using System;
using System.Linq;
using UnityEngine;
using XCharts.Runtime;

[RequireComponent(typeof(LineChart))]
public class HistogramChart : MonoBehaviour
{
    [Header("Configuración")]
    public int bins = 10;
    [Header("Opciones")]
    public bool showNormalCurve = true;
    public string chartTitle = "Histograma";

    private LineChart chart;


    private void Awake()
    {
        chart = GetComponent<LineChart>();
        ConfigureChart();
    }
    private void ConfigureChart() 
    {
        // Tooltip
        var tooltip = chart.EnsureChartComponent<Tooltip>();
        tooltip.show = true;

        // Leyenda
        var legend = chart.EnsureChartComponent<Legend>();
        legend.show = true;

        // Eje X
        var xAxis = chart.EnsureChartComponent<XAxis>();
        xAxis.show = true;
        xAxis.type = Axis.AxisType.Category;
        xAxis.boundaryGap = true;

        // Eje Y
        var yAxis = chart.EnsureChartComponent<YAxis>();
        yAxis.show = true;
        yAxis.type = Axis.AxisType.Value;
    }
    
    
    public void SetData(double[] values) 
    {
        if (chart == null) GetComponent<LineChart>();

        if (values == null) return;

        double[] data = values.Where(v => !double.IsNaN(v) && !double.IsInfinity(v)).ToArray();
        if(data.Length == 0)return;

        //calcular limites
        double min = data.Min();
        double max = data.Max();
        if (max == min)
        {
            min -= 0.5;
            max += 0.5;
        }

        // Calcular media y desviación típica
        double mean = data.Average();

        double variance = data.Sum(v => (v - mean) * (v - mean)) / data.Length;
        double sd = Math.Sqrt(variance);

        // Calcular intervalos
        int numberBins = Mathf.Max(2, bins);
        double binWidth = (max - min) / numberBins;

        int[] frequencies = new int[numberBins];
        foreach(double value in data) 
        {
            int index = (int)((value - min) / binWidth);

            if (index >= numberBins)
                index = numberBins - 1;

            frequencies[index]++;
        }

        // Limpiar gráfico anterior
        chart.RemoveData();

        // Crear serie de barras
        chart.AddSerie<Bar>("Frecuencia");

        // Crear serie de línea
        if (showNormalCurve)
            chart.AddSerie<Line>("Distribución normal");

        // Añadir intervalos y frecuencias
        for (int i = 0; i < numberBins; i++)
        {
            double lower = min + i * binWidth;
            double upper = lower + binWidth;

            string interval =$"{lower:F2} - {upper:F2}";

            // Etiqueta del eje X
            chart.AddXAxisData(interval);

            // Frecuencia del intervalo
            chart.AddData(0, frequencies[i]);

            // Curva normal
            if (showNormalCurve)
            {
                double expectedFrequency = 0;

                if (sd > 0)
                {
                    double center = (lower + upper) / 2.0;

                    double z = (center - mean) / sd;

                    double density = Math.Exp(-0.5 * z * z) /(sd * Math.Sqrt(2 * Math.PI));

                    expectedFrequency =density * data.Length * binWidth;
                }
                chart.AddData(1, expectedFrequency);
            }
        }
    }

    public void SetTitle(string newTitle)
    {
        chartTitle = newTitle;

        if (chart == null)
            chart = GetComponent<LineChart>();

        var title = chart.EnsureChartComponent<Title>();
        title.show = true;
        title.text = chartTitle;
    }

}
