using System;
using System.Reflection;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.MapLighting
{
    public sealed class Entry : MBSubModuleBase
    {
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(new RestoreGalaxy()); TaleWorlds.Library.Debug.Print("[SC Galaxy Lighting] Mission initialized; native map GPU cleanup enabled.");
        }
    }

    internal sealed class RestoreGalaxy : MissionLogic
    {
        protected override void OnEndMission()
        {
            base.OnEndMission();
            // A battle can replace the renderer state without changing the map scene pointer.
            // Invalidate only the cache. The next galaxy visual tick owns all lighting.
            try
            {
                Type galaxy = Type.GetType("SeparatistCrisis.Map.SCGalaxyEnvironment, SeparatistCrisis", true);
                galaxy.GetMethod("Reset", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).Invoke(null, null);
                TaleWorlds.Library.Debug.Print("[SC Galaxy Lighting] Cleared map cache at mission end.");
            }
            catch (Exception error)
            {
                TaleWorlds.Library.Debug.Print("[SC Galaxy Lighting] Map reset failed: " + error);
            }
        }
    }
}

