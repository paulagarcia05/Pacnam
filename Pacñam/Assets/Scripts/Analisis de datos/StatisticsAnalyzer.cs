using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using TMPro;

public class StatisticsAnalyzer : MonoBehaviour
{
    public TMP_Text statisticsTextMonedas;
    public TMP_Text statisticsTextMovimientos;
    public TMP_Text statisticsTextTiempo;
    private const double ALPHA = 0.05;
    public HistogramChart graficaMonedas;
    public HistogramChart graficaMovimientos;
    public HistogramChart graficaTiempo;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MostrarEstadisticas();
    }

    public void MostrarEstadisticas() 
    {
        List<GameRecord> records = RankingManager.GetAllRecords();

        if (records.Count == 0)
        {
            statisticsTextMonedas.text = "No hay partidas guardadas";
            statisticsTextMovimientos.text = "No hay partidas guardadas";
            statisticsTextTiempo.text = "No hay partidas guardadas";
            return;
        }

        // Mostrar las tres gráficas
        MostrarGraficaMonedas();
        MostrarGraficaMovimientos();
        MostrarGraficaTiempo();

        // MONEDAS
        double[] coins = records.Select(r => (double)r.coins).ToArray();
        StringBuilder outputMonedas = new StringBuilder();
        AnalizarMetrica(outputMonedas, "Monedas", coins);

        // MOVIMIENTOS
        double[] movements = records.Select(r => (double)r.movements).ToArray();
        StringBuilder outputMovimientos = new StringBuilder();
        AnalizarMetrica(outputMovimientos, "Movimientos", movements);


        // TIEMPO
        double[] time = records.Select(r => (double)r.time).ToArray();
        StringBuilder outputTiempo = new StringBuilder();
        AnalizarMetrica(outputTiempo, "Tiempo (s)", time);

        // Asignar resultados a cada pantalla
        statisticsTextMonedas.text = outputMonedas.ToString();
        statisticsTextMovimientos.text = outputMovimientos.ToString();
        statisticsTextTiempo.text = outputTiempo.ToString();
    }

    public void AnalizarMetrica(StringBuilder output, string nombre, double[] values) 
    {
        if (values.Length == 0) return;

        double media = values.Average();

        double low = Percentile(values, 0.10);
        double high = Percentile(values, 0.90);

        output.AppendLine();
        output.AppendLine("Metrica: " + nombre);

        output.AppendLine("Media: " + media.ToString("F2"));

        output.AppendLine("Rango 80%: [" + low.ToString("F2") + ", " + high.ToString("F2") + "]");

        //Comprobar normalidad 
        if (values.Length < 3)
        {
            output.AppendLine("No hay suficientes datos para comrpobar la normalidad");
        }
        else if (values.Distinct().Count() == 1)
        {
            output.AppendLine("Todos los valores son iguales");
        }
        else if (values.Length > 5000)
        {
            output.AppendLine("Demasiados datos para este test(maximo 5000");
        }
        else
        {
            try
            {

                double W;
                double p;
                ShapiroWilk.Calculate(values, out W, out p);

                output.AppendLine("Shapirot-Wilk W: " + W.ToString("E4"));
                output.AppendLine("p-value: " + p.ToString("E4"));

                if (p > ALPHA) { output.AppendLine("Distribución compatible con la normalidad"); }
                else { output.AppendLine("\nSe rechaza la hipótesis de normalidad."); }

            }
            catch (Exception e) 
            {
                output.AppendLine("Error al comprobar normalidad: " + e.Message);
            }
        }
    }

    // Percentil con interpolación lineal,
    // equivalente al método por defecto de pandas.
    private double Percentile(double[] values, double percentile)
    {
        double[] sortedValues = values.OrderBy(v => v).ToArray();

        double index = percentile * (sortedValues.Length - 1);

        int lowerIndex = (int)Math.Floor(index);
        int upperIndex = (int)Math.Ceiling(index);

        if (lowerIndex == upperIndex)
            return sortedValues[lowerIndex];

        double fraction = index - lowerIndex;

        return sortedValues[lowerIndex] + (sortedValues[upperIndex] - sortedValues[lowerIndex]) * fraction;
    }

    /// <summary>
    /// MOSTRAR GRAFICAS
    /// </summary>
    public void MostrarGraficaMonedas() 
    {
        List<GameRecord> records = RankingManager.GetAllRecords();

        double[] coins = records.Select(r => (double)r.coins).ToArray();

        if(coins.Length < 2) 
        {
            Debug.Log("No hay suficientes datos para mostrar la gráfica.");
            return;
        }
        graficaMonedas.SetTitle("Distribución de MONEDAS");
        graficaMonedas.SetData(coins);
    }

    public void MostrarGraficaMovimientos()
    {
        List<GameRecord> records = RankingManager.GetAllRecords();

        double[] moves = records.Select(r => (double)r.movements).ToArray();

        if (moves.Length < 2)
        {
            Debug.Log("No hay suficientes datos para mostrar la gráfica.");
            return;
        }
        graficaMovimientos.SetTitle("Distribución de MOVIMIENTOS");
        graficaMovimientos.SetData(moves);//luego se tiene que cambiar a la grafica correspondiente 
    }

    public void MostrarGraficaTiempo()
    {
        List<GameRecord> records = RankingManager.GetAllRecords();

        double[] times = records.Select(r => (double)r.time).ToArray();

        if (times.Length < 2)
        {
            Debug.Log("No hay suficientes datos para mostrar la gráfica.");
            return;
        }
        graficaTiempo.SetTitle("Distribución de TIEMPO");
        graficaTiempo.SetData(times); //luego se tiene que cambiar a la grafica correspondiente 
    }
}
