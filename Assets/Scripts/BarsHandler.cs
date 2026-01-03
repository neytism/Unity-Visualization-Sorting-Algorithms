
using System.Collections;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class BarsHandler : MonoBehaviour
{
    #region Instance

    private static BarsHandler _instance;

    public static BarsHandler Instance
    {
        get { return _instance; }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    #endregion
    
    [SerializeField] private Bar _barPrefab;
    [SerializeField] private int _barCount = 100;
    [SerializeField] private RectTransform _barHolder;

    [SerializeField] private float delay = 0.005f;
    
    [SerializeField] private int _sortingAlgorithmIndex = 0;
    [SerializeField] private TextMeshProUGUI _sortingAlgorithmTitle;

    [SerializeField] private Color[] _levelColors;

    private Bar[] _bars;

    private Coroutine _sortRoutine;

    private float _maxHeight;
    public float MaxHeight => _maxHeight;

    private float _minHeight = 5f;
    public float MinHeight => _minHeight;
    
    private IEnumerator Start()
    {
        GenerateBars(_barCount);
        yield return new WaitForEndOfFrame();
        
        _maxHeight = _barHolder.rect.height;
        _minHeight = 5f;

        RandomizeBarsHeight();
        _sortingAlgorithmTitle.text = AlgorithmManager.Instance.SortingAlgorithmSOs[_sortingAlgorithmIndex].ID;
    }

    private void GenerateBars(int count)
    {
        _bars = new Bar[count];
        
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(_barPrefab.gameObject, _barHolder);
            Bar bar = obj.GetComponent<Bar>();

            _bars[i] = bar;
        }
    }

    private void RandomizeBarsHeight()
    {
        for (int i = 0; i < _bars.Length; i++)
        {
            float value = (float)(i + 1) / _bars.Length;
            _bars[i].SetInitialValue(value);
            _bars[i].SetImageDefaultColor();
        }
        
        //fisher-yates algo
        for (int i = _bars.Length - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            // RectTransform temp = bars[i];
            // bars[i] = bars[rand];
            // bars[rand] = temp;
            SwapBars(_bars, i, rand);
        }
    }

    public void Sort()
    {
        if (_sortRoutine != null)
        {
            StopCoroutine(_sortRoutine);
            _sortRoutine = null;
        }
        
        _sortRoutine = StartCoroutine(AlgorithmManager.Instance.SortingAlgorithmSOs[_sortingAlgorithmIndex].SortingAlgorithm.SortBars(_bars, delay));
    }
    
    public void Shuffle()
    {
        ResetBarColorsDefault(_bars);
        RandomizeBarsHeight();
        
        if (_sortRoutine != null)
        {
            StopCoroutine(_sortRoutine);
            _sortRoutine = null;
        }
    }

    public void ResetBarColors(Bar[] bars)
    {
        foreach (var bar in bars)
        {
            bar.SetImageDefaultColor();
        }
    }
    
    public void ResetBarColorsDefault(Bar[] bars)
    {
        foreach (var bar in bars)
        {
            bar.SetColor(Color.lightGray);
        }
    }

    // public static void SwapBars(Bar[] bars, int indexA, int indexB)
    // {
    //     if (indexA == indexB) return;
    //
    //     Bar a = bars[indexA];
    //     Bar b = bars[indexB];
    //
    //     (bars[indexA], bars[indexB]) = (b, a);
    //
    //     int aIndex = a.transform.GetSiblingIndex();
    //     int bIndex = b.transform.GetSiblingIndex();
    //
    //     a.transform.SetSiblingIndex(bIndex);
    //     b.transform.SetSiblingIndex(aIndex);
    // }
    
    public void SwapBars(Bar[] bars, int indexA, int indexB)
    {
        if (indexA == indexB) return;

        float a = bars[indexA].GetValue();
        float b = bars[indexB].GetValue();

        bars[indexA].SetInitialValue(b);
        bars[indexB].SetInitialValue(a);
    }
    
    public void CycleButton(bool isIncrease)
    {
        int length = AlgorithmManager.Instance.SortingAlgorithmSOs.Length;

        if (isIncrease)
        {
            _sortingAlgorithmIndex = (_sortingAlgorithmIndex + 1) % length;
        }
        else
        {
            _sortingAlgorithmIndex = (_sortingAlgorithmIndex - 1 + length) % length;
        }
        
        _sortingAlgorithmTitle.text = AlgorithmManager.Instance.SortingAlgorithmSOs[_sortingAlgorithmIndex].ID;
    }

    public Color GetColorForLevel(int index)
    {
        return index < _levelColors.Length ? _levelColors[index] : _levelColors[_levelColors.Length - 1];
    }
}
