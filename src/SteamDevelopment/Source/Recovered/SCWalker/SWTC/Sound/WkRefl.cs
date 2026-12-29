using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWTC.Sound;

internal static class WkRefl
{
	public static string LastError = "";

	private static readonly Dictionary<string, MethodInfo> _cache = new Dictionary<string, MethodInfo>();

	private static readonly BindingFlags Inst = BindingFlags.Instance | BindingFlags.Public;

	private static readonly BindingFlags Stat = BindingFlags.Static | BindingFlags.Public;

	public static Type T(string full)
	{
		Type type = typeof(Agent).Assembly.GetType(full);
		if (type == null)
		{
			type = typeof(Equipment).Assembly.GetType(full);
		}
		if (type == null)
		{
			type = typeof(GameEntity).Assembly.GetType(full);
		}
		return type;
	}

	private static bool Fits(ParameterInfo[] ps, object[] args)
	{
		if (ps.Length != args.Length)
		{
			return false;
		}
		for (int i = 0; i < ps.Length; i++)
		{
			Type type = ps[i].ParameterType;
			if (type.IsByRef)
			{
				type = type.GetElementType();
			}
			if (args[i] == null)
			{
				if (type.IsValueType)
				{
					return false;
				}
			}
			else if (!type.IsInstanceOfType(args[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static MethodInfo Find(Type t, string name, object[] args, bool isStatic)
	{
		string text = t.FullName + "|" + name + "|" + args.Length + "|" + (isStatic ? "s" : "i");
		for (int i = 0; i < args.Length; i++)
		{
			text = text + "|" + ((args[i] == null) ? "null" : args[i].GetType().FullName);
		}
		if (_cache.TryGetValue(text, out var value))
		{
			return value;
		}
		value = null;
		MethodInfo[] methods = t.GetMethods(isStatic ? Stat : Inst);
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == name && Fits(methodInfo.GetParameters(), args))
			{
				value = methodInfo;
				break;
			}
		}
		if (value == null && !isStatic)
		{
			Type[] interfaces = t.GetInterfaces();
			for (int k = 0; k < interfaces.Length; k++)
			{
				methods = interfaces[k].GetMethods(Inst);
				foreach (MethodInfo methodInfo2 in methods)
				{
					if (methodInfo2.Name == name && Fits(methodInfo2.GetParameters(), args))
					{
						value = methodInfo2;
						break;
					}
				}
			}
		}
		_cache[text] = value;
		return value;
	}

	public static object Invoke(object target, Type t, string name, object[] args, out bool ok)
	{
		ok = false;
		try
		{
			if (t == null)
			{
				t = target?.GetType();
			}
			if (t == null)
			{
				LastError = name + ": no target";
				return null;
			}
			MethodInfo methodInfo = Find(t, name, args, target == null);
			if (methodInfo == null)
			{
				LastError = t.Name + "." + name + " not found";
				return null;
			}
			object? result = methodInfo.Invoke(target, args);
			ok = true;
			return result;
		}
		catch (Exception ex)
		{
			LastError = name + ": " + ((ex.InnerException != null) ? ex.InnerException.Message : ex.Message);
			return null;
		}
	}

	public static object I(object target, string name, params object[] args)
	{
		bool ok;
		return Invoke(target, null, name, args, out ok);
	}

	public static bool Call(object target, string name, params object[] args)
	{
		Invoke(target, null, name, args, out var ok);
		return ok;
	}

	public static object S(string type, string name, params object[] args)
	{
		Type type2 = T(type);
		if (type2 == null)
		{
			LastError = type + " not found";
			return null;
		}
		bool ok;
		return Invoke(null, type2, name, args, out ok);
	}

	public static object Get(object target, string prop)
	{
		try
		{
			PropertyInfo property = target.GetType().GetProperty(prop, Inst);
			if (property != null)
			{
				return property.GetValue(target, null);
			}
			FieldInfo field = target.GetType().GetField(prop, Inst);
			if (field != null)
			{
				return field.GetValue(target);
			}
			LastError = target.GetType().Name + "." + prop + " not found";
		}
		catch (Exception ex)
		{
			LastError = prop + ": " + ex.Message;
		}
		return null;
	}

	private static object StaticMember(Type t, string name)
	{
		PropertyInfo property = t.GetProperty(name, Stat);
		if (property != null)
		{
			return property.GetValue(null, null);
		}
		FieldInfo field = t.GetField(name, Stat);
		if (!(field != null))
		{
			return null;
		}
		return field.GetValue(null);
	}

	public static bool SetVisible(Agent a, bool v)
	{
		if (a == null)
		{
			return false;
		}
		object obj = Get(a, "AgentVisuals");
		if (obj == null)
		{
			LastError = "no AgentVisuals";
			return false;
		}
		object obj2 = I(obj, "GetVisible");
		if (obj2 is bool && (bool)obj2 == v)
		{
			return true;
		}
		return Call(obj, "SetVisible", v);
	}

	public static bool PelvisOf(object vis, out Vec3 p)
	{
		p = Vec3.Zero;
		if (vis == null)
		{
			return false;
		}
		Type type = T("TaleWorlds.Core.HumanBone");
		if (type == null)
		{
			return false;
		}
		object obj = I(vis, "GetRealBoneIndex", Enum.ToObject(type, 0));
		if (obj == null)
		{
			return false;
		}
		object obj2 = I(vis, "GetBoneEntitialFrame", obj, true);
		if (!(obj2 is MatrixFrame))
		{
			return false;
		}
		p = ((MatrixFrame)obj2).origin;
		return true;
	}

	public static void SetVisualsFrame(object vis, MatrixFrame f)
	{
		if (vis != null)
		{
			Call(vis, "SetFrame", f);
		}
	}

	public static void DropCopy(object vis)
	{
		if (vis == null)
		{
			return;
		}
		if (I(vis, "GetEntity") is GameEntity gameEntity)
		{
			try
			{
				gameEntity.SetVisibilityExcludeParents(visible: false);
			}
			catch (Exception)
			{
			}
		}
		Call(vis, "Reset");
	}

	public static object MakeRiderCopy(Mission m, Agent rider, string action, MatrixFrame fr, bool weapons, out object vis)
	{
		vis = null;
		try
		{
			object obj = Get(m, "AgentVisualCreator");
			if (obj == null)
			{
				LastError = "no Mission.AgentVisualCreator";
				return null;
			}
			object obj2 = Activator.CreateInstance(typeof(Equipment), rider.SpawnEquipment);
			object obj3 = StaticMember(typeof(EquipmentElement), "Invalid");
			if (obj3 != null)
			{
				Call(obj2, "set_Item", EquipmentIndex.ArmorItemEndSlot, obj3);
				try
				{
					Call(obj2, "set_Item", Enum.Parse(typeof(EquipmentIndex), "HorseHarness"), obj3);
				}
				catch (Exception)
				{
				}
				if (!weapons)
				{
					for (int i = 0; i <= 4; i++)
					{
						Call(obj2, "set_Item", (EquipmentIndex)i, obj3);
					}
				}
			}
			object obj4 = Get(rider, "IsFemale");
			bool flag = obj4 is bool && (bool)obj4;
			object obj5 = S("TaleWorlds.MountAndBlade.ActionIndexCache", "Create", action);
			object obj6 = S("TaleWorlds.MountAndBlade.MBGlobals", "GetActionSetWithSuffix", rider.Monster, flag, "_warrior");
			Type type = T("TaleWorlds.MountAndBlade.AgentVisualsData");
			Type type2 = T("TaleWorlds.MountAndBlade.SkeletonType");
			if (type == null || obj5 == null || obj6 == null)
			{
				LastError = "AgentVisualsData / action / action set: " + LastError;
				return null;
			}
			object obj7 = Activator.CreateInstance(type);
			obj7 = I(obj7, "Equipment", obj2) ?? obj7;
			object obj8 = Get(rider, "BodyPropertiesValue");
			if (obj8 != null)
			{
				obj7 = I(obj7, "BodyProperties", obj8) ?? obj7;
			}
			obj7 = I(obj7, "Race", (rider.Character != null) ? rider.Character.Race : 0) ?? obj7;
			obj7 = I(obj7, "Frame", fr) ?? obj7;
			obj7 = I(obj7, "ActionSet", obj6) ?? obj7;
			obj7 = I(obj7, "Scene", m.Scene) ?? obj7;
			obj7 = I(obj7, "Monster", rider.Monster) ?? obj7;
			obj7 = I(obj7, "PrepareImmediately", true) ?? obj7;
			obj7 = I(obj7, "UseMorphAnims", true) ?? obj7;
			if (type2 != null)
			{
				obj7 = I(obj7, "SkeletonType", Enum.Parse(type2, flag ? "Female" : "Male")) ?? obj7;
			}
			object obj9 = Get(rider, "ClothingColor1");
			object obj10 = Get(rider, "ClothingColor2");
			if (obj9 is uint)
			{
				obj7 = I(obj7, "ClothColor1", obj9) ?? obj7;
			}
			if (obj10 is uint)
			{
				obj7 = I(obj7, "ClothColor2", obj10) ?? obj7;
			}
			obj7 = I(obj7, "ActionCode", obj5) ?? obj7;
			object obj11 = I(obj, "Create", obj7, "swtc_walker_rider_" + rider.Index, false, false);
			if (obj11 == null)
			{
				LastError = "Create: " + LastError;
				return null;
			}
			Call(obj11, "SetAction", obj5, 0f, true);
			vis = I(obj11, "GetVisuals");
			if (vis == null)
			{
				LastError = "GetVisuals: " + LastError;
				return null;
			}
			object obj12 = I(vis, "GetSkeleton");
			if (obj12 != null)
			{
				Call(obj12, "TickAnimationsAndForceUpdate", 0.05f, fr, true);
			}
			return obj11;
		}
		catch (Exception ex2)
		{
			LastError = ex2.Message;
			vis = null;
			return null;
		}
	}
}
