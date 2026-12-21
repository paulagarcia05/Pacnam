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
    private GameObject moneda;

    public void Inicializar(bool isWall, bool hasCoin, int fila, int columna, Sprite spritePared, Sprite spritePasillo, Sprite spriteMoneda) 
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


        if (hasCoin) 
        {
            moneda = new GameObject("Moneda");
            moneda.transform.SetParent(transform);
            moneda.transform.localPosition = Vector3.zero;

            SpriteRenderer spriteMonedaRenderer = moneda.AddComponent<SpriteRenderer>();
            spriteMonedaRenderer.sprite = spriteMoneda;

            spriteMonedaRenderer.sortingOrder = 1;
        }
    }
    public bool RecogerMoneda() 
    {
        if(!hasCoin) return false;

        hasCoin = false;
        Destroy(moneda);
        return true;
    }
}
