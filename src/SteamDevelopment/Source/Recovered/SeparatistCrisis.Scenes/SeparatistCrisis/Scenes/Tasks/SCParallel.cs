using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaleWorlds.Library;

namespace SeparatistCrisis.Scenes.Tasks;

public static class SCParallel
{
	private static SCParallelDriver _driver;

	public static void InitializeAndSetImplementation()
	{
		_driver = new SCParallelDriver();
	}

	public static ParallelLoopResult ForEach<TSource>(IEnumerable<TSource> source, Action<TSource> body)
	{
		return TWParallel.ForEach(source, body);
	}

	public static void For(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
	{
		TWParallel.For(fromInclusive, toExclusive, body, grainSize);
	}

	public static void ForWithoutRenderThread(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
	{
		TWParallel.ForWithoutRenderThread(fromInclusive, toExclusive, body, grainSize);
	}

	public static void For(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize = 16)
	{
		TWParallel.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
	}

	public static async Task ForWhenAll(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
	{
		await _driver.ForWhenAll(fromInclusive, toExclusive, body, grainSize);
	}
}
