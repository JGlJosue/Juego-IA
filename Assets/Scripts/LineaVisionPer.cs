using UnityEngine;

public class LineaVisionPer : MonoBehaviour
{
    public float velocidad = 5;
    public Transform objetivo; // El objetivo a perseguir
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(objetivo); // Orientar hacia el objetivo
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime); // Mover hacia adelante
    }
}
