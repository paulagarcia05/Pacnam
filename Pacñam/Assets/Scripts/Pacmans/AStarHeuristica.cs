using System.IO.Hashing;
using UnityEngine;

public class AStarHeuristica : MonoBehaviour
{
    public float get_score((int row, int col) posicion, (int row, int col) destino) 
    {
        //distancia manhattan
        return Mathf.Abs(destino.row - posicion.row) + Mathf.Abs(destino.col - posicion.col);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
      
}
