using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider volumeSlider;

    private const string MixerParam = "MasterVolume";
    private const float MinDb = -40f;   // ниже Ч почти тишина
    private const float MaxDb = 0f;

    private void Start()
    {
        // √арантируем корректное стартовое состо€ние
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0.0001f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = 1f;

            SetVolume(volumeSlider.value);
        }
    }

    public void SetVolume(float value)
    {
        // √аранти€, что не будет 0
        value = Mathf.Clamp01(value);

        // ћя√ јя крива€ громкости
        float dB = Mathf.Lerp(-40f, 0f, value * value);

        mixer.SetFloat("MasterVolume", dB);
    }

}
