using UnityEngine;

public class Huir : MonoBehaviour
{
    public float velocidad = 5f; // Velocidad de persecución
    public Transform objetivo; // El objetivo a perseguir

    private float x, y, z; // Posiciones del objeto perseguidor
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        y = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        x = transform.position.x;
        z = transform.position.z;
        if (objetivo.position.x > x)
        {
            x += velocidad * Time.deltaTime;
        }
        else if (objetivo.position.x < x)
        {
            x -= velocidad * Time.deltaTime;
        }
        if (objetivo.position.z > z)
        {
            z += velocidad * Time.deltaTime;
        }
        else if (objetivo.position.z < z)
        {
            z -= velocidad * Time.deltaTime;
        }

        transform.position = new Vector3(x, y, z);
    }
}
