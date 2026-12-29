using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace SWScopedReticle;

public sealed class DirectWave : IDisposable
{
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	private struct Format
	{
		public ushort tag;

		public ushort channels;

		public uint rate;

		public uint bytes;

		public ushort align;

		public ushort bits;

		public ushort extra;
	}

	private struct Header
	{
		public IntPtr data;

		public uint length;

		public uint recorded;

		public UIntPtr user;

		public uint flags;

		public uint loops;

		public IntPtr next;

		public UIntPtr reserved;
	}

	private sealed class Voice
	{
		public float[] Sample;

		public int Index;

		public float Gain;

		public bool Local;
	}

	private sealed class Block
	{
		public IntPtr H;

		public IntPtr D;

		public bool Prepared;

		public bool Queued;
	}

	private const int Rate = 48000;

	private const int Frames = 960;

	private const int MaxVoices = 24;

	private readonly object gate = new object();

	private readonly List<Voice> pending = new List<Voice>();

	private readonly Dictionary<string, List<float[]>> samples = new Dictionary<string, List<float[]>>(StringComparer.Ordinal);

	private readonly Random random = new Random(1907);

	private readonly AutoResetEvent wake = new AutoResetEvent(initialState: false);

	private Thread thread;

	private volatile bool stop;

	private volatile bool ready;

	private volatile bool failed;

	public volatile string Status = "starting";

	public bool Ready
	{
		get
		{
			if (ready && !failed)
			{
				return !stop;
			}
			return false;
		}
	}

	public int FamilyCount => samples.Count;

	[DllImport("winmm.dll")]
	private static extern uint waveOutOpen(out IntPtr h, uint dev, ref Format fmt, IntPtr cb, IntPtr inst, uint flags);

	[DllImport("winmm.dll")]
	private static extern uint waveOutPrepareHeader(IntPtr h, IntPtr p, uint size);

	[DllImport("winmm.dll")]
	private static extern uint waveOutWrite(IntPtr h, IntPtr p, uint size);

	[DllImport("winmm.dll")]
	private static extern uint waveOutUnprepareHeader(IntPtr h, IntPtr p, uint size);

	[DllImport("winmm.dll")]
	private static extern uint waveOutReset(IntPtr h);

	[DllImport("winmm.dll")]
	private static extern uint waveOutClose(IntPtr h);

	public DirectWave(string root, bool start = true)
	{
		foreach (KeyValuePair<string, string> item in new Dictionary<string, string>
		{
			{ "dc15", "sw_dc15_shot_*.wav" },
			{ "dc15le", "sw_dc15le_shot_*.wav" },
			{ "ee3", "sw_ee3_shot_*.wav" },
			{ "e5", "sw_e5_shot_*.wav" },
			{ "t21", "sw_t21_shot_*.wav" },
			{ "relby", "sw_relby_shot_*.wav" },
			{ "bf2_dl44", "sw_bf2_dl44_shot_*.wav" },
			{ "dc17", "sw_dc17_shot_*.wav" },
			{ "droideka", "sw_dk_fire_*.wav" }
		})
		{
			List<float[]> list = new List<float[]>();
			string[] files = Directory.GetFiles(Path.Combine(root, (item.Key == "droideka") ? "droideka" : "blaster"), item.Value);
			foreach (string file in files)
			{
				list.Add(ReadPcm(file));
			}
			if (list.Count == 0)
			{
				throw new IOException("Missing Hemp family " + item.Key);
			}
			samples.Add(item.Key, list);
		}
		if (start)
		{
			thread = new Thread(Run);
			thread.IsBackground = true;
			thread.Name = "SW bounded blaster PCM";
			thread.Start();
		}
	}

