using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UrutanChatAR : MonoBehaviour
{
    public GameObject[] daftarBalonChat;
    public AudioSource audioPesan;
    public float jedaAwal = 0.3f;
    public float jedaAntarChat = 0.85f;
    public float durasiPop = 0.22f;

    private readonly List<Vector3> skalaAwal = new List<Vector3>();
    private Coroutine rutin;

    void Awake()
    {
        skalaAwal.Clear();
        if (daftarBalonChat == null) return;

        for (int i = 0; i < daftarBalonChat.Length; i++)
        {
            if (daftarBalonChat[i] != null)
                skalaAwal.Add(daftarBalonChat[i].transform.localScale);
            else
                skalaAwal.Add(Vector3.one);
        }
    }

    public void MulaiChat()
    {
        if (rutin != null) StopCoroutine(rutin);
        rutin = StartCoroutine(JalankanUrutan());
    }

    public void ResetChat()
    {
        if (rutin != null) StopCoroutine(rutin);
        if (daftarBalonChat == null) return;

        for (int i = 0; i < daftarBalonChat.Length; i++)
        {
            if (daftarBalonChat[i] != null)
                daftarBalonChat[i].SetActive(false);
        }
    }

    private IEnumerator JalankanUrutan()
    {
        ResetChat();
        yield return new WaitForSeconds(jedaAwal);

        if (daftarBalonChat == null) yield break;

        for (int i = 0; i < daftarBalonChat.Length; i++)
        {
            yield return StartCoroutine(MunculkanBalon(daftarBalonChat[i], skalaAwal[i]));
            if (i < daftarBalonChat.Length - 1)
                yield return new WaitForSeconds(jedaAntarChat);
        }
    }

    private IEnumerator MunculkanBalon(GameObject target, Vector3 skalaTujuan)
    {
        if (target == null) yield break;

        target.transform.localScale = Vector3.zero;
        target.SetActive(true);

        if (audioPesan != null && audioPesan.clip != null)
        {
            audioPesan.PlayOneShot(audioPesan.clip);
        }

        float waktu = 0f;
        while (waktu < durasiPop)
        {
            waktu += Time.deltaTime;
            float t = Mathf.Clamp01(waktu / durasiPop);
            float kurva = Mathf.Sin(t * Mathf.PI * 0.5f);
            target.transform.localScale = Vector3.LerpUnclamped(Vector3.zero, skalaTujuan, kurva);
            yield return null;
        }

        target.transform.localScale = skalaTujuan;
    }
}