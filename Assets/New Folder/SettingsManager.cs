using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("UI Sliders")]
    public Slider sliderBGM;
    public Slider sliderSFX;

    void Start()
    {
        // Otomatis cari BGM_Player jika slot bgmSource belum terisi atau ter-reset saat pindah scene
        if (bgmSource == null)
        {
            GameObject bgmObj = GameObject.Find("BGM_Player");
            if (bgmObj != null)
            {
                bgmSource = bgmObj.GetComponent<AudioSource>();
            }
        }

        // Ambil nilai volume tersimpan (default 1f = penuh)
        float savedBGM = PlayerPrefs.GetFloat("VolumeBGM", 1f);
        float savedSFX = PlayerPrefs.GetFloat("VolumeSFX", 1f);

        // Terapkan ke AudioSource & posisi Slider
        if (bgmSource != null) bgmSource.volume = savedBGM;
        if (sfxSource != null) sfxSource.volume = savedSFX;

        if (sliderBGM != null) sliderBGM.value = savedBGM;
        if (sliderSFX != null) sliderSFX.value = savedSFX;
    }

    // Hubungkan ke On Value Changed (Dynamic float) pada Slider_BGM
    public void UbahVolumeBGM(float nilaiVolume)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = nilaiVolume;
        }
        PlayerPrefs.SetFloat("VolumeBGM", nilaiVolume);
        PlayerPrefs.Save();
    }

    // Hubungkan ke On Value Changed (Dynamic float) pada Slider_SFX
    public void UbahVolumeSFX(float nilaiVolume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = nilaiVolume;
        }
        PlayerPrefs.SetFloat("VolumeSFX", nilaiVolume);
        PlayerPrefs.Save();
    }
}