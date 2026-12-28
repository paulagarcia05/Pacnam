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

        //calcular dimensiones del tablero 
        float anchoTablero = tablero.number_columns * ancho;
        float altoTablero = tablero.number_rows * alto;

        //ajustar zoom de la camara
        Camera cam = GetComponent<Camera>();
        float zoomHorizontal = anchoTablero / (2 * cam.aspect);
        float zoomVertical = altoTablero / 2;

        cam.orthographicSize = Mathf.Max(zoomHorizontal, zoomVertical) * 1.1f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
