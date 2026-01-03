using UnityEngine;

public class AlgorithmManager : MonoBehaviour
{
    #region Instance

    private static AlgorithmManager _instance;

    public static AlgorithmManager Instance
    {
        get { return _instance; }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            CreateAlgorithmArray();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(this);
        }
    }

    #endregion

    private SortingAlgorithmSO[] _sortingAlgorithmSos;
    public SortingAlgorithmSO[] SortingAlgorithmSOs => _sortingAlgorithmSos;

    private void CreateAlgorithmArray()
    {
        _sortingAlgorithmSos = Resources.LoadAll<SortingAlgorithmSO>("");

        foreach (var s in _sortingAlgorithmSos)
        {
            if (AssignIAlgorithm(s.ID, out IAlgorithm algorithm))
            {
                s.AssignAlgorithm(algorithm);
            }
            else
            {
                Debug.LogWarning($"{s.ID} doesnt have an assigned IAlgorithm");
            }
        }
    }
    
    //AlgorithmFactory
    private bool AssignIAlgorithm(string ID, out IAlgorithm IA)
    {
        IA = null;
        
        switch (ID)
        {
            case "SelectionSort":
                IA = new SelectionSort();
                return true;
            case "InsertionSort":
                IA = new InsertionSort();
                return true;
            case "QuickSort":
                IA = new QuickSort();
                return true;
            case "MergeSort":
                IA = new MergeSort();
                return true;
            case "HeapSort":
                IA = new HeapSort();
                return true;
            case "BubbleSort":
                IA = new BubbleSort();
                return true;
            case "RadixSort":
                IA = new RadixSort();
                return true;
            default:
                return false;
        }
    }
    
    
}
