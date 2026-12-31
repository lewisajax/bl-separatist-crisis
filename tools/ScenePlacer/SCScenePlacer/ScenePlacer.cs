using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ObjectSystem;
using TaleWorlds.ScreenSystem;

namespace SCScenePlacer;

public sealed partial class ScenePlacer : MissionView
{
	private static readonly CultureInfo CI = CultureInfo.InvariantCulture;

	private readonly List<Target> targets = new List<Target>();

	

	private Camera freeCamera;

	private Camera previousCamera;

	private bool previousInput;

	private bool cursorArmed;

	private XmlDocument doc;

	private string path;

	private string hash;

	private string sceneName;

	private Target selected;

	private PanelVM panel;

	private GauntletLayer layer;

	private MissionScreen layerScreen;
    private bool autoOpened; private float autoDelay;

	public IEnumerable<Target> Targets => targets;

	public Target Selected => selected;

	public string SceneLabel => sceneName ?? "";

	private static string Root => System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(SubModule).Assembly.Location), "..", "..", ".."));

	private static string ToolRoot => System.IO.Path.Combine(Root, "SCScenePlacer");

	private static bool Chord
	{
		get
		{
			if (Held(InputKey.LeftControl) || Held(InputKey.RightControl))
			{
				if (!Held(InputKey.LeftShift))
				{
					return Held(InputKey.RightShift);
				}
				return true;
			}
			return false;
		}
	}

	private MissionScreen Screen => MissionScreen ?? (ScreenManager.TopScreen as MissionScreen);

	private static bool Held(InputKey k)
	{
		return TaleWorlds.InputSystem.Input.IsKeyDown(k);
	}

	private void Say(string s)
	{
		if (panel != null)
		{
			panel.Info = s;
		}
		InformationManager.DisplayMessage(new InformationMessage("[Scene Placer] " + s));
	}

	private void Guard(Action a)
	{
		try
		{
			a();
		}
		catch (Exception ex)
		{
			Say(ex.Message);
		}
	}

	private static string Hash(string f)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(f);
		return Convert.ToBase64String(sHA.ComputeHash(inputStream));
	}

	private static Vec3 Parse(string s)
	{
		string[] array = s.Split(new char[1] { ',' });
		if (array.Length != 3)
		{
			throw new FormatException("Invalid transform");
		}
		return new Vec3(float.Parse(array[0], CI), float.Parse(array[1], CI), float.Parse(array[2], CI));
	}

	private static string Format(Vec3 p)
	{
		return string.Format(CI, "{0:F3}, {1:F3}, {2:F3}", p.x, p.y, p.z);
	}

	private static bool Near(Vec3 a, Vec3 b, float m)
	{
		return (a - b).LengthSquared < m * m;
	}

	private static bool IsSpawn(string s)
	{
		if (!s.StartsWith("sp_", StringComparison.OrdinalIgnoreCase))
		{
			return s.StartsWith("spawnpoint_", StringComparison.OrdinalIgnoreCase) || s.EndsWith("_attacker_origin", StringComparison.OrdinalIgnoreCase) || s.EndsWith("_defender_origin", StringComparison.OrdinalIgnoreCase) || s == "attacker_archer_position" || s == "defender_archer_position" || s == "archer_position" || s == "archer_position_attacker";
		}
		return true;
	}

	private static bool Valid(float f)
	{
		if (!float.IsNaN(f) && !float.IsInfinity(f))
		{
			return Math.Abs(f) < 10000f;
		}
		return false;
	}

	private static float Number(string s)
	{
		if (!float.TryParse(s.Replace(',', '.'), NumberStyles.Float, CI, out var result) || !Valid(result))
		{
			throw new FormatException("Enter finite numeric coordinates.");
		}
		return result;
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt); if(IsTownEditor) Guard(()=>TickTown(dt));
        if (!autoOpened && Mission.GetMissionBehavior<SiegeEditorSandbox>() != null && Mission.MainAgent != null && Mission.MainAgent.IsActive() && Screen != null && ScreenManager.TopScreen == Screen && Screen.CombatCamera != null)
        {
            autoDelay += dt;
            if (autoDelay >= .35f)
            {
                autoOpened=true;
                Guard(() => { OpenPanel(); if (layer != null) FocusMarker(); });
                return;
            }
        }
		if (layer != null && (ScreenManager.TopScreen != layerScreen || Mission.MissionEnded))
		{
			ClosePanel();
			return;
		}
		if (layer != null && TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.Escape))
		{
            if(cursorArmed){CancelPlacement();return;}
			ClosePanel();
			return;
		}
		if (layer != null)
		{
			Guard(() =>
			{
				TickEditor(dt); DrawSpawnRings();
			});
		}
		if (Chord && TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.F8))
		{
			if (layer != null)
			{
				ClosePanel();
			}
			else
			{
				Guard(OpenPanel);
			}
		}
	}

	public override void OnMissionScreenFinalize()
	{
		ClosePanel();
		base.OnMissionScreenFinalize();
	}

	private void OpenPanel()
	{
		if ((Mission.MainAgent == null || !Mission.MainAgent.IsActive()) && Mission.Mode != MissionMode.Deployment)
		{
			throw new InvalidOperationException("Enter a scene on foot first.");
		}
		if(IsTownEditor && !TownNpcRuntime.Ready(Mission)){Say("NPC placement is available during normal settlement visits only. Exit sneak or combat mode first.");return;} MissionScreen screen = Screen;
		if (screen == null)
		{
			return;
		}
		if (doc == null)
		{
			LoadScene();
		}
		RefreshNpcs();
		panel = new PanelVM(this);
		layer = new GauntletLayer("SCScenePlacer", 510);
		try
		{
			layer.LoadMovie("SCScenePlacerPanel", panel);
			layer.InputRestrictions.SetInputRestrictions(isMouseVisible: true, InputUsageMask.All);
			layer.IsFocusLayer = true;
			screen.AddLayer(layer);
			layerScreen = screen;
			ScreenManager.TrySetFocus(layer);
            if(freeCamera == null) ToggleCamera();
		}
		catch
		{
			ClosePanel();
			throw;
		}
	}

	    public void ReturnToMap()
    {
        if (Mission.GetMissionBehavior<SiegeEditorSandbox>() == null) { Say("Return to map is only available in the standalone siege editor."); return; }
        if (targets.Any(t=>t.Dirty && t.Persistent)) { Say("Unsaved changes. Save Scene or reset edits before returning."); return; }
        ClosePanel();
        Mission.EndMission();
    }

    public void ClosePanel()
	{
        CancelPlacement();
        RemoveRings();
		StopCamera();
		if (layer != null)
		{
			layer.InputRestrictions.ResetInputRestrictions();
			layer.IsFocusLayer = false;
			ScreenManager.TryLoseFocus(layer);
			if (layerScreen != null)
			{
				layerScreen.RemoveLayer(layer);
			}
			layer = null;
			layerScreen = null;
		}
		StopCamera();
		cursorArmed = false;
        mouseLookCaptured=false;
		pendingTownPreviews.Clear();
panel = null;
	}

	private void LoadScene()
	{
		targets.Clear();
		selected = null;
		sceneName = Mission.Scene.GetName();
		if (string.IsNullOrWhiteSpace(sceneName) || sceneName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0 || sceneName.Contains("..") || sceneName.Contains("/") || sceneName.Contains("\\"))
		{
			throw new InvalidOperationException("Unknown scene.");
		}
		path = System.IO.Path.Combine(Root, "SeparatistCrisis.Core", "SceneObj", sceneName, "scene.xscene");
		if (IsTownEditor && !File.Exists(path))
        {
            overlayOnly=true; path=TownNpcRuntime.OverlayPath(sceneName);
            if (!File.Exists(path))
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                XmlDocument empty=new XmlDocument(); var r=empty.CreateElement("scene");r.SetAttribute("name",sceneName);empty.AppendChild(r);r.AppendChild(empty.CreateElement("entities"));empty.Save(path);
            }
        }
        if (!File.Exists(path))
		{
			throw new InvalidOperationException("Scene is not in SeparatistCrisis.Core: " + sceneName);
		}
		hash = Hash(path);
		doc = new XmlDocument
		{
			PreserveWhitespace = true,
			XmlResolver = null
		};
		doc.Load(path);
		if (doc.DocumentElement.GetAttribute("name") != sceneName)
		{
			throw new InvalidOperationException("Scene identity mismatch.");
		}
		if (IsTownEditor) { LoadTownTargets(); return; } List<GameEntity> entities = new List<GameEntity>();
		Mission.Scene.GetEntities(ref entities);
		foreach (XmlElement item in doc.SelectNodes("/scene/entities//game_entity"))
		{
			if (!(item.SelectSingleNode("transform") is XmlElement xmlElement2) || !xmlElement2.HasAttribute("position"))
			{
				continue;
			}
			Vec3 pos = Parse(xmlElement2.GetAttribute("position"));
			string name = item.GetAttribute("name");
			string prefab = item.GetAttribute("prefab");
			string[] tags = (from XmlElement t in item.SelectNodes("tags/tag")
				select t.GetAttribute("name") into t
				where !string.IsNullOrEmpty(t)
				select t).ToArray();
			bool flag = tags.Any(IsSpawn) || IsSpawn(prefab) || IsSpawn(name);
			bool nested = item.ParentNode.Name == "children";
            if (prefab == "sp_battle_set" || (nested && (item.ParentNode.ParentNode as XmlElement)?.GetAttribute("prefab") == "sp_battle_set")) continue;
			if (nested && !flag)
			{
				continue;
			}
			GameEntity[] matches = entities.Where((GameEntity e) =>
			{
				bool num;
				if (e != null)
				{
					if (!nested)
					{
						if (e.Parent == null)
						{
							num = Near(e.GlobalPosition, pos, 0.3f);
							goto IL_008f;
						}
					}
					else if (e.Parent != null)
					{
						num = Near(e.GetFrame().origin, pos, 0.3f);
						goto IL_008f;
					}
				}
				goto IL_010d;
				IL_010d:
				return false;
				IL_008f:
				if (num)
				{
					if ((string.IsNullOrEmpty(name) || !(e.Name == name)) && (string.IsNullOrEmpty(prefab) || (!(e.Name == prefab) && !(e.GetPrefabName() == prefab))))
					{
						return tags.Any((string t) => IsSpawn(t) && Enumerable.Contains(e.Tags, t));
					}
					return true;
				}
				goto IL_010d;
			}).Take(2).ToArray();
			if (matches.Length != 1 || targets.Any((Target t) => t.Entity == matches[0]))
			{
				if (flag && !nested)
				{
					Vec3 originalEuler = (xmlElement2.HasAttribute("rotation_euler") ? Parse(xmlElement2.GetAttribute("rotation_euler")) : Vec3.Zero);
					MatrixFrame identity = MatrixFrame.Identity;
					identity.origin = pos;
					identity.rotation.RotateAboutUp(originalEuler.z);
					targets.Add(new Target
					{
						Node = item,
						Transform = xmlElement2,
						Original = identity,
						Current = identity,
						OriginalEuler = originalEuler,
						Label = tags.FirstOrDefault(t => t.EndsWith("_origin")) ?? (string.IsNullOrEmpty(name) ? prefab : name),
						Tags = string.Join(" ", tags) + " " + prefab,
						Spawn = true
					});
				}
				continue;
			}
			GameEntity gameEntity = matches[0];
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			Vec3 originalEuler2 = (xmlElement2.HasAttribute("rotation_euler") ? Parse(xmlElement2.GetAttribute("rotation_euler")) : Vec3.Zero);
			string label;
			if (Enumerable.Contains(tags, "spawnpoint_tournamentmaster"))
			{
				label = "Training Coordinator";
			}
			else if (string.IsNullOrEmpty(name))
			{
				label = ((!string.IsNullOrEmpty(prefab)) ? prefab : string.Join(", ", tags));
			}
			else
			{
				label = name;
			}
			targets.Add(new Target
			{
				Node = item,
				Transform = xmlElement2,
				Entity = gameEntity,
				Original = globalFrame,
				Current = globalFrame,
				OriginalEuler = originalEuler2,
				Label = tags.FirstOrDefault(t => t.EndsWith("_origin")) ?? label,
				Tags = string.Join(" ", tags) + " " + prefab,
				Spawn = flag,
				Nested = nested
			});
		}
		LoadBattleSlots();
        if (targets.Count == 0)
		{
			selected = null;
			return;
		}
		selected = (IsSiegeScene ? targets.FirstOrDefault(t => t.SiegeMarker) : targets.FirstOrDefault((Target t) => t.Tags.Contains("spawnpoint_tournamentmaster"))) ?? targets.FirstOrDefault((Target t) => t.Spawn) ?? targets[0];
	}

	    public bool IsSiegeScene => !IsTownEditor && doc != null && doc.SelectSingleNode("//game_entity[tags/tag[@name='middle_attacker_origin'] or tags/tag[@name='middle_defender_origin'] or @prefab='siege_deployment_placeholder_part_a']") != null;

    private static readonly string[] BattleSlotNames = {
        "attacker_archer_reinforcement", "attacker_cavalry_reinforcement", "attacker_horsearcher_reinforcement", "attacker_infantry_reinforcement",
        "defender_archer_reinforcement", "defender_cavalry_reinforcement", "defender_horsearcher_reinforcement", "defender_infantry_reinforcement",
        "attacker_archer", "attacker_cavalry", "attacker_horsearcher", "attacker_infantry",
        "defender_infantry", "defender_horsearcher", "defender_cavalry", "defender_archer"
    };

    private void LoadBattleSlots()
    {
        foreach (XmlElement group in doc.SelectNodes("/scene/entities/game_entity[@prefab='sp_battle_set']"))
        {
            XmlElement tr = group.SelectSingleNode("transform") as XmlElement;
            if (tr == null) continue;
            MatrixFrame parent = MatrixFrame.Identity;
            parent.origin = Parse(tr.GetAttribute("position"));
            Vec3 groupEuler = tr.HasAttribute("rotation_euler") ? Parse(tr.GetAttribute("rotation_euler")) : Vec3.Zero;
            if (Math.Abs(groupEuler.x) > .01f || Math.Abs(groupEuler.y) > .01f || tr.HasAttribute("scale")) continue;
            parent.rotation.RotateAboutUp(groupEuler.z);
            foreach (XmlElement slot in group.SelectNodes("children/game_entity[@_index_]"))
            {
                if (!int.TryParse(slot.GetAttribute("_index_"), out int index) || index < 0 || index >= BattleSlotNames.Length) continue;
                XmlElement st = slot.SelectSingleNode("transform") as XmlElement;
                if (st == null || !st.HasAttribute("position")) continue;
                string tag = BattleSlotNames[index];
                Vec3 euler = st.HasAttribute("rotation_euler") ? Parse(st.GetAttribute("rotation_euler")) : Vec3.Zero;
                MatrixFrame local = MatrixFrame.Identity;
                local.origin = Parse(st.GetAttribute("position"));
                local.rotation.RotateAboutUp(euler.z);
                MatrixFrame world = parent.TransformToParent(local);
                targets.Add(new Target { Node=slot, Transform=st, Original=world, Current=world,
                    OriginalEuler=euler, Label=tag.Replace('_',' '), Tags=tag + " troop siege", Spawn=true,
                    Nested=true, BattleSlot=true, ParentFrame=parent, ParentYaw=groupEuler.z });
            }
        }
    }

    public void AddSiegeOrigin(string role)
    {
        Guard(() => {
            if (doc == null || !IsSiegeScene) { Say("Open a siege scene first."); return; }
            string[] roles = { "left_attacker_origin", "middle_attacker_origin", "right_attacker_origin",
                "left_defender_origin", "middle_defender_origin", "right_defender_origin" };
            role = (role ?? "").Trim().ToLowerInvariant().Replace(' ', '_');
            if (!roles.Contains(role)) { Say("Enter a role in Search, e.g. left_attacker_origin, then Add spawn. Existing roles can be repositioned."); return; }
            Target existing = targets.FirstOrDefault(t => t.Tags.Split(' ').Contains(role));
            if (existing != null) { selected=existing; panel?.UpdateAfterApply(); ArmCursor(); return; }
            MatrixFrame f = MatrixFrame.Identity;
            if (Mission.MainAgent != null) f.origin=Mission.MainAgent.Position;
            else if (selected != null && !selected.CatalogEntry) f.origin=selected.Current.origin;
            else throw new InvalidOperationException("Select an existing marker first.");
            XmlElement node=doc.CreateElement("game_entity");
            node.SetAttribute("prefab","empty_entity");
            XmlElement tags=doc.CreateElement("tags"), tag=doc.CreateElement("tag"); tag.SetAttribute("name",role); tags.AppendChild(tag); node.AppendChild(tags);
            XmlElement tr=doc.CreateElement("transform"); tr.SetAttribute("position",Format(f.origin)); tr.SetAttribute("rotation_euler","0.000, 0.000, 0.000"); node.AppendChild(tr);
            doc.SelectSingleNode("/scene/entities").AppendChild(node);
            selected=new Target { Node=node, Transform=tr, Original=f, Current=f, OriginalEuler=Vec3.Zero, Label=role, Tags=role, Spawn=true, Dirty=true, NewMarker=true };
            targets.Add(selected); panel?.ExecuteSpawns(); panel?.UpdateAfterApply(); ArmCursor();
        });
    }
