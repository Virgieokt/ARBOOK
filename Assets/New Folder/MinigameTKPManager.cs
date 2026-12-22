using UnityEngine;
using TMPro;

public class MinigameTKPManager : MonoBehaviour
{
    [Header("Referensi UI")]
    public GameObject bingkaiStatusBukti;      // Masukkan objek Bingkai (Image merah marun)
    public TextMeshProUGUI teksStatusBukti;    // Masukkan Teks_StatusBukti di dalam bingkai
    public GameObject panelFoundIt;            // Masukkan Panel_FoundIt

    [Header("Objek Target & Barang Bukti")]
    public GameObject objekImageTarget;        // Masukkan ImageTarget_1
    public GameObject buktiKorekTengkorak;     // Masukkan Bukti_KorekTengkorak
    public GameObject buktiBercakDarah;        // Masukkan Bukti_BercakDarah

    [Header("Audio Investigasi")]
    public AudioSource audioInvestigasi;       // AudioSource untuk sound menegangkan
    public AudioClip soundMenegangkan;        // File audio menegangkan saat investigasi

    private int jumlahDitemukan = 0;
    private bool korekSudahDitemukan = false;
    private bool darahSudahDitemukan = false;

    void Start()
    {
        if (bingkaiStatusBukti != null)
            bingkaiStatusBukti.SetActive(false);

        if (panelFoundIt != null)
            panelFoundIt.SetActive(false);

        if (audioInvestigasi != null)
        {
            audioInvestigasi.Stop();
            audioInvestigasi.loop = true;
        }

        UpdateTeksStatus();
    }

    // Dipanggil oleh Vuforia On Target Found () saat marker terdeteksi
    public void SaatTargetDitemukan()
    {
        if (jumlahDitemukan < 2)
        {
            if (bingkaiStatusBukti != null)
                bingkaiStatusBukti.SetActive(true);

            PutarSoundMenegangkan();
            UpdateTeksStatus();
        }
    }

    // Dipanggil oleh Vuforia On Target Lost () saat marker hilang dari kamera
    public void SaatTargetHilang()
    {
        if (bingkaiStatusBukti != null)
            bingkaiStatusBukti.SetActive(false);

        HentikanSoundMenegangkan();
    }

    // Dipanggil oleh script KlikBarangBukti saat korek atau darah disentuh
    public void KlaimBarangBukti(string namaBukti)
    {
        if (namaBukti == "Korek" && !korekSudahDitemukan)
        {
            korekSudahDitemukan = true;
            jumlahDitemukan++;
            if (buktiKorekTengkorak != null)
                buktiKorekTengkorak.SetActive(false);
        }
        else if (namaBukti == "Darah" && !darahSudahDitemukan)
        {
            darahSudahDitemukan = true;
            jumlahDitemukan++;
            if (buktiBercakDarah != null)
                buktiBercakDarah.SetActive(false);
        }

        UpdateTeksStatus();

        // Jika kedua bukti sudah ketemu, tutup bingkai status, stop sound menegangkan & munculkan FOUND IT!
        if (jumlahDitemukan >= 2)
        {
            if (bingkaiStatusBukti != null)
                bingkaiStatusBukti.SetActive(false);

            HentikanSoundMenegangkan();

            if (panelFoundIt != null)
                panelFoundIt.SetActive(true);
        }
    }

    void PutarSoundMenegangkan()
    {
        if (audioInvestigasi == null || soundMenegangkan == null) return;

        audioInvestigasi.clip = soundMenegangkan;
        audioInvestigasi.loop = true;

        if (!audioInvestigasi.isPlaying)
            audioInvestigasi.Play();
    }

    void HentikanSoundMenegangkan()
    {
        if (audioInvestigasi != null && audioInvestigasi.isPlaying)
            audioInvestigasi.Stop();
    }

    void UpdateTeksStatus()
    {
        if (teksStatusBukti != null)
        {
            teksStatusBukti.text = $"Cari 2 Barang Bukti:\n({jumlahDitemukan}/2)";
        }
    }

    public void ResetMinigameTKP()
    {
        jumlahDitemukan = 0;
        korekSudahDitemukan = false;
        darahSudahDitemukan = false;

        HentikanSoundMenegangkan();

        if (panelFoundIt != null)
            panelFoundIt.SetActive(false);

        if (bingkaiStatusBukti != null)
            bingkaiStatusBukti.SetActive(false);

        if (buktiKorekTengkorak != null)
            buktiKorekTengkorak.SetActive(true);

        if (buktiBercakDarah != null)
            buktiBercakDarah.SetActive(true);

        UpdateTeksStatus();
    }

    // Dipanggil oleh tombol Btn_KeluarMinigame
    public void KeluarDariMinigame()
    {
        ResetMinigameTKP();

        if (objekImageTarget != null)
            objekImageTarget.SetActive(false);
    }
}