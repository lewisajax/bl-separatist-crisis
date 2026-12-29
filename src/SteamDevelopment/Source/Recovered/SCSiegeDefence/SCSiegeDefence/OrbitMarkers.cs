using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SandBox.View.Map.Managers;
using SandBox.ViewModelCollection.MapSiege;
using SeparatistCrisis.Map;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SCSiegeDefence;

internal static class OrbitMarkers
{
	private sealed class Context
	{
		public SiegeEvent? Siege;

		public Vec3 Center;

		public float Radius;

		public bool Valid;

		public bool Failed;

		public int WaitTicks;
	}

	private static readonly ConditionalWeakTable<SCMapSiegeVM, Context> Cache = new ConditionalWeakTable<SCMapSiegeVM, Context>();

	private static bool Finite(float x)
	{
		if (!float.IsNaN(x))
		{
			return !float.IsInfinity(x);
		}
		return false;
	}

	private static float Clamp(float x, float min, float max)
	{
		return Math.Max(min, Math.Min(max, x));
	}

	private static bool Project(Camera camera, Vec3 position, out Vec2 point)
	{
		float screenX = 0f;
		float screenY = 0f;
		float w = 0f;
		MBWindowManager.WorldToScreenInsideUsableArea(camera, position, ref screenX, ref screenY, ref w);
		point = new Vec2(screenX, screenY);
		if (Finite(screenX) && Finite(screenY) && Finite(w))
		{
			return w > 0f;
		}
		return false;
	}

	private static bool TryPlanet(SiegeEvent siege, Context ctx)
	{
		ctx.Siege = siege;
		ctx.Valid = false;
		if (!(SettlementVisualManager.Current.GetSettlementVisual(siege.BesiegedSettlement) is SCSettlementVisual sCSettlementVisual) || sCSettlementVisual.SCStrategicEntity == null)
		{
			return false;
		}
		GameEntity gameEntity = sCSettlementVisual.SCStrategicEntity.GetChildren().FirstOrDefault((GameEntity x) => x.Name == "planet_sphere_wclouds_watmo");
		if (gameEntity == null)
		{
			return false;
		}
		BoundingBox globalBoundingBox = gameEntity.GetGlobalBoundingBox();
		Vec3 vec = globalBoundingBox.max - globalBoundingBox.min;
		ctx.Center = (globalBoundingBox.max + globalBoundingBox.min) * 0.5f;
		ctx.Radius = Math.Max(vec.x, Math.Max(vec.y, vec.z)) * 0.5f;
		ctx.Valid = Finite(ctx.Radius) && ctx.Radius > 0.01f && ctx.Radius < 100f;
		if (ctx.Valid)
		{
			Hooks.Log("Orbital markers bound to " + siege.BesiegedSettlement.StringId + " radius " + ctx.Radius);
		}
		return ctx.Valid;
	}

	private static Vec2 FleetPoint(SiegeEvent siege, Camera camera, Context ctx, Vec2 center, Vec2 fallback)
	{
		try
		{
			MobileParty mobileParty = ((PlayerSiege.PlayerSide == BattleSideEnum.Attacker) ? MobileParty.MainParty : siege.BesiegerCamp.LeaderParty);
			if (mobileParty == null)
			{
				return fallback;
			}
			Vec3 position;
			if (SCMobilePartyVisualManager.Current.GetVisualOfEntity(mobileParty.Party) is SCMobilePartyVisual sCMobilePartyVisual && sCMobilePartyVisual.StrategicEntity != null)
			{
				position = sCMobilePartyVisual.StrategicEntity.GlobalPosition;
			}
			else
			{
				Vec2 vec = mobileParty.Position.ToVec2();
				position = new Vec3(vec.x, vec.y, ctx.Center.z);
			}
			if (Project(camera, position, out var point) && (point - center).LengthSquared > 9f)
			{
				return point;
			}
		}
		catch
		{
		}
		return fallback;
	}

