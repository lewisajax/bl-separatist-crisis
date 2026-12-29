using System;
using System.Collections.Generic;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.PartyVisuals;

public class SCMobilePartyVisualManager : EntityVisualManagerBase<PartyBase>
{
	private readonly Dictionary<PartyBase, SCMobilePartyVisual> _partiesAndVisuals = new Dictionary<PartyBase, SCMobilePartyVisual>();

	private readonly List<SCMobilePartyVisual> _visualsFlattened = new List<SCMobilePartyVisual>();

	private int _dirtyPartyVisualCount;

	private SCMobilePartyVisual[] _dirtyPartiesList = new SCMobilePartyVisual[2500];

	private readonly List<SCMobilePartyVisual> _fadingPartiesFlatten = new List<SCMobilePartyVisual>();

	private readonly HashSet<SCMobilePartyVisual> _fadingPartiesSet = new HashSet<SCMobilePartyVisual>();

	public static SCMobilePartyVisualManager Current => SandBoxViewSubModule.SandBoxViewVisualManager.GetEntityComponent<SCMobilePartyVisualManager>();

	public override void OnTick(float realDt, float dt)
	{
		_dirtyPartyVisualCount = -1;
		TWParallel.For(0, _visualsFlattened.Count, (int startInclusive, int endExclusive) =>
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				_visualsFlattened[i].Tick(dt, realDt, ref _dirtyPartyVisualCount, ref _dirtyPartiesList);
			}
		});
		for (int num = 0; num < _dirtyPartyVisualCount + 1; num++)
		{
			_dirtyPartiesList[num].ValidateIsDirty();
		}
		for (int num2 = _fadingPartiesFlatten.Count - 1; num2 >= 0; num2--)
		{
			_fadingPartiesFlatten[num2].TickFadingState(realDt, dt);
		}
	}

	public override void OnVisualTick(MapScreen screen, float realDt, float dt)
	{
		base.OnVisualTick(screen, realDt, dt);
	}

	public override bool OnVisualIntersected(Ray mouseRay, UIntPtr[] intersectedEntityIDs, Intersection[] intersectionInfos, int entityCount, Vec3 worldMouseNear, Vec3 worldMouseFar, Vec3 terrainIntersectionPoint, ref MapEntityVisual hoveredVisual, ref MapEntityVisual selectedVisual)
	{
		for (int num = entityCount - 1; num >= 0; num--)
		{
			UIntPtr uIntPtr = intersectedEntityIDs[num];
			if (uIntPtr != UIntPtr.Zero && MapScreen.VisualsOfEntities.TryGetValue(uIntPtr, out var value) && value is SCMobilePartyVisual sCMobilePartyVisual && value.IsVisibleOrFadingOut() && (!sCMobilePartyVisual.MapEntity.IsMobile || sCMobilePartyVisual.MapEntity.MobileParty.IsMainParty || !sCMobilePartyVisual.MapEntity.MobileParty.IsInRaftState))
			{
				hoveredVisual = value.AttachedTo ?? value;
				if (!value.IsMainEntity && (value.AttachedTo == null || !value.AttachedTo.IsMainEntity))
				{
					selectedVisual = value.AttachedTo ?? value;
				}
			}
		}
		return selectedVisual != null;
	}

	public override MapEntityVisual<PartyBase> GetVisualOfEntity(PartyBase partyBase)
	{
		MobileParty mobileParty = partyBase.MobileParty;
		if (mobileParty == null || mobileParty.IsCurrentlyAtSea)
		{
			return null;
		}
		_partiesAndVisuals.TryGetValue(partyBase, out SCMobilePartyVisual value);
		return value;
	}

	protected override void OnFinalize()
	{
		foreach (SCMobilePartyVisual value in _partiesAndVisuals.Values)
		{
			value.ReleaseResources();
		}
		CampaignEventDispatcher.Instance.RemoveListeners(this);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		foreach (MobileParty item in MobileParty.All)
		{
			AddNewPartyVisualForParty(item, shouldTick: true);
		}
		CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, OnMobilePartyCreated);
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, OnMobilePartyDestroyed);
	}

	private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
	{
		RemovePartyVisualForParty(mobileParty);
	}

	private void OnMobilePartyCreated(MobileParty mobileParty)
	{
		AddNewPartyVisualForParty(mobileParty);
	}

	public SCMobilePartyVisual GetPartyVisual(PartyBase partyBase)
	{
		return _partiesAndVisuals[partyBase];
	}

	public void RegisterFadingVisual(SCMobilePartyVisual visual)
	{
		if (!_fadingPartiesSet.Contains(visual))
		{
			_fadingPartiesFlatten.Add(visual);
			_fadingPartiesSet.Add(visual);
		}
	}

	public void UnRegisterFadingVisual(SCMobilePartyVisual visual)
	{
		if (_fadingPartiesSet.Contains(visual))
		{
			_fadingPartiesFlatten[_fadingPartiesFlatten.IndexOf(visual)] = _fadingPartiesFlatten[_fadingPartiesFlatten.Count - 1];
			_fadingPartiesFlatten.Remove(_fadingPartiesFlatten[_fadingPartiesFlatten.Count - 1]);
			_fadingPartiesSet.Remove(visual);
		}
	}

	private void AddNewPartyVisualForParty(MobileParty mobileParty, bool shouldTick = false)
	{
		if (!mobileParty.IsGarrison && !mobileParty.IsMilitia && !_partiesAndVisuals.ContainsKey(mobileParty.Party))
		{
			SCMobilePartyVisual sCMobilePartyVisual = new SCMobilePartyVisual(mobileParty.Party);
			sCMobilePartyVisual.OnStartup();
			_partiesAndVisuals.Add(mobileParty.Party, sCMobilePartyVisual);
			_visualsFlattened.Add(sCMobilePartyVisual);
			if (shouldTick)
			{
				sCMobilePartyVisual.Tick(0.1f, 0.1f, ref _dirtyPartyVisualCount, ref _dirtyPartiesList);
			}
		}
	}

	private void RemovePartyVisualForParty(MobileParty mobileParty)
	{
		if (_partiesAndVisuals.TryGetValue(mobileParty.Party, out SCMobilePartyVisual value))
		{
			value.OnPartyRemoved();
			_visualsFlattened.Remove(value);
			_partiesAndVisuals.Remove(mobileParty.Party);
		}
	}
}
