using UnityEngine;
using System.Collections;

public class MenuSlider : MonoBehaviour
{
    public RectTransform contenedor;
    public RectTransform panel1;
    public RectTransform panel2;

    public float velocidad = 0.7f;
    private bool animando = false;
    private bool enPanel2 = false;

    private float ultimoAncho;

    private void Start()
    {
        Canvas.ForceUpdateCanvases();

        ConfigurarPaneles();

        ultimoAncho = contenedor.rect.width;
    }
    void ConfigurarPaneles()
    {
        panel1.anchorMin = Vector2.zero;
        panel1.anchorMax = Vector2.one;
        panel1.pivot = new Vector2(0.5f, 0.5f);
        panel1.offsetMin = Vector2.zero;
        panel1.offsetMax = Vector2.zero;

        panel2.anchorMin = Vector2.zero;
        panel2.anchorMax = Vector2.one;
        panel2.pivot = new Vector2(0.5f, 0.5f);
        panel2.offsetMin = Vector2.zero;
        panel2.offsetMax = Vector2.zero;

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

        if (enPanel2)
        {
            panel1.anchoredPosition = new Vector2(-ancho, 0);
            panel2.anchoredPosition = Vector2.zero;
        }
        else
        {
            panel1.anchoredPosition = Vector2.zero;
            panel2.anchoredPosition = new Vector2(ancho, 0);
        }
    }
    public void IrPanel2() 
    {
        if(animando||enPanel2) return;
        StartCoroutine(MoverPaneles(1));
    }
    public void VolverPanel1() 
    {
        if(animando || !enPanel2) return ;
        StartCoroutine(MoverPaneles(-1));
    }
    IEnumerator MoverPaneles(int direccion) 
    {
        animando = true;

        float ancho = contenedor.rect.width;

        Vector2 inicio1 = panel1.anchoredPosition;
        Vector2 inicio2 = panel2.anchoredPosition;

        Vector2 destino1 = inicio1 + Vector2.left*ancho*direccion;
        Vector2 destino2 = inicio2 + Vector2.left * ancho * direccion;

        float time = 0;

        while(time < velocidad) 
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time/velocidad);
            t = Mathf.SmoothStep(0, 1, t);
            panel1.anchoredPosition = Vector2.Lerp(inicio1, destino1, t);
            panel2.anchoredPosition = Vector2.Lerp(inicio2, destino2, t);
            yield return null;
        }
        panel1.anchoredPosition = destino1;
        panel2.anchoredPosition = destino2;

        enPanel2 = direccion == 1;
        animando = false;
    }
}
