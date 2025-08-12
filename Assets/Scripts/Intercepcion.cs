using UnityEngine;

public class Intercepcion : MonoBehaviour
{
    public GameObject objetivo; // El objeto que se va a interceptar
    public GameObject prediccion; // El objeto que representa la predicción de la trayectoria del objetivo
    public float velocidad = 10; // Velocidad de movimiento del interceptor

    private Vector3 velRelativa; // Velocidad relativa entre el interceptor y el objetivo
    private Vector3 miVelocidad; // Velocidad del interceptor
    private Vector3 velObjetivo; // Velocidad del objetivo
    private Vector3 miPosAnterior; // Posición anterior del interceptor
    private Vector3 objPosAnterior; // Posición anterior del objetivo
    
    private float tiempoIntercepcion; // Tiempo de intercepción
    private Vector3 distRelativa; // Distancia relativa entre el interceptor y el objetivo
    private Vector3 posFutura; // Posición futura del objetivo
    private Vector3 posPrediccion; // Posición de la predicción
    void Start()
    {
        miPosAnterior = transform.position;
        objPosAnterior = objetivo.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        miVelocidad = (transform.position - miPosAnterior) / Time.deltaTime; // Calcular la velocidad del interceptor
        miPosAnterior = transform.position; // Actualizar la posición anterior del interceptor

        velObjetivo = (objetivo.transform.position - objPosAnterior) / Time.deltaTime; // Calcular la velocidad del objetivo
        objPosAnterior = objetivo.transform.position; // Actualizar la posición anterior del objetivo

        velRelativa = velObjetivo - miVelocidad; // Calcular la velocidad relativa entre el interceptor y el objetivo
        distRelativa = objetivo.transform.position - transform.position; // Calcular la distancia relativa entre el interceptor y el objetivo

        tiempoIntercepcion = distRelativa.magnitude / velRelativa.magnitude; // Calcular el tiempo de intercepción

        posFutura = objetivo.transform.position + (velObjetivo * tiempoIntercepcion); // Calcular la posición futura del objetivo
        posPrediccion = new Vector3(posFutura.x, transform.position.y, posFutura.z); // Calcular la posición de la predicción
        
        transform.LookAt(posPrediccion); // Orientar el interceptor hacia la posición de la predicción
        prediccion.transform.position = posPrediccion; // Actualizar la posición de la predicción

        transform.Translate(Vector3.forward * velocidad * Time.deltaTime); // Mover el interceptor hacia adelante
    }
}
