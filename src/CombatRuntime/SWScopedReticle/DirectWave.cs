using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Runtime.InteropServices;
namespace SWScopedReticle {
 // Bounded PCM playback outside the failing FMOD event dispatch. No game API calls on the worker.
 public sealed class DirectWave : IDisposable {
  [StructLayout(LayoutKind.Sequential,Pack=2)] struct Format { public ushort tag,channels;public uint rate,bytes;public ushort align,bits,extra; }
  [StructLayout(LayoutKind.Sequential)] struct Header {public IntPtr data;public uint length,recorded;public UIntPtr user;public uint flags,loops;public IntPtr next;public UIntPtr reserved;}
  [DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr h,uint dev,ref Format fmt,IntPtr cb,IntPtr inst,uint flags);
  [DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr h);
  [DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr h);
  const int Rate=48000, Frames=960, MaxVoices=24;
  sealed class Voice {public float[] Sample;public int Index;public float Gain;public bool Local;}
  sealed class Block {public IntPtr H,D;public bool Prepared,Queued;}
  readonly object gate=new object();
  readonly List<Voice> pending=new List<Voice>();
  readonly Dictionary<string,List<float[]>> samples=new Dictionary<string,List<float[]>>(StringComparer.Ordinal);
  readonly Random random=new Random(1907);
  readonly AutoResetEvent wake=new AutoResetEvent(false);
  Thread thread; volatile bool stop,ready,failed; public volatile string Status="starting";
  public bool Ready {get{return ready&&!failed&&!stop;}}
  public int FamilyCount {get{return samples.Count;}}
  public DirectWave(string root,bool start=true) {
   var families=new Dictionary<string,string>{{"dc15","sw_dc15_shot_*.wav"},{"dc15le","sw_dc15le_shot_*.wav"},{"ee3","sw_ee3_shot_*.wav"},{"e5","sw_e5_shot_*.wav"},{"t21","sw_t21_shot_*.wav"},{"relby","sw_relby_shot_*.wav"},{"bf2_dl44","sw_bf2_dl44_shot_*.wav"},{"dc17","sw_dc17_shot_*.wav"},{"droideka","sw_dk_fire_*.wav"}};
   foreach(var kv in families){var list=new List<float[]>();string dir=Path.Combine(root,kv.Key=="droideka"?"droideka":"blaster");foreach(string file in Directory.GetFiles(dir,kv.Value)){list.Add(ReadPcm(file));}if(list.Count==0)throw new IOException("Missing Hemp family "+kv.Key);samples.Add(kv.Key,list);}
   if(start){thread=new Thread(Run);thread.IsBackground=true;thread.Name="SW bounded blaster PCM";thread.Start();}
  }
  public static float[] ReadPcm(string file){
   using(var br=new BinaryReader(File.OpenRead(file))){
    if(br.ReadUInt32()!=0x46464952)throw new IOException("RIFF expected");br.ReadUInt32();if(br.ReadUInt32()!=0x45564157)throw new IOException("WAVE expected");
    int channels=0,rate=0,bits=0,tag=0;byte[] data=null;
    while(br.BaseStream.Position+8<=br.BaseStream.Length){uint id=br.ReadUInt32(),len=br.ReadUInt32();long end=br.BaseStream.Position+len;if(end>br.BaseStream.Length)throw new IOException("Bad WAV length");
     if(id==0x20746d66){if(len<16)throw new IOException("Bad fmt");tag=br.ReadUInt16();channels=br.ReadUInt16();rate=br.ReadInt32();br.ReadUInt32();br.ReadUInt16();bits=br.ReadUInt16();}
     else if(id==0x61746164){if(len>8000000)throw new IOException("Oversized shot");data=br.ReadBytes((int)len);}
     br.BaseStream.Position=Math.Min(end+(len&1),br.BaseStream.Length);
    }
    if(tag!=1||bits!=16||channels<1||channels>2||rate<8000||rate>96000||data==null)throw new IOException("Expected PCM16 "+file);
    int count=data.Length/(channels*2);if(count<10)throw new IOException("Empty shot");
    float[] mono=new float[count];for(int i=0;i<count;i++){float v=0;for(int c=0;c<channels;c++)v+=BitConverter.ToInt16(data,(i*channels+c)*2)/32768f;mono[i]=v/channels;}
    if(rate==Rate)return mono;
    float[] dst=new float[(int)((long)count*Rate/rate)];for(int i=0;i<dst.Length;i++){double t=i*(double)rate/Rate;int j=Math.Min((int)t,count-1);dst[i]=mono[j]+(mono[Math.Min(j+1,count-1)]-mono[j])*(float)(t-j);}return dst;
   }
  }
  public bool Enqueue(string family,float gain,bool local){
   if(!Ready)return false;
   if(gain<=.001f)return true;
   List<float[]> list;if(!samples.TryGetValue(family,out list))return false;
   lock(gate){if(stop)return false;if(pending.Count>=48){if(!local)return true;int j=pending.FindIndex(v=>!v.Local);if(j<0)j=0;pending.RemoveAt(j);}pending.Add(new Voice{Sample=list[random.Next(list.Count)],Gain=Math.Min(1f,gain),Local=local});}
   wake.Set();return true;
  }
  void Run(){
   IntPtr h=IntPtr.Zero;var blocks=new List<Block>();uint sz=(uint)Marshal.SizeOf(typeof(Header));var active=new List<Voice>();var mix=new float[Frames];var pcm=new short[Frames*2];
   try{
    Format fmt=new Format{tag=1,channels=2,rate=Rate,bytes=Rate*4,align=4,bits=16,extra=0};
    uint err=waveOutOpen(out h,0xffffffff,ref fmt,IntPtr.Zero,IntPtr.Zero,0);if(err!=0)throw new IOException("waveOutOpen "+err);
    for(int i=0;i<3;i++){var b=new Block();blocks.Add(b);b.H=Marshal.AllocHGlobal((int)sz);b.D=Marshal.AllocHGlobal(Frames*4);var hdr=new Header{data=b.D,length=Frames*4};Marshal.StructureToPtr(hdr,b.H,false);err=waveOutPrepareHeader(h,b.H,sz);if(err!=0)throw new IOException("prepare "+err);b.Prepared=true;}
    ready=true;Status="PCM output open";
    while(!stop){
     bool wrote=false;
     foreach(var b in blocks){
      if(stop)break;
      var hdr=(Header)Marshal.PtrToStructure(b.H,typeof(Header));if(b.Queued&&(hdr.flags&1)==0)continue;
      lock(gate){foreach(var v in pending){if(active.Count>=MaxVoices){int j=active.FindIndex(x=>!x.Local);if(j<0){if(!v.Local)continue;j=0;}active.RemoveAt(j);}active.Add(v);}pending.Clear();}
      Array.Clear(mix,0,mix.Length);
      for(int j=active.Count-1;j>=0;j--){var v=active[j];int n=Math.Min(Frames,v.Sample.Length-v.Index);for(int k=0;k<n;k++)mix[k]+=v.Sample[v.Index+k]*v.Gain;v.Index+=n;if(v.Index>=v.Sample.Length)active.RemoveAt(j);}
      for(int k=0;k<Frames;k++){float f=mix[k];f=f/(1f+Math.Abs(f)*.35f);short v=(short)(Math.Max(-1f,Math.Min(1f,f))*32760);pcm[2*k]=pcm[2*k+1]=v;}
      Marshal.Copy(pcm,0,b.D,pcm.Length);err=waveOutWrite(h,b.H,sz);if(err!=0)throw new IOException("write "+err);b.Queued=true;wrote=true;
     }
     if(!wrote)wake.WaitOne(5);
    }
   }catch(Exception e){failed=true;Status=e.Message;}
   finally{ready=false;if(h!=IntPtr.Zero){waveOutReset(h);foreach(var b in blocks)if(b.Prepared)waveOutUnprepareHeader(h,b.H,sz);waveOutClose(h);}foreach(var b in blocks){if(b.H!=IntPtr.Zero)Marshal.FreeHGlobal(b.H);if(b.D!=IntPtr.Zero)Marshal.FreeHGlobal(b.D);}wake.Dispose();}
  }
  public void Dispose(){stop=true;try{wake.Set();}catch(ObjectDisposedException){}}
 }
}
