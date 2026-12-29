using System;

namespace SeparatistCrisis.BlasterCooldownFx;

internal sealed class ScorchBudget
{
	internal const int WindowLimit = 128;

	internal const float WindowSeconds = 20f;

	internal const float Rate = 6f;

	internal const float Burst = 8f;

	private readonly float[] _times = new float[128];

	private int _head;

	private int _count;

	private float _tokens = 8f;

	private float _last;

	private bool _started;

	internal bool CouldTake(float now)
	{
		if (float.IsNaN(now) || float.IsInfinity(now) || now < 0f)
		{
			return false;
		}
		if (!_started)
		{
			_started = true;
			_last = now;
		}
		if (now < _last)
		{
			return false;
		}
		_tokens = Math.Min(8f, _tokens + (now - _last) * 6f);
		_last = now;
		while (_count > 0 && now - _times[_head] >= 20f)
		{
			_head = (_head + 1) % 128;
			_count--;
		}
		if (_count < 128)
		{
			return _tokens >= 1f;
		}
		return false;
	}

	internal bool TryTake(float now)
	{
		if (!CouldTake(now))
		{
			return false;
		}
		_tokens--;
		_times[(_head + _count) % 128] = now;
		_count++;
		return true;
	}
}
