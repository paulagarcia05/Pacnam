using System.Collections;
using UnityEngine;

public class MovimientoIntro : MonoBehaviour
{

    [Header("Personajes")]
    public RectTransform pacman;
    public RectTransform[] fantasmas;

    [Header("Movimiento")]
    public float velocidad = 200f;
    public float distanciaEntrePersonajes = 100f;
    
    [Header("Posición final")]
    public float posicionFinalX = 600f;

    private void Start()
    {
        StartCoroutine(MoverPersonajes());
    }
    IEnumerator MoverPersonajes() 
    {
        for (int i = 0; i< fantasmas.Length; i++) 
        {
            fantasmas[i].anchoredPosition = pacman.anchoredPosition + Vector2.left * distanciaEntrePersonajes * (i + 1);
        }

        while(pacman.anchoredPosition.x < posicionFinalX) 
        {
            float movimiento = velocidad + Time.deltaTime;
            pacman.anchoredPosition += Vector2.right * movimiento;
            foreach(RectTransform fantasma in fantasmas) 
            {
                fantasma.anchoredPosition += Vector2.right * movimiento;
            }
            yield return null;
        }
    }
}
