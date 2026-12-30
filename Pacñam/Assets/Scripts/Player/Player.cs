using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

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

    //Animación
    public SpriteRenderer spriteRenderer;
    public Sprite bocaAbierta;
    public Sprite bocaCerrada;
    public float velocidadAnimacion = 0.15f;

    void Awake()
    {
        tablero = FindFirstObjectByType<Tablero>();
        //ActualizarTextoMonedas();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //tablero = FindFirstObjectByType<Tablero>();
        ActualizarTextoMonedas();
        StartCoroutine(AnimarBoca());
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

        if (tablero == null)
        {
            Debug.LogError("No se ha encontrado el Tablero.");
            return;
        }

        if (GameStats.Instance == null)
        {
            Debug.LogError("No existe GameStats en la escena.");
            return;
        }

        (int fila, int columna) posicionActual = tablero.ObtenerPosicionJugador();

        int nuevaFila = posicionActual.fila + direccion.fila;
        int nuevaColumna = posicionActual.columna + direccion.columna;

        //comprobar que esté dentro del tablero
        if (!tablero.is_into_maze(nuevaFila,nuevaColumna)) return;
        //comprobar que no sea pared
        if (tablero.is_wall(nuevaFila,nuevaColumna)) return;

        RotarJugador(direccion);
        // Preparar el movimiento
        destinoMovimiento = tablero.GetWorldPosition(nuevaFila, nuevaColumna);
        moviendo = true;
        //contabilizar el movimiento
        GameStats.Instance.AddMovement();

        //comprobar si hay moneda
        if (tablero.RecogerMoneda(nuevaFila, nuevaColumna)) 
        {
            playerCoins++;
            ActualizarTextoMonedas();
            GameStats.Instance.AddCoin();

            //Finalizar partida si ha cogido todas las monedas
            if(playerCoins >= tablero.totalCoins) 
            {
                GameStats.Instance.FinishGame();
                return;
            }
        }
    }
    private void RotarJugador((int fila, int columna) direccion) 
    {
        float angulo = 0f;
        if (direccion == (0, 1)) // Derecha
            angulo = 0f;

        else if (direccion == (-1, 0)) // Abajo
            angulo = -90f;

        else if (direccion == (0, -1)) // Izquierda
            angulo = 180f;

        else if (direccion == (1, 0)) // Arriba
            angulo = 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);
    }

    private IEnumerator AnimarBoca() 
    {
        while (true) 
        {
            spriteRenderer.sprite= bocaAbierta;
            yield return new WaitForSeconds(velocidadAnimacion);
            spriteRenderer.sprite= bocaCerrada;
            yield return new WaitForSeconds(velocidadAnimacion);
        }
    }
    public void Teletransportar((int fila, int columna) nuevaPosicion) 
    {
        moviendo = false;
        destinoMovimiento = Vector3.zero;

        stickArmed = true;
        Vector3 nuevaPosicionMundo = tablero.GetWorldPosition(nuevaPosicion.fila, nuevaPosicion.columna);
        transform.position = nuevaPosicionMundo;
    }
    public void ActualizarTextoMonedas() 
    {
        if (coinsText == null)
        {
            Debug.LogError("No está asignado coinsText en el Inspector.");
            return;
        }

        if (tablero == null)
        {
            tablero = FindFirstObjectByType<Tablero>();
        }

        if (tablero == null)
        {
            Debug.LogError("No se ha encontrado el Tablero.");
            return;
        }
        coinsText.text = playerCoins + " / " + tablero.totalCoins;
    }
}
