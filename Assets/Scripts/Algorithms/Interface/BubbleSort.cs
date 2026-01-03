using System.Collections;
using UnityEngine;

public class BubbleSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        yield return BubbleSortHelper(bars, n, delay);

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }

    private IEnumerator BubbleSortHelper(Bar[] bars, int size, float delay)
    {
        bool swapped;

        for (int i = 0; i < size - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < size - i - 1; j++)
            {
                bars[j].SetImageMarkedColor();
                yield return new WaitForSeconds(delay);
                if (bars[j].GetValue() > bars[j + 1].GetValue())
                {
                    BarsHandler.Instance.SwapBars(bars, j, j+1);
                    swapped = true;
                }
            }

            if (!swapped) break;
            BarsHandler.Instance.ResetBarColors(bars);
        }
    }
}