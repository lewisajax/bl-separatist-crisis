using System;
using System.Globalization;
using System.IO;
using System.Xml;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Map;

internal static class SCGalaxyEnvironment
{
	internal const string AtmosphereName = "sc_galaxy_editor_space";

	private static Harmony? _harmony;

	private static Scene? _scene;

	private static Material? _skyMaterial;

	private static Texture? _texture;

	private static bool _applied;

	private static bool _reportedFailure;

	private static string _textureName = "";

	private static float _brightness;

	private static float _exposure;

	private static float _rotation;

	internal static void Install()
	{
		if (_harmony == null)
		{
			Harmony harmony = new Harmony("separatistcrisis.galaxy.environment");
			harmony.Patch(AccessTools.Method(typeof(MBMapScene), "TickVisuals"), null, new HarmonyMethod(typeof(SCGalaxyEnvironment), "AfterMapVisuals"));
			harmony.Patch(AccessTools.Method(typeof(MBMapScene), "SetFrameForAtmosphere"), new HarmonyMethod(typeof(SCGalaxyEnvironment), "AllowCampaignAtmosphere"));
			harmony.Patch(AccessTools.Method(typeof(Scene), "GetTerrainHeight", new Type[2]
			{
				typeof(Vec2),
				typeof(bool)
			}), null, new HarmonyMethod(typeof(SCGalaxyEnvironment), "KeepMapHeight"));
			harmony.Patch(AccessTools.Method(typeof(Scene), "GetTerrainHeightAndNormal"), null, new HarmonyMethod(typeof(SCGalaxyEnvironment), "KeepMapHeightAndNormal"));
			harmony.Patch(AccessTools.Method(typeof(Scene), "GetHeightAtPoint", new Type[3]
			{
				typeof(Vec2),
				typeof(BodyFlags),
				typeof(float).MakeByRefType()
			}), null, new HarmonyMethod(typeof(SCGalaxyEnvironment), "KeepMapPointHeight"));
			_harmony = harmony;
		}
	}

	private static bool IsGalaxyMap(Scene scene)
	{
		if (scene != null && MapScreen.Instance?.MapScene != null && scene.Pointer == MapScreen.Instance.MapScene.Pointer)
		{
			if (!string.Equals(scene.GetName(), "Main_map", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(scene.GetName(), "scn_galaxy_map", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static bool IsBuriedCampaignTerrain(Scene scene, float height)
	{
		if (height < -1000f && scene != null)
		{
			return string.Equals(scene.GetName(), "Main_map", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static float MapWalkHeight(Scene scene, Vec2 point)
	{
		PathFaceRecord record = default;
		scene.GetNavMeshFaceIndex(ref record, point, isRegion1: true, checkIfDisabled: false);
		if (record.FaceIndex < 0)
		{
			return 0f;
		}
		return scene.GetNavMeshFaceFirstVertexZ(record.FaceIndex);
	}

	private static void KeepMapHeight(Scene __instance, Vec2 __0, ref float __result)
	{
		if (IsBuriedCampaignTerrain(__instance, __result))
		{
			__result = MapWalkHeight(__instance, __0);
		}
	}

	private static void KeepMapHeightAndNormal(Scene __instance, Vec2 __0, ref float __1, ref Vec3 __2)
	{
		if (IsBuriedCampaignTerrain(__instance, __1))
		{
			__1 = MapWalkHeight(__instance, __0);
			__2 = new Vec3(0f, 0f, 1f);
		}
	}

	private static void KeepMapPointHeight(Scene __instance, Vec2 __0, ref float __2, ref bool __result)
	{
		if (__result && IsBuriedCampaignTerrain(__instance, __2))
		{
			__2 = MapWalkHeight(__instance, __0);
		}
	}

	private static bool AllowCampaignAtmosphere(Scene __0)
	{
		return !IsGalaxyMap(__0);
	}

	internal static string SceneAtmospherePath()
	{
		return System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(SCGalaxyEnvironment).Assembly.Location), "..", "..", "SceneObj", "Main_map", "atmosphere.xml"));
	}

	internal static void ReadSelection(string path)
	{
		XmlDocument xmlDocument = new XmlDocument
		{
			XmlResolver = null
		};
		xmlDocument.Load(path);
		_textureName = xmlDocument.SelectSingleNode("/atmosphere/values/value[@name='skybox_background_texture_name']")?.Attributes?["value"]?.Value ?? "";
		if (string.IsNullOrWhiteSpace(_textureName))
		{
			throw new InvalidDataException("Main_map has no skybox texture selected.");
		}
		_brightness = ReadFloat(xmlDocument, "sky_brightness", 1f);
		_exposure = ReadFloat(xmlDocument, "target_exposure", -9f);
		_rotation = ReadFloat(xmlDocument, "skybox_rotation", 0f);
	}

	private static float ReadFloat(XmlDocument xml, string name, float fallback)
	{
		string s = xml.SelectSingleNode("/atmosphere/*/value[@name='" + name + "']")?.Attributes?["value"]?.Value;
		if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result))
		{
			return fallback;
		}
		return result;
	}

	private static void AfterMapVisuals(Scene __0)
	{
		if (!IsGalaxyMap(__0))
		{
			return;
		}
		try
		{
			if (_scene == null || _scene.Pointer != __0.Pointer)
			{
				Reset();
				_scene = __0;
				ReadSelection(SceneAtmospherePath());
			}
			if (!_applied)
			{
				__0.SetAtmosphereWithName("sc_galaxy_editor_space");
				_applied = true;
			}
			if (_texture == null)
			{
				_texture = Texture.CheckAndGetFromResource(_textureName);
				if (_texture == null || !_texture.IsValid)
				{
					throw new InvalidDataException("Selected galaxy sky texture unavailable: " + _textureName);
				}
			}
			Mesh skyboxMesh = __0.GetSkyboxMesh();
			if (skyboxMesh == null)
			{
				return;
			}
			if (_skyMaterial == null)
			{
				Material material = skyboxMesh.GetMaterial();
				if (material == null)
				{
					return;
				}
				_skyMaterial = material.CreateCopy();
				_skyMaterial.Name = "sc_galaxy_selected_panorama";
				_skyMaterial.SetTextureAtSlot(0, _texture);
				Debug.Print("[SC Galaxy] Applied explicit atmosphere; texture=" + _textureName + "; brightness=" + _brightness + "; exposure=" + _exposure);
			}
			skyboxMesh.SetMaterial(_skyMaterial);
			Vec3 color = Vec3.Zero;
			__0.SetSun(ref color, 90f, 0f, 0f);
			__0.SetSunSize(0f);
			__0.SetSunShaftStrength(0f);
			__0.SetSunshaftMode(mode: false);
			__0.SetShadow(shadowEnabled: false);
			__0.SetFog(0f, ref color, 0f);
			__0.SetSkyRotation(_rotation);
			__0.SetSkyBrightness(_brightness);
			__0.SetMinExposure(_exposure);
			__0.SetMaxExposure(_exposure);
			__0.SetTargetExposure(_exposure);
		}
		catch (Exception ex)
		{
			if (!_reportedFailure)
			{
				Debug.Print("[SC Galaxy] Explicit atmosphere failed: " + ex);
				_reportedFailure = true;
			}
		}
	}

	internal static void Reset()
	{
		_scene = null;
		_skyMaterial = null;
		_texture = null;
		_applied = false;
		_reportedFailure = false;
	}
}
