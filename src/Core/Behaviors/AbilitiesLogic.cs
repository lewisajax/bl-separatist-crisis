using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using SeparatistCrisis.Abilities;
using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.Views;

namespace SeparatistCrisis.Behaviors
{
    public class AbilitiesLogic : MissionLogic
    {
        private Agent? owner;
        private AbilityAgent? user;
        private BaseAbility? active;
        private int testSlot = -1;
        private int lastSlot = -1;
        private static readonly string[] TestIds = { "abi_force_push", "abi_force_choke", "abi_force_lightning" };

        private void ResetCast()
        {
            var old = active;
            active = null;
            old?.Dispose();
        }

        private void ResetOwner()
        {
            ResetCast();
            owner = null;
            user = null;
            lastSlot = testSlot = -1;
        }

        public override void OnAgentRemoved(Agent agent, Agent killerAgent, AgentState agentState, KillingBlow killingBlow)
        {
            if (ReferenceEquals(owner, agent)) ResetOwner();
            base.OnAgentRemoved(agent, killerAgent, agentState, killingBlow);
        }
        public override void OnClearScene() { ResetOwner(); base.OnClearScene(); }
        protected override void OnEndMission() { ResetOwner(); base.OnEndMission(); }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            if (GameNetwork.IsMultiplayer || Mission != Mission.Current || Mission.Mode != MissionMode.Battle ||
                !ForcePulse.Live(Mission, Mission.MainAgent))
            {
                if (owner != null) ResetOwner();
                return;
            }
            Agent player = Mission.MainAgent;
            if (!ReferenceEquals(owner, player))
            {
                ResetOwner();
                owner = player;
                user = new AbilityAgent(player);
            }
            var view = Mission.GetMissionBehavior<MissionGauntletMainAgentAbilityEquipView>();
            int slot = view?.WieldedIndex ?? -1;
            bool change = slot != lastSlot;
            if (change) { lastSlot = slot; testSlot = -1; }
            var keys = Mission.InputManager;
            if (keys == null) return;
            if (keys.IsKeyDown(InputKey.LeftControl) && keys.IsKeyDown(InputKey.LeftShift) && keys.IsKeyPressed(InputKey.J))
            {
                testSlot = testSlot == TestIds.Length - 1 ? -1 : testSlot + 1;
                change = true;
                if (testSlot == -1) InformationManager.DisplayMessage(new InformationMessage("Force test off"));
            }
            if (change)
            {
                ResetCast();
                var slots = user?.Hero?.Abilities;
                Ability? choice = testSlot >= 0 ? Ability.Find(TestIds[testSlot]) :
                    slots != null && slot >= 0 && slot < slots.Count ? slots[slot] : null;
                if (choice?.Action != null && user != null)
                    active = Activator.CreateInstance(choice.Action, user, choice) as BaseAbility;
                if (testSlot >= 0)
                    InformationManager.DisplayMessage(new InformationMessage(active == null ?
                        "Force test unavailable " + TestIds[testSlot] : "Force test " + choice!.Name + " (B)"));
            }
            active?.OnTick(dt);
        }
    }
}