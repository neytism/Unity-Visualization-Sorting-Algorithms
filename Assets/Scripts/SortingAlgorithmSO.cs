using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "SortingAlgorithmSO", menuName = "Scriptable Objects/SortingAlgorithmSO")]
public class SortingAlgorithmSO : ScriptableObject
{
    public string ID;
    private IAlgorithm _sortingAlgorithm;
    public IAlgorithm SortingAlgorithm => _sortingAlgorithm;
    
    public void AssignAlgorithm(IAlgorithm algorithm)
    {
        _sortingAlgorithm = algorithm;
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (ID != name)
        {
            ID = name;
            EditorUtility.SetDirty(this);
        }
#endif
    }
}
