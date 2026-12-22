using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MinigameCongkelGembok : MonoBehaviour
{
    [Header("Referensi UI")]
    public GameObject panelMinigame;
    public Slider sliderProgress;
    public RectTransform ikonGembok;
    public Image gambarGembok;
    public Sprite spriteGembokTerkunci;
    public Sprite spriteGembokTerbuka;
    public TMP_Text teksInstruksi;

    [Header("Pengaturan Tap")]
    [Range(0.02f, 0.3f)] public float tambahPerTap = 0.09f;
    [Range(0f, 0.5f)] public float turunPerDetik = 0.14f;
    public float kekuatanGetar = 12f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sfxTapBesi;
    public AudioClip sfxGembokTerbuka;

    private float progress = 0f;
    private bool sudahTerbuka = false;
    private bool sedangAktif = false;
    private Vector2 posisiAwalGembok;

    void Awake()
    {
        if (ikonGembok != null)
            posisiAwalGembok = ikonGembok.anchoredPosition;
    }

    void Update()
    {
        if (!sedangAktif || sudahTerbuka) return;

        if (progress > 0f)
        {
            progress = Mathf.Max(0f, progress - turunPerDetik * Time.deltaTime);
            if (sliderProgress != null) sliderProgress.value = progress;
        }
    }

    public void MulaiMinigame()
    {
        sedangAktif = true;
        sudahTerbuka = false;
        progress = 0f;

        if (sliderProgress != null) sliderProgress.value = 0f;
        if (gambarGembok != null && spriteGembokTerkunci != null)
            gambarGembok.sprite = spriteGembokTerkunci;
        if (teksInstruksi != null)
            teksInstruksi.text = "TAP CEPAT UNTUK MENCONGKEL GEMBOK!";
        if (ikonGembok != null)
            ikonGembok.anchoredPosition = posisiAwalGembok;
        if (panelMinigame != null)
            panelMinigame.SetActive(true);

        if (audioSource != null && audioSource.clip != null && !audioSource.isPlaying)
            audioSource.Play();
    }

    public void TutupMinigame()
    {
        sedangAktif = false;
        if (panelMinigame != null)
            panelMinigame.SetActive(false);

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void TekanTap()
    {
        if (!sedangAktif || sudahTerbuka) return;

        progress = Mathf.Clamp01(progress + tambahPerTap);
        if (sliderProgress != null) sliderProgress.value = progress;

        if (audioSource != null && sfxTapBesi != null)
            audioSource.PlayOneShot(sfxTapBesi);

        if (ikonGembok != null)
        {
            StopCoroutine(nameof(GetarGembok));
            StartCoroutine(nameof(GetarGembok));
        }

        if (progress >= 1f)
        {
            StartCoroutine(ProsesGembokTerbuka());
        }
    }

    private IEnumerator GetarGembok()
    {
        float durasi = 0.08f;
        float waktu = 0f;
        while (waktu < durasi)
        {
            waktu += Time.deltaTime;
            Vector2 acak = Random.insideUnitCircle * kekuatanGetar;
            ikonGembok.anchoredPosition = posisiAwalGembok + acak;
            yield return null;
        }
        ikonGembok.anchoredPosition = posisiAwalGembok;
    }

    private IEnumerator ProsesGembokTerbuka()
    {
        sudahTerbuka = true;

        if (audioSource != null && sfxGembokTerbuka != null)
            audioSource.PlayOneShot(sfxGembokTerbuka);

        if (gambarGembok != null && spriteGembokTerbuka != null)
            gambarGembok.sprite = spriteGembokTerbuka;

        if (teksInstruksi != null)
            teksInstruksi.text = "GEMBOK TERBUKA!";

        yield return new WaitForSeconds(1.5f);

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        if (panelMinigame != null)
            panelMinigame.SetActive(false);
    }
}