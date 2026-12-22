using UnityEngine;

public class KlikBarangBukti : MonoBehaviour
{
    [Tooltip("Isi persis: Korek atau Darah")]
    public string kodeBukti = "Korek";
    public MinigameTKPManager manajerMinigame;

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            CekSentuhan(Input.GetTouch(0).position);
        }
        else if (Input.GetMouseButtonDown(0))
        {
            CekSentuhan(Input.mousePosition);
        }
    }

    void CekSentuhan(Vector2 posisiLayar)
    {
        if (Camera.main == null) return;

        Ray sinar = Camera.main.ScreenPointToRay(posisiLayar);
        if (Physics.Raycast(sinar, out RaycastHit kena))
        {
            if (kena.transform == transform && manajerMinigame != null)
            {
                manajerMinigame.KlaimBarangBukti(kodeBukti);
            }
        }
    }
}