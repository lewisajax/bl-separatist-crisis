using HarmonyLib;
using JetBrains.Annotations;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.PatchTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Patches
{
    public class CampaignObjectManagerOnInitPatch: PatchClass<CampaignObjectManagerOnInitPatch, Campaign>
    {
        public static MethodInfo InitAfterLoadMethod = AccessTools.Method(typeof(Campaign), "InitializeCampaignObjectsOnAfterLoad");
        public static MethodInfo InitNewGameMethod = AccessTools.Method(typeof(CampaignObjectManager), "InitializeOnNewGame");

        protected override IEnumerable<Patch> Prepare() => new Patch[]
        {
            new Transpiler(nameof(InitTranspiler), "OnInitialize"),
        };

        private static void CallInitOnLoadMethods()
        {
            MethodInfo? InitializeCampaignObjectsOnAfterLoadMethod = typeof(Campaign).GetMethod("InitializeCampaignObjectsOnAfterLoad", BindingFlags.NonPublic | BindingFlags.Instance);
            if (InitializeCampaignObjectsOnAfterLoadMethod != null)
            {
                InitializeCampaignObjectsOnAfterLoadMethod.Invoke(Campaign.Current, null);
                SCCampaign.Current.CampaignObjectManager.InitializeOnLoad();
            }
        }

        private static void CallInitOnNewGameMethods()
        {
            MethodInfo? InitializeOnNewGameMethod = typeof(CampaignObjectManager).GetMethod("InitializeOnNewGame", BindingFlags.NonPublic | BindingFlags.Instance); // Internal Method
            if (InitializeOnNewGameMethod != null)
            {
                InitializeOnNewGameMethod.Invoke(Campaign.Current.CampaignObjectManager, null);
                SCCampaign.Current.CampaignObjectManager.InitializeOnNewGame();
            }
        }

        private static IEnumerable<CodeInstruction> InitTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            CodeMatcher matcher = new CodeMatcher(instructions);
            matcher.MatchStartForward(
                    CodeMatch.Calls(InitAfterLoadMethod)
                ).ThrowIfInvalid("The init after load method call could not be found!")
                .RemoveUntilBackward(
                    CodeMatch.LoadsArgument()
                ).RemoveInstruction()
                .Insert(new CodeInstruction[] {
                    new CodeInstruction(OpCodes.Nop),
                    CodeInstruction.Call(typeof(CampaignObjectManagerOnInitPatch), "CallInitOnLoadMethods")
                });

            matcher.MatchStartForward(
                    CodeMatch.Calls(InitNewGameMethod)
                ).ThrowIfInvalid("The init new game method call could not be found!")
                .MatchEndBackwards(
                    CodeMatch.LoadsArgument()
                ).Insert(new CodeInstruction[] {
                    new CodeInstruction(OpCodes.Nop).MoveLabelsFrom(instructions.ElementAt(matcher.Pos)), // Label18
                    new CodeInstruction(OpCodes.Nop),
                    CodeInstruction.Call(typeof(CampaignObjectManagerOnInitPatch), "CallInitOnNewGameMethods")
                }).MatchStartForward(
                    CodeMatch.Calls(InitNewGameMethod)
                ).RemoveUntilBackward(
                    CodeMatch.LoadsArgument()
                ).RemoveInstruction();

            return matcher.Instructions();
        }
    }

    public class CampaignObjectManagerOnGameLoadedPatch : PatchClass<CampaignObjectManagerOnGameLoadedPatch, Campaign>
    {
        public static MethodInfo PreLoadMethod = AccessTools.Method(typeof(CampaignObjectManager), "PreAfterLoad");
        public static MethodInfo AfterLoadMethod = AccessTools.Method(typeof(CampaignObjectManager), "AfterLoad");

        protected override IEnumerable<Patch> Prepare() => new Patch[]
        {
            new Transpiler(nameof(OnGameLoadedTranspiler), "OnGameLoaded"),
        };

        private static void CallPreLoadMethods()
        {
            MethodInfo? CampaignPreAfterLoadMethod = typeof(CampaignObjectManager).GetMethod("PreAfterLoad", BindingFlags.NonPublic | BindingFlags.Instance); // Internal Method
            if (CampaignPreAfterLoadMethod != null)
            {
                CampaignPreAfterLoadMethod.Invoke(Campaign.Current.CampaignObjectManager, null);
                SCCampaign.Current.CampaignObjectManager.PreAfterLoad();
            }
        }

        private static void CallAfterLoadMethods()
        {
            MethodInfo? CampaignAfterLoadMethod = typeof(CampaignObjectManager).GetMethod("AfterLoad", BindingFlags.NonPublic | BindingFlags.Instance); // Internal Method
            if (CampaignAfterLoadMethod != null)
            {
                CampaignAfterLoadMethod.Invoke(Campaign.Current.CampaignObjectManager, null);
                SCCampaign.Current.CampaignObjectManager.AfterLoad();
            }
        }

        private static IEnumerable<CodeInstruction> OnGameLoadedTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo CurrentObjectManager = AccessTools.PropertyGetter(typeof(SCCampaignObjectManager), "Current");
            MethodInfo CurrentPreAfterLoad = AccessTools.Method(typeof(SCCampaignObjectManager), "PreAfterLoad");
            MethodInfo CurrentAfterLoad = AccessTools.Method(typeof(SCCampaignObjectManager), "AfterLoad");

            CodeMatcher matcher = new CodeMatcher(instructions);
            matcher.MatchStartForward(
                    CodeMatch.Calls(PreLoadMethod)
                ).ThrowIfInvalid("The pre load method call could not be found!")
                .RemoveUntilBackward(
                    CodeMatch.LoadsArgument()
                ).RemoveInstruction().Insert(new CodeInstruction[] {
                    new CodeInstruction(OpCodes.Nop),
                    new CodeInstruction(OpCodes.Nop),
                    CodeInstruction.Call(typeof(CampaignObjectManagerOnGameLoadedPatch), "CallPreLoadMethods")
                }).MatchStartForward(
                    CodeMatch.Calls(AfterLoadMethod)
                ).ThrowIfInvalid("The after load method call could not be found!")
                .RemoveUntilBackward(
                    CodeMatch.LoadsArgument()
                ).RemoveInstruction().Insert(new CodeInstruction[] {
                    new CodeInstruction(OpCodes.Nop),
                    new CodeInstruction(OpCodes.Nop),
                    CodeInstruction.Call(typeof(CampaignObjectManagerOnGameLoadedPatch), "CallAfterLoadMethods")
                });

            return matcher.Instructions();
        }
    }

    public class CampaignSetLoadingParamsPatch : PatchClass<CampaignSetLoadingParamsPatch, Campaign>
    {
        protected override IEnumerable<Patch> Prepare() => new Patch[]
        {
            new Postfix(nameof(SetLoadingParamsPostfix), "SetLoadingParameters")
        };

        private static void SetLoadingParamsPostfix(Campaign.GameLoadingType gameLoadingType)
        {
            // SCCampaign.Current.SetLoadingParameters(gameLoadingType);
            
            //SCCampaignObjectManager campaignObjectManager = new SCCampaignObjectManager();
            //campaignObjectManager.SetLoadingParameters(gameLoadingType);
        }
    }



}
