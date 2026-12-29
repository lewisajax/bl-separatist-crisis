using System;
using System.Collections.Generic;
using System.Linq;

namespace SeparatistCrisis.Extensions;

public static class IEnumerableExtensions
{
	public static void RemoveIfExists<T>(this IEnumerable<T> collection, T item) where T : class
	{
		collection = collection.Where((T x) => x != item);
	}

	public static void RemoveAllOfType<T>(this IEnumerable<T> collection, Type type) where T : class
	{
		collection = collection.Where((T x) => x.GetType() != type);
	}
}
