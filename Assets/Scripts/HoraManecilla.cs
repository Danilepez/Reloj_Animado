using UnityEngine;

public class HoraManecilla : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        System.DateTime hora_actual = System.DateTime.Now;

        // hora decimal
        float horas = hora_actual.Hour % 12 + hora_actual.Minute / 60f;

        // 360 / 12 = 30 grados por hora
        float angulo = horas * 30f;

        transform.localRotation = Quaternion.Euler(0f, angulo, 0f);
    }
}
