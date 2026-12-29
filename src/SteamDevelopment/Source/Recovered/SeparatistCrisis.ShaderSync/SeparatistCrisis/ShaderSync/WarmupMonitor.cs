using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ShaderSync;

internal sealed class WarmupMonitor : MissionLogic
{
	private float elapsed;

	private float interval;

	private bool seen;

	private bool notified;

	private int quiet;

	public override void OnMissionTick(float dt)
	{
		elapsed += dt;
		interval += dt;
		if (interval < 5f)
		{
			return;
		}
		interval = 0f;
		try
		{
			int numberOfShaderCompilationsInProgress = Utilities.GetNumberOfShaderCompilationsInProgress();
			Debug.Print("[SC Warmup] Seconds=" + (int)elapsed + " pending=" + numberOfShaderCompilationsInProgress);
			if (numberOfShaderCompilationsInProgress > 0)
			{
				seen = true;
				quiet = 0;
			}
			else
			{
				quiet++;
			}
			if (!notified && elapsed >= 30f && quiet >= 3)
			{
				notified = true;
				InformationManager.DisplayMessage(new InformationMessage(seen ? "Shader warmup queue is empty. You may leave this battle." : "No pending shader jobs reported. Move and fire to warm more variants, then leave when ready."));
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Warmup] Queue query: " + ex.Message);
		}
	}

	protected override void OnEndMission()
	{
		CrisisWarmupManager.Active = false;
		base.OnEndMission();
	}
}
