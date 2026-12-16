using System;
using System.Collections.Generic;

public static class FisherYates
 {
    public static void Shuffle<T>(List<T> items)
    {
        if (items == null)
        throw new ArgumentNullException(nameof(items));
        for (int index = items.Count - 1; index > 0; index--)
        {
            int randomIndex = UnityEngine.Random.Range(0, index + 1);
            T item = items[index];
            items[index] = items[randomIndex];
            items[randomIndex] = item;
        }
    }
}