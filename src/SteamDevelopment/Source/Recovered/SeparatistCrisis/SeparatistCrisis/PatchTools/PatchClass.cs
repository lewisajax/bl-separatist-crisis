using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.Utils;

namespace SeparatistCrisis.PatchTools;

public abstract class PatchClass
{
	public abstract class Patch
	{
		[Serializable]
		public sealed class PatchCreationException : Exception
		{
			public PatchCreationException(Patch patch)
				: base($"Harmony: Failed to create patch: {patch}")
			{
			}

			public PatchCreationException()
			{
			}

			public PatchCreationException(string message)
				: base(message)
			{
			}

			public PatchCreationException(string message, Exception innerException)
				: base(message, innerException)
			{
			}
		}

		private readonly HarmonyPatchType _type;

		private readonly Reflect.Method _patchMethod;

		private readonly MethodBase _targetMethod;

		private readonly int _priority;

		protected Patch(HarmonyPatchType type, Reflect.Method patchMethod, Reflect.Method targetMethod, int priority)
			: this(type, patchMethod, targetMethod.MethodInfo, priority)
		{
		}

		protected Patch(HarmonyPatchType type, Reflect.Method patchMethod, MethodBase targetMethod, int priority)
		{
			_type = type;
			_patchMethod = patchMethod;
			_targetMethod = targetMethod;
			_priority = priority;
		}

		public void Apply(Harmony harmony)
		{
			HarmonyMethod harmonyMethod = new HarmonyMethod(_patchMethod.MethodInfo, _priority);
			MethodInfo methodInfo = harmony?.Patch(_targetMethod, (_type == HarmonyPatchType.Prefix) ? harmonyMethod : null, (_type == HarmonyPatchType.Postfix) ? harmonyMethod : null, (_type == HarmonyPatchType.Transpiler) ? harmonyMethod : null, (_type == HarmonyPatchType.Finalizer) ? harmonyMethod : null);
			if ((object)methodInfo == null)
			{
				throw new PatchCreationException(this);
			}
		}

		public void Remove(Harmony harmony)
		{
			harmony?.Unpatch(_targetMethod, _patchMethod.MethodInfo);
		}

		public override string ToString()
		{
			return Enum.GetName(typeof(HarmonyPatchType), _type) + " patch of " + _targetMethod.Name + " in type " + _targetMethod.DeclaringType.Name + " (" + _targetMethod.DeclaringType.FullName + ")";
		}
	}

	private Patch[]? _patches;

	public Patch[] Patches => _patches ?? (_patches = Prepare().ToArray());

	protected abstract IEnumerable<Patch> Prepare();
}
public abstract class PatchClass<TPatch> : PatchClass where TPatch : PatchClass<TPatch>, new()
{
	protected sealed class Prefix : Patch
	{
		public Prefix(string patchMethodName, Reflect.Method targetMethod, int priority = -1)
			: base(HarmonyPatchType.Prefix, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Prefix(string patchMethodName, Type targetType, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Prefix, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(targetType, targetMethodName), priority)
		{
		}
	}

	protected sealed class Postfix : Patch
	{
		public Postfix(string patchMethodName, Reflect.Method targetMethod, int priority = -1)
			: base(HarmonyPatchType.Postfix, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Postfix(string patchMethodName, Type targetType, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Postfix, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(targetType, targetMethodName), priority)
		{
		}
	}

	protected sealed class Transpiler : Patch
	{
		public Transpiler(string patchMethodName, Reflect.Method targetMethod, int priority = -1)
			: base(HarmonyPatchType.Transpiler, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Transpiler(string patchMethodName, Type targetType, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Transpiler, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(targetType, targetMethodName), priority)
		{
		}
	}

	protected sealed class Finalizer : Patch
	{
		public Finalizer(string patchMethodName, Reflect.Method targetMethod, int priority = -1)
			: base(HarmonyPatchType.Finalizer, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Finalizer(string patchMethodName, Type targetType, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Finalizer, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(targetType, targetMethodName), priority)
		{
		}
	}
}
public abstract class PatchClass<TPatch, TTarget> : PatchClass<TPatch> where TPatch : PatchClass<TPatch, TTarget>, new()
{
	protected new sealed class Prefix : Patch
	{
		public Prefix(string patchMethodName, Reflect.Method<TTarget> targetMethod, int priority = -1)
			: base(HarmonyPatchType.Prefix, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Prefix(string patchMethodName, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Prefix, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(typeof(TTarget), targetMethodName), priority)
		{
		}
	}

	protected new sealed class Postfix : Patch
	{
		public Postfix(string patchMethodName, Reflect.Method<TTarget> targetMethod, int priority = -1)
			: base(HarmonyPatchType.Postfix, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Postfix(string patchMethodName, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Postfix, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(typeof(TTarget), targetMethodName), priority)
		{
		}

		public Postfix(string patchMethodName, MethodBase targetMethod, int priority = -1)
			: base(HarmonyPatchType.Postfix, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}
	}

	protected new sealed class Transpiler : Patch
	{
		public Transpiler(string patchMethodName, Reflect.Method<TTarget> targetMethod, int priority = -1)
			: base(HarmonyPatchType.Transpiler, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Transpiler(string patchMethodName, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Transpiler, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(typeof(TTarget), targetMethodName), priority)
		{
		}
	}

	protected new sealed class Finalizer : Patch
	{
		public Finalizer(string patchMethodName, Reflect.Method<TTarget> targetMethod, int priority = -1)
			: base(HarmonyPatchType.Finalizer, new Reflect.Method(typeof(TPatch), patchMethodName), targetMethod, priority)
		{
		}

		public Finalizer(string patchMethodName, string targetMethodName, int priority = -1)
			: base(HarmonyPatchType.Finalizer, new Reflect.Method(typeof(TPatch), patchMethodName), new Reflect.Method(typeof(TTarget), targetMethodName), priority)
		{
		}
	}
}
