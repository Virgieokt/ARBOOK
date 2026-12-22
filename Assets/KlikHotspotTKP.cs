using UnityEngine;
using TMPro;

public class KlikHotspotTKP : MonoBehaviour
{
    public GameObject panelInfo;
    public TextMeshProUGUI teksJudul;
    public TextMeshProUGUI teksIsi;

    [Header("Isi Informasi Petunjuk")]
    public string judulPetunjuk;
    [TextArea(3, 5)]
    public string isiPetunjuk;

    void Update()
    {
        // Deteksi klik mouse di PC atau sentuhan jari di HP
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == this.transform)
                {
                    TampilkanInfo();
                }
            }
        }
    }

    void TampilkanInfo()
    {
        panelInfo.SetActive(true);
        teksJudul.text = judulPetunjuk;
        teksIsi.text = isiPetunjuk;
    }
}