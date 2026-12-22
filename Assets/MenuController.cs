using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Hubungkan Panel Panduan di Sini")]
    public GameObject panelPanduan;

    public void BukaKameraAR()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void KembaliKeMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void BukaPanduan()
    {
        if (panelPanduan != null)
            panelPanduan.SetActive(true);
    }

    public void TutupPanduan()
    {
        if (panelPanduan != null)
            panelPanduan.SetActive(false);
    }

    public void KeluarAplikasi()
    {
        Application.Quit();
    }
}