using UnityEngine;

public class Casilla : MonoBehaviour
{
    public int fila;
    public int columna;

    public bool isWall;
    public bool isOccupied;
    public bool hasCoin;

    public float ancho;
    public float alto;

    SpriteRenderer sprite;

    public void Inicializar(bool isWall, bool hasCoin, int fila, int columna, Sprite spritePared, Sprite spritePasillo) 
    {
        this.isWall = isWall;
        this.hasCoin = hasCoin;
        this.isOccupied = false;

        this.fila = fila;
        this.columna = columna;

        sprite = gameObject.AddComponent<SpriteRenderer>();

        if (isWall)
            sprite.sprite = spritePared;
        else
            sprite.sprite = spritePasillo;

        //Obtener el tamaño del sprite
        ancho = sprite.sprite.bounds.size.x; //el sprite de la componente spriteRenderer
        alto = sprite.sprite.bounds.size.y;

    }
}
