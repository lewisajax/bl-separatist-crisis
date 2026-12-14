using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Character
{
    internal sealed class SCCreationFallbackBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents() => CampaignEvents.OnCharacterCreationInitializedEvent
            .AddNonSerializedListener(this, OnInitialized);
        public override void SyncData(IDataStore store) { }
        private static void OnInitialized(CharacterCreationManager manager)
        {
            if (manager == null) return;
            SCNarrativeInjector.ResetSession();
            SCNarrativeInjector.Install();
            manager.RegisterCharacterCreationContentHandler(new SCNarrativeHandler(), 1050);
        }
    }

    internal sealed class SCNarrativeHandler : ICharacterCreationContentHandler
    {
        public void InitializeContent(CharacterCreationManager manager) { }
        public void AfterInitializeContent(CharacterCreationManager manager)
        {
            SCNarrativeInjector.Ensure(manager);
            manager.CharacterCreationContent.ChangeReviewPageDescription(new TextObject(
                "{=!}The galaxy awaits. Review your history and prepare to set out among the stars."));
        }
        public void OnStageCompleted(CharacterCreationStageBase stage) { }
        public void OnCharacterCreationFinalize(CharacterCreationManager manager) { }
    }

    // Extend Native's existing menus and lifecycle; do not replace the wizard or suppress exceptions.
    internal static class SCNarrativeInjector
    {
        private static readonly string[] Cultures = { "republic", "separatist", "new_mandalorians", "hutt" };
        private static bool _installed;
        private static bool _inEnsure;
        private static readonly HashSet<string> Logged = new HashSet<string>();
        internal static void ResetSession() => Logged.Clear();
        internal static bool IsCustomCulture(string id) => Array.IndexOf(Cultures, id) >= 0;
        public static void Install()
        {
            if (_installed) return;
            var harmony = new Harmony("separatistcrisis.charactercreation");
            // Injection is idempotent. Menu-added handles Native initialization; the two
            // getters also cover re-entry, culture changes, and another handler's menus.
            foreach (string name in new[] { "GetSuitableNarrativeMenuOptions", "GetCurrentMenuOptions" })
            {
                var method = AccessTools.Method(typeof(CharacterCreationManager), name);
                if (method == null) throw new MissingMethodException(typeof(CharacterCreationManager).FullName, name);
                harmony.Patch(method,
                    prefix: new HarmonyMethod(typeof(SCNarrativeInjector), nameof(BeforeOptions)),
                    postfix: new HarmonyMethod(typeof(SCNarrativeInjector), nameof(FilterOptions)));
            }
            harmony.Patch(AccessTools.Method(typeof(CharacterCreationManager), "AddNewMenu"),
                postfix: new HarmonyMethod(typeof(SCNarrativeInjector), nameof(BeforeOptions)));
            _installed = true;
        }
        private static void BeforeOptions(CharacterCreationManager __instance) => Ensure(__instance);
        internal static void Log(string message) => Debug.Print("[SC Character Creation] " + message);
        private static void FilterOptions(CharacterCreationManager __instance,
            ref IEnumerable<NarrativeMenuOption> __result)
        {
            string culture = __instance.CharacterCreationContent?.SelectedCulture?.StringId;
            if (!IsCustomCulture(culture) || __result == null) return;
            var all = __result.ToList();
            string prefix = "sc_" + culture + "_";
            var custom = all.Where(o => o?.StringId != null && o.StringId.StartsWith(prefix, StringComparison.Ordinal)).ToList();
            // Match the returned options themselves: GetCurrentMenuOptions(index) can
            // ask about a menu other than CurrentMenu (review/back navigation).
            if (custom.Count == 6) __result = custom;
        }
        public static void Ensure(CharacterCreationManager manager)
        {
            if (_inEnsure || manager?.NarrativeMenus == null) return;
            _inEnsure = true;
            try
            {
                foreach (NarrativeMenu menu in manager.NarrativeMenus)
                {
                    string stage = StageFor(menu.StringId);
                    if (stage == null) continue;
                    foreach (string culture in Cultures)
                    {
                        var entries = culture == "republic" ? Republic(stage) : OtherCulture(stage, culture);
                        for (int i = 0; i < entries.Length; i++)
                        {
                            Entry entry = entries[i];
                            string optionId = "sc_" + culture + "_" + stage + "_" + (i + 1);
                            if (menu.CharacterCreationMenuOptions.Any(o => o.StringId == optionId)) continue;
                            string selectedCulture = culture;
                            int choice = i;
                            menu.AddNarrativeMenuOption(new NarrativeMenuOption(optionId,
                                new TextObject("{=!}" + entry.Title), new TextObject("{=!}" + entry.Description),
                                args => {
                                    SkillObject first = Skill(entry.Skill1);
                                    args.SetAffectedSkills(new[] { first, Skill(entry.Skill2) });
                                    args.SetFocusToSkills(1);
                                    args.SetLevelToSkills(10);
                                    args.SetLevelToAttribute(first.Attributes[0], 1);
                                },
                                m => m?.CharacterCreationContent?.SelectedCulture?.StringId == selectedCulture,
                                m => Select(m, stage, choice, entry), m => { }));
                        }
                    }
                    if (Logged.Add(menu.StringId)) Log("Prepared " + stage + ": six choices for each of four cultures.");
                }
            }
            finally { _inEnsure = false; }
        }
        private static string StageFor(string id)
        {
            switch (id)
            {
                case "narrative_parent_menu": return "parents";
                case "narrative_childhood_menu": return "childhood";
                case "narrative_education_menu": return "adolescence";
                case "narrative_youth_menu": return "youth";
                case "narrative_adulthood_menu": return "adulthood";
                default: return null; // Never turn age selection into a life-history menu.
            }
        }
        private static readonly string[] Occupations = { "retainer", "merchant_urban", "farmer", "artisan_urban", "hunter", "vagabond_urban" };
        private static void Select(CharacterCreationManager manager, string stage, int index, Entry entry)
        {
            var content = manager.CharacterCreationContent;
            string culture = content.SelectedCulture.StringId;
            if (stage == "parents") content.SetParentOccupation(Occupations[index]);
            if (stage == "youth")
                content.SelectedTitleType = entry.Skill1 == "Riding" || entry.Skill2 == "Riding" ? "retainer" :
                    entry.Skill1 == "Crossbow" || entry.Skill2 == "Crossbow" ? "hunter" : "guard";
            string gender = CharacterObject.PlayerCharacter.IsFemale ? "f" : "m";
            string occupation = content.SelectedParentOccupation.Replace("_urban", "");
            foreach (var character in manager.CurrentMenu.Characters)
            {
                if (!character.IsHuman) continue;
                string id = null;
                if (stage == "parents")
                    id = (character.IsFemale ? "mother" : "father") + "_char_creation_" + occupation + "_" + culture;
                else if (stage == "childhood" || stage == "adolescence")
                    id = "player_char_creation_" + (stage == "childhood" ? "childhood" : "education") + "_age_" + culture + "_" + occupation + "_" + gender;
                else id = "player_char_creation_" + culture + "_" + content.SelectedTitleType + "_" + gender;
                var roster = MBObjectManager.Instance.GetObject<MBEquipmentRoster>(id);
                if (roster == null) throw new InvalidOperationException("Missing SC character creation roster: " + id);
                character.SetEquipment(roster);
                if (stage != "parents") character.SetAnimationId(stage == "youth" || stage == "adulthood" ? "act_run_idle_crossbow" : "act_childhood_schooled");
            }
        }
        private static SkillObject Skill(string name)
        {
            switch (name)
            {
                case "Charm": return DefaultSkills.Charm;
                case "Steward": return DefaultSkills.Steward;
                case "Leadership": return DefaultSkills.Leadership;
                case "Engineering": return DefaultSkills.Engineering;
                case "Trade": return DefaultSkills.Trade;
                case "Athletics": return DefaultSkills.Athletics;
                case "Scouting": return DefaultSkills.Scouting;
                case "OneHanded": return DefaultSkills.OneHanded;
                case "Roguery": return DefaultSkills.Roguery;
                case "Tactics": return DefaultSkills.Tactics;
                case "Crossbow": return DefaultSkills.Crossbow; // Blasters use the Crossbow skill.
                case "Riding": return DefaultSkills.Riding;
                case "Medicine": return DefaultSkills.Medicine;
                case "Crafting": return DefaultSkills.Crafting;
                default: throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown narrative skill");
            }
        }
        private struct Entry
        {
            internal readonly string Title, Description, Skill1, Skill2;
            internal Entry(string title, string description, string first, string second)
            { Title = title; Description = description; Skill1 = first; Skill2 = second; }
        }
        private static Entry[] OtherCulture(string stage, string culture)
        {
            switch (culture + ":" + stage)
            {
                case "separatist:parents": return new[] {
                    new Entry("Secessionist Delegates", "Your family argued for planetary independence in assemblies far from Coruscant.", "Charm", "Leadership"),
                    new Entry("Commerce Guild Factors", "Your household negotiated industrial contracts and supplied distant systems.", "Trade", "Steward"),
                    new Entry("Frontier Ranchers", "Your family raised riding animals on a neglected frontier world.", "Riding", "Scouting"),
                    new Entry("Droid Foundry Engineers", "You grew up among assembly lines, maintenance crews, and production schedules.", "Engineering", "Crafting"),
                    new Entry("Planetary Defence Veterans", "Your parents taught you blaster safety while defending their homeworld.", "Crossbow", "Tactics"),
                    new Entry("Independent Haulers", "Your family carried freight beyond the Republic customs lanes.", "Trade", "Roguery"),
                };
                case "separatist:childhood": return new[] {
                    new Entry("A Persuasive Voice", "You persuaded rival groups to work toward a shared goal.", "Charm", "Leadership"),
                    new Entry("A Talent for Machinery", "You learned to diagnose droid faults by sound alone.", "Engineering", "Crafting"),
                    new Entry("A Steady Aim", "Target practice with training blasters rewarded your patience.", "Crossbow", "Athletics"),
                    new Entry("A Frontier Rider", "You rode between isolated homesteads and learned to read the terrain.", "Riding", "Scouting"),
                    new Entry("An Eye for Opportunity", "You traded spare parts and quickly learned what people valued.", "Trade", "Roguery"),
                    new Entry("A Careful Planner", "You organized games and supplies with unusual precision.", "Tactics", "Steward"),
                };
                case "separatist:adolescence": return new[] {
                    new Entry("Diplomatic Aide", "You assisted a delegation seeking recognition for an independent system.", "Charm", "Steward"),
                    new Entry("Droid Technician Apprentice", "You serviced security droids and studied battlefield machinery.", "Engineering", "Crafting"),
                    new Entry("Militia Marksman", "You trained to protect your settlement with a blaster.", "Crossbow", "Tactics"),
                    new Entry("Mounted Survey Assistant", "You rode through difficult country to chart resources and routes.", "Riding", "Scouting"),
                    new Entry("Guild Logistics Clerk", "You tracked cargo, contracts, and shortages across several worlds.", "Trade", "Steward"),
                    new Entry("Emergency Medical Trainee", "You treated injured workers and assisted frontier relief teams.", "Medicine", "Athletics"),
                };
                case "separatist:youth": return new[] {
                    new Entry("Planetary Defence Recruit", "You joined a local force defending your system against outside interference.", "Crossbow", "Leadership"),
                    new Entry("Confederate Liaison", "You helped coordinate the many interests joining the Confederacy.", "Charm", "Tactics"),
                    new Entry("Frontier Reconnaissance Rider", "You scouted remote approaches and delivered urgent reports.", "Riding", "Scouting"),
                    new Entry("Droid Maintenance Specialist", "You repaired damaged droids and kept field workshops operating.", "Engineering", "Crafting"),
                    new Entry("Guild Supply Officer", "You negotiated transport and kept essential cargo moving.", "Trade", "Steward"),
                    new Entry("Blockade Runner", "You learned to slip through inspections while carrying scarce supplies.", "Roguery", "Scouting"),
                };
                case "separatist:adulthood": return new[] {
                    new Entry("Confederate Field Officer", "You led planetary volunteers and coordinated supporting droid units.", "Leadership", "Tactics"),
                    new Entry("Independent Systems Envoy", "You represented your homeworld in the Confederate assembly.", "Charm", "Steward"),
                    new Entry("Veteran Blaster Specialist", "You earned a reputation for disciplined, accurate fire.", "Crossbow", "Athletics"),
                    new Entry("Frontier Patrol Leader", "You commanded mounted patrols protecting scattered settlements.", "Riding", "Scouting"),
                    new Entry("Industrial Operations Director", "You organized factories and the flow of materials they required.", "Engineering", "Trade"),
                    new Entry("Relief Convoy Organizer", "You brought medical supplies to worlds cut off by war.", "Medicine", "Steward"),
                };
                case "hutt:parents": return new[] {
                    new Entry("Cartel Negotiators", "Your family settled debts and disputes in the service of a Hutt patron.", "Charm", "Roguery"),
                    new Entry("Spaceport Traders", "Your household bought and sold cargo in the busy markets of Hutt Space.", "Trade", "Steward"),
                    new Entry("Desert Beast Herders", "Your family raised riding beasts along dangerous desert routes.", "Riding", "Scouting"),
                    new Entry("Dockside Mechanics", "Your parents kept freighters and battered cargo equipment working.", "Engineering", "Crafting"),
                    new Entry("Caravan Blaster Guards", "Your family earned credits protecting merchants from raiders.", "Crossbow", "Tactics"),
                    new Entry("Underworld Couriers", "You grew up carrying messages through crowded streets and secret passages.", "Roguery", "Athletics"),
                };
                case "hutt:childhood": return new[] {
                    new Entry("A Silver Tongue", "You talked your way out of trouble with creditors and street gangs.", "Charm", "Roguery"),
                    new Entry("A Sharp Bargainer", "You could spot a valuable component among piles of scrap.", "Trade", "Engineering"),
                    new Entry("A Patient Shot", "You practiced with an old blaster beyond the spaceport walls.", "Crossbow", "Scouting"),
                    new Entry("A Fearless Rider", "You learned to handle stubborn riding beasts on exposed trails.", "Riding", "Athletics"),
                    new Entry("A Streetwise Survivor", "You learned when to hide, when to run, and whom to trust.", "Roguery", "Scouting"),
                    new Entry("A Reliable Organizer", "Friends relied on you to divide supplies and plan their next venture.", "Steward", "Leadership"),
                };
                case "hutt:adolescence": return new[] {
                    new Entry("Cantina Broker Apprentice", "You carried offers between clients and learned how deals were made.", "Charm", "Trade"),
                    new Entry("Freighter Repair Hand", "You patched damaged ships with whatever parts the docks could spare.", "Engineering", "Crafting"),
                    new Entry("Caravan Guard Trainee", "You practiced blaster drills and watched the desert approaches.", "Crossbow", "Tactics"),
                    new Entry("Beast Caravan Scout", "You rode ahead to find water, shelter, and safe routes.", "Riding", "Scouting"),
                    new Entry("Backstreet Medic", "You treated wounds for people who could not visit official clinics.", "Medicine", "Roguery"),
                    new Entry("Warehouse Clerk", "You learned manifests, hidden compartments, and the true cost of lost cargo.", "Steward", "Trade"),
                };
                case "hutt:youth": return new[] {
                    new Entry("Syndicate Security Guard", "You guarded shipments and learned to keep a blaster ready.", "Crossbow", "Athletics"),
                    new Entry("Independent Cargo Broker", "You matched traders with crews willing to take difficult jobs.", "Trade", "Charm"),
                    new Entry("Desert Patrol Rider", "You escorted caravans across territory beyond the reach of port security.", "Riding", "Scouting"),
                    new Entry("Smuggler Crew Member", "You carried restricted goods past customs officers and rival gangs.", "Roguery", "Trade"),
                    new Entry("Dockyard Supervisor", "You coordinated crews and repaired equipment under relentless deadlines.", "Engineering", "Steward"),
                    new Entry("Underworld Fixer", "You built contacts and mediated disputes before they became firefights.", "Charm", "Leadership"),
                };
                case "hutt:adulthood": return new[] {
                    new Entry("Cartel Crew Leader", "You led a small crew and balanced loyalty against the price of failure.", "Leadership", "Roguery"),
                    new Entry("Established Arms Dealer", "You negotiated weapons contracts and tested the merchandise yourself.", "Trade", "Crossbow"),
                    new Entry("Frontier Caravan Master", "You led mounted caravans between isolated trading posts.", "Riding", "Steward"),
                    new Entry("Professional Bounty Hunter", "You tracked dangerous fugitives and brought steady aim to difficult captures.", "Crossbow", "Scouting"),
                    new Entry("Independent Port Operator", "You managed berths, crews, and cargo while keeping patrons satisfied.", "Steward", "Charm"),
                    new Entry("Free Clinic Founder", "You organized care for workers and families overlooked by the powerful.", "Medicine", "Leadership"),
                };
                case "new_mandalorians:parents": return new[] {
                    new Entry("Civic Peacekeepers", "Your family served the public institutions of a changing Mandalore.", "Leadership", "Charm"),
                    new Entry("Concordian Traders", "Your household traded between Mandalore and its neighboring worlds.", "Trade", "Steward"),
                    new Entry("Frontier Beast Ranchers", "Your family tended riding animals beyond the great cities.", "Riding", "Scouting"),
                    new Entry("Armorers and Metalworkers", "You grew up around careful craftsmanship and the traditions of the forge.", "Crafting", "Engineering"),
                    new Entry("Clan Defence Veterans", "Your elders preserved disciplined blaster training alongside the new peace.", "Crossbow", "Tactics"),
                    new Entry("Displaced Clan Households", "Your family rebuilt its life after years of conflict and displacement.", "Athletics", "Medicine"),
                };
                case "new_mandalorians:childhood": return new[] {
                    new Entry("A Patient Mediator", "You settled disagreements between children from rival households.", "Charm", "Leadership"),
                    new Entry("A Gift for Craftsmanship", "You repaired tools and learned to shape small pieces of metal.", "Crafting", "Engineering"),
                    new Entry("A Disciplined Marksman", "You practiced blaster safety and target drills under careful supervision.", "Crossbow", "Tactics"),
                    new Entry("A Confident Rider", "You rode through open country and learned to care for your mount.", "Riding", "Scouting"),
                    new Entry("A Strong Sense of Duty", "You volunteered for difficult tasks when others hesitated.", "Athletics", "Leadership"),
                    new Entry("A Scholarly Mind", "You studied your peoples history and the demands of rebuilding society.", "Steward", "Medicine"),
                };
                case "new_mandalorians:adolescence": return new[] {
                    new Entry("Civic Academy Student", "You studied law, diplomacy, and the institutions of the New Mandalorians.", "Charm", "Steward"),
                    new Entry("Forge Apprentice", "You learned to maintain armor and repair essential equipment.", "Crafting", "Engineering"),
                    new Entry("Defensive Blaster Cadet", "You trained to protect civilians without seeking unnecessary conflict.", "Crossbow", "Tactics"),
                    new Entry("Rural Patrol Apprentice", "You rode between settlements and helped watch remote approaches.", "Riding", "Scouting"),
                    new Entry("Medical Relief Assistant", "You assisted clinics serving families displaced by clan warfare.", "Medicine", "Athletics"),
                    new Entry("Trade Delegation Assistant", "You helped negotiate contracts supporting the reconstruction of Mandalore.", "Trade", "Charm"),
                };
                case "new_mandalorians:youth": return new[] {
                    new Entry("Mandalorian Protector Trainee", "You trained in disciplined blaster use and the protection of your people.", "Crossbow", "Leadership"),
                    new Entry("New Mandalorian Civil Servant", "You helped resolve disputes and administer a peaceful society.", "Steward", "Charm"),
                    new Entry("Frontier Ranger", "You rode patrols beyond the cities and guided travelers to safety.", "Riding", "Scouting"),
                    new Entry("Journeyman Armorer", "You maintained protective equipment and earned the respect of skilled craftspeople.", "Crafting", "Engineering"),
                    new Entry("Diplomatic Escort", "You guarded delegations and learned restraint in tense negotiations.", "Tactics", "Charm"),
                    new Entry("Relief Team Coordinator", "You organized volunteers and delivered aid to isolated households.", "Medicine", "Leadership"),
                };
                case "new_mandalorians:adulthood": return new[] {
                    new Entry("Clan Defence Captain", "You led a defensive unit with discipline, steady aim, and respect for civilian life.", "Leadership", "Crossbow"),
                    new Entry("Mandalorian Diplomatic Envoy", "You represented Mandalore while balancing its traditions and peaceful ambitions.", "Charm", "Steward"),
                    new Entry("Frontier Patrol Commander", "You led mounted patrols safeguarding rural communities.", "Riding", "Tactics"),
                    new Entry("Master Equipment Artisan", "You built a workshop known for reliable armor and careful engineering.", "Crafting", "Engineering"),
                    new Entry("Interworld Trade Organizer", "You established dependable routes supplying Mandalorian communities.", "Trade", "Scouting"),
                    new Entry("Community Reconstruction Leader", "You brought volunteers and medical teams together to rebuild damaged settlements.", "Medicine", "Leadership"),
                };
                default: return new Entry[0];
            }
        }
        private static Entry[] Republic(string stage)
        {
            switch (stage)
            {
                case "parents": return new[] {
                    new Entry("Mid-Rim Ambassadors", "Your family represented Republic interests, mediating disputes and building alliances across the Mid Rim.", "Charm", "Leadership"),
                    new Entry("Core-World Senators", "You grew up among senators, aides, and the complex politics of the Republic.", "Charm", "Steward"),
                    new Entry("Outer-Rim Moisture Farmers", "Your family maintained vaporators on a dry frontier world, where every harvest mattered.", "Riding", "Scouting"),
                    new Entry("Mid-Rim Industrialists", "You were raised amid factory floors, shipyards and the commercial concerns of a growing Republic.", "Engineering", "Trade"),
                    new Entry("Core-World Security Staff", "Your household served in planetary security and judicial enforcement.", "Crossbow", "Roguery"),
                    new Entry("Freighter Captains", "Your family crossed hyperspace routes hauling legitimate cargo between distant ports.", "Trade", "Scouting"),
                };
                case "childhood": return new[] {
                    new Entry("A Gift for Diplomacy", "From an early age, you settled disagreements through patience, empathy, and persuasion.", "Charm", "Leadership"),
                    new Entry("Mechanical Curiosity", "You dismantled household droids and machinery to learn how every component worked.", "Engineering", "Trade"),
                    new Entry("An Adventurous Spirit", "You ventured beyond familiar streets and settlements, learning to find your way home.", "Scouting", "Riding"),
                    new Entry("A Natural Leader", "Other children looked to you for direction when games became disputes or challenges.", "Leadership", "Tactics"),
                    new Entry("An Analytical Mind", "Puzzles, tactical games, and careful observation fascinated you more than idle chatter.", "Tactics", "Steward"),
                    new Entry("Exceptional Reflexes", "You excelled in competitive sports and reacted quickly when danger surprised others.", "Athletics", "Crossbow"),
                };
                case "adolescence": return new[] {
                    new Entry("Senatorial Page", "You assisted diplomatic delegations, observed Senate proceedings, and learned political etiquette.", "Charm", "Steward"),
                    new Entry("Starship Mechanic's Apprentice", "You repaired freighters, shuttle systems, and droids alongside experienced technicians.", "Engineering", "Trade"),
                    new Entry("Planetary Security Cadet", "You trained in observation, defensive techniques, and the responsibilities of public safety.", "Crossbow", "Athletics"),
                    new Entry("Interstellar Trade Assistant", "You managed manifests, cargo contracts, and shipments between distant trading worlds.", "Trade", "Steward"),
                    new Entry("Frontier Explorer", "You accompanied surveys and learned to navigate dangerous, lightly settled regions.", "Scouting", "Riding"),
                    new Entry("Republic Academy Student", "You pursued formal studies in history, tactics, administration, and galactic affairs.", "Leadership", "Tactics"),
                };
                case "youth": return new[] {
                    new Entry("Republic Judicial Recruit", "You joined the Republic Judicial Forces, helping keep peace beyond local jurisdictions.", "Crossbow", "Leadership"),
                    new Entry("Diplomatic Attaché", "You accompanied ambassadors on delicate missions and learned the art of negotiation.", "Charm", "Steward"),
                    new Entry("Independent Freighter Pilot", "You qualified to pilot commercial transports on the Republic's hyperspace routes.", "Riding", "Trade"),
                    new Entry("Planetary Defence Volunteer", "You trained with a local defence force and helped protect your homeworld.", "Leadership", "Tactics"),
                    new Entry("Shipyard Engineering Specialist", "You maintained and refitted starship systems in busy orbital facilities.", "Engineering", "Steward"),
                    new Entry("Commercial Venture Founder", "You started a small enterprise, establishing contacts and negotiating your first contracts.", "Trade", "Charm"),
                };
                case "adulthood": return new[] {
                    new Entry("Republic Naval Officer", "You entered naval service and learned fleet operations and shipboard command.", "Leadership", "Tactics"),
                    new Entry("Republic Intelligence Operative", "You carried out discreet investigations in service of Republic security.", "Roguery", "Scouting"),
                    new Entry("Senatorial Representative", "You built support for your homeworld through negotiation and political alliances.", "Charm", "Steward"),
                    new Entry("Independent Freighter Captain", "You took command of a ship and navigated the risks of interstellar trade.", "Trade", "Riding"),
                    new Entry("Planetary Defence Commander", "You organized a local defence force and prepared citizens for emergencies.", "Crossbow", "Riding"),
                    new Entry("Commercial Entrepreneur", "You established an independent enterprise relying on initiative and contacts.", "Trade", "Steward"),
                };
                default: return new Entry[0];
            }
        }
    }
}
