using System.Collections.Generic;

namespace SeparatistCrisis.BountyHunting;

public class HeroTemplate
{
	public string CharacterTemplateId = "jabba";

	public string NameText;

	public int MinAge = 25;

	public int MaxAge = 45;

	public bool HasBodyProperties;

	public float BodyPropertiesWeight;

	public float BodyPropertiesBuild;

	public string BodyPropertiesKeyHex;

	public Dictionary<string, string> EquipmentSlots = new Dictionary<string, string>();
}
