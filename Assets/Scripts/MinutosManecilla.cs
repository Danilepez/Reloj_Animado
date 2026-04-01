using UnityEngine;

public class MinutosManecilla : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        System.DateTime hora_actual = System.DateTime.Now;

        float minutos = hora_actual.Minute + hora_actual.Second / 60f;

        // 360 / 60 = 6 grados por minuto
        float angulo = minutos * 6f;

        transform.localRotation = Quaternion.Euler(0f, angulo, 0f);
    }
}
