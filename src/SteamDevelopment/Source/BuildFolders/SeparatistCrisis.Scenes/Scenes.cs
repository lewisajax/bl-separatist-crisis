using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;

[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright c 2020-2025 Separatist Crisis Team")]
[assembly: AssemblyDescription("Unofficial Star Wars total overhaul mod for Mount & Blade II: Bannerlord")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0+42b1a5095e3ccbbe24cf91a98415f032eff45828")]
[assembly: AssemblyProduct("Separatist Crisis mod for Bannerlord")]
[assembly: AssemblyTitle("SeparatistCrisis.Scenes")]
[assembly: AssemblyMetadata("GameVersion", "v1.5.7")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	[CompilerGenerated]
	[Embedded]
	internal sealed class EmbeddedAttribute : Attribute
	{
	}
}
namespace System.Runtime.CompilerServices
{
	[CompilerGenerated]
	[Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			NullableFlags = new byte[1] { P_0 };
		}

		public NullableAttribute(byte[] P_0)
		{
			NullableFlags = P_0;
		}
	}
	[CompilerGenerated]
	[Embedded]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			Flag = P_0;
		}
	}
}
namespace SeparatistCrisis.Scenes
{
	public sealed class SubModule : MBSubModuleBase
	{
		public static readonly string Version = "v" + typeof(SubModule).Assembly.GetName().Version.ToString(3);

		public static readonly string Name = typeof(SubModule).Namespace;

		public static readonly string DisplayName = new TextObject("{=MYz8nKqq}" + Name).ToString();

		internal static readonly Color StdTextColor = Color.FromUint(15822118u);

		private bool _hasLoaded;

		internal static SubModule Instance { get; set; } = null;

		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			Instance = this;
            TownEntryCasualtyGuard.Install();
		}

		protected override void OnSubModuleUnloaded()
		{
			base.OnSubModuleUnloaded();
		}

		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
		}

		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			base.OnBeforeInitialModuleScreenSetAsRoot();
			if (!_hasLoaded)
			{
				_hasLoaded = true;
				InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=hPERH3u4}Loaded {NAME}").SetTextVariable("NAME", DisplayName).ToString(), StdTextColor));
			}
		}

		private void TransferShaders(string moduleName)
		{
			string moduleFullPath = ModuleHelper.GetModuleFullPath(moduleName);
			if (moduleFullPath == null || moduleFullPath.Length <= 0)
			{
				MBDebug.Print("Could not find the module path.");
				return;
			}
			string directoryName = System.IO.Path.GetDirectoryName(System.IO.Path.Combine(typeof(BasePath).Assembly.Location, "/../../Shaders"));
			if (directoryName == null)
			{
				MBDebug.Print("There is no Shaders folder to be found in the base game directory.");
				return;
			}
			string path = System.IO.Path.Combine(moduleFullPath, "/ModuleData/Shaders");
			string[] directories = Directory.GetDirectories(path);
			string[] array = directories;
			foreach (string text in array)
			{
				InformationManager.DisplayMessage(new InformationMessage(text ?? "", StdTextColor));
			}
		}
	}
}
namespace SeparatistCrisis.Scenes.Tasks
{
	public static class SCParallel
	{
		private static SCParallelDriver _driver;

		public static void InitializeAndSetImplementation()
		{
			SCParallelDriver driver = new SCParallelDriver();
			_driver = driver;
		}

		public static ParallelLoopResult ForEach<TSource>(IEnumerable<TSource> source, Action<TSource> body)
		{
			return TWParallel.ForEach(source, body);
		}

