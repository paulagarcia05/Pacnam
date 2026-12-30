using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Fantasma : MonoBehaviour
{
    public int idFantasma;
    public (int row, int col) previous_position;
    public (int row, int col) current_position;
    public (int row, int col) destino;

    public AStarHeuristica heuristica;


    private List<(int x, int y)> path = new List<(int x, int y)>();
    int pathIndex = 0;

    private Tablero tablero;

    public float velocidad = 3f;

    public float tiempoEntreCasillas = 0.5f;
    private float timer = 0f;

    public float intervaloRecalculo = 0.5f;
    private float timerRecalculo = 0f;

    public float intervaloReintento = 0.5f;
    private float timerReintento = 0f;
    private class Node
    {
        public (int, int) position;
        public float g;
        public float h;
        public float f;
        public Node parent;

        public Node((int, int) position, float g, float h, float f, Node parent)
        {
            this.position = position;
            this.g = g;
            this.h = h;
            this.f = f;
            this.parent = parent;
        }
    }


    public void Inicializar((int row, int col) posicionInicial, (int row, int col) posicionDestino, Tablero tablero)
    {
        current_position = posicionInicial;
        previous_position = posicionInicial;
        destino = posicionDestino;

        this.tablero = tablero;

        heuristica = gameObject.AddComponent<AStarHeuristica>();

        path = FindPath();
        pathIndex = 1;

    }


    // Update is called once per frame
    void Update()//Equivale a la función think
    {
        if (tablero == null) return; 

        timerRecalculo += Time.deltaTime;
        //recalcular el camino periodicamente 
        if (timerRecalculo >= intervaloRecalculo)
        {
            timerRecalculo = 0f;
            var nuevoDestino = tablero.ObtenerDestino(this);
            ActualizarDestino(nuevoDestino);
        }
        if (path == null || path.Count == 0 || pathIndex >= path.Count) 
        {
            // Si ya hemos llegado al destino, no necesitamos buscar
            if (current_position == destino) return;

            // Intentar encontrar un nuevo camino
            timerReintento += Time.deltaTime;

            if (timerReintento >= intervaloReintento)
            {
                timerReintento = 0f;

                path = FindPath();
                pathIndex = 1;
            }
            return;
        }

        timer += Time.deltaTime;

        if (timer >= tiempoEntreCasillas)
        {
            timer = 0f;

            //obtener la siguiente posicion
            (int x, int y) next_position = path[pathIndex];

            //actualizar posiciones
            previous_position = current_position;
            current_position = next_position;

            //mover fantasma a la siguiente casilla
            transform.position = tablero.GetWorldPosition(next_position.x, next_position.y);

            pathIndex++;

        }
    }

    private Node CreateNode((int, int) position, float g, float h, Node parent)
    {
        return new Node(position, g, h, g + h, parent);
    }

    private List<(int x, int y)> GetValidNeighbors((int x, int y) position)
    {
        List<(int x, int y)> neighbors = new List<(int x, int y)>();
        int row = position.x;
        int column = position.y;

        (int x, int y)[] directions = { (1, 0), (-1, 0), (0, 1), (0, -1) };

        foreach (var move in directions)
        {
            int new_row = row + move.x;
            int new_column = column + move.y;

            if (tablero.is_into_maze(new_row, new_column) && !tablero.is_wall(new_row, new_column) && !CasillaOcupada(new_row,new_column))
                neighbors.Add((new_row, new_column));
        }
        return neighbors;
    }

    private List<(int, int)> ReconstructPath(Node destinoNode)
    {
        List<(int, int)> path = new List<(int, int)>();

        Node current = destinoNode;

        while (current != null)
        {
            path.Add(current.position);
            current = current.parent;
        }
        path.Reverse();
        return path;
    }
    private List<(int, int)> FindPath()
    {
        Node start_node = CreateNode(current_position, 0, heuristica.get_score(current_position, destino), null);

        List<Node> open_list = new List<Node>();
        open_list.Add(start_node);
        Dictionary<(int, int), Node> open_dict = new Dictionary<(int, int), Node>();
        open_dict.Add(start_node.position, start_node);
        HashSet<(int, int)> closedSet = new HashSet<(int, int)>();

        Node current = open_list.OrderBy(n => n.f).First();

        while (open_list.Count > 0)
        {
            //Buscar el nodo con menor f
            Node currentNode = open_list[0];

            foreach (Node node in open_list)
            {
                if (node.f < currentNode.f)
                    currentNode = node;
            }
            open_list.Remove(currentNode);

            (int x, int y) currentPos = currentNode.position;
            if (currentPos == destino)
                return ReconstructPath(currentNode);

            closedSet.Add(currentPos);

            List<(int x, int y)> neighbors = GetValidNeighbors(currentPos);

            foreach ((int x, int y) neighbor in neighbors)
            {
                if (closedSet.Contains(neighbor)) continue;

                float tentative_g = currentNode.g + 1;

                if (!open_dict.ContainsKey(neighbor))
                {
                    Node neighborNode = CreateNode(neighbor, tentative_g, heuristica.get_score(neighbor, destino), currentNode);

                    open_dict.Add(neighbor, neighborNode);
                    open_list.Add(neighborNode);
                }
                else
                {
                    Node neighborNode = open_dict[neighbor];

                    if (tentative_g < neighborNode.g)
                    {
                        neighborNode.g = tentative_g;
                        neighborNode.f = tentative_g + neighborNode.h;
                        neighborNode.parent = currentNode;
                        if (!open_list.Contains(neighborNode))
                            open_list.Add(neighborNode);
                    }
                }
            }
        }
        return new List<(int, int)>();
    }

    private bool CasillaOcupada(int fila, int columna) 
    {
        Fantasma[] fantasmas = FindObjectsByType<Fantasma>(FindObjectsSortMode.None);
        foreach (Fantasma fantasma in fantasmas) 
        {
            if (fantasma == this) continue;
            if(fantasma.current_position.row == fila && fantasma.current_position.col == columna) return true;
        }
        return false;
    }

    public void ActualizarDestino((int fila, int columna) nuevoDestino)
    {
        //Si el destino no ha cambiado, no hacemos nada
        if (destino == nuevoDestino) return;
        destino = nuevoDestino;
        //recalcular el camino desde la posicion actual 
        RecalcularCamino();
        timerRecalculo = 0f;
    }
    private void RecalcularCamino() 
    {
        path = FindPath();
        pathIndex = 1;
        timer = 0f;
        timerReintento = 0f;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            HealthManager.Instance.LoseLife();
    }
}

