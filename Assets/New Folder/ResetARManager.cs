using System.Collections;
using UnityEngine;
using Vuforia;

public class ResetARManager : MonoBehaviour
{
    [Header("Daftar ImageTarget yang Punya Objek 3D")]
    public ImageTargetBehaviour[] daftarImageTarget;

    [Header("Daftar Objek 3D AR yang Mau Dihilangkan")]
    public GameObject[] objek3DAR;

    [Header("Audio AR (Opsional)")]
    public AudioSource[] audioSourcesAR;

    public void ResetObjek3DAR()
    {
        // 1. Sembunyikan semua objek 3D AR
        if (objek3DAR != null)
        {
            foreach (GameObject obj in objek3DAR)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // 2. Hentikan suara kalau ada
        if (audioSourcesAR != null)
        {
            foreach (AudioSource audio in audioSourcesAR)
            {
                if (audio != null && audio.isPlaying)
                    audio.Stop();
            }
        }

        // 3. Reset tracking Vuforia biar AR-nya beneran hilang & harus scan ulang
        StartCoroutine(ResetVuforiaTargets());
    }

    private IEnumerator ResetVuforiaTargets()
    {
        if (daftarImageTarget == null) yield break;

        foreach (ImageTargetBehaviour target in daftarImageTarget)
        {
            if (target != null)
                target.enabled = false;
        }

        yield return null; // tunggu 1 frame agar Vuforia melepas tracking

        foreach (ImageTargetBehaviour target in daftarImageTarget)
        {
            if (target != null)
                target.enabled = true;
        }
    }
}