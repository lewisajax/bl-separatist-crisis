using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using HarmonyLib.BUTR.Extensions;

namespace SeparatistCrisis.Utils;

public static class Reflect
{
	public class Method
	{
		public Type RequestedType { get; init; }

		public string Name { get; init; }

		public Type[]? Parameters { get; init; }

		public Type[]? Generics { get; init; }

		public MethodInfo MethodInfo { get; init; }

		public Type Type
		{
			get
			{
				MethodInfo methodInfo = MethodInfo;
				if ((object)methodInfo != null)
				{
					Type declaringType = methodInfo.DeclaringType;
					if ((object)declaringType != null)
					{
						return declaringType;
					}
				}
				return RequestedType;
			}
		}

		protected virtual string MethodType => "method";

		public virtual string PrettyName => MethodType + " " + Name + GenericsString + ParametersString;

		protected string ParametersString
		{
			get
			{
				if (Parameters != null && Parameters.Length != 0)
				{
					return "(" + string.Join(", ", Parameters.Select((Type t) => t.Name)) + ")";
				}
				return string.Empty;
			}
		}

		protected string GenericsString
		{
			get
			{
				if (Generics != null && Generics.Length != 0)
				{
					return "<" + string.Join(",", Generics.Select((Type t) => t.Name)) + ">";
				}
				return string.Empty;
			}
		}

		protected virtual MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.Method(RequestedType, Name, Parameters, Generics);
		}

		public Method(Type type, string name, Type[]? parameters = null, Type[]? generics = null)
		{
			Name = name;
			Parameters = parameters;
			Generics = generics;
			RequestedType = type ?? throw new ArgumentNullException("type", "Null type given when reflecting " + PrettyName + "!");
			MethodInfo = ResolveMethodInfo() ?? throw new MissingMethodException("Failed to find " + PrettyName + " in type " + Type.FullName + "!");
		}

		public TDelegate GetDelegate<TDelegate>(object instance) where TDelegate : Delegate
		{
			if (instance != null)
			{
				return AccessTools2.GetDelegate<TDelegate>(instance, MethodInfo) ?? throw new InvalidOperationException("Failed to bind closed delegate to instance " + PrettyName + " of type " + instance.GetType().FullName + "!");
			}
			throw new ArgumentNullException("instance", Type.Name + " instance cannot be null when binding closed instance delegate to " + PrettyName + "!");
		}

		public TDelegate GetOpenDelegate<TDelegate>() where TDelegate : Delegate
		{
			return AccessTools2.GetDelegate<TDelegate>(MethodInfo) ?? throw new InvalidOperationException("Failed to bind open delegate to " + PrettyName + " of type " + Type.FullName + "!");
		}

		public TDelegate GetDelegate<TDelegate>() where TDelegate : Delegate
		{
			return AccessTools2.GetDelegate<TDelegate>(MethodInfo) ?? throw new InvalidOperationException("Failed to bind closed delegate to " + PrettyName + " of type " + Type.FullName + "!");
		}
	}

	public class DeclaredMethod : Method
	{
		public DeclaredMethod(Type type, string name, Type[]? parameters = null, Type[]? generics = null)
			: base(type, name, parameters, generics)
		{
		}

		protected override MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.DeclaredMethod(Type, Name, Parameters, Generics);
		}
	}

	public class Getter : Method
	{
		protected override string MethodType => "property getter";

		public Getter(Type type, string name)
			: base(type, name)
		{
		}

		protected override MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.PropertyGetter(Type, Name);
		}
	}

	public class DeclaredGetter : Getter
	{
		public DeclaredGetter(Type type, string name)
			: base(type, name)
		{
		}

		protected override MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.DeclaredPropertyGetter(Type, Name);
		}
	}

	public class Setter : Method
	{
		protected override string MethodType => "property setter";

		public Setter(Type type, string name)
			: base(type, name)
		{
		}

		protected override MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.PropertySetter(Type, Name);
		}
	}

	public class DeclaredSetter : Setter
	{
		public DeclaredSetter(Type type, string name)
			: base(type, name)
		{
		}

		protected override MethodInfo? ResolveMethodInfo()
		{
			return AccessTools.DeclaredPropertySetter(Type, Name);
		}
	}

	public sealed class Method<T> : Method
	{
		public Method(string name, Type[]? parameters = null, Type[]? generics = null)
			: base(typeof(T), name, parameters, generics)
		{
		}
	}

	public sealed class DeclaredMethod<T> : DeclaredMethod
	{
		public DeclaredMethod(string name, Type[]? parameters = null, Type[]? generics = null)
			: base(typeof(T), name, parameters, generics)
		{
		}
	}

	public sealed class Getter<T> : Getter
	{
		public Getter(string name)
			: base(typeof(T), name)
		{
		}
	}

	public sealed class DeclaredGetter<T> : DeclaredGetter
	{
		public DeclaredGetter(string name)
			: base(typeof(T), name)
		{
		}
	}

	public sealed class Setter<T> : Setter
	{
		public Setter(string name)
			: base(typeof(T), name)
		{
		}
	}

	public sealed class DeclaredSetter<T> : DeclaredSetter
	{
		public DeclaredSetter(string name)
			: base(typeof(T), name)
		{
		}
	}
}
