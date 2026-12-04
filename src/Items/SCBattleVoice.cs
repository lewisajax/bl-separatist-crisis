using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Items
{
    // Intercept managed requests only. Never substitute monsters or alter face rigs.
    internal static class SCVoiceRequests
    {
        private static Harmony? _harmony;
        internal static void Install()
        {
            if (_harmony != null) return;
            _harmony = new Harmony("SeparatistCrisis.Items.ManagedVoice");
            _harmony.Patch(AccessTools.Method(typeof(Agent), nameof(Agent.MakeVoice)),
                prefix: new HarmonyMethod(typeof(SCVoiceRequests), nameof(MakeVoice)));
        }
        internal static void Uninstall()
        {
            _harmony?.UnpatchAll("SeparatistCrisis.Items.ManagedVoice");
            _harmony = null;
        }
        private static bool MakeVoice(Agent __instance, SkinVoiceManager.SkinVoiceType voiceType)
        {
            if (GameNetwork.IsMultiplayer) return true;
            var behavior = __instance.Mission?.GetMissionBehavior<SCBattleVoice>();
            if (behavior == null || SCBattleVoice.Speaker(__instance) == null) return true;
            behavior.Speak(__instance, voiceType.TypeID);
            // Avoid the native voice/facial call for these speakers, including intents
            // without recordings. Automatic native grunts bypass this managed API.
            return false;
        }
    }

    internal sealed class SCBattleVoice : MissionLogic
    {
        private sealed class Playing
        {
            internal Agent Agent = null!;
            internal SoundEvent Sound = null!;
        }
        private readonly List<Playing> _playing = new List<Playing>();
        private readonly Dictionary<Agent, float> _nextVoice = new Dictionary<Agent, float>();
        private readonly Dictionary<Agent, float> _nextReaction = new Dictionary<Agent, float>();
        private readonly Dictionary<string, float> _nextChatter = new Dictionary<string, float>();
        private readonly Dictionary<Agent, float> _nextCombatTaunt = new Dictionary<Agent, float>();
        private readonly HashSet<string> _logged = new HashSet<string>();
        private OrderController? _orders;
        private float _time, _nextAcknowledgement;

        internal static string? Speaker(Agent agent)
        {
            if (!agent.IsHuman) return null;
            string? body = agent.SpawnEquipment?[EquipmentIndex.Body].Item?.StringId;
            return SpeakerForBody(body, agent.IsFemale);
        }

        internal static string? SpeakerForBody(string? body, bool female)
        {
            if (female) return null;
            if (body == null) return null;
            if (SCAudioCatalog.B1Bodies.Contains(body)) return "b1";
            if (SCAudioCatalog.CloneArmor.Contains(body) || body == "clone_bodysuit") return "clone";
            return null;
        }

        internal static string[] Variants(string speaker, string intent)
        {
            string? group = null;
            string suffixes = "abc";
            if (speaker == "clone")
            {
                switch (intent)
                {
                    case "Pain": case "Death": case "Stun": group = "clone_hurt"; break;
                    case "Yell": case "Victory": group = "clone_taunt"; break;
                    case "Retreat": case "FallBack": case "Debacle": group = "clone_retreat"; suffixes = "ab"; break;
                    case "Focus": group = "clone_statement"; break;
                    case "MpNegative": group = "clone_negative_response"; suffixes = "ab"; break;
                }
            }
            else if (speaker == "b1")
            {
                switch (intent)
                {
                    case "Pain": case "Death": case "Stun": group = "b1_droid_hurt"; suffixes = "abcd"; break;
                    case "Yell": case "Victory": group = "b1_droid_taunt"; suffixes = "ab"; break;
                    case "Acknowledge": case "MpAffirmative": case "Focus": group = "b1_droid_acknowledge"; break;
                }
            }
            if (group == null) return Array.Empty<string>();
            var names = new string[suffixes.Length];
            for (int i = 0; i < names.Length; i++) names[i] = group + "_" + suffixes[i];
            return names;
        }

        internal void Speak(Agent agent, string intent)
        {
            string? speaker = Speaker(agent);
            if (speaker == null || Mission.Scene == null) return;
            var variants = Variants(speaker, intent);
            if (variants.Length == 0 || _playing.Count >= 12) return;
            if (Mission.MainAgent != null && (agent.Position - Mission.MainAgent.Position).LengthSquared > 1600) return;
            bool death = intent == "Death";
            bool reaction = death || intent == "Pain" || intent == "Stun";
            if (!reaction && _nextChatter.TryGetValue(speaker, out float chatter) && _time < chatter) return;
            if (!death && (reaction ? _nextReaction : _nextVoice).TryGetValue(agent, out float next) && _time < next) return;
            // Death takes priority over chatter; never stack voices on one unit.
            for (int i = _playing.Count - 1; i >= 0; i--)
                if (_playing[i].Agent == agent)
                {
                    _playing[i].Sound.Stop(); _playing[i].Sound.Release(); _playing.RemoveAt(i);
                }
            string name = variants[MBRandom.RandomInt(variants.Length)];
            var sound = SoundEvent.CreateEventFromString("event:/sc/items/" + name, Mission.Scene);
            if (sound.IsValid && sound.PlayInPosition(agent.Position))
            {
                _playing.Add(new Playing { Agent = agent, Sound = sound });
                if (reaction) _nextReaction[agent] = _time + 2.5f;
                else
                {
                    _nextVoice[agent] = _time + 20;
                    _nextChatter[speaker] = _time + (speaker == "b1" ? 12 : 8);
                }
                if (_logged.Add(speaker + "/" + intent))
                    TaleWorlds.Library.Debug.Print("[SC Voice] Started " + speaker + "/" + intent + ": " + name);
            }
            else
            {
                sound.Release();
                if (_logged.Add("failed/" + name)) TaleWorlds.Library.Debug.Print("[SC Voice] Could not start event:/sc/items/" + name);
            }
        }

        public override void OnAgentHit(Agent affectedAgent, Agent affectorAgent, in MissionWeapon affectorWeapon,
            in Blow blow, in AttackCollisionData attackCollisionData)
        {
            if (affectedAgent != null && blow.InflictedDamage > 0 && affectedAgent.Health > 0) Speak(affectedAgent, "Pain");
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
        {
            if (affectedAgent != null && (agentState == AgentState.Killed || agentState == AgentState.Unconscious)) Speak(affectedAgent, "Death");
            if (affectedAgent != null) _nextVoice.Remove(affectedAgent);
            if (affectedAgent != null) { _nextReaction.Remove(affectedAgent); _nextCombatTaunt.Remove(affectedAgent); }
        }

        private void CombatTaunt(Agent agent)
        {
            // Ranged clones may never receive a managed Yell request. Use actual
            // combat as the trigger, with both unit and speaker-group cooldowns.
            if (Mission.Mode != MissionMode.Battle || Speaker(agent) != "clone") return;
            if (_nextCombatTaunt.TryGetValue(agent, out float next) && _time < next) return;
            _nextCombatTaunt[agent] = _time + 30;
            Speak(agent, "Yell");
        }

        public override void OnAgentShootMissile(Agent shooter, EquipmentIndex slot, Vec3 position,
            Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex) => CombatTaunt(shooter);

        public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            if (attacker != null && !isCanceled) CombatTaunt(attacker);
        }

        private void OnOrderIssued(OrderType order, MBReadOnlyList<Formation> formations, OrderController controller, params object[] args)
        {
            if (Mission.Mode != MissionMode.Battle || _time < _nextAcknowledgement || order == OrderType.None) return;
            Agent? selected = null;
            float closest = 1600;
            var listener = Mission.MainAgent;
            if (listener == null) return;
            // One nearby selected unit responds, rather than the entire formation.
            foreach (var agent in Mission.Agents)
            {
                if (!agent.IsActive() || agent == listener || agent.Formation == null) continue;
                bool included = false;
                foreach (var formation in formations) if (agent.Formation == formation) { included = true; break; }
                if (!included) continue;
                string? speaker = Speaker(agent);
                if (speaker != "b1" && !(speaker == "clone" && (order == OrderType.Retreat || order == OrderType.FallBack))) continue;
                float distance = (agent.Position - listener.Position).LengthSquared;
                if (distance < closest) { selected = agent; closest = distance; }
            }
            if (selected == null) return;
            _nextAcknowledgement = _time + 12;
            Speak(selected, Speaker(selected) == "b1" ? "Acknowledge" : "Retreat");
        }

        public override void OnMissionTick(float dt)
        {
            _time += dt;
            var orders = Mission.PlayerTeam?.PlayerOrderController;
            if (_orders != orders)
            {
                if (_orders != null) _orders.OnOrderIssued -= OnOrderIssued;
                _orders = orders;
                if (_orders != null) _orders.OnOrderIssued += OnOrderIssued;
            }
            for (int i = _playing.Count - 1; i >= 0; i--)
            {
                var playing = _playing[i];
                if (!playing.Sound.IsPlaying()) { playing.Sound.Release(); _playing.RemoveAt(i); }
                else if (playing.Agent.IsActive()) playing.Sound.SetPosition(playing.Agent.Position);
            }
        }

        public override void OnRemoveBehavior()
        {
            if (_orders != null) _orders.OnOrderIssued -= OnOrderIssued;
            _orders = null;
            foreach (var playing in _playing) { playing.Sound.Stop(); playing.Sound.Release(); }
            _playing.Clear(); _nextVoice.Clear(); _nextReaction.Clear(); _nextChatter.Clear(); _nextCombatTaunt.Clear(); _logged.Clear();
            base.OnRemoveBehavior();
        }
    }
}
