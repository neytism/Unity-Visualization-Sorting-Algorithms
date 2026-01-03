using System.Collections;
using UnityEngine;

public class HeapSort : IAlgorithm
{
    public IEnumerator SortBars(Bar[] bars, float delay)
    {
        
        yield return HeapSortHelper(bars, delay);

        foreach (var bar in bars)
        {
            bar.SetImageHighlightedColor();
            yield return new WaitForSeconds(delay);
        }
        
        yield return new WaitForSeconds(1f);
        BarsHandler.Instance.ResetBarColorsDefault(bars);
    }
    
    private IEnumerator HeapSortHelper(Bar[] bars, float delay)
    {
        int n = bars.Length;
        
        // build max heap
        // starting from last non-leaf node at index (n / 2 - 1)
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            // [Build Heap] Heapifying subtree rooted at index i
            yield return Heapify(bars, n, i, delay);
        }
        
        // repeatedly moving max element to end and reducing heap size
        for (int i = n - 1; i > 0; i--)
        {
            // [Extract Max] Step (n - i) / (n - 1):
            // swap index 0 (largest) with last element (index i)
            BarsHandler.Instance.SwapBars(bars, 0, i);
            
            // heap size reduced to i. re-heapifying from root...
            
            yield return Heapify(bars, i, 0, delay);
        }
    }
    
    private IEnumerator Heapify(Bar[] bars, int n, int i, float delay)
    {
        // get level for coloring bar
        int level = (int)Mathf.Floor(Mathf.Log(i + 1, 2));
    
        // color the current node based on its level
        bars[i].SetColor(BarsHandler.Instance.GetColorForLevel(level));

        int largest = i;
        int leftChild = 2 * i + 1;
        int rightChild = 2 * i + 2;
        
        if (leftChild < n) bars[leftChild].SetColor(BarsHandler.Instance.GetColorForLevel(level + 1));
        if (rightChild < n) bars[rightChild].SetColor(BarsHandler.Instance.GetColorForLevel(level + 1));

        // checking node at index i
        
        // check if left child exists and is greater than root
        if (leftChild < n && bars[leftChild].GetValue() > bars[largest].GetValue())
        {
            // left child at index 'left' is LARGER than current largest
            bars[leftChild].SetImageMarkedColor();
            largest = leftChild;
        }
        // else: Left child is not larger OR doesn't exist (left >= n)

        // check if right child exists and is greater than largest so far
        if (rightChild < n && bars[rightChild].GetValue() > bars[largest].GetValue())
        {
            // right child at index 'right' is LARGER than current largest
            bars[rightChild].SetImageMarkedColor();
            largest = rightChild;
        }
        // else: right child is not larger OR doesn't exist (right >= n)

        bars[largest].SetImageMarkedColor();
        
        if (largest != i)
        {
            // swap needed: swap child and parent
            yield return new WaitForSeconds(delay);
            BarsHandler.Instance.ResetBarColors(bars);
            
            BarsHandler.Instance.SwapBars(bars, i, largest);
            // recursively heapify affected subtree at index 'largest'
            
            yield return Heapify(bars, n, largest, delay);
        }
        else
        {
            yield return new WaitForSeconds(delay);
            BarsHandler.Instance.ResetBarColors(bars);
        }
    }
}