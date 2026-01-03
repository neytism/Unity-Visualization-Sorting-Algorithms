using System.Collections;
using UnityEngine;

public class QuickSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        yield return QuickSortHelper(bars, 0, n - 1, delay);

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }

    private IEnumerator QuickSortHelper(Bar[] bars, int low, int high, float delay)
    {
        if (low < high)
        {
            PartitionResult partitionResult = new PartitionResult();
            yield return PartitionCoroutine(bars, low, high, delay, partitionResult);
            int pivotIndex = partitionResult.pivotIndex;

            yield return QuickSortHelper(bars, low, pivotIndex - 1, delay);
            yield return QuickSortHelper(bars, pivotIndex + 1, high, delay);
        }
    }

    private IEnumerator PartitionCoroutine(Bar[] bars, int low, int high, float delay, PartitionResult result)
    {
        Bar pivot = bars[high];
        int i = low - 1;
        
        for (int j = low; j <= high - 1; j++)
        {
            yield return new WaitForSeconds(delay);
            bars[j].SetImageMarkedColor();
            
            if (bars[j].GetValue() < pivot.GetValue())
            {
                i++;
                BarsHandler.Instance.SwapBars(bars, i, j);
                BarsHandler.Instance.ResetBarColors(bars);
                bars[i].SetImageMarkedColor();
            }
            
            pivot.SetImageHighlightedColor(false);
            bars[low].SetImageHighlightedColor(false);
        }
        
        BarsHandler.Instance.SwapBars(bars, i + 1, high);
        BarsHandler.Instance.ResetBarColors(bars);
        
        result.pivotIndex = i + 1;
    }

    private class PartitionResult
    {
        public int pivotIndex;
    }
}