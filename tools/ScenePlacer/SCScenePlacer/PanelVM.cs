using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TaleWorlds.Library;

namespace SCScenePlacer;

public sealed class PanelVM : ViewModel
{
	private readonly ScenePlacer owner;

	private string search = "";

	private string x = "";

	private string y = "";

	private string z = "";

	private string yaw = "";

	private string info = "";

	private string selection = "";

	private string pageText = "";

	private string filterText = "Spawns";

	private int page;

	private int filter = 1;

	private const int PageSize = 6;

	[DataSourceProperty]
	public MBBindingList<RowVM> Rows { get; } = new MBBindingList<RowVM>();

	[DataSourceProperty]
	public string Search
	{
		get
		{
			return search;
		}
		set
		{
			if (search != value)
			{
				Set(ref search, value, "Search");
				page = 0;
				Refresh();
			}
		}
	}

	[DataSourceProperty]
	public string X
	{
		get
		{
			return x;
		}
		set
		{
			Set(ref x, value, "X");
		}
	}

	[DataSourceProperty]
	public string Y
	{
		get
		{
			return y;
		}
		set
		{
			Set(ref y, value, "Y");
		}
	}

	[DataSourceProperty]
	public string Z
	{
		get
		{
			return z;
		}
		set
		{
			Set(ref z, value, "Z");
		}
	}

	[DataSourceProperty]
	public string Yaw
	{
		get
		{
			return yaw;
		}
		set
		{
			Set(ref yaw, value, "Yaw");
		}
	}

	[DataSourceProperty]
	public string Info
	{
		get
		{
			return info;
		}
		set
		{
			Set(ref info, value, "Info");
		}
	}

	[DataSourceProperty]
	public string Selection
	{
		get
		{
			return selection;
		}
		set
		{
			Set(ref selection, value, "Selection");
		}
	}

	[DataSourceProperty]
	public string PageText
	{
		get
		{
			return pageText;
		}
		set
		{
			Set(ref pageText, value, "PageText");
		}
	}

	[DataSourceProperty]
	public string FilterText
	{
		get
		{
			return filterText;
		}
		set
		{
			Set(ref filterText, value, "FilterText");
		}
	}

	[DataSourceProperty]
	public string SceneName => owner.SceneLabel; [DataSourceProperty] public string RosterButtonText => owner.IsTownEditor ? "Roster" : "All";

	public PanelVM(ScenePlacer o)
	{
		owner = o; if (owner.IsTownEditor) { filter=2; filterText="Existing scene NPCs"; var first=owner.Targets.FirstOrDefault(t=>t.IsNpc); if(first!=null) owner.Choose(first); } else if (owner.IsSiegeScene) { filter=4; filterText="Siege troop spawns"; }
		Refresh();
		Sync();
	}

	private void Set(ref string f, string v, string n)
	{
		if (f != v)
		{
			f = v;
			OnPropertyChangedWithValue(v, n);
		}
	}

	public void Refresh()
	{
		List<Target> list = (from t in (filter==6 ? owner.AssetCatalog : (filter==5||filter==7) ? owner.Catalog : owner.Targets)
			where (filter == 6 || filter == 5 || (filter==7 && t.CharacterId!=null && (t.CharacterId.StartsWith("sc_jedi_")||t.CharacterId=="sc_wandering_force_adept")) || filter == 0 || (filter == 1 && t.Spawn) || (filter == 2 && (owner.IsTownEditor ? (t.IsNpc || t.TownMarker&&t.Persistent&&!string.IsNullOrEmpty(t.CharacterId)) : (t.IsNpc||t.IsNpcMarker))) || (filter == 3 && !t.Spawn && !t.IsNpc) || (filter == 4 && t.SiegeMarker)) && (string.IsNullOrWhiteSpace(Search) || (t.Label + " " + t.Tags + " " + t.Kind).IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0)
			orderby t.Label
			select t).ToList();
		int num = Math.Max(0, (list.Count - 1) / PageSize);
		page = Math.Max(0, Math.Min(page, num));
		Rows.Clear();
		foreach (Target item in list.Skip(page * PageSize).Take(PageSize))
		{
			Rows.Add(new RowVM(item, (Target a) =>
			{
				owner.Choose(a);
				Sync();
			}));
		}
		PageText = page + 1 + " / " + (num + 1) + "  |  " + list.Count + " results";
	}

