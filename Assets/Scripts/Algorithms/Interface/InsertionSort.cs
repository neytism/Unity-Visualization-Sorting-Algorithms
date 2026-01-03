using System.Collections;
using UnityEngine;

public class InsertionSort : IAlgorithm
{
    
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        int n = bars.Length;

        for (int i = 0; i < n - 1; i++)
        {
            
            for (int j = i + 1; j > 0; j--)
            {
                yield return new WaitForSeconds(delay);
                
                if (bars[j-1].GetValue() > bars[j].GetValue())
                {
                    BarsHandler.Instance.SwapBars(bars,j-1, j);
                    bars[j].SetImageMarkedColor();
                }
                else
                {
                    break;
                }
            }
            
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