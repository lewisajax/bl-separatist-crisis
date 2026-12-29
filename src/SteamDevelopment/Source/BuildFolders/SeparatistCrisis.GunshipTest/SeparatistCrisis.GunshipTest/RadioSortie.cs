namespace SeparatistCrisis.GunshipTest;

public sealed class RadioSortie
{
	public RadioPhase Phase { get; private set; }

	public bool Select()
	{
		if (Phase != RadioPhase.Available)
		{
			return false;
		}
		Phase = RadioPhase.Targeting;
		return true;
	}

	public bool Confirm(bool valid)
	{
		if (Phase != RadioPhase.Targeting || !valid)
		{
			return false;
		}
		Phase = RadioPhase.Inbound;
		return true;
	}

	public void Cancel()
	{
		if (Phase == RadioPhase.Targeting)
		{
			Phase = RadioPhase.Available;
		}
	}

	public bool Arrive(bool stopped, bool safe)
	{
		if (Phase != RadioPhase.Inbound || !stopped || !safe)
		{
			return false;
		}
		Phase = RadioPhase.Outbound;
		return true;
	}

	public void Reset()
	{
		if (Phase == RadioPhase.Spent)
		{
			Phase = RadioPhase.Available;
		}
	}

	public void Finish()
	{
		if (Phase == RadioPhase.Inbound || Phase == RadioPhase.Outbound)
		{
			Phase = RadioPhase.Spent;
		}
	}
}