		public static void For(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
		{
			TWParallel.For(fromInclusive, toExclusive, body, grainSize);
		}

		public static void ForWithoutRenderThread(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
		{
			TWParallel.ForWithoutRenderThread(fromInclusive, toExclusive, body, grainSize);
		}

		public static void For(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize = 16)
		{
			TWParallel.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
		}

		public static async Task ForWhenAll(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
		{
			await _driver.ForWhenAll(fromInclusive, toExclusive, body, grainSize);
		}
	}
	public sealed class SCParallelDriver : IParallelDriver
	{
		private DefaultParallelDriver _driver = new DefaultParallelDriver();

		public void For(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
		{
			_driver.For(fromInclusive, toExclusive, body, grainSize);
		}

		public void ForWithoutRenderThread(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
		{
			_driver.For(fromInclusive, toExclusive, body, grainSize);
		}

		public void ForWithoutRenderThreadDt(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize)
		{
			_driver.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
		}

		public void For(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize)
		{
			_driver.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
		}

		public async Task ForRes(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
		{
			Parallel.ForEach(Partitioner.Create(fromInclusive, toExclusive, grainSize), Common.ParallelOptions, (Tuple<int, int> range, ParallelLoopState loopState) =>
			{
				body(range.Item1, range.Item2);
			});
		}

		public async Task ForWhenAll(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
		{
			await Task.WhenAll(Task.Run(() => ForRes(fromInclusive, toExclusive, body, grainSize)));
		}

		public ulong GetMainThreadId()
		{
			return _driver.GetMainThreadId();
		}

		public ulong GetCurrentThreadId()
		{
			return _driver.GetCurrentThreadId();
		}
	}
}
namespace SeparatistCrisis.Scenes.ScriptComponents
{
	public class SCRotateSubMesh : ScriptComponentBehavior
	{
		private Mat3 _currentRotaton;

		[EditableScriptComponentVariable(true, "X")]
		private float _xRotation;

		[EditableScriptComponentVariable(true, "Y")]
		private float _yRotation;

		[EditableScriptComponentVariable(true, "Z")]
		private float _zRotation;

		[EditableScriptComponentVariable(true, "Mesh Tag")]
		private string _subMeshTag = "";

		public Mesh[]? Meshes { get; set; }

		public bool IsEntityVisible { get; set; }

		protected override void OnInit()
		{
			SetScriptComponentToTick(GetTickRequirement());
		}

		private void Rotate(float dt)
		{
			if (Meshes != null && Meshes.Length != 0)
			{
				Mesh baseMesh = Meshes[0].GetBaseMesh();
				_currentRotaton.RotateAboutForward(_yRotation * dt);
				_currentRotaton.RotateAboutSide(_xRotation * dt);
				_currentRotaton.RotateAboutUp(_zRotation * dt);
				for (int i = 0; i < Meshes.Length; i++)
				{
					Mesh obj = Meshes[i];
					ref Mat3 currentRotaton = ref _currentRotaton;
					MatrixFrame localFrame = baseMesh.GetLocalFrame();
					obj.SetLocalFrame(new MatrixFrame(in currentRotaton, in localFrame.origin));
				}
				GameEntity.UpdateTriadFrameForEditorForAllChildren();
			}
		}

		public override TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | TickRequirement.TickParallel;
		}

		protected override void OnTickParallel(float dt)
		{
			if (IsEntityVisible)
			{
				Rotate(dt);
			}
		}

		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			IsEntityVisible = true;
		}

		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (IsEntityVisible)
			{
				Rotate(dt);
			}
		}

		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "Mesh Tag" && GameEntity != null)
			{
				IEnumerable<Mesh> allMeshesWithTag = GameEntity.GetAllMeshesWithTag(_subMeshTag);
				Meshes = allMeshesWithTag.ToArray();
				if (Meshes.Length != 0)
				{
					_currentRotaton = Meshes[0].GetBaseMesh().GetLocalFrame().rotation.ToQuaternion().ToMat3();
				}
			}
		}
	}
}
namespace System.Runtime.CompilerServices
{
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal static class IsExternalInit
	{
	}
}
namespace System.Diagnostics.CodeAnalysis
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class AllowNullAttribute : Attribute
	{
	}
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class DisallowNullAttribute : Attribute
	{
	}
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class DoesNotReturnAttribute : Attribute
	{
	}
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class DoesNotReturnIfAttribute : Attribute
	{
		public bool ParameterValue { get; }

		public DoesNotReturnIfAttribute(bool parameterValue)
		{
			ParameterValue = parameterValue;
		}
	}
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MaybeNullAttribute : Attribute
	{
	}
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MaybeNullWhenAttribute : Attribute
	{
		public bool ReturnValue { get; }

		public MaybeNullWhenAttribute(bool returnValue)
		{
			ReturnValue = returnValue;
		}
	}
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullAttribute : Attribute
	{
		public string[] Members { get; }

		public MemberNotNullAttribute(string member)
		{
			Members = new string[1] { member };
		}

		public MemberNotNullAttribute(params string[] members)
		{
			Members = members;
		}
	}
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class MemberNotNullWhenAttribute : Attribute
	{
		public bool ReturnValue { get; }

		public string[] Members { get; }

		public MemberNotNullWhenAttribute(bool returnValue, string member)
		{
			ReturnValue = returnValue;
			Members = new string[1] { member };
		}

		public MemberNotNullWhenAttribute(bool returnValue, params string[] members)
		{
			ReturnValue = returnValue;
			Members = members;
		}
	}
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class NotNullAttribute : Attribute
	{
	}
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class NotNullIfNotNullAttribute : Attribute
	{
		public string ParameterName { get; }

		public NotNullIfNotNullAttribute(string parameterName)
		{
			ParameterName = parameterName;
		}
	}
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	internal sealed class NotNullWhenAttribute : Attribute
	{
		public bool ReturnValue { get; }

		public NotNullWhenAttribute(bool returnValue)
		{
			ReturnValue = returnValue;
		}
	}
}
