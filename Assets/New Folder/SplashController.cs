using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashController : MonoBehaviour
{
    public string namaSceneTujuan = "MainMenu"; // Pastikan namanya sama persis dengan scene Main Menu kamu
    public float durasiSplash = 4f; // Durasi splash dalam detik

    void Start()
    {
        StartCoroutine(PindahKeMenu());
    }

    IEnumerator PindahKeMenu()
    {
        yield return new WaitForSeconds(durasiSplash);
        SceneManager.LoadScene(namaSceneTujuan);
    }
}