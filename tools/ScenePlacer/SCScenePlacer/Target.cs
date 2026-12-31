using System;
using System.Xml;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCScenePlacer;

public sealed class Target
{
	public XmlElement AssetTemplate; public string MeshName; public bool AssetEntry; public string IdleAction, OriginalIdleAction; public XmlElement Node; public bool TownMarker; public bool CatalogEntry; public string CharacterId; public string RolePrefab; public bool ExtraNpc;

	public XmlElement Transform;

	public GameEntity Entity;

	public Agent Npc;

	public MatrixFrame Original;

	public MatrixFrame Current;

	public Vec3 OriginalEuler;

	public float Yaw;

	public string Label;

	public string Tags;

	public bool Spawn;

	public bool Dirty;

	public bool Nested;
    public bool BattleSlot; public bool NewMarker; public MatrixFrame ParentFrame; public float ParentYaw;

	public bool Persistent => Node != null; public bool SiegeMarker => BattleSlot || (Spawn && (Tags.Contains("_origin") || Tags.Contains("archer_position")));

	public bool IsNpc => Npc != null;

	public bool IsNpcMarker
	{
		get
		{
			if (TownMarker || CatalogEntry) return true; if ((!Spawn || (Tags + " " + Label).IndexOf("sp_npc", StringComparison.OrdinalIgnoreCase) < 0) && (!Spawn || (Tags + " " + Label).IndexOf("sp_guard", StringComparison.OrdinalIgnoreCase) < 0) && (!Spawn || (Tags + " " + Label).IndexOf("sp_merchant", StringComparison.OrdinalIgnoreCase) < 0))
			{
				if (Spawn)
				{
					return (Tags + " " + Label).IndexOf("spawnpoint_tournamentmaster", StringComparison.OrdinalIgnoreCase) >= 0;
				}
				return false;
			}
			return true;
		}
	}

	public string Kind
	{
		get
		{
			if(AssetEntry)return "Mesh"; if(CatalogEntry)return "Roster"; if(TownMarker && Persistent)return "NPC placement"; if (!IsNpc)
			{
				if (!Spawn)
				{
					return "Object";
				}
				return "Spawn";
			}
			if (!Persistent)
			{
				return "NPC preview";
			}
			return "NPC + spawn";
		}
	}

	public string Display => Kind + " | " + Label + (Dirty ? " *" : "");
}