	internal static Vec2[] Layout(Vec2 center, float rx, float ry, Vec2 fleet, float width, float height, int walls, int defenders, int attackers)
	{
		Vec2[] array = new Vec2[walls + defenders + attackers];
		int num = 0;
		float num2 = Math.Min(width / 1920f, height / 1080f);
		float num3 = Math.Max(25f, 36f * num2);
		float num4 = Math.Max(60f, 112f * num2);
		float val = Math.Max(72f, 126f * num2);
		float num5 = Math.Max(num3, 70f * num2);
		float max = Math.Max(num5 + 1f, height - 115f * num2);
		float num6 = Math.Max(num3, width - num3 - num4);
		for (int i = 0; i < walls; i++)
		{
			float num7 = ((i % 2 == 0) ? (-1f) : 1f);
			float x = center.y + ((float)(i / 2) - (float)(walls - 1) / 4f) * Math.Min(0.2f * ry, 30f * num2);
			array[num++] = new Vec2(Clamp(center.x + num7 * rx * 0.91f - num4 * 0.35f, num3, num6), Clamp(x, num5, max));
		}
		float num8 = Math.Min(val, Math.Max(40f, (width - 2f * num3 - num4) / (float)Math.Max(1, defenders)));
		float num9 = Clamp(center.x - (float)(defenders - 1) * num8 * 0.5f - num4 * 0.35f, num3, Math.Max(num3, num6 - (float)(defenders - 1) * num8));
		for (int j = 0; j < defenders; j++)
		{
			float num10 = ((defenders < 2) ? 0f : (2f * (float)j / (float)(defenders - 1) - 1f));
			float x2 = center.y - ry * (0.73f - 0.14f * num10 * num10);
			array[num++] = new Vec2(num9 + (float)j * num8, Clamp(x2, num5, max));
		}
		Vec2 vec = fleet - center;
		if (vec.LengthSquared < 16f)
		{
			vec = new Vec2(0f, ry);
		}
		float length = vec.Length;
		vec.Normalize();
		float num11 = (float)(1.0 / Math.Sqrt(vec.x * vec.x / (rx * rx) + vec.y * vec.y / (ry * ry)));
		float val2 = ((length > num11 + 30f * num2) ? ((num11 + length) * 0.5f) : Math.Max(num11 * 0.42f, length * 0.53f));
		val2 = Math.Min(val2, num11 * 1.35f);
		Vec2 vec2 = center + vec * val2;
		if (vec2.y < center.y - ry * 0.3f)
		{
			vec2.y = center.y - ry * 0.18f;
		}
		float num12 = Math.Min(val, Math.Max(40f, (width - 2f * num3 - num4) / (float)Math.Max(1, attackers)));
		float num13 = Clamp(vec2.x - (float)(attackers - 1) * num12 * 0.5f - num4 * 0.35f, num3, Math.Max(num3, num6 - (float)(attackers - 1) * num12));
		for (int k = 0; k < attackers; k++)
		{
			float x3 = vec2.y + ((k % 2 == 0) ? 0f : (18f * num2));
			array[num++] = new Vec2(num13 + (float)k * num12, Clamp(x3, num5, max));
		}
		return array;
	}

	public static void Update(SCMapSiegeVM source, Camera? camera)
	{
		if (camera == null || PlayerSiege.PlayerSiegeEvent == null)
		{
			return;
		}
		SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
		Context value = Cache.GetValue(source, (SCMapSiegeVM _) => new Context());
		if (value.Siege != playerSiegeEvent)
		{
			value.Valid = false;
			value.Failed = false;
			value.Siege = null;
			value.WaitTicks = 0;
		}
		if (value.Failed)
		{
			return;
		}
		try
		{
			if (!value.Valid)
			{
				if (value.Siege == null)
				{
					value.Siege = playerSiegeEvent;
				}
				if (++value.WaitTicks % 60 != 1 || !TryPlanet(playerSiegeEvent, value))
				{
					return;
				}
			}
			Vec3 s = camera.Frame.rotation.s;
			s.Normalize();
			Vec3 u = camera.Frame.rotation.u;
			u.Normalize();
			if (!Project(camera, value.Center, out var point) || !Project(camera, value.Center + s * value.Radius, out var point2) || !Project(camera, value.Center + u * value.Radius, out var point3))
			{
				return;
			}
			float num = Screen.RealScreenResolutionWidth * ScreenManager.UsableArea.X;
			float num2 = Screen.RealScreenResolutionHeight * ScreenManager.UsableArea.Y;
			if (num < 200f || num2 < 200f)
			{
				return;
			}
			float num3 = (point2 - point).Length;
			float num4 = (point3 - point).Length;
			if (!Finite(num3) || !Finite(num4) || (num3 < 8f && num4 < 8f))
			{
				return;
			}
			if (num3 < 8f)
			{
				num3 = num4;
			}
			if (num4 < 8f)
			{
				num4 = num3;
			}
			if (point.x + num3 < 0f || point.x - num3 > num || point.y + num4 < 0f || point.y - num4 > num2)
			{
				return;
			}
			num3 = Clamp(num3, 32f, num * 0.46f);
			num4 = Clamp(num4, 32f, num2 * 0.44f);
			MapSiegePOIVM[] array = (from p in source.PointsOfInterest
				where p.Type == MapSiegePOIVM.POIType.WallSection
				orderby p.MachineIndex
				select p).ToArray();
			MapSiegePOIVM[] array2 = (from p in source.PointsOfInterest
				where p.Type == MapSiegePOIVM.POIType.DefenderSiegeMachine
				orderby p.MachineIndex
				select p).ToArray();
			MapSiegePOIVM[] array3 = (from p in source.PointsOfInterest
				where p.Type == MapSiegePOIVM.POIType.AttackerRangedSiegeMachine || p.Type == MapSiegePOIVM.POIType.AttackerRamSiegeMachine || p.Type == MapSiegePOIVM.POIType.AttackerTowerSiegeMachine
				orderby p.Type, p.MachineIndex
				select p).ToArray();
			Vec2 fallback = ((array3.Length == 0) ? new Vec2(point.x, point.y + num4) : new Vec2(array3.Average((MapSiegePOIVM p) => p.Position.x), array3.Average((MapSiegePOIVM p) => p.Position.y)));
			Vec2 fleet = FleetPoint(playerSiegeEvent, camera, value, point, fallback);
			Vec2[] array4 = Layout(point, num3, num4, fleet, num, num2, array.Length, array2.Length, array3.Length);
			int num5 = 0;
			foreach (MapSiegePOIVM item in array.Concat(array2).Concat(array3))
			{
				item.Position = array4[num5++];
			}
		}
		catch (Exception ex)
		{
			value.Failed = true;
			Hooks.Log("Orbital markers reverted to standard positions: " + ex);
		}
	}
}
