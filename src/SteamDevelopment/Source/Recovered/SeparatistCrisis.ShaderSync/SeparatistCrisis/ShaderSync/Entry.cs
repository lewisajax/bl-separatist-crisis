#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Engine.Options;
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

	private float _elapsed;

	private int _zeroPolls;

	private ScreenBase _screen;

	private GauntletLayer _layer;

	private ShaderStatusVM _vm = new ShaderStatusVM();

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		CrisisLoadingArt.Install();
		CrisisCityPresentation.Install();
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
				TaleWorlds.Library.Debug.Print("[SC ShaderSync] Installed " + num + " shader file(s) to " + text6);
			}
		}
		catch (Exception ex)
		{
			TaleWorlds.Library.Debug.Print("[SC ShaderSync] Non-fatal shader sync error: " + ex.Message);
		}
	}

	private static void RepairTerrain(string root)
	{
	}

	private void StartWarmup()
	{
		if (CrisisWarmupManager.Active)
		{
			return;
		}
		try
		{
			CrisisWarmupManager.Active = true;
			_vm.Status = "Opening a small shader warmup battle. Move and shoot; leave when ready.";
			MBGameManager.StartNewGame(new CrisisWarmupManager());
		}
		catch (Exception ex)
		{
			CrisisWarmupManager.Active = false;
			_vm.Status = "Could not start shader warmup. See log.";
			TaleWorlds.Library.Debug.Print("[SC Warmup] " + ex);
		}
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		CheckHighShaderScattering();
		base.OnMissionBehaviorInitialize(mission);
		if (CrisisWarmupManager.Active && !GameNetwork.IsMultiplayer)
		{
			mission.AddMissionBehavior(new WarmupMonitor());
		}
	}

	private void RequestCompile()
	{
		try
		{
			int numberOfShaderCompilationsInProgress = Utilities.GetNumberOfShaderCompilationsInProgress();
			string fullName = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)).FullName).FullName).FullName).FullName;
			bool flag = File.Exists(System.IO.Path.Combine(fullName, "bin", "Win64_Shipping_Client", "dbsapi.exe")) || File.Exists(System.IO.Path.Combine(fullName, "bin", "Win64_Shipping_wEditor", "dbsapi.exe"));
			string text = "Shader jobs: " + numberOfShaderCompilationsInProgress + (flag ? ". Use editor Publish Module for bulk compilation." : ". Bulk compiler dbsapi.exe not installed; runtime compilation active.");
			_vm.Status = text;
			TaleWorlds.Library.Debug.Print("[SC ShaderSync] " + text);
		}
		catch (Exception ex)
		{
			_vm.Status = "Shader status unavailable; see game log.";
			TaleWorlds.Library.Debug.Print("[SC ShaderSync] Queue status: " + ex.Message);
		}
	}

	private void CheckBarc()
	{
		try
		{
			MetaMesh copy = MetaMesh.GetCopy("swsc_barc_native_horse32_speeder", showErrors: false, mayReturnNull: true);
			if (copy == null)
			{
				_vm.Status = "BARC mesh NOT FOUND. Reinstall BARC asset packages.";
				TaleWorlds.Library.Debug.Print("[SC BARC Diagnose] Mesh NOT FOUND.");
				return;
			}
			int meshCount = copy.MeshCount;
			TaleWorlds.Library.Debug.Print("[SC BARC Diagnose] Mesh found; submeshes=" + meshCount);
			for (int i = 0; i < meshCount; i++)
			{
				Mesh meshAtIndex = copy.GetMeshAtIndex(i);
				Material material = ((meshAtIndex != null) ? meshAtIndex.GetMaterial() : null);
				Shader shader = ((material != null) ? material.GetShader() : null);
				TaleWorlds.Library.Debug.Print("[SC BARC Diagnose] Part " + i + " " + ((meshAtIndex != null) ? meshAtIndex.Name : null) + " material=" + ((material != null) ? material.Name : null) + " shader=" + ((shader != null) ? shader.Name : null));
			}
			_vm.Status = "BARC mesh found: " + meshCount + " parts. See game log for material/shader details.";
		}
		catch (Exception ex)
		{
			_vm.Status = "BARC resource check failed; see game log.";
			TaleWorlds.Library.Debug.Print("[SC BARC Diagnose] " + ex);
		}
	}

	protected override void OnApplicationTick(float dt)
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
					_seenWork = true;
					_zeroPolls = 0;
				}
				if (numberOfShaderCompilationsInProgress == 0)
				{
					_zeroPolls++;
				}
				TaleWorlds.Library.Debug.Print("[SC ShaderSync] Active compilation jobs: " + numberOfShaderCompilationsInProgress);
				_vm.Status = "Shaders compiling / queued: " + numberOfShaderCompilationsInProgress + "  |  Stay on the main menu";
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
			TaleWorlds.Library.Debug.Print("[SC ShaderSync] Compile/status: " + ex.Message);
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
		base.OnBeforeInitialModuleScreenSetAsRoot();
		RegisterScatteringCompatibility();
		CheckHighShaderScattering();
		CrisisLoadingArt.Install();
		CrisisCityPresentation.Install();
		if (!_registered)
		{
			TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_compile_shaders", new TextObject("Compile Shaders (Warmup)"), 9500, StartWarmup, () => (CrisisWarmupManager.Active, new TextObject("Warmup already active."))));
			TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_shader_status", new TextObject("Check Shader Status"), 9502, RequestCompile, () => (false, new TextObject(""))));
			TaleWorlds.MountAndBlade.Module.CurrentModule.AddInitialStateOption(new InitialStateOption("sc_check_barc", new TextObject("Check BARC Assets"), 9501, CheckBarc, () => (false, new TextObject(""))));
			_registered = true;
		}
		if (!_notified && _copiedCount > 0)
		{
			_notified = true;
			InformationManager.DisplayMessage(new InformationMessage("Separatist Crisis installed " + _copiedCount + " custom shader files. If planets look flat on this first launch, restart the game once."));
		}
	}

	private static void RegisterScatteringCompatibility()
	{
		NativeOptions.OnNativeOptionsApplied -= CheckHighShaderScattering;
		NativeOptions.OnNativeOptionsApplied += CheckHighShaderScattering;
	}

	private static void CheckHighShaderScattering()
	{
		try
		{
			if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.ShaderQuality) >= 2f)
			{
				NativeOptions.SetConfig(NativeOptions.NativeOptionsType.ShaderQuality, 1f);
				NativeOptions.ApplyConfigChanges(resizeWindow: false);
			}
		}
		catch (Exception value)
		{
			Trace.WriteLine(value);
		}
	}
}
