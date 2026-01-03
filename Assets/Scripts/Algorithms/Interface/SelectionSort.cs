using System.Collections;
using UnityEngine;

public class SelectionSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        for (int i = 0; i < n - 1; i++)
        {
            // assume the current position holds the minimum value element
            int minimumElement = i;
            
            if(i > 0) bars[i - 1].SetImageHighlightedColor(false);
            bars[minimumElement].SetImageMarkedColor();
            
            // look through the unsorted portion to find the actual minimum value
            for (int j = i + 1; j < n; j++)
            {
                yield return new WaitForSeconds(delay);
                bars[j].SetImageMarkedColor();
                if (bars[j].GetValue() < bars[minimumElement].GetValue())
                {
                    bars[minimumElement].SetImageMarkedColor();
                    minimumElement = j;
                    bars[minimumElement].SetImageHighlightedColor(false);
                }
            }
            
            // Move minimum element to its correct position
            BarsHandler.Instance.SwapBars(bars,i, minimumElement);
            BarsHandler.Instance.ResetBarColors(bars);
        }

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }
}
