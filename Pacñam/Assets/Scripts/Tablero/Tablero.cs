using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Tablero : MonoBehaviour
{
    public static Tablero Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int number_rows = 31;
    public int number_columns = 31;
    float[,] cells = null;
    private Casilla[,] tablero;

    public GameObject jugador = null;

    public Sprite spritePared;
    public Sprite spritePasillo;
    public Sprite spriteMoneda;

    public GameObject pacmanPrefab;
    public int rangoAparicionPacmans = 5;
    private int jugadorFila;
    private int jugadorColumna; 
    private int numPacmans = 4;

    public int totalCoins = 0;
    
    public float get_cell(int row, int column) { return cells[row,column]; }
    public bool is_wall(int row, int column) { return cells[row,column] == 0f; }//Es pared
    public bool is_into_maze(float fila, float columna) { return 0 <= fila && fila < number_rows && 0 <= columna && columna < number_columns; }

    void Start()
    {
        Instance = this;
        jugador = GameObject.Find("Jugador");
        
        GenerarTableroDFS();
        CrearTablero();
        SituarJugador();
        SituarPacmans();
    }


    void GenerarTableroDFS() 
    {
        cells = new float[number_rows, number_columns];
        //Inicializar todas las celdas como paredes
        for (int i= 0; i < number_rows; i++) 
        {
            for (int j = 0; j < number_columns; j++) 
            {
                cells[i, j] = 0;
            }
        }

        Stack<(int fila, int columna)> stack = new Stack<(int fila, int colummna)>();
        int inicio_fila = 0, inicio_columna = 0;

        cells[inicio_fila, inicio_columna] = 1;
        stack.Push((inicio_fila, inicio_columna));

        (int dfila, int dcolumna)[] direcciones = { (-2, 0), (2, 0), (0, -2), (0, 2) };

        while (stack.Count > 0) 
        {
            // Consultar la posición de la cima sin eliminarla
            var actual = stack.Peek();
            int fila = actual.fila, columna = actual.columna;

            //Guardar los vecinos que todavis son paredes 
            List<(int fila, int columna, int dfila, int dcolumna)> vecinos = new List<(int fila, int columna, int dfila, int dcolumna)>();

            foreach (var direccion in direcciones) 
            {
                int dfila = direccion.dfila, dcolumna = direccion.dcolumna;
                int vecino_fila = fila + dfila;
                int vecino_columna = columna + dcolumna;

                //Comprobar que el vecino está dentro del tablero
                if (is_into_maze(vecino_fila, vecino_columna) && is_wall(vecino_fila, vecino_columna)) 
                {
                    vecinos.Add((vecino_fila, vecino_columna, dfila, dcolumna));
                }
            }
            if (vecinos.Count > 0) 
            {
                //Elegir un vecino aleatorio
                int indice_radom = UnityEngine.Random.Range(0, vecinos.Count);
                var vecino = vecinos[indice_radom];
                //Derribar la pared intermedia/vacio
                cells[fila + vecino.dfila / 2, columna + vecino.dcolumna / 2] = 1;
                //Visitar al vecino
                cells[vecino.fila, vecino.columna] = 1;
                stack.Push((vecino.fila, vecino.columna));
            }
            else
            {
                stack.Pop();
            }
        }
    }

    void CrearTablero() //se crea un tablero de Casillas, las casillas sirven para almacenar si hay alguien y para cambiar el sprite
    {
        tablero = new Casilla[number_rows, number_columns];

        // Obtener dimensiones de los sprites
        float ancho = spritePared.bounds.size.x;
        float alto = spritePared.bounds.size.y;

        for (int row = 0; row < number_rows; row++)
        {
            for (int column = 0; column < number_columns; column++)
            {
                bool isWall = is_wall(row, column);
                bool hasCoin = true;
                if (isWall)
                {
                    hasCoin = false;
                    
                }
                else 
                {
                    totalCoins++;
                }


                GameObject objeto = new GameObject("Casilla");
                objeto.transform.SetParent(transform);
                Casilla casilla = objeto.AddComponent<Casilla>();
                casilla.Inicializar(isWall, hasCoin, row, column, spritePared, spritePasillo,spriteMoneda);

                
                casilla.transform.position = new Vector3(column * ancho, row * alto, 0);

                tablero[row, column] = casilla;
            }
        }
    }

  

    public void SituarJugador() //el jugador solo puede aparecer en los pasillos
    {
        List<(int fila, int columna)> cellsTransitables = new List<(int fila, int columna)>();
        for (int row = 0; row < number_rows; row++)
        {
            for (int column = 0; column < number_columns; column++) 
            {
                if (!is_wall(row, column)) 
                {
                    cellsTransitables.Add((row, column));
                }
            }
        }

        int indice_random = UnityEngine.Random.Range(0, cellsTransitables.Count);

        var cell = cellsTransitables[indice_random];

        var posicionAnterior = ObtenerPosicionJugador();
        if (is_into_maze(posicionAnterior.fila, posicionAnterior.columna)){tablero[posicionAnterior.fila, posicionAnterior.columna].isOccupied = false;}

        jugadorFila = cell.fila;
        jugadorColumna = cell.columna;
        Player componente = jugador.GetComponent<Player>();
        componente.Teletransportar(cell);


        Casilla casilla = tablero[cell.fila, cell.columna];
        casilla.isOccupied = true;

        // Actualizar el sprite
        SpriteRenderer spriteJugador = jugador.GetComponent<SpriteRenderer>();
        spriteJugador.sortingOrder = 2;

        
        
        componente.ActualizarTextoMonedas();
        
    }
    public (int fila, int columna) ObtenerPosicionJugador()
    {
        Vector3 posicion = jugador.transform.position;
        int columna = Mathf.RoundToInt(posicion.x / tablero[0, 0].ancho);
        int fila = Mathf.RoundToInt(posicion.y / tablero[0, 0].alto);
        return (fila, columna);
    }

    public Vector3 GetWorldPosition(int row, int column) 
    {
        Casilla casilla = tablero[row, column];
        return new Vector3(column * casilla.ancho, row * casilla.alto, -1);
    }

    //////////////////////////////////////////
    /// PACMANS
    //////////////////////////////////////////
    void SituarPacmans()
    {
        List<(int fila, int columna)> casillasDisponibles = new List<(int fila, int columna)>();
        for (int fila = 0; fila < number_rows; fila++)
        {
            for (int columna = 0; columna < number_columns; columna++)
            {
                Casilla casilla = tablero[fila, columna];
                if (casilla != null && !casilla.isWall && !casilla.isOccupied)
                {
                    //comprobar la distancia respecto al jugador
                    int distancia = Mathf.Abs(fila - jugadorFila) + Mathf.Abs(columna - jugadorColumna);

                    if (distancia >= rangoAparicionPacmans)
                        casillasDisponibles.Add((fila, columna));
                }
            }
        }

        // Necesitamos 4 posiciones diferentes
        if (casillasDisponibles.Count < numPacmans)
        {
            Debug.LogError("No hay suficientes casillas para colocar los 4 Pacmans");
            return;
        }

        //elegir las posiciones iniciales de los cuatro pacman
        List<(int fila, int columna)> posicionesPacman = new List<(int fila, int columna)>();
        for (int i = 0; i < numPacmans; i++)
        {
            int indice = UnityEngine.Random.Range(0, casillasDisponibles.Count);

            posicionesPacman.Add(casillasDisponibles[indice]);

            casillasDisponibles.RemoveAt(indice);
        }

        //posicion inicial pacman 1
        var posicionPacman1 = posicionesPacman[0];
        //calcular los destinos 
        var destino1 = (jugadorFila, jugadorColumna);
        var destino2 = CalcularDestinoPorPasillo(destino1, 1);
        var destino3 = CalcularDestinoPorPasillo(posicionPacman1, 4);
        var destino4 = CalcularDestinoPorPasillo(destino1, 2);
        //guardar los destinos en una lista 
        List<(int fila, int columna)> destinos = new List<(int fila, int columna)> { destino1, destino2, destino3, destino4 };

        //crear los 4 pacmans y asignar los destinos
        for (int i = 0; i < numPacmans; i++)
        {
            var posicion = posicionesPacman[i];
            var destino = destinos[i];

            GameObject nuevoPacman = Instantiate(pacmanPrefab, GetWorldPosition(posicion.fila, posicion.columna), Quaternion.identity);
            Pacman pacman = nuevoPacman.GetComponent<Pacman>();
            pacman.Inicializar(posicion, destino, this);
            pacman.idPacman = i;
            tablero[posicion.fila, posicion.columna].isOccupied = true;
            SpriteRenderer pacmanSprite = pacman.GetComponent<SpriteRenderer>();
            pacmanSprite.sortingOrder = 2;
        }
    }
    private (int fila, int columna) CalcularDestinoPorPasillo((int fila, int columna) inicio, int distancia) 
    {
        var actual = inicio;
        (int fila, int columna)[] direcciones = {(1,0),(-1,0),(0,1),(0,-1)};
        (int fila, int columna) anterior = (-1, -1);

        for(int i = 0; i < distancia; i++) 
        {
            List<(int fila, int columna)> vecinos = new List<(int fila, int columna)>();

            foreach (var dir in direcciones) 
            {
                int nuevaFila = actual.fila + dir.fila;
                int nuevaColumna = actual.columna + dir.columna;

                if(is_into_maze(nuevaFila,nuevaColumna)&&!is_wall(nuevaFila,nuevaColumna)&&(nuevaFila,nuevaColumna)!= anterior) 
                {
                    vecinos.Add((nuevaFila,nuevaColumna));
                }
            }
            if (vecinos.Count == 0)
                break;
            anterior = actual;

            actual = vecinos[UnityEngine.Random.Range(0, vecinos.Count)];
        }
        return actual;
    }
    public (int fila, int columna) ObtenerDestino(Pacman pacman) 
    {
        switch (pacman.idPacman) 
        {
            case 0:
                return ObtenerPosicionJugador();
            case 1:
                return CalcularDestinoPorPasillo(ObtenerPosicionJugador(), 1);
            case 2:
                Pacman pacman1 = FindObjectsByType<Pacman>(FindObjectsSortMode.None).FirstOrDefault(p => p.idPacman == 0);
                if (pacman1 != null)
                    return CalcularDestinoPorPasillo(pacman1.current_position, 4);
                return ObtenerPosicionJugador();
            case 3:
                return CalcularDestinoPorPasillo(ObtenerPosicionJugador(), 2);
            default:
                return ObtenerPosicionJugador();

        }
    }
    
    
    
    
    
    public bool RecogerMoneda(int fila, int columna) 
    {
        Casilla casilla = tablero[fila, columna];
        return casilla.RecogerMoneda();
    }
    public bool TodasLsMonedasRecogidas() 
    {
        Player componente = jugador.GetComponent<Player>();
        return totalCoins == componente.playerCoins; 
    }
}
