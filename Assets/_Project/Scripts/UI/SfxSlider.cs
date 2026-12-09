using UnityEngine;
using UnityEngine.UI;

public class SfxSlider : MonoBehaviour
{
    public delegate void SfxVolumeChanged(float value);
    public static event SfxVolumeChanged OnSfxVolumeChanged;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(SetVolume);
    }

    private void SetVolume(float value)
    {
        OnSfxVolumeChanged?.Invoke(value);
    }
}
