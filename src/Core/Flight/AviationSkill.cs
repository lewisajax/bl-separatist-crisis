using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using TaleWorlds.CampaignSystem;
namespace SeparatistCrisis.Flight
{
internal static class AviationSkill {
 internal static SkillObject Value => MBObjectManager.Instance?.GetObject<SkillObject>("sc_aviation");
 internal static int Level(BasicCharacterObject character) {
  if (character == null) return 0;
  var skill=Value;
  if (skill==null) return character.GetSkillValue(DefaultSkills.Riding);
  int level=character.GetSkillValue(skill);
  return character is CharacterObject c && c.IsHero ? level : System.Math.Max(level, character.GetSkillValue(DefaultSkills.Riding));
 }
}
}