	public static float[] ReadPcm(string file)
	{
		using BinaryReader binaryReader = new BinaryReader(File.OpenRead(file));
		if (binaryReader.ReadUInt32() != 1179011410)
		{
			throw new IOException("RIFF expected");
		}
		binaryReader.ReadUInt32();
		if (binaryReader.ReadUInt32() != 1163280727)
		{
			throw new IOException("WAVE expected");
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		byte[] array = null;
		while (binaryReader.BaseStream.Position + 8 <= binaryReader.BaseStream.Length)
		{
			uint num5 = binaryReader.ReadUInt32();
			uint num6 = binaryReader.ReadUInt32();
			long num7 = binaryReader.BaseStream.Position + num6;
			if (num7 > binaryReader.BaseStream.Length)
			{
				throw new IOException("Bad WAV length");
			}
			switch (num5)
			{
			case 544501094u:
				if (num6 < 16)
				{
					throw new IOException("Bad fmt");
				}
				num4 = binaryReader.ReadUInt16();
				num = binaryReader.ReadUInt16();
				num2 = binaryReader.ReadInt32();
				binaryReader.ReadUInt32();
				binaryReader.ReadUInt16();
				num3 = binaryReader.ReadUInt16();
				break;
			case 1635017060u:
				if (num6 > 8000000)
				{
					throw new IOException("Oversized shot");
				}
				array = binaryReader.ReadBytes((int)num6);
				break;
			}
			binaryReader.BaseStream.Position = Math.Min(num7 + (num6 & 1), binaryReader.BaseStream.Length);
		}
		if (num4 != 1 || num3 != 16 || num < 1 || num > 2 || num2 < 8000 || num2 > 96000 || array == null)
		{
			throw new IOException("Expected PCM16 " + file);
		}
		int num8 = array.Length / (num * 2);
		if (num8 < 10)
		{
			throw new IOException("Empty shot");
		}
		float[] array2 = new float[num8];
		for (int i = 0; i < num8; i++)
		{
			float num9 = 0f;
			for (int j = 0; j < num; j++)
			{
				num9 += (float)BitConverter.ToInt16(array, (i * num + j) * 2) / 32768f;
			}
			array2[i] = num9 / (float)num;
		}
		if (num2 == 48000)
		{
			return array2;
		}
		float[] array3 = new float[(int)((long)num8 * 48000L / num2)];
		for (int k = 0; k < array3.Length; k++)
		{
			double num10 = (double)k * (double)num2 / 48000.0;
			int num11 = Math.Min((int)num10, num8 - 1);
			array3[k] = array2[num11] + (array2[Math.Min(num11 + 1, num8 - 1)] - array2[num11]) * (float)(num10 - (double)num11);
		}
		return array3;
	}

	public bool Enqueue(string family, float gain, bool local)
	{
		if (!Ready)
		{
			return false;
		}
		if (gain <= 0.001f)
		{
			return true;
		}
		if (!samples.TryGetValue(family, out var value))
		{
			return false;
		}
		lock (gate)
		{
			if (stop)
			{
				return false;
			}
			if (pending.Count >= 48)
			{
				if (!local)
				{
					return true;
				}
				int num = pending.FindIndex((Voice v) => !v.Local);
				if (num < 0)
				{
					num = 0;
				}
				pending.RemoveAt(num);
			}
			pending.Add(new Voice
			{
				Sample = value[random.Next(value.Count)],
				Gain = Math.Min(1f, gain),
				Local = local
			});
		}
		wake.Set();
		return true;
	}

	private void Run()
	{
		IntPtr h = IntPtr.Zero;
		List<Block> list = new List<Block>();
		uint num = (uint)Marshal.SizeOf(typeof(Header));
		List<Voice> list2 = new List<Voice>();
		float[] array = new float[960];
		short[] array2 = new short[1920];
		try
		{
			Format fmt = new Format
			{
				tag = 1,
				channels = 2,
				rate = 48000u,
				bytes = 192000u,
				align = 4,
				bits = 16,
				extra = 0
			};
			uint num2 = waveOutOpen(out h, uint.MaxValue, ref fmt, IntPtr.Zero, IntPtr.Zero, 0u);
			if (num2 != 0)
			{
				throw new IOException("waveOutOpen " + num2);
			}
			for (int i = 0; i < 3; i++)
			{
				Block block = new Block();
				list.Add(block);
				block.H = Marshal.AllocHGlobal((int)num);
				block.D = Marshal.AllocHGlobal(3840);
				Marshal.StructureToPtr(new Header
				{
					data = block.D,
					length = 3840u
				}, block.H, fDeleteOld: false);
				num2 = waveOutPrepareHeader(h, block.H, num);
				if (num2 != 0)
				{
					throw new IOException("prepare " + num2);
				}
				block.Prepared = true;
			}
			ready = true;
			Status = "PCM output open";
			while (!stop)
			{
				bool flag = false;
				foreach (Block item in list)
				{
					if (stop)
					{
						break;
					}
					Header header = (Header)Marshal.PtrToStructure(item.H, typeof(Header));
					if (item.Queued && (header.flags & 1) == 0)
					{
						continue;
					}
					lock (gate)
					{
						foreach (Voice item2 in pending)
						{
							if (list2.Count >= 24)
							{
								int num3 = list2.FindIndex((Voice x) => !x.Local);
								if (num3 < 0)
								{
									if (!item2.Local)
									{
										continue;
									}
									num3 = 0;
								}
								list2.RemoveAt(num3);
							}
							list2.Add(item2);
						}
						pending.Clear();
					}
					Array.Clear(array, 0, array.Length);
					for (int num4 = list2.Count - 1; num4 >= 0; num4--)
					{
						Voice voice = list2[num4];
						int num5 = Math.Min(960, voice.Sample.Length - voice.Index);
						for (int num6 = 0; num6 < num5; num6++)
						{
							array[num6] += voice.Sample[voice.Index + num6] * voice.Gain;
						}
						voice.Index += num5;
						if (voice.Index >= voice.Sample.Length)
						{
							list2.RemoveAt(num4);
						}
					}
					for (int num7 = 0; num7 < 960; num7++)
					{
						float num8 = array[num7];
						num8 /= 1f + Math.Abs(num8) * 0.35f;
						short num9 = (short)(Math.Max(-1f, Math.Min(1f, num8)) * 32760f);
						array2[2 * num7] = (array2[2 * num7 + 1] = num9);
					}
					Marshal.Copy(array2, 0, item.D, array2.Length);
					num2 = waveOutWrite(h, item.H, num);
					if (num2 != 0)
					{
						throw new IOException("write " + num2);
					}
					item.Queued = true;
					flag = true;
				}
				if (!flag)
				{
					wake.WaitOne(5);
				}
			}
		}
		catch (Exception ex)
		{
			failed = true;
			Status = ex.Message;
		}
		finally
		{
			ready = false;
			if (h != IntPtr.Zero)
			{
				waveOutReset(h);
				foreach (Block item3 in list)
				{
					if (item3.Prepared)
					{
						waveOutUnprepareHeader(h, item3.H, num);
					}
				}
				waveOutClose(h);
			}
			foreach (Block item4 in list)
			{
				if (item4.H != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(item4.H);
				}
				if (item4.D != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(item4.D);
				}
			}
			wake.Dispose();
		}
	}

	public void Dispose()
	{
		stop = true;
		try
		{
			wake.Set();
		}
		catch (ObjectDisposedException)
		{
		}
	}
}
