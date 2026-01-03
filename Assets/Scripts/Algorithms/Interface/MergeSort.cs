using System.Collections;
using UnityEngine;

public class MergeSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        yield return MergeSortHelper(bars, 0, n - 1, delay);

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }

    private IEnumerator MergeSortHelper(Bar[] bars, int start, int end, float delay)
    {
        if (start < end)
        {
            int middle = start + (end - start) / 2;
            
            yield return MergeSortHelper(bars, start, middle, delay);
            yield return MergeSortHelper(bars, middle + 1, end, delay);
            
            yield return Merge(bars, start, middle, end, delay);
        }
    }

    private IEnumerator Merge(Bar[] bars, int start, int middle, int end, float delay)
    {
        int n1 = middle - start + 1;
        int n2 = end - middle;

        float[] leftValues = new float[n1];
        float[] rightValues = new float[n2];

        int i, j;
        
        //copy
        for (i = 0; i < n1; i++)
        {
            leftValues[i] = bars[start + i].GetValue();
        }
        
        for (j = 0; j < n2; j++)
        {
            rightValues[j] = bars[middle + 1 + j].GetValue();
        }

        i = 0;
        j = 0;
        int k = start;

        while (i < n1 && j < n2)
        {
            bars[k].SetImageMarkedColor();
            bars[start].SetImageHighlightedColor(false);
            bars[end].SetImageHighlightedColor(false);
            yield return new WaitForSeconds(delay);
            if (leftValues[i] <= rightValues[j])
            {
                bars[k].SetInitialValue(leftValues[i]);
                i++;
            }
            else
            {
                bars[k].SetInitialValue(rightValues[j]);
                j++;
            }
            BarsHandler.Instance.ResetBarColors(bars);
            k++;
        }

        while (i < n1)
        {
            bars[k].SetImageMarkedColor();
            yield return new WaitForSeconds(delay);
            bars[k].SetInitialValue(leftValues[i]);
            BarsHandler.Instance.ResetBarColors(bars);
            i++;
            k++;
            
        }
        
        while (j < n2)
        {
            bars[k].SetImageMarkedColor();
            yield return new WaitForSeconds(delay);
            bars[k].SetInitialValue(rightValues[j]);
            BarsHandler.Instance.ResetBarColors(bars);
            j++;
            k++;
        }
        
    }
}