using UnityEngine;
using Vuforia;

public class KontrolDenahAR : MonoBehaviour
{
    [Header("Referensi Vuforia")]
    public ObserverBehaviour imageTarget;

    [Header("Animasi Muncul Otomatis")]
    public float kecepatanMuncul = 5.0f;
    private bool targetTerdeteksi = false;
    private Vector3 skalaAwal;
    private float pengaliZoom = 1.0f;

    [Header("Kontrol Putar 1 Jari")]
    public float kecepatanPutarJari = 0.4f;
    public float kecepatanPutarMouse = 5.0f;
    public float kehalusan = 12f;

    [Header("Kontrol Zoom 2 Jari (Pinch)")]
    public float kecepatanZoomJari = 0.005f;
    public float kecepatanZoomScroll = 0.5f;
    public float zoomMinimal = 0.6f; // Batas terkecil (0.6x)
    public float zoomMaksimal = 3.0f; // Batas terbesar (3x lipat)

    private Quaternion targetRotasi;
    private Transform kameraUtama;

    void Start()
    {
        skalaAwal = transform.localScale;
        targetRotasi = transform.rotation;

        if (Camera.main != null)
            kameraUtama = Camera.main.transform;

        if (imageTarget != null)
            imageTarget.OnTargetStatusChanged += SaatStatusTargetBerubah;
    }

    void SaatStatusTargetBerubah(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            targetTerdeteksi = true;
            pengaliZoom = 1.0f; // Reset ukuran zoom tiap kali halaman baru dipindai
            transform.localScale = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            targetRotasi = transform.rotation;
        }
        else
        {
            targetTerdeteksi = false;
        }
    }

    void Update()
    {
        if (!targetTerdeteksi) return;

        // 1. KONTROL ZOOM (Cubit 2 jari di HP atau Scroll Mouse di PC)
        if (Input.touchCount == 2)
        {
            Touch jari1 = Input.GetTouch(0);
            Touch jari2 = Input.GetTouch(1);

            Vector2 posisiSebelumnya1 = jari1.position - jari1.deltaPosition;
            Vector2 posisiSebelumnya2 = jari2.position - jari2.deltaPosition;

            float jarakSebelumnya = (posisiSebelumnya1 - posisiSebelumnya2).magnitude;
            float jarakSekarang = (jari1.position - jari2.position).magnitude;
            float selisihJarak = jarakSekarang - jarakSebelumnya;

            pengaliZoom += selisihJarak * kecepatanZoomJari;
            pengaliZoom = Mathf.Clamp(pengaliZoom, zoomMinimal, zoomMaksimal);
        }
        else if (Input.mouseScrollDelta.y != 0f)
        {
            pengaliZoom += Input.mouseScrollDelta.y * kecepatanZoomScroll;
            pengaliZoom = Mathf.Clamp(pengaliZoom, zoomMinimal, zoomMaksimal);
        }

        // Terapkan animasi muncul + ukuran zoom dengan halus
        Vector3 targetSkala = skalaAwal * pengaliZoom;
        transform.localScale = Vector3.Lerp(transform.localScale, targetSkala, Time.deltaTime * kecepatanMuncul);

        // 2. KONTROL PUTAR (Hanya aktif saat memakai 1 jari agar tidak bentrok dengan zoom)
        float geserX = 0f;
        float geserY = 0f;

        if (Input.touchCount == 1)
        {
            Touch sentuhan = Input.GetTouch(0);
            if (sentuhan.phase == TouchPhase.Moved)
            {
                geserX = sentuhan.deltaPosition.x * kecepatanPutarJari;
                geserY = sentuhan.deltaPosition.y * kecepatanPutarJari;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            geserX = Input.GetAxis("Mouse X") * kecepatanPutarMouse;
            geserY = Input.GetAxis("Mouse Y") * kecepatanPutarMouse;
        }

        if ((geserX != 0f || geserY != 0f) && kameraUtama != null)
        {
            Quaternion putarHorizontal = Quaternion.AngleAxis(-geserX, kameraUtama.up);
            Quaternion putarVertikal = Quaternion.AngleAxis(geserY, kameraUtama.right);
            targetRotasi = putarHorizontal * putarVertikal * targetRotasi;
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotasi, Time.deltaTime * kehalusan);
    }

    void OnDestroy()
    {
        if (imageTarget != null)
            imageTarget.OnTargetStatusChanged -= SaatStatusTargetBerubah;
    }
}