	public void Sync()
	{
		Target selected = owner.Selected;
		if (selected == null)
		{
			Selection = "No selection";
			return;
		}
		OnPropertyChanged(nameof(IdleText));
        Selection = selected.Display; if(selected.CatalogEntry) { X=Y=Z=Yaw=""; Info="Move cursor into scene and click to place."; return; }
		X = Num(selected.Current.origin.x);
		Y = Num(selected.Current.origin.y);
		Z = Num(selected.Current.origin.z);
		Yaw = Num((selected.OriginalEuler.z + selected.Yaw + selected.ParentYaw) * 180f / ((float)Math.PI));
		Info = selected.TownMarker ? (selected.Persistent ? "NPC placement. Use XYZ or click ground. Save, then re-enter." : "Live NPC: click Place at cursor to move and save this NPC.") : selected.BattleSlot ? "Native troop slot. World XYZ; saved relative to battle set. Reload siege after saving." : (selected.Persistent ? "Edits save to the scene file." : "Live NPC preview only: no unique authored spawn is linked.");
	}

	private static string Num(float v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public void ExecuteAll()
	{
		filter = owner.IsTownEditor ? 5 : 0;
		FilterText = owner.IsTownEditor ? "Add NPC - choose a troop" : "All"; Search="";
		page = 0;
		Refresh();
	}

	    public void ExecuteSiege()
    {
        filter=4; FilterText="Siege troop spawns"; page=0; Search=""; Refresh();
    }

    public void ExecuteFocus() { owner.FocusMarker(); } public void ExecuteReturnToMap() { owner.ReturnToMap(); }

    public void ExecuteSpawns()
	{
		filter = 1;
		FilterText = "Spawns";
		page = 0;
		Refresh();
	}

	[DataSourceProperty] public bool InspectorVisible => !owner.IsPlacing;
    [DataSourceProperty] public bool PlacementVisible => owner.IsPlacing;
    public void PlacementChanged(){OnPropertyChanged(nameof(InspectorVisible));OnPropertyChanged(nameof(PlacementVisible));}
    public void ExecuteJedi(){filter=7;FilterText="Add Jedi - choose a troop";page=0;Search="";Refresh();}
    [DataSourceProperty] public string IdleText => "Idle: "+owner.IdleLabel;
    public void ExecuteIdle(){owner.CycleIdle();OnPropertyChanged(nameof(IdleText));}
    public void ExecuteAssets(){filter=6;FilterText="Scene mesh library - click to place";page=0;Search="";Refresh();}
    public void ExecuteNpcs()
	{
		filter = 2;
		FilterText = "Existing NPCs"; Search="";
		page = 0;
		Refresh();
	}

	public void ExecuteObjects()
	{
		filter = 3;
		FilterText = "Objects";
		page = 0;
		Refresh();
	}

	public void ExecutePrev()
	{
		page--;
		Refresh();
	}

	public void ExecuteNext()
	{
		page++;
		Refresh();
	}

	public void ExecuteRefresh()
	{
		owner.RefreshNpcs();
		Refresh();
		Info = "Refreshed NPC list.";
	}

	public void ExecuteApply()
	{
		owner.ApplyFields(X, Y, Z, Yaw);
	}

	public void ExecuteSave()
	{
		if (owner.Selected == null || owner.Selected.CatalogEntry || owner.ApplyFields(X, Y, Z, Yaw))
		{
			owner.Save();
		}
	}

	public void ExecuteReset()
	{
		owner.Reset();
	}

	public void ExecuteAtPlayer()
	{
		owner.AtPlayer();
	}

	public void ExecutePreview()
	{
		if (owner.IsSiegeScene) owner.FocusMarker(); else owner.PreviewNpc();
	}

	public void ExecuteNewNpc()
	{
		owner.AddNpcMarker();
	}

	public void ExecuteCamera()
	{
		owner.ToggleCamera();
	}

	public void ExecuteCursor()
	{
		owner.ArmCursor();
	}

	public void ExecuteClose()
	{
		owner.ClosePanel();
	}

	public void UpdateAfterApply()
	{
		Sync();
		Refresh();
	}
}
