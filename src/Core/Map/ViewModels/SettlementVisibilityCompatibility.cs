using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.ViewModels
{
    /// <summary>Compatibility with Bannerlord versions where hideout/retreat components
    /// no longer expose the IsSpotted member at compile time.</summary>
    internal static class SettlementVisibilityCompatibility
    {
        internal static bool IsSpottedOrVisible(Settlement settlement)
        {
            if (settlement == null) return false;
            object component = settlement.IsHideout
                ? (object)settlement.Hideout
                : settlement.SettlementComponent;
            if (component != null)
            {
                // Preserve the original behaviour on versions that still expose IsSpotted.
                PropertyInfo property = component.GetType().GetProperty(
                    "IsSpotted", BindingFlags.Instance | BindingFlags.Public);
                if (property != null && property.PropertyType == typeof(bool) && property.GetIndexParameters().Length == 0)
                {
                    try { return (bool)property.GetValue(component, null); }
                    catch (TargetInvocationException) { }
                    catch (MemberAccessException) { }
                }
            }
            // Version-compatible fallback: only show settlements the engine marks visible.
            // This may differ from the v1.4.6 spotted-state rules and must be tested in game.
            return settlement.IsVisible;
        }
    }
}
