using System.Collections.Generic;

namespace SeparatistCrisis.BountyHunting;

public class BountyDefinition
{
	public string Id;

	public string Name;

	public string Description;

	public BountySpawnType SpawnType;

	public int MinValue = 500;

	public int MaxValue = 5000;

	public int MinExpiryDays = 10;

	public int MaxExpiryDays = 30;

	public List<string> SettlementIds = new List<string>();

	public HeroTemplate Template;

	public string FactionId;

	public string TargetFactionId;

	public string BountyFactionId;

	public string ExistingLordId;

	public string PatrolCenterSettlementId;

	public float PatrolRadius = 15f;

	public string TroopId = "looter";

	public int TroopCount = 10;

	public int ThugCount = 2;

	public override string ToString()
	{
		return string.Format("BountyDefinition(Id={0}, Name={1}, SpawnType={2}, Settlements=[{3}], Value=[{4}-{5}], ExpiryDays=[{6}-{7}])", Id, Name, SpawnType, string.Join(",", SettlementIds), MinValue, MaxValue, MinExpiryDays, MaxExpiryDays);
	}
}
