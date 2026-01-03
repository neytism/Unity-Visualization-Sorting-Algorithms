using System.Collections;
using UnityEngine;

public class RadixSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        yield return RadixSortHelper(bars, n, delay);

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }

    private IEnumerator RadixSortHelper(Bar[] bars, int size, float delay)
    {
        float max = GetMax(bars, size);
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            yield return CountSort(bars, size, exp, delay);
        }
        
    }
    
    private float GetMax(Bar[] bars, int size)
    {
        float max = bars[0].GetValue();
        for (int i = 1; i < size; i++)
        {
            if (bars[i].GetValue() > max) max = bars[i].GetValue();
        }

        return max;
    }

    private IEnumerator CountSort(Bar[] bars, int size, int exp, float delay)
    {
        yield return null;
    }

}