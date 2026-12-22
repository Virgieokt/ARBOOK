using UnityEngine;

public class KontrolPutar360 : MonoBehaviour
{
    [Header("Pengaturan Kenyamanan Putar")]
    public float kecepatanSentuh = 0.08f; // Jauh lebih pelan dan terkontrol di HP
    public float kecepatanMouse = 2.0f;
    public float kehalusanGerak = 10f;    // Efek rem halus (smooth damping)

    private float targetRotasiX = 0f;
    private float targetRotasiY = 0f;
    private float rotasiXSaatIni = 0f;
    private float rotasiYSaatIni = 0f;

    void Start()
    {
        Vector3 rot = transform.localEulerAngles;
        targetRotasiY = rotasiYSaatIni = rot.y;
        targetRotasiX = rotasiXSaatIni = rot.x;
    }

    void Update()
    {
        // Kontrol geser jari di layar HP (arah natural seperti menggeser foto 360)
        if (Input.touchCount == 1)
        {
            Touch sentuhan = Input.GetTouch(0);
            if (sentuhan.phase == TouchPhase.Moved)
            {
                targetRotasiY += sentuhan.deltaPosition.x * kecepatanSentuh;
                targetRotasiX -= sentuhan.deltaPosition.y * kecepatanSentuh;
                targetRotasiX = Mathf.Clamp(targetRotasiX, -35f, 35f); // Batas atas-bawah lebih nyaman
            }
        }
        // Kontrol mouse saat uji coba di Unity Editor
        else if (Input.GetMouseButton(0))
        {
            targetRotasiY += Input.GetAxis("Mouse X") * kecepatanMouse;
            targetRotasiX -= Input.GetAxis("Mouse Y") * kecepatanMouse;
            targetRotasiX = Mathf.Clamp(targetRotasiX, -35f, 35f);
        }

        // Gerakan halus (tidak patah-patah saat jari berhenti/diangkat)
        rotasiYSaatIni = Mathf.Lerp(rotasiYSaatIni, targetRotasiY, Time.deltaTime * kehalusanGerak);
        rotasiXSaatIni = Mathf.Lerp(rotasiXSaatIni, targetRotasiX, Time.deltaTime * kehalusanGerak);

        transform.localEulerAngles = new Vector3(rotasiXSaatIni, rotasiYSaatIni, 0f);
    }
}