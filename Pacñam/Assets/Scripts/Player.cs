using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    public float velocidad = 1f;

    private Tablero tablero;

    private bool moviendo = false;
    private Vector3 destinoMovimiento;

    private bool stickArmed = true;
    private float threshold = 0.85f;

    // Estadísticas
    public int humanSteps = 0;
    public List<string> humanPath = new List<string>();

    public int playerCoins = 0;

    public TMP_Text coinsText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tablero = FindFirstObjectByType<Tablero>();
        ActualizarTextoMonedas();
    }

    // Update is called once per frame
    void Update()
    {
        //si está realizando un movimiento, terminarlo antes de aceptar otro movimiento 
        if (moviendo) 
        {
            transform.position = Vector3.MoveTowards(transform.position, destinoMovimiento, velocidad * Time.deltaTime);
            if(transform.position == destinoMovimiento)
                moviendo = false;

            return;
        }

        (int fila, int columna) direccion = (0,0);

        //TECLADO:felchas y wasd
        if (Keyboard.current != null) 
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
                direccion = (0,-1);
            else if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
                direccion = (0,1);
            else if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
                direccion = (1,0);
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
                direccion = (-1,0);
        }

        //MANDO:joystick izquierdo y cruceta
        if (Gamepad.current != null) 
        {
            //cruceta
            if (Gamepad.current.dpad.left.wasPressedThisFrame)
                direccion = (0,-1);
            else if (Gamepad.current.dpad.right.wasPressedThisFrame)
                direccion = (0,1);
            else if (Gamepad.current.dpad.up.wasPressedThisFrame)
                direccion = (1,0);
            else if (Gamepad.current.dpad.down.wasPressedThisFrame)
                direccion = (-1,0);

            //Joystick
            
            Vector2 joystick = Gamepad.current.leftStick.ReadValue();
            if(joystick.magnitude <0.25f)
                stickArmed = true;

            if (direccion == (0, 0) && stickArmed) 
            {
                if (Mathf.Abs(joystick.x) > threshold || Mathf.Abs(joystick.y) > threshold) 
                {
                    
                    if (Mathf.Abs(joystick.x) > Mathf.Abs(joystick.y))
                        direccion = joystick.x > 0 ? (0, 1) : (0, -1); //derecha : izquierda
                    
                    else
                        direccion = joystick.y > 0 ? (1, 0) : (-1, 0); //arriba : abajo
                    
                    stickArmed = false;
                }
                
            }
            
            
        }
        if (direccion != (0, 0)) 
        {
            IntentarMover(direccion);
        }
            
    }
    private void IntentarMover((int fila, int columna) direccion) 
    {
        (int fila, int columna) posicionActual = tablero.ObtenerPosicionJugador();

        

        int nuevaFila = posicionActual.fila + direccion.fila;
        int nuevaColumna = posicionActual.columna + direccion.columna;

        

        //comprobar que esté dentro del tablero
        if (!tablero.is_into_maze(nuevaFila,nuevaColumna)) return;
        //comprobar que no sea pared
        if (tablero.is_wall(nuevaFila,nuevaColumna)) return;

        if (tablero.RecogerMoneda(nuevaFila, nuevaColumna)) 
        {
            playerCoins++;
            ActualizarTextoMonedas();
        }

        //obtener la posicion del mundo de la nueva casilla
        destinoMovimiento = tablero.GetWorldPosition(nuevaFila, nuevaColumna);

        moviendo = true;

    }

    public void ActualizarTextoMonedas() 
    {
        coinsText.text = playerCoins + " / " + tablero.totalCoins;
    }
}
