using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.ShaderSync;

public sealed class Entry : MBSubModuleBase
{
	private static int _copiedCount;

	private static bool _notified;

	private bool _registered;

	private bool _requested;

	private bool _running;

	private bool _seenWork;

	private float _poll;

	private float _elapsed; private int _zeroPolls;

	private ScreenBase _screen;

	private GauntletLayer _layer;

	private ShaderStatusVM _vm = new ShaderStatusVM();

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad(); CrisisLoadingArt.Install(); CrisisCityPresentation.Install();
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(location))
			{
				return;
			}
			string directoryName = System.IO.Path.GetDirectoryName(location);
			string text = ((directoryName == null) ? null : Directory.GetParent(directoryName)?.FullName);
			string text2 = ((text == null) ? null : Directory.GetParent(text)?.FullName);
			string text3 = ((text2 == null) ? null : Directory.GetParent(text2)?.FullName);
			string text4 = ((text3 == null) ? null : Directory.GetParent(text3)?.FullName);
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text4))
			{
				return;
			}
			RepairTerrain(text4);
			string text5 = System.IO.Path.Combine(text2, "ModuleData", "Shaders", "Sources", "SepCrisis");
			if (!Directory.Exists(text5))
			{
				return;
			}
			string text6 = System.IO.Path.Combine(text4, "Shaders", "Sources", "SepCrisis");
			Directory.CreateDirectory(text6);
			int num = 0;
			string[] files = Directory.GetFiles(text5, "*", SearchOption.AllDirectories);
			foreach (string text7 in files)
			{
				string path = text7.Substring(text5.Length).TrimStart(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
				string text8 = System.IO.Path.Combine(text6, path);
				string directoryName2 = System.IO.Path.GetDirectoryName(text8);
				if (!string.IsNullOrEmpty(directoryName2))
				{
					Directory.CreateDirectory(directoryName2);
				}
				bool flag = !File.Exists(text8);
				if (!flag)
				{
					FileInfo fileInfo = new FileInfo(text7);
					FileInfo fileInfo2 = new FileInfo(text8);
					if (fileInfo.Length != fileInfo2.Length || !SameContent(text7, text8))
					{
						flag = true;
					}
				}
				if (flag)
				{
					File.Copy(text7, text8, overwrite: true);
					num++;
				}
			}
			_copiedCount = num;
			if (num > 0)
			{
				Debug.Print("[SC ShaderSync] Installed " + num + " shader file(s) to " + text6);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC ShaderSync] Non-fatal shader sync error: " + ex.Message);
		}
	}

	private static void RepairTerrain(string root)
	{
		try
		{
			string text = System.IO.Path.Combine(root, "Shaders", "Sources", "terrain_pixel_functions.rsh");
			if (!File.Exists(text))
			{
				return;
			}
			string text2 = File.ReadAllText(text);
			if (!text2.Contains("final_world_space_normal = final_world_space_normal * rsqrt(max(dot(final_world_space_normal, final_world_space_normal), 1e-12f));"))
			{
				if (Regex.Matches(text2, "(?m)(final_world_space_normal\\s*=\\s*lerp\\(final_world_space_normal,\\s*node_normal,\\s*vista_blend_weight\\s*\\);\\s*\\r?\\n[ \\t]*)final_world_space_normal\\s*=\\s*normalize\\(final_world_space_normal\\);").Count != 1)
				{
					Debug.Print("[SC ShaderSync] Terrain source differs; left unchanged.");
					return;
				}
				string destFileName = text + ".sc-backup-" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
				File.Copy(text, destFileName, overwrite: false);
				byte[] array = File.ReadAllBytes(text);
				bool encoderShouldEmitUTF8Identifier = array.Length >= 3 && array[0] == 239 && array[1] == 187 && array[2] == 191;
				File.WriteAllText(text, Regex.Replace(text2, "(?m)(final_world_space_normal\\s*=\\s*lerp\\(final_world_space_normal,\\s*node_normal,\\s*vista_blend_weight\\s*\\);\\s*\\r?\\n[ \\t]*)final_world_space_normal\\s*=\\s*normalize\\(final_world_space_normal\\);", "$1final_world_space_normal = final_world_space_normal * rsqrt(max(dot(final_world_space_normal, final_world_space_normal), 1e-12f));"), new UTF8Encoding(encoderShouldEmitUTF8Identifier));
				Debug.Print("[SC ShaderSync] Guarded terrain normal; restart required if already loaded.");
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC ShaderSync] Terrain repair not applied: " + ex.Message);
		}
	}

	private void StartWarmup() { if(CrisisWarmupManager.Active)return; try { CrisisWarmupManager.Active=true; _vm.Status="Opening a small shader warmup battle. Move and shoot; leave when ready."; MBGameManager.StartNewGame(new CrisisWarmupManager()); } catch(Exception ex) { CrisisWarmupManager.Active=false; _vm.Status="Could not start shader warmup. See log."; Debug.Print("[SC Warmup] "+ex); } } public override void OnMissionBehaviorInitialize(Mission mission) { base.OnMissionBehaviorInitialize(mission); if(CrisisWarmupManager.Active&&!GameNetwork.IsMultiplayer) mission.AddMissionBehavior(new WarmupMonitor()); } private void RequestCompile() { try { var n = Utilities.GetNumberOfShaderCompilationsInProgress(); string root = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)).FullName).FullName).FullName).FullName; bool compiler = File.Exists(System.IO.Path.Combine(root,"bin","Win64_Shipping_Client","dbsapi.exe")) || File.Exists(System.IO.Path.Combine(root,"bin","Win64_Shipping_wEditor","dbsapi.exe")); string message = "Shader jobs: " + n + (compiler ? ". Use editor Publish Module for bulk compilation." : ". Bulk compiler dbsapi.exe not installed; runtime compilation active."); _vm.Status=message; Debug.Print("[SC ShaderSync] "+message); } catch(Exception ex) { _vm.Status="Shader status unavailable; see game log."; Debug.Print("[SC ShaderSync] Queue status: "+ex.Message); } } private void CheckBarc() { try { var mesh=MetaMesh.GetCopy("swsc_barc_native_horse32_speeder",false,true); if(mesh==null) { _vm.Status="BARC mesh NOT FOUND. Reinstall BARC asset packages."; Debug.Print("[SC BARC Diagnose] Mesh NOT FOUND."); return; } int n=mesh.MeshCount; Debug.Print("[SC BARC Diagnose] Mesh found; submeshes="+n); for(int i=0;i<n;i++) { var part=mesh.GetMeshAtIndex(i); var mat=part?.GetMaterial(); var shader=mat?.GetShader(); Debug.Print("[SC BARC Diagnose] Part "+i+" "+part?.Name+" material="+mat?.Name+" shader="+shader?.Name); } _vm.Status="BARC mesh found: "+n+" parts. See game log for material/shader details."; } catch(Exception ex) { _vm.Status="BARC resource check failed; see game log."; Debug.Print("[SC BARC Diagnose] "+ex); } } protected override void OnApplicationTick(float dt)
	{
		base.OnApplicationTick(dt);
		try
		{
			ScreenBase topScreen = ScreenManager.TopScreen;
			if (topScreen != _screen)
			{
				if (_screen != null && _layer != null)
				{
					_screen.RemoveLayer(_layer);
				}
				_screen = topScreen;
				_layer = null;
				if (topScreen is MBInitialScreenBase)
				{
					_layer = new GauntletLayer("SCShaderStatus", 100);
					_layer.LoadMovie("SCShaderStatus", _vm);
					topScreen.AddLayer(_layer);
				}
			}
			if (!_running)
			{
				return;
			}
			_poll += dt;
			_elapsed += dt;
			if (!(_poll < 3f))
			{
				_poll = 0f;
				int numberOfShaderCompilationsInProgress = Utilities.GetNumberOfShaderCompilationsInProgress();
				if (numberOfShaderCompilationsInProgress > 0)
				{
					_seenWork = true; _zeroPolls = 0;
				}
				if (numberOfShaderCompilationsInProgress == 0) _zeroPolls++; Debug.Print("[SC ShaderSync] Active compilation jobs: " + numberOfShaderCompilationsInProgress); _vm.Status = "Shaders compiling / queued: " + numberOfShaderCompilationsInProgress + "  |  Stay on the main menu";
				if (numberOfShaderCompilationsInProgress == 0 && ((_seenWork && _zeroPolls >= 2) || (!_seenWork && _elapsed >= 30f)))
				{
					_running = false;
					_vm.Status = (_seenWork ? "Shader queue empty. Check the log for compiler errors." : "No shader jobs reported. Bulk compilation not verified; see log.");
				}
			}
		}
		catch (Exception ex)
		{
			_requested = false;
			_running = false;
			_vm.Status = "Shader compiler unavailable: see game log.";
			Debug.Print("[SC ShaderSync] Compile/status: " + ex.Message);
		}
	}

	private static bool SameContent(string a, string b)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(a);
		using FileStream inputStream2 = File.OpenRead(b);
		return Convert.ToBase64String(sHA.ComputeHash(inputStream)) == Convert.ToBase64String(sHA.ComputeHash(inputStream2));
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot(); CrisisLoadingArt.Install(); CrisisCityPresentation.Install();
		if (!_registered)
		{
			TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_compile_shaders", new TextObject("Compile Shaders (Warmup)"), 9500, StartWarmup, () => (CrisisWarmupManager.Active, new TextObject("Warmup already active.")))); TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_shader_status",new TextObject("Check Shader Status"),9502,RequestCompile,()=> (false,new TextObject("")))); TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_check_barc", new TextObject("Check BARC Assets"), 9501, CheckBarc, () => (false, new TextObject(""))));
			_registered = true;
		}
		if (!_notified && _copiedCount > 0)
		{
			_notified = true;
			InformationManager.DisplayMessage(new InformationMessage("Separatist Crisis installed " + _copiedCount + " custom shader files. If planets look flat on this first launch, restart the game once."));
		}
	}
}



