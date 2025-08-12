using UnityEngine;

public class LineaVisionH : MonoBehaviour
{
    public float velocidad = 5; // Velocidad de movimiento
    public Transform objetivo; // El objetivo a perseguir
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 punto = objetivo.position - transform.position; // Vector desde la posición del objeto a la posición del objetivo
        Vector3 vision = transform.position - punto;

        vision.y= objetivo.position.y; // Mantener la altura del objetivo

        transform.LookAt(vision); // Orientar hacia el objetivo
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime); // Mover hacia adelante
    }
}
