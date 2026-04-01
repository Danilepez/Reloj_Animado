using UnityEngine;

public class SegundosManecilla : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        System.DateTime hora_actual = System.DateTime.Now;

        float segundos = hora_actual.Second;

        // 360 / 60 = 6 grados por segundo
        float angulo = segundos * 6f;

        transform.localRotation = Quaternion.Euler(0f, angulo, 0f);
    }
}
