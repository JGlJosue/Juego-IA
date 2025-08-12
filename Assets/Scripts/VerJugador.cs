using UnityEngine;

public class VerJugador : MonoBehaviour
{
    public float velocidad = 5; // Velocidad de persecución
    public float rangoVision = 50; // Rango de visión del perseguidor
    public float rangoFOV= 30; // Rango de visión del campo de visión
    public Transform jugador; // Referencia al transform del jugador

    
    public float distanciaJugador = 0;
    public float angulo = 0;
    private Vector3 JugadorDesdeIA;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool visto = false;
        distanciaJugador = Vector3.SqrMagnitude(transform.position - jugador.position);
        if(distanciaJugador <= rangoVision * rangoVision)
        {
            JugadorDesdeIA = jugador.position - transform.position;
            angulo = Vector3.Angle(transform.forward, JugadorDesdeIA);
            if(angulo <= rangoFOV)
            {
                visto = true;
            }
        }
        if (visto)
        {
            // Moverse hacia el jugador
            Vector3 direccion = (jugador.position - transform.position).normalized;
            transform.position += direccion * velocidad * Time.deltaTime;
            // Orientar hacia el jugador
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);
        }
    }
}
