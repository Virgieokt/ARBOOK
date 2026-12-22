using UnityEngine;
using UnityEngine.UI;

public class KarakterUI : MonoBehaviour
{
    [Header("Panel & Gambar Detail")]
    public GameObject popupDetail;
    public Image imgCardBesar;

    [Header("Sprite Card Besar (0=Irfan, 1=Fudo, 2=Galing, 3=Bambang, 4=Carwani)")]
    public Sprite[] listCardBesar;

    public void BukaDetail(int indexKarakter)
    {
        if (listCardBesar == null || imgCardBesar == null || popupDetail == null) return;

        if (indexKarakter >= 0 && indexKarakter < listCardBesar.Length && listCardBesar[indexKarakter] != null)
        {
            imgCardBesar.sprite = listCardBesar[indexKarakter];
            imgCardBesar.preserveAspect = true;
            popupDetail.SetActive(true);
        }
    }

    public void TutupDetail()
    {
        if (popupDetail != null)
            popupDetail.SetActive(false);
    }
}
