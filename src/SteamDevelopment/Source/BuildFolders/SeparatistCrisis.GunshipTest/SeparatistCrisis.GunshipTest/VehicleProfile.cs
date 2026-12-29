namespace SeparatistCrisis.GunshipTest;

public static class VehicleProfile
{
	public const string SithPilot = "swsc_sith_gunship_pilot";

	public const string SithGunner = "swsc_sith_gunship_gunner";

	private static readonly CrewLayout.Point[] SithSlots = new CrewLayout.Point[4]
	{
		new CrewLayout.Point(2.4f, 0.92f, 1.704f),
		new CrewLayout.Point(2.4f, -0.92f, 1.704f),
		new CrewLayout.Point(-2.4f, 0.92f, 1.704f),
		new CrewLayout.Point(-2.4f, -0.92f, 1.704f)
	};

	public static bool IsSith(string id)
	{
		return id == "swsc_sith_gunship_pilot";
	}

	public static bool IsPilot(string id)
	{
		if (!(id == "swsc_clone_gunship_pilot"))
		{
			return IsSith(id);
		}
		return true;
	}

	public static bool IsGunner(string id)
	{
		if (!(id == "swsc_clone_gunship_gunner"))
		{
			return id == "swsc_sith_gunship_gunner";
		}
		return true;
	}

	public static string Visual(string id)
	{
		if (!IsSith(id))
		{
			return "swsc_laat_vehicle_visual";
		}
		return "swsc_sith_vehicle_visual";
	}

	public static CrewLayout.Point[] Slots(string id)
	{
		if (!IsSith(id))
		{
			return CrewLayout.Slots;
		}
		return SithSlots;
	}

	public static string Deck(string id)
	{
		if (!IsSith(id))
		{
			return "bo_swsc_laat_deck";
		}
		return "bo_swsc_sith_deck";
	}

	public static string Hull(string id)
	{
		if (!IsSith(id))
		{
			return "bo_swsc_laat_hull_body";
		}
		return "bo_swsc_sith_hull_body";
	}

	public static string Platform(string id)
	{
		if (!IsSith(id))
		{
			return "swsc_laat_crew_platform";
		}
		return "swsc_sith_crew_platform";
	}

	public static string Gunner(string id)
	{
		if (!IsSith(id))
		{
			return "swsc_clone_gunship_gunner";
		}
		return "swsc_sith_gunship_gunner";
	}

	public static string Cockpit(string id)
	{
		if (!IsSith(id))
		{
			return "swsc_clone_laat_cockpit";
		}
		return "swsc_sith_gunship_cockpit";
	}

	public static CrewLayout.Point CockpitSeat(string id)
	{
		if (!IsSith(id))
		{
			return new CrewLayout.Point(0f, -4.48f, 4.52f);
		}
		return new CrewLayout.Point(1.2f, -5f, 2.65f);
	}
}
