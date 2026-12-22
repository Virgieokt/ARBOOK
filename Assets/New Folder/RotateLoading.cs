using UnityEngine;

public class RotateLoading : MonoBehaviour
{
    public float kecepatanPutar = -150f; // Kecepatan berputar (negatif untuk searah jarum jam)

    void Update()
    {
        transform.Rotate(0f, 0f, kecepatanPutar * Time.deltaTime);
    }
}