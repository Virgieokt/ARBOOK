using System.Collections;
using UnityEngine;
using TMPro;

public class TeksKetikAR : MonoBehaviour
{
    [Header("Referensi UI")]
    public GameObject panelTeks;
    public TMP_Text teksPenjelasan;

    [Header("Isi & Kecepatan Ketik")]
    [TextArea(3, 6)]
    public string isiPenjelasan = "Irfan sudah mengetahui rahasia di balik ruang CCTV... dan itu jadi awal petaka.";
    [Range(0.01f, 0.2f)]
    public float jedaPerHuruf = 0.04f;

    [Header("SFX Ketik (Opsional)")]
    public AudioSource audioSource;
    public AudioClip sfxKetik;

    private Coroutine prosesKetik;

    public void MulaiKetik()
    {
        HentikanKetik();

        if (panelTeks != null)
            panelTeks.SetActive(true);

        if (teksPenjelasan != null)
            teksPenjelasan.text = "";

        prosesKetik = StartCoroutine(KetikHurufDemiHuruf());
    }

    public void HentikanKetik()
    {
        if (prosesKetik != null)
        {
            StopCoroutine(prosesKetik);
            prosesKetik = null;
        }

        if (audioSource != null)
            audioSource.Stop();

        if (panelTeks != null)
            panelTeks.SetActive(false);

        if (teksPenjelasan != null)
            teksPenjelasan.text = "";
    }

    private IEnumerator KetikHurufDemiHuruf()
    {
        if (teksPenjelasan == null) yield break;

        for (int i = 0; i < isiPenjelasan.Length; i++)
        {
            teksPenjelasan.text += isiPenjelasan[i];

            if (audioSource != null && sfxKetik != null && i % 3 == 0 && !char.IsWhiteSpace(isiPenjelasan[i]))
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.clip = sfxKetik;
                    audioSource.Play();
                }
            }

            yield return new WaitForSeconds(jedaPerHuruf);
        }

        if (audioSource != null)
            audioSource.Stop();

        prosesKetik = null;
    }
}