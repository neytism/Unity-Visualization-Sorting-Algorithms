using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform), typeof(Image))]
public class Bar : MonoBehaviour
{
    private Color _defaultColor = Color.lightGray;
    [SerializeField] private Color _markedColor = Color.red;
    [SerializeField] private Color _highLightedColor = Color.green;
    
    private RectTransform _rectTransform;
    
    private Image _image;
    
    private float _value;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _image = GetComponent<Image>();
    }

    public void SetInitialValue(float value)
    {
        SetValue(value);
        SetBarHeight(value);
    }

    private void SetValue(float value)
    {
        _value = value;
    }

    private void SetBarHeight(float value)
    {
        _rectTransform.sizeDelta = new Vector2(_rectTransform.rect.width, Mathf.Lerp(BarsHandler.Instance.MinHeight, BarsHandler.Instance.MaxHeight,value));
    }

    public float GetValue()
    {
        return _value;
    }

    public void SetImageDefaultColor()
    {
        _image.color = _defaultColor;
    }
    
    public void SetImageMarkedColor()
    {
        _image.color = _markedColor;
        SoundManager.Instance.PlayOneShotPitch(SoundManager.Sounds.UIClick, _value);
    }

    public void SetImageHighlightedColor(bool hasSound = true)
    {
        _image.color = _highLightedColor;
        if(hasSound) SoundManager.Instance.PlayOneShotPitch(SoundManager.Sounds.UIClick, _value);
    }

    public void SetColor(Color color)
    {
        _defaultColor = color;
        _image.color = _defaultColor;
    }
    

}
