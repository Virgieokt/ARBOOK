using UnityEngine;
using UnityEngine.EventSystems;

public class Putar3DTouch : MonoBehaviour
{
    [Header("Pengaturan Putaran")]
    public float kecepatanPutar = 0.35f;
    public bool balikArah = false;

    [Header("Pengaturan Zoom (Scale)")]
    public float kecepatanZoomTouch = 0.004f;
    public float kecepatanZoomScroll = 0.15f;
    public float pengaliBatasMin = 0.5f;
    public float pengaliBatasMax = 2.0f;

    private Vector2 posisiSentuhSebelumnya;
    private bool sedangDragSatuJari = false;
    private float jarakCubitSebelumnya = 0f;

    private Quaternion rotasiAwal;
    private Vector3 skalaAwal;
    private float skalaMinimum;
    private float skalaMaksimum;

    void Awake()
    {
        rotasiAwal = transform.localRotation;
        skalaAwal = transform.localScale;
        skalaMinimum = skalaAwal.x * pengaliBatasMin;
        skalaMaksimum = skalaAwal.x * pengaliBatasMax;
    }

    private bool MenyentuhUI()
    {
        if (EventSystem.current == null) return false;
        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return EventSystem.current.IsPointerOverGameObject();
    }

    void Update()
    {
        if (Input.touchCount >= 2)
        {
            sedangDragSatuJari = false;
            Touch jari1 = Input.GetTouch(0);
            Touch jari2 = Input.GetTouch(1);
            float jarakSekarang = Vector2.Distance(jari1.position, jari2.position);

            if (jari1.phase == TouchPhase.Began || jari2.phase == TouchPhase.Began)
            {
                jarakCubitSebelumnya = jarakSekarang;
            }
            else if (jari1.phase == TouchPhase.Moved || jari2.phase == TouchPhase.Moved)
            {
                TerapkanZoom((jarakSekarang - jarakCubitSebelumnya) * kecepatanZoomTouch);
                jarakCubitSebelumnya = jarakSekarang;
            }
        }
        else if (Input.touchCount == 1)
        {
            jarakCubitSebelumnya = 0f;
            Touch sentuhan = Input.GetTouch(0);

            if (sentuhan.phase == TouchPhase.Began)
            {
                if (MenyentuhUI()) return;
                posisiSentuhSebelumnya = sentuhan.position;
                sedangDragSatuJari = true;
            }
            else if (sentuhan.phase == TouchPhase.Moved && sedangDragSatuJari)
            {
                Vector2 delta = sentuhan.position - posisiSentuhSebelumnya;
                PutarKiriKanan(delta.x);
                posisiSentuhSebelumnya = sentuhan.position;
            }
            else if (sentuhan.phase == TouchPhase.Ended || sentuhan.phase == TouchPhase.Canceled)
            {
                sedangDragSatuJari = false;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (MenyentuhUI()) return;
                posisiSentuhSebelumnya = Input.mousePosition;
                sedangDragSatuJari = true;
            }
            else if (Input.GetMouseButton(0) && sedangDragSatuJari)
            {
                Vector2 delta = (Vector2)Input.mousePosition - posisiSentuhSebelumnya;
                PutarKiriKanan(delta.x);
                posisiSentuhSebelumnya = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                sedangDragSatuJari = false;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                TerapkanZoom(scroll * kecepatanZoomScroll);
            }
        }
    }

    private void PutarKiriKanan(float deltaX)
    {
        float arah = balikArah ? 1f : -1f;
        float sudutPutar = deltaX * kecepatanPutar * arah;
        Vector3 sumbuPutar = Camera.main != null ? Camera.main.transform.up : Vector3.up;
        transform.Rotate(sumbuPutar, sudutPutar, Space.World);
    }

    private void TerapkanZoom(float perubahan)
    {
        float skalaBaru = Mathf.Clamp(transform.localScale.x + perubahan, skalaMinimum, skalaMaksimum);
        transform.localScale = new Vector3(skalaBaru, skalaBaru, skalaBaru);
    }

    public void ResetTransformAwal()
    {
        transform.localRotation = rotasiAwal;
        transform.localScale = skalaAwal;
    }
}