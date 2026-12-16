using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Tablero : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int number_rows = 15;
    public int number_columns = 15;
    int[,] cells = null;

    
    public GameObject jugador = null;
    public Sprite paredes;
    public Sprite pasillo;

    //Obtener el tamaño del sprite
    float ancho;
    float alto;

    private SpriteRenderer[,] tablero;
    public int get_cell(int row, int column) { return cells[row,column]; }
    public bool is_wall(int row, int column) { return cells[row,column] == 0; }//Es pared
    bool is_into_maze(int fila, int columna) { return 0 <= fila && fila < number_rows && 0 <= columna && columna < number_columns; }

    void Start()
    {
        jugador = GameObject.Find("Jugador");
        //Obtener el tamaño del sprite
        ancho = paredes.bounds.size.x;
        alto = paredes.bounds.size.y;
        GenerarTableroDFS();
        CrearTablero();
        SituarJugador();
    }

    void GenerarTableroDFS() 
    {
        cells = new int[number_rows, number_columns];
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

    void CrearTablero()
    {
        tablero = new SpriteRenderer[number_rows, number_columns];

        

        for (int row = 0; row < number_rows; row++)
        {
            for (int column = 0; column < number_columns; column++)
            {
                GameObject casilla = new GameObject("Casilla");
                SpriteRenderer render = casilla.AddComponent<SpriteRenderer>();
                

                if (is_wall(row, column))
                    render.sprite = paredes;

                else
                    render.sprite = pasillo;

                casilla.transform.SetParent(transform);
                casilla.transform.position = new Vector3(column * ancho, row * alto, 0);

                tablero[row, column] = render;
            }
        }
    }

  

    void SituarJugador() //el jugador solo puede aparecer en los pasillos
    {
        List<(int fila, int columna)> CasillasTransitables = new List<(int fila, int columna)>();
        for (int row = 0; row < number_rows; row++)
        {
            for (int column = 0; column < number_columns; column++) 
            {
                if (!is_wall(row, column)) 
                {
                    CasillasTransitables.Add((row, column));
                }
            }
        }

        int indice_random = UnityEngine.Random.Range(0, CasillasTransitables.Count);
        var casilla = CasillasTransitables[indice_random];

       
        jugador.transform.position = new Vector3(casilla.columna * ancho, casilla.fila * alto, -1);
     
    }

}
