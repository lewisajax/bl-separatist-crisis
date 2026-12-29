using System;
using TaleWorlds.Library;

namespace SCScenePlacer;

public sealed class RowVM : ViewModel
{
	private readonly Action<Target> choose;

	private readonly Target target;

	[DataSourceProperty]
	public string Label => target.Display;

	public RowVM(Target t, Action<Target> c)
	{
		target = t;
		choose = c;
	}

	public void ExecuteChoose()
	{
		choose(target);
	}
}
