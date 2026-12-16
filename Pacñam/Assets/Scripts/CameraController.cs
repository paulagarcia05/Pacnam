using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Tablero tablero;
    public Sprite paredes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Obtener dimensiones del sprite
        float ancho = paredes.bounds.size.x;
        float alto = paredes.bounds.size.y;

        float centroX = (tablero.number_columns - 1) * ancho / 2;
        float centroY = (tablero.number_rows - 1) * alto / 2;

        //situar la cámara en el centro
        transform.position = new Vector3(centroX, centroY, -10);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