public void RefreshNpcs()
	{
        if (IsTownEditor) { RefreshTownNpcs(); return; } if (IsSiegeScene || Mission.Mode == MissionMode.Deployment) return;
		targets.RemoveAll((Target t) => !t.Persistent && (t.Npc == null || !t.Npc.IsActive()));
		if (selected != null && !targets.Contains(selected))
		{
			selected = targets.FirstOrDefault((Target t) => t.Spawn) ?? targets.FirstOrDefault();
		}
		foreach (Target item in targets.Where((Target t) => t.Persistent && t.Npc != null && !t.Npc.IsActive()))
		{
			item.Npc = null;
		}
		List<Agent> list = Mission.Agents.Where((Agent agent) => agent != null && agent.IsActive() && !agent.IsMainAgent && agent.IsHuman && agent.MountAgent == null && agent.RiderAgent == null).ToList();
		foreach (Agent a in list)
		{
			if (!targets.Any((Target t) => t.Npc == a))
			{
				string text = a.Character?.StringId ?? "";
				string text2 = a.Character?.Name?.ToString() ?? text;
				string role = Role(text);
				Target[] array = (string.IsNullOrEmpty(role) ? new Target[0] : targets.Where((Target t) => t.Persistent && t.Spawn && Enumerable.Contains(t.Tags.Split(new char[1] { ' ' }), role)).ToArray());
				if (array.Length == 1 && array[0].Npc == null && Enumerable.Count(list, (Agent n) => Role(n.Character?.StringId ?? "") == role) == 1)
				{
					array[0].Npc = a;
					array[0].Label = text2;
					continue;
				}
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = a.Position;
				Vec2 vec = a.LookDirection.AsVec2.Normalized();
				float num = (float)Math.Atan2(0f - vec.x, vec.y);
				identity.rotation.RotateAboutUp(num);
				targets.Add(new Target
				{
					Npc = a,
					Original = identity,
					Current = identity,
					OriginalEuler = new Vec3(0f, 0f, num),
					Label = text2 + " #" + a.Index,
					Tags = text
				});
			}
		}
	}

	public void AddNpcMarker()
    {
        if(selected?.CatalogEntry==true){ArmCursor();return;}
        if(IsTownEditor) { if(selected?.TownMarker==true){ArmCursor();return;} panel?.ExecuteAll(); return; }
        if(IsSiegeScene || Mission.Mode==MissionMode.Deployment) { AddSiegeOrigin(panel?.Search); return; }
        Say("NPC placement is supported only in normal settlement missions.");
    }

    public void PreviewNpc()
    {
        if(IsTownEditor) { Guard(QueueTownPreview); return; }
        if(IsSiegeScene) { FocusMarker(); return; }
        Say("Open a settlement to place NPCs.");
    }

    private readonly Dictionary<Target, Ring> rings = new Dictionary<Target, Ring>();
    private bool decalFailed;
    private sealed class Ring { public GameEntity Entity; public Decal Decal; public Vec3 Position; public uint Color; public bool Initialized; }

    private static uint RingColor(Target t)
    {
        if (t.Tags.Contains("reinforcement")) return t.Tags.Contains("defender") ? 0xFFB46CFFu : 0xFFFFB020u;
        if (t.Tags.Contains("attacker")) return 0xFFFF4848u;
        if (t.Tags.Contains("defender")) return 0xFF38B9FFu;
        return 0xFF64E6A0u;
    }

    private Ring CreateRing()
    {
        Material material=Material.GetFromResource("decal_city_circle_a");
        if (material==null) { decalFailed=true; return null; }
        GameEntity entity=GameEntity.CreateEmpty(Mission.Scene,false,false,false);
        try
        {
            Decal decal=Decal.CreateDecal();
            if (decal==null || !decal.IsValid) throw new InvalidOperationException("No native decal");
            decal.SetMaterial(material);
            decal.SetVectorArgument(1,1,0,0);
            decal.SetAlpha(1f);
            entity.AddComponent(decal); decal.SetIsVisible(true);
            return new Ring { Entity=entity, Decal=decal };
        }
        catch { entity.Remove(103); throw; }
    }

    private void DrawSpawnRings()
    {
        // No baked scene edits: all markers are editor-only and removed on close.
        foreach (Target t in targets.Where(t => t.Spawn && (IsTownEditor ? t==selected : (IsSiegeScene ? t.SiegeMarker : true))))
        {
            if (!t.Persistent) continue;
            Vec3 p=t.Current.origin;
            uint color=selected==t ? 0xFFFFFFFFu : RingColor(t);
            float radius=t.Tags.Contains("_origin") ? 2.0f : 1.2f;
            if (!decalFailed && !IsTownEditor)
            {
                try
                {
                    if (!rings.TryGetValue(t,out var ring))
                    {
                        ring=CreateRing();
                        if(ring!=null) rings.Add(t,ring);
                    }
                    if (ring!=null && (!ring.Initialized || !Near(ring.Position,p,.001f) || ring.Color!=color))
                    {
                        MatrixFrame frame=MatrixFrame.Identity;
                        frame.origin=p+new Vec3(0,0,.2f);
                        float size=radius*2f;
                        frame.rotation.s*=size;
                        frame.rotation.f*=size;
                        frame.rotation.u*=1.6f;
                        ring.Entity.SetGlobalFrame(in frame);
                        ring.Decal.SetFactor1(color); if (!ring.Initialized) ring.Decal.CheckAndRegisterToDecalSet(); ring.Initialized=true; ring.Position=p; ring.Color=color;
                    }
                }
                catch { decalFailed=true; RemoveRings(); }
            }
            // Thin outline and orientation cue are drawn at exact authored elevation.
            Vec3 center=p+new Vec3(0,0,.18f);
            uint lineColor=selected==t ? 0xFFFFFFFFu : color;
            const int count=16;
            for (int i=0;i<count;i++)
            {
                double a=i*2*Math.PI/count, b=(i+1)*2*Math.PI/count;
                Vec3 from=center+new Vec3((float)Math.Cos(a)*radius,(float)Math.Sin(a)*radius,0);
                Vec3 to=center+new Vec3((float)Math.Cos(b)*radius,(float)Math.Sin(b)*radius,0);
                MBDebug.RenderDebugLine(from,to-from,lineColor,true,0f);
            }
            if(selected==t)
            {
                Vec3 forward=t.Current.rotation.f; forward.z=0; forward.Normalize();
                MBDebug.RenderDebugDirectionArrow(center,forward*radius*1.5f,lineColor,true);
                MBDebug.RenderDebugText3D(center+new Vec3(0,0,.7f),t.Label,lineColor);
            }
        }
    }

    private void RemoveRings()
    {
        foreach (var ring in rings.Values)
            try { if(ring.Entity!=null) ring.Entity.Remove(103); } catch {}
        rings.Clear();
    }

    public void FocusMarker()
    {
        Guard(() => {
            if (selected == null || selected.CatalogEntry) { Say("Select a spawn point first."); return; }
            if (freeCamera == null) ToggleCamera();
            if (freeCamera == null) return;
            Vec3 p = selected.Current.origin;
            freeCamera.LookAt(p + new Vec3(0,-12,9), p, new Vec3(0,0,1));
            Screen.UpdateFreeCamera(freeCamera.Frame);
            Say("Focused on " + selected.Label + ". Use Place at cursor or XYZ, then Save Scene.");
        });
    }

    public void ToggleCamera()
	{
		Guard(() =>
		{
			if (freeCamera != null)
			{
				StopCamera();
				Say("Free camera off.");
			}
			else
			{
				MissionScreen screen = Screen;
				if (screen != null && !(screen.CombatCamera == null))
				{
					previousCamera = screen.CustomCamera;
                    originalCombatFrame=screen.CombatCamera.Frame;
					previousInput = screen.AllowInputWithCustomCamera;
					freeCamera = Camera.CreateCamera();
					freeCamera.FillParametersFrom(screen.CombatCamera);
					freeCamera.Frame = screen.CombatCamera.Frame;
					screen.CustomCamera = freeCamera;
					screen.AllowInputWithCustomCamera = false;
					Say("Free camera active. RMB + mouse to look; WASD to fly, Q/E height, Shift fast. Player input blocked.");
				}
			}
		});
	}

	private void StopCamera()
	{
		if (!(freeCamera == null))
		{
			MissionScreen missionScreen = layerScreen ?? Screen;
			if (missionScreen != null && missionScreen.CustomCamera == freeCamera)
			{
				missionScreen.UpdateFreeCamera(originalCombatFrame);
                missionScreen.CustomCamera = previousCamera;
				missionScreen.AllowInputWithCustomCamera = previousInput;
			}
			freeCamera.ReleaseCamera();
			freeCamera = null;
			previousCamera = null;
		}
	}

    public void ArmCursor()
    {
        if(selected==null){Say("Select an entity or NPC first.");return;}
        if(selected.TownMarker&&!selected.Persistent&&!selected.CatalogEntry&&string.IsNullOrEmpty(selected.CharacterId)){Say("This NPC has no valid identity.");return;}
        CancelPlacement();
        cursorArmed=true;
        placementWaitRelease=true;
        panel?.PlacementChanged();
        cursorYaw=selected.CatalogEntry?0f:selected.OriginalEuler.z+selected.Yaw+selected.ParentYaw;
        cursorHeight=0f;
        Say("Move cursor into scene. Z + mouse: rotate; T + mouse: height; left click to place; Esc cancels.");
    }

    private void TickEditor(float dt)
    {
        if(Chord && TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.F7)) ToggleCamera();
        if(Chord && TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.F6)) PreviewNpc();
        if(Chord && TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.F5)) AddNpcMarker();
        bool outside=cursorArmed||TaleWorlds.InputSystem.Input.MousePositionRanged.x>.50f;
        bool looking=Held(InputKey.RightMouseButton);
        if(looking!=mouseLookCaptured){mouseLookCaptured=looking;layer.InputRestrictions.SetInputRestrictions(!looking,InputUsageMask.All);}
        if(freeCamera!=null && looking)
        {
            MatrixFrame frame=freeCamera.Frame;
            float speed=(Held(InputKey.LeftShift)||Held(InputKey.RightShift)?18f:5f)*Math.Min(dt,.1f);
            frame.rotation.RotateAboutUp(-TaleWorlds.InputSystem.Input.GetMouseMoveX()*.003f);
            frame.rotation.RotateAboutSide(-TaleWorlds.InputSystem.Input.GetMouseMoveY()*.003f);
            if(Held(InputKey.W))frame.origin-=frame.rotation.u*speed;
            if(Held(InputKey.S))frame.origin+=frame.rotation.u*speed;
            if(Held(InputKey.A))frame.origin-=frame.rotation.s*speed;
            if(Held(InputKey.D))frame.origin+=frame.rotation.s*speed;
            if(Held(InputKey.Q))frame.origin.z-=speed;
            if(Held(InputKey.E))frame.origin.z+=speed;
            freeCamera.Frame=frame;
            Screen.UpdateFreeCamera(frame);
            HidePlacementGhost();
            return;
        }
        if(!outside){HidePlacementGhost();return;}
        bool rotate=Held(InputKey.Z),raise=Held(InputKey.T);
        float dyaw=rotate ? TaleWorlds.InputSystem.Input.GetMouseMoveX()*.008f:0f;
        float dz=raise ? -TaleWorlds.InputSystem.Input.GetMouseMoveY()*.015f:0f;
        if(cursorArmed && selected!=null)
        {
            if(placementWaitRelease && !Held(InputKey.LeftMouseButton))placementWaitRelease=false;
            if(!selected.CatalogEntry&&(Math.Abs(selected.OriginalEuler.x)>.01f||Math.Abs(selected.OriginalEuler.y)>.01f))dyaw=0f;
            cursorYaw+=dyaw;
            cursorHeight=Math.Max(-10f,Math.Min(10f,cursorHeight+dz));
            if(Screen.GetProjectedMousePositionOnGround(out Vec3 hit,out Vec3 normal,BodyFlags.None,true))
            {
                MatrixFrame f=selected.CatalogEntry?MatrixFrame.Identity:selected.Current;
                f.origin=hit+new Vec3(0,0,cursorHeight);
                float original=selected.CatalogEntry?0f:selected.OriginalEuler.z+selected.Yaw+selected.ParentYaw;
                f.rotation.RotateAboutUp(cursorYaw-original);
                bool valid=selected.AssetEntry || (!(selected.Spawn||selected.IsNpc||selected.CatalogEntry)||OnNavMesh(f.origin));
                DrawPlacementGhost(f,valid);
                if(!placementWaitRelease&&!rotate&&!raise&&TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.LeftMouseButton))
                {
                    if(!valid){Say("That location has no enabled navmesh.");return;}
                    Target t=selected;
                    CancelPlacement();
                    if(t.AssetEntry) PlaceAsset(t,f,cursorYaw);
                    else if(t.CatalogEntry||(t.TownMarker&&!t.Persistent)) AddTownNpc(f,cursorYaw);
                    else Apply(f,cursorYaw-original);
                }
            }
            else HidePlacementGhost();
            return;
        }
        if((rotate||raise)&&selected!=null&&!selected.CatalogEntry&&selected.Persistent)
        {
            if(rotate && (Math.Abs(selected.OriginalEuler.x)>.01f||Math.Abs(selected.OriginalEuler.y)>.01f))return;
            if(Math.Abs(dyaw)+Math.Abs(dz)>.00001f)
            {
                MatrixFrame f=selected.Current;
                f.rotation.RotateAboutUp(dyaw);
                f.origin.z+=dz;
                if(!(selected.Spawn||selected.IsNpc)||OnNavMesh(f.origin))Apply(f,dyaw,true);
                panel?.Sync();
            }
            return;
        }
        if(TaleWorlds.InputSystem.Input.IsKeyPressed(InputKey.LeftMouseButton) &&
           Screen.GetProjectedMousePositionOnGround(out Vec3 point,out Vec3 n,BodyFlags.None,true))
        {
            if((Held(InputKey.LeftControl)||Held(InputKey.RightControl))&&selected!=null&&!selected.CatalogEntry)
            {
                MatrixFrame f=selected.Current;f.origin=point;Apply(f,0f);return;
            }
            var nearest=targets.Where(t=>t.Persistent&&t.Spawn&&Near(t.Current.origin,point,2.3f))
                .OrderBy(t=>(t.Current.origin-point).LengthSquared).FirstOrDefault();
            if(nearest==null)nearest=targets.Where(t=>t.Persistent&&!t.Spawn&&t.Entity!=null&&t.Entity.CheckPointWithOrientedBoundingBox(point))
                .OrderBy(t=>t.Entity.GetBoundingBoxRadius()).FirstOrDefault();
            if(nearest==null)nearest=targets.Where(t=>t.Persistent&&Near(t.Current.origin,point,2.3f))
                .OrderBy(t=>(t.Current.origin-point).LengthSquared).FirstOrDefault();
            if(nearest!=null){Choose(nearest);panel?.UpdateAfterApply();}
        }
    }

	private static string Role(string id)
	{
		if (id.IndexOf("tournament_master", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "spawnpoint_tournamentmaster";
		}
		if (id.IndexOf("tavernkeeper", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "sp_tavernkeeper";
		}
		if (id.IndexOf("prison_guard", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "sp_prison_guard";
		}
		return null;
	}

	public void Choose(Target t)
	{
		CancelPlacement();
        selected=t;
        if(t?.CatalogEntry==true)ArmCursor();
	}

	private bool OnNavMesh(Vec3 p)
	{
		PathFaceRecord record = PathFaceRecord.NullFaceRecord;
		Mission.Scene.GetNavMeshFaceIndex(ref record, p, checkIfDisabled: true);
		return record.IsValid();
	}

	public bool ApplyFields(string x, string y, string z, string yaw)
	{
		try
		{
			if (selected == null || selected.CatalogEntry)
			{
				throw new InvalidOperationException("Select a target first.");
			}
			MatrixFrame current = selected.Current;
			current.origin = new Vec3(Number(x), Number(y), Number(z));
			float num = Number(yaw) * ((float)Math.PI) / 180f - (selected.OriginalEuler.z + selected.Yaw + selected.ParentYaw);
			if (Math.Abs(num) > 0.0001f)
			{
				if (Math.Abs(selected.OriginalEuler.x) > 0.01f || Math.Abs(selected.OriginalEuler.y) > 0.01f)
				{
					throw new InvalidOperationException("Tilted object: position only.");
				}
				current.rotation.RotateAboutUp(num);
			}
			if (Near(current.origin, selected.Current.origin, 0.0001f) && Math.Abs(num) < 0.0001f)
			{
				return true;
			}
			Apply(current, num);
			return true;
		}
		catch (Exception ex)
		{
			Say(ex.Message);
			return false;
		}
	}

	private void Apply(MatrixFrame f, float delta, bool quiet=false)
	{
		Target target = selected; if(target!=null && target.TownMarker && !target.Persistent){Say("Select Add spawn to create a persistent placement for this live NPC.");return;}
		if (target != null && !target.CatalogEntry)
		{
			if ((target.Spawn || target.IsNpc) && !OnNavMesh(f.origin))
			{
				throw new InvalidOperationException("No enabled navmesh at this position.");
			}
			if (!target.TownMarker && target.Persistent && target.Entity != null && !target.BattleSlot)
			{
				target.Entity.SetGlobalFrame(in f);
			}
			if (!target.TownMarker && target.Npc != null && target.Npc.IsActive())
			{
				target.Npc.TeleportToPosition(f.origin);
				Vec2 direction = f.rotation.f.AsVec2.Normalized();
				target.Npc.SetMovementDirection(in direction);
				target.Npc.LookDirection = new Vec3(direction.x, direction.y);
			}
			target.Current = f;
			target.Yaw += delta;
			target.Dirty = true;
			if(quiet)return;
            panel?.UpdateAfterApply();
			Say(target.TownMarker ? "NPC marker staged. Save Scene and re-enter to apply native placement." : (target.BattleSlot ? "Spawn position staged. Save, then reload the siege." : (target.Persistent ? "Preview applied. Save to persist." : "NPC moved for this visit only.")));
		}
	}

	public void AtPlayer()
	{
		Guard(() =>
		{
			if (selected != null && !selected.CatalogEntry)
			{
				MatrixFrame current = selected.Current;
				if (Mission.MainAgent == null) throw new InvalidOperationException("No player agent; use Place at cursor.");
                current.origin = Mission.MainAgent.Position;
				Apply(current, 0f);
			}
		});
	}

	public void Reset()
	{
		Guard(() =>
		{
			if (selected != null && !selected.CatalogEntry)
			{
				Target target = selected; if(target!=null && target.TownMarker && !target.Persistent){Say("Select Add spawn to create a persistent placement for this live NPC.");return;}
				if (!target.TownMarker && target.Persistent && target.Entity != null && !target.BattleSlot)
				{
					target.Entity.SetGlobalFrame(in target.Original);
				}
				if (!target.TownMarker && target.Npc != null && target.Npc.IsActive())
				{
					target.Npc.TeleportToPosition(target.Original.origin);
					Vec2 direction = target.Original.rotation.f.AsVec2.Normalized();
					target.Npc.SetMovementDirection(in direction);
					target.Npc.LookDirection = new Vec3(direction.x, direction.y);
				}
				target.Current = target.Original;
				target.Yaw = 0f;
				target.Dirty = target.NewMarker;
                target.IdleAction=target.OriginalIdleAction;
				panel?.UpdateAfterApply();
				Say("Restored last saved position.");
			}
		});
	}

	public void Save()
	{
		Guard(() =>
		{
			Target[] array = targets.Where((Target t) => t.Dirty && t.Persistent).ToArray();
			if (array.Length == 0)
			{
				Say("No persistent edits to save. NPCs without a unique spawn marker are preview-only.");
				return;
			}
			if (Hash(this.path) != hash)
			{
				throw new IOException("Scene file changed separately. Reload before saving.");
			}
			Target[] array2 = array;
			foreach (Target target in array2)
			{
				if (target.Spawn && !OnNavMesh(target.Current.origin))
				{
					throw new InvalidOperationException("Invalid spawn: " + target.Label);
				}
			}
			XmlDocument xmlDocument = (XmlDocument)doc.CloneNode(deep: true);
			List<XmlElement> list = doc.SelectNodes("/scene/entities//game_entity").Cast<XmlElement>().ToList();
			List<XmlElement> list2 = xmlDocument.SelectNodes("/scene/entities//game_entity").Cast<XmlElement>().ToList();
			array2 = array;
			foreach (Target target2 in array2)
			{
				XmlElement node=list2[list.IndexOf(target2.Node)];
                XmlElement xmlElement=(XmlElement)node.SelectSingleNode("transform");
                if(target2.TownMarker&&target2.ExtraNpc) WriteIdleTag(node,target2.IdleAction);
				xmlElement.SetAttribute("position", Format(target2.BattleSlot ? target2.ParentFrame.TransformToLocal(target2.Current.origin) : (target2.Nested ? target2.Entity.GetFrame().origin : target2.Current.origin)));
				if (Math.Abs(target2.Yaw) > 1E-05f)
				{
					Vec3 originalEuler = target2.OriginalEuler;
					originalEuler.z += target2.Yaw;
					xmlElement.SetAttribute("rotation_euler", Format(originalEuler));
				}
			}
			string path = System.IO.Path.Combine(ToolRoot, "Backups", sceneName);
			Directory.CreateDirectory(path);
			string text = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff", CI) + "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			string destinationBackupFileName = System.IO.Path.Combine(path, "scene_" + text + ".xscene");
			string text2 = this.path + "." + text + ".tmp";
			try
			{
				xmlDocument.Save(text2);
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.XmlResolver = null;
				xmlDocument2.Load(text2);
				if (xmlDocument2.DocumentElement.GetAttribute("name") != sceneName || Hash(this.path) != hash)
				{
					throw new IOException("Scene changed during save.");
				}
				File.Replace(text2, this.path, destinationBackupFileName);
				hash = Hash(this.path);
				foreach (Target item in targets.Where((Target t) => t.Persistent))
				{
					item.Node = list2[list.IndexOf(item.Node)];
					item.Transform = (XmlElement)item.Node.SelectSingleNode("transform");
				}
				doc = xmlDocument;
				array2 = array;
				foreach (Target target3 in array2)
				{
					target3.Original = target3.Current;
					target3.OriginalEuler.z += target3.Yaw;
					target3.Yaw = 0f;
					target3.Dirty = false; target3.NewMarker = false; target3.OriginalIdleAction=target3.IdleAction;
				}
				panel?.UpdateAfterApply();
				Say("Saved " + array.Length + " scene transforms. Backup created. Reload to verify.");
			}
			finally
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
			}
		});
	}
}
