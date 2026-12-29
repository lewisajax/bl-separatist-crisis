using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using TaleWorlds.Library;

namespace SeparatistCrisis.Scenes.Tasks;

public sealed class SCParallelDriver : IParallelDriver
{
	private DefaultParallelDriver _driver = new DefaultParallelDriver();

	public void For(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
	{
		_driver.For(fromInclusive, toExclusive, body, grainSize);
	}

	public void ForWithoutRenderThread(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
	{
		_driver.For(fromInclusive, toExclusive, body, grainSize);
	}

	public void ForWithoutRenderThreadDt(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize)
	{
		_driver.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
	}

	public void For(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize)
	{
		_driver.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
	}

	public async Task ForRes(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
	{
		Parallel.ForEach(Partitioner.Create(fromInclusive, toExclusive, grainSize), Common.ParallelOptions, (Tuple<int, int> range, ParallelLoopState loopState) =>
		{
			body(range.Item1, range.Item2);
		});
	}

	public async Task ForWhenAll(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize)
	{
		await Task.WhenAll(Task.Run(() => ForRes(fromInclusive, toExclusive, body, grainSize)));
	}

	public ulong GetMainThreadId()
	{
		return _driver.GetMainThreadId();
	}

	public ulong GetCurrentThreadId()
	{
		return _driver.GetCurrentThreadId();
	}
}
