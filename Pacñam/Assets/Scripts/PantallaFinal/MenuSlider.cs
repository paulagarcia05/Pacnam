using UnityEngine;
using System.Collections;

public class MenuSlider : MonoBehaviour
{
    public RectTransform contenedor;
    public RectTransform[] paneles;

    public float velocidad = 0.7f;
    private bool animando = false;
    private int panelActual  = 0;

    private float ultimoAncho;

    private void Start()
    {
        Canvas.ForceUpdateCanvases();

        ConfigurarPaneles();

        ultimoAncho = contenedor.rect.width;
    }
    void ConfigurarPaneles()
    {
        for(int i = 0; i< paneles.Length; i++) 
        {
            paneles[i].anchorMin = Vector2.zero;
            paneles[i].anchorMax = Vector2.one;
            paneles[i].pivot = new Vector2(0.5f, 0.5f);
            paneles[i].offsetMin = Vector2.zero;
            paneles[i].offsetMax = Vector2.zero;
        }
 
        ActualizarPosiciones();
    }
    private void Update()
    {
        float anchoActual = contenedor.rect.width;

        if (!Mathf.Approximately(anchoActual, ultimoAncho))
        {
            ultimoAncho = anchoActual;

            // Solo recolocamos si no hay animación
            if (!animando)
            {
                ActualizarPosiciones();
            }
        }
    }
    void ActualizarPosiciones()
    {
        float ancho = contenedor.rect.width;
        for(int i = 0; i<paneles.Length; i++) 
        {
            paneles[i].anchoredPosition = new Vector2((i - panelActual) * ancho, 0);
        }
    }
    public void Siguiente() 
    {
        if(animando||panelActual>= paneles.Length) return;
        StartCoroutine(MoverPaneles(1));
    }
    public void Anterior() 
    {
        if(animando || panelActual<= 0) return ;
        StartCoroutine(MoverPaneles(-1));
    }
    IEnumerator MoverPaneles(int direccion) 
    {
        animando = true;

        float ancho = contenedor.rect.width;

        Vector2[] inicios = new Vector2[paneles.Length];
        Vector2[] destinos = new Vector2[paneles.Length];
        for(int i = 0; i < paneles.Length; i++) 
        {
            inicios[i] = paneles[i].anchoredPosition;
            destinos[i] = inicios[i] + Vector2.left * ancho * direccion;
        }

        float time = 0;

        while(time < velocidad) 
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time/velocidad);
            t = Mathf.SmoothStep(0, 1, t);
            for(int i = 0; i < paneles.Length; i++) 
            {
                paneles[i].anchoredPosition = Vector2.Lerp(inicios[i], destinos[i], t);
            }
            yield return null;
        }
        for (int i = 0; i < paneles.Length; i++)
        {
            paneles[i].anchoredPosition = destinos[i];
        }

        panelActual += direccion;
        animando = false;
    }
}
