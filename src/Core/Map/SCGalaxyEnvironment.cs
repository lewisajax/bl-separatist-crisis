using System;
using System.Globalization;
using System.IO;
using Path = System.IO.Path;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Map
{
    internal static class SCGalaxyEnvironment
    {
        internal const string AtmosphereName = "sc_galaxy_editor_space";
        private static Harmony? _harmony;
        private static Scene? _scene;
        private static Material? _skyMaterial;
        private static Texture? _texture;
        private static bool _applied, _reportedFailure;
        private static string _textureName = "";
        private static float _brightness, _exposure, _rotation;

        internal static void Install()
        {
            if (_harmony != null) return;
            var harmony = new Harmony("separatistcrisis.galaxy.environment");
            harmony.Patch(AccessTools.Method(typeof(MBMapScene), nameof(MBMapScene.TickVisuals)),
                postfix: new HarmonyMethod(typeof(SCGalaxyEnvironment), nameof(AfterMapVisuals)));
            harmony.Patch(AccessTools.Method(typeof(MBMapScene), nameof(MBMapScene.SetFrameForAtmosphere)),
                prefix: new HarmonyMethod(typeof(SCGalaxyEnvironment), nameof(AllowCampaignAtmosphere)));
            _harmony = harmony;
        }

        private static bool IsGalaxyMap(Scene scene) =>
            scene != null && MapScreen.Instance?.MapScene != null &&
            scene.Pointer == MapScreen.Instance.MapScene.Pointer &&
            (string.Equals(scene.GetName(), "Main_map", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(scene.GetName(), "scn_galaxy_map", StringComparison.OrdinalIgnoreCase));

        // Do not let campaign weather replace the explicit space atmosphere.
        // TickVisuals still runs: party animation and map meshes must continue.
        private static bool AllowCampaignAtmosphere(Scene __0) => !IsGalaxyMap(__0);

        internal static string SceneAtmospherePath() => Path.GetFullPath(Path.Combine(
            Path.GetDirectoryName(typeof(SCGalaxyEnvironment).Assembly.Location),
            "..", "..", "..", "SeparatistCrisis.Scenes", "SceneObj", "Main_map", "atmosphere.xml"));

        internal static void ReadSelection(string path)
        {
            var xml = new XmlDocument { XmlResolver = null };
            xml.Load(path);
            _textureName = xml.SelectSingleNode("/atmosphere/values/value[@name='skybox_background_texture_name']")?.Attributes?["value"]?.Value ?? "";
            if (string.IsNullOrWhiteSpace(_textureName)) throw new InvalidDataException("Main_map has no skybox texture selected.");
            _brightness = ReadFloat(xml, "sky_brightness", 1f);
            _exposure = ReadFloat(xml, "target_exposure", -9f);
            _rotation = ReadFloat(xml, "skybox_rotation", 0f);
        }

        private static float ReadFloat(XmlDocument xml, string name, float fallback)
        {
            string value = xml.SelectSingleNode("/atmosphere/*/value[@name='" + name + "']")?.Attributes?["value"]?.Value;
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float number) &&
                !float.IsNaN(number) && !float.IsInfinity(number) ? number : fallback;
        }

        private static void AfterMapVisuals(Scene __0)
        {
            if (!IsGalaxyMap(__0)) return;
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
                    // This registered preset configures native panorama sampling,
                    // fog/scattering and post effects; copying a mesh cannot do that.
                    __0.SetAtmosphereWithName(AtmosphereName);
                    _applied = true;
                }
                if (_texture == null)
                {
                    _texture = Texture.CheckAndGetFromResource(_textureName);
                    if (_texture == null || !_texture.IsValid)
                        throw new InvalidDataException("Selected galaxy sky texture unavailable: " + _textureName);
                }
                Mesh sky = __0.GetSkyboxMesh();
                if (sky == null) return;
                if (_skyMaterial == null)
                {
                    var original = sky.GetMaterial();
                    if (original == null) return;
                    _skyMaterial = original.CreateCopy();
                    _skyMaterial.Name = "sc_galaxy_selected_panorama";
                    // The engine sky shader is already self illuminated. Preserve
                    // its flags and sampler setup; bind the actual scene selection.
                    _skyMaterial.SetTextureAtSlot(0, _texture);
                    Debug.Print("[SC Galaxy] Applied explicit atmosphere; texture=" + _textureName +
                        "; brightness=" + _brightness + "; exposure=" + _exposure);
                }
                sky.SetMaterial(_skyMaterial);
                Vec3 black = Vec3.Zero;
                __0.SetSun(ref black, 90f, 0f, 0f);
                __0.SetSunSize(0f);
                __0.SetSunShaftStrength(0f);
                __0.SetSunshaftMode(false);
                __0.SetShadow(false);
                __0.SetFog(0f, ref black, 0f);
                __0.SetSkyRotation(_rotation);
                __0.SetSkyBrightness(_brightness);
                // Honor the editor's HDR balance. Exposure 0 blew out its -9 sky.
                __0.SetMinExposure(_exposure);
                __0.SetMaxExposure(_exposure);
                __0.SetTargetExposure(_exposure);
            }
            catch (Exception exception)
            {
                if (!_reportedFailure)
                {
                    Debug.Print("[SC Galaxy] Explicit atmosphere failed: " + exception);
                    _reportedFailure = true;
                }
            }
        }

        internal static void Reset()
        {
            _scene = null; _skyMaterial = null; _texture = null;
            _applied = false; _reportedFailure = false;
        }
    }
}

