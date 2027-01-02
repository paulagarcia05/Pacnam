using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Tablero : MonoBehaviour
{
    private const int PARED = 0;
    private const int PASILLO = 1;
    private const int HABITACION = 2;

    //cosas del tablero
    public static Tablero Instance;
    public int number_rows = 31;
    public int number_columns = 31;
    float[,] cells = null;
    private Casilla[,] tablero;

    //jugador
    public GameObject jugador = null;
    private int jugadorFila;
    private int jugadorColumna;

    public Sprite spritePared;
    public Sprite spritePasillo;
    public Sprite spriteMoneda;

    //fantasmas
    public GameObject fantasmaPrefab;
    public List<Sprite> spritesFantasmas = new List<Sprite>();
    public int rangoAparicionFantasmas = 5;
    private int numFantasmas = 4;

    public int totalCoins = 0;

    //HABITACIONES
    public int minSize = 10;
    public int maxDepth = 4;
    public int minRoomSize = 3;
    public int maxRoomSize = 5;
    BSPNode raiz;

    public float get_cell(int row, int column) { return cells[row,column]; }
    public bool is_wall(int row, int column) { return cells[row, column] == PARED; }//Es pared
    public bool is_into_maze(float fila, float columna) { return 0 <= fila && fila < number_rows && 0 <= columna && columna < number_columns; }

    //CLASE BSPNODE
    public class BSPNode 
    {
        public int x;
        public int y;
        public int width;
        public int height;

        public BSPNode left;
        public BSPNode right;

        public (int x, int y, int width, int height)? room;
        //CONSTRCUTOR
        public BSPNode(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;

            left = null;
            right = null;
            room = null;
        }
    }

    void Start()
    {
        Instance = this;
        jugador = GameObject.Find("Jugador");
        
        GenerarTableroDFS();

        raiz = new BSPNode(1, 1, number_columns - 2, number_rows - 2);
        DividirBSP(raiz, 0);
        CrearHabitacionesBSP(raiz);

        CrearTablero();

        SituarJugador();
        SituarFantasmas();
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
    void DividirBSP(BSPNode node, int depth) 
    {
        if(depth >= maxDepth) return;

        int width = node.width;
        int height = node.height;

        bool canVertical = width >= 2 + minSize;
        bool canHorizontal = height >= 2 + minSize;

        if (!canVertical && !canHorizontal) return;

        bool vertical;
        if(canVertical && canHorizontal) 
        {
            if(width>height) vertical = true;
            else if(height>width) vertical = false;
            else vertical = UnityEngine.Random.value > 0.5f;
        }
        else if(canVertical) vertical  = true;
        else vertical = false;

        //hacmeos division vertical
        if (vertical) 
        {
            int division = UnityEngine.Random.Range(minSize, width - minSize);
            //HIJOS
            node.left = new BSPNode(node.x, node.y, division, height);
            node.right = new BSPNode(node.x + division, node.y, width - division, height);
        }
        else //division en hortizontal
        {
            int division = UnityEngine.Random.Range(minSize, height - minSize);
            //HIJOS
            node.left = new BSPNode(node.x, node.y, width, division);
            node.right = new BSPNode(node.x, node.y + division, width, height - division);
        }
        DividirBSP(node.left, depth + 1);
        DividirBSP(node.right, depth + 1);
    }
    void CrearHabitacionesBSP(BSPNode node) 
    {
        if (node.left != null) CrearHabitacionesBSP(node.left);
        if (node.right != null) CrearHabitacionesBSP(node.right);

        if (node.left != null || node.right != null) return;

        int maxWidth = Mathf.Min(maxRoomSize, node.width - 2);
        int maxHeight = Mathf.Min(maxRoomSize, node.height - 2);

        if (maxWidth < minRoomSize || maxHeight < minRoomSize) return;

        //elegir el tamaño de la habitacion
        int roomWidth = UnityEngine.Random.Range(minRoomSize, maxWidth);
        int roomHeigth = UnityEngine.Random.Range(minRoomSize, maxHeight);
        //elegir la posicion dentro del nodo
        int roomX = UnityEngine.Random.Range(node.x + 1, node.x + node.width - roomWidth - 1);
        int roomY = UnityEngine.Random.Range(node.y + 1, node.y + node.height - roomHeigth - 1);

        //guardar la habitacion en el nodo
        node.room = (roomX, roomY, roomWidth, roomHeigth);

        // Comprobar qué zonas se pueden ampliar
        for (int fila = roomY; fila < roomY + roomHeigth; fila++)
        {
            for (int columna = roomX; columna < roomX + roomWidth; columna++)
            {
                if (cells[fila, columna] == PARED)cells[fila, columna] = HABITACION;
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
                bool isWall = cells[row, column] == PARED;
                bool hasCoin = cells[row, column] == PASILLO;

                if (hasCoin)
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


    //////////////////////////////////////////
    /// SITUAR AL JUGADOR
    //////////////////////////////////////////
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
    /// SITUAR A LOS FANTASMAS Y DARLES OBJETIVO
    //////////////////////////////////////////
    void SituarFantasmas()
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

                    if (distancia >= rangoAparicionFantasmas)
                        casillasDisponibles.Add((fila, columna));
                }
            }
        }

        // Necesitamos 4 posiciones diferentes
        if (casillasDisponibles.Count < numFantasmas)
        {
            Debug.LogError("No hay suficientes casillas para colocar los 4 Fantasmas");
            return;
        }

        //elegir las posiciones iniciales de los cuatro fantasma
        List<(int fila, int columna)> posicionesFantasmas = new List<(int fila, int columna)>();
        for (int i = 0; i < numFantasmas; i++)
        {
            int indice = UnityEngine.Random.Range(0, casillasDisponibles.Count);

            posicionesFantasmas.Add(casillasDisponibles[indice]);

            casillasDisponibles.RemoveAt(indice);
        }

        //posicion inicial fantasma 1
        var posicionFantasma1 = posicionesFantasmas[0];
        //calcular los destinos 
        var destino1 = (jugadorFila, jugadorColumna);
        var destino2 = CalcularDestinoPorPasillo(destino1, 1);
        var destino3 = CalcularDestinoPorPasillo(posicionFantasma1, 4);
        var destino4 = CalcularDestinoPorPasillo(destino1, 2);
        //guardar los destinos en una lista 
        List<(int fila, int columna)> destinos = new List<(int fila, int columna)> { destino1, destino2, destino3, destino4 };

        //crear los 4 fantasma y asignar los destinos
        for (int i = 0; i < numFantasmas; i++)
        {
            var posicion = posicionesFantasmas[i];
            var destino = destinos[i];

            GameObject nuevoFantasma = Instantiate(fantasmaPrefab, GetWorldPosition(posicion.fila, posicion.columna), Quaternion.identity);
            Fantasma fantasma = nuevoFantasma.GetComponent<Fantasma>();
            fantasma.Inicializar(posicion, destino, this);
            fantasma.idFantasma = i;
            tablero[posicion.fila, posicion.columna].isOccupied = true;
            SpriteRenderer fantasmaSprite = fantasma.GetComponent<SpriteRenderer>();
            fantasmaSprite.sprite = spritesFantasmas[i];
            fantasmaSprite.sortingOrder = 2;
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
    private (int fila, int columna) ObtenerDestinoAleatorio() 
    {
        List<(int fila, int columna)> casillasDisponibles = new List<(int fila, int columna)>();

        for(int fila = 0; fila < number_rows; fila++) 
        {
            for(int columna = 0; columna < number_columns; columna++) 
            {
                if (!is_wall(fila, columna))
                    casillasDisponibles.Add((fila, columna));
            }
        }
        int indice = UnityEngine.Random.Range(0, casillasDisponibles.Count);
        return casillasDisponibles[indice];
    }
    public (int fila, int columna) ObtenerDestino(Fantasma fantasma) 
    {
        switch (fantasma.idFantasma) 
        {
            case 0:
                return ObtenerPosicionJugador();
            case 1:
                return CalcularDestinoPorPasillo(ObtenerPosicionJugador(), 1);
            case 2:
                Fantasma fantasma1 = FindObjectsByType<Fantasma>(FindObjectsSortMode.None).FirstOrDefault(p => p.idFantasma == 0);
                if (fantasma1 != null)
                    return CalcularDestinoPorPasillo(fantasma1.current_position, 4);
                return ObtenerPosicionJugador();
            case 3:
                return ObtenerDestinoAleatorio();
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
