using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Patches;

internal static class SCBarcPreview
{
	private const string Root = "republic_mount_barc_speeder_";

	private const string Id = "swsc_barc_speeder_mount";

	private static bool installed;

	internal static void Install()
	{
		if (!installed)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(MountVisualCreator), "AddMountMesh");
			if (!(methodInfo == null) && !(methodInfo.ReturnType != typeof(MountVisualCreationOutput)))
			{
				new Harmony("separatistcrisis.barc.preview").Patch(methodInfo, null, new HarmonyMethod(typeof(SCBarcPreview), "BindPreview"));
				installed = true;
			}
		}
	}

	private static void BindPreview(ItemObject __1, Agent __4, MountVisualCreationOutput __result)
	{
		if (__1?.StringId != "swsc_barc_speeder_mount" || __4 != null || !(GameStateManager.Current?.ActiveState is CharacterCreationState))
		{
			return;
		}
		MetaMesh mountMesh = __result.MountMesh;
		if (mountMesh == null)
		{
			return;
		}
		try
		{
			Dictionary<string, Material> dictionary = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
			int num = 0;
			for (int i = 0; i < mountMesh.MeshCount; i++)
			{
				Mesh meshAtIndex = mountMesh.GetMeshAtIndex(i);
				Material material = meshAtIndex?.GetMaterial();
				string text = material?.Name ?? "";
				if (meshAtIndex == null || material == null || !text.StartsWith("republic_mount_barc_speeder_", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string text2 = text.Substring("republic_mount_barc_speeder_".Length).ToLowerInvariant();
				if (text2 != "base" && text2 != "metals" && text2 != "seat")
				{
					continue;
				}
				if (!dictionary.TryGetValue(text2, out var value))
				{
					string text3 = "republic_mount_barc_speeder_" + text2;
					Texture texture = Load(text3 + "_d");
					Texture texture2 = Load(text3 + "_n");
					Texture texture3 = Load(text3 + "_s");
					if (texture == null || texture2 == null || texture3 == null)
					{
						continue;
					}
					value = material.CreateCopy();
					if (value == null)
					{
						continue;
					}
					value.SetTextureAtSlot(0, texture);
					value.SetTextureAtSlot(2, texture2);
					value.SetTextureAtSlot(4, texture3);
					dictionary.Add(text2, value);
					Debug.Print("[SC BARC preview] " + text2 + " diffuse=" + value.GetTextureWithSlot(0)?.Name);
				}
				meshAtIndex.SetMaterial(value);
				num++;
			}
			if (num > 0)
			{
				mountMesh.PreloadForRendering();
			}
			Debug.Print("[SC BARC preview] rebound=" + num + "/" + mountMesh.MeshCount);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BARC preview] " + ex);
		}
	}

	private static Texture? Load(string name)
	{
		Texture fromResource = Texture.GetFromResource(name);
		if (fromResource != null)
		{
			fromResource.PreloadTexture(blocking: true);
			if (fromResource.IsLoaded() && string.Equals(fromResource.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return fromResource;
			}
		}
		Debug.Print("[SC BARC preview] unavailable " + name);
		return null;
	}
}
