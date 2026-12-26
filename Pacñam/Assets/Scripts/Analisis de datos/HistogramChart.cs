using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HistogramChart : Graphic
{
    [Header("Configuración")]
    public int bins = 10;
    public float curveThickness = 3f;

    [Header("Colores")]
    public Color histogramColor = new Color(0.3f, 0.6f, 0.9f, 0.65f);
    public Color normalCurveColor = Color.red;

    private double[] data = new double[0];

    public void SetData(double[] values)
    {
        if (values == null)
        {
            data = new double[0];
        }
        else
        {
            data = values.Where(v => !double.IsNaN(v) && !double.IsInfinity(v)).ToArray();
        }

        SetVerticesDirty();
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (data.Length < 2) return;

        Rect rect = GetPixelAdjustedRect();

        double min = data.Min();
        double max = data.Max();

        if (max <= min) return;

        double mean = data.Average();

        double variance = data.Sum(v =>(v - mean) * (v - mean)) / (data.Length - 1);

        double sd = System.Math.Sqrt(variance);

        if (sd <= 0) return;

        int numberBins = Mathf.Max(2, bins);
        double binWidth = (max - min) / numberBins;

        int[] frequencies = new int[numberBins];

        foreach (double value in data)
        {
            int index = (int)((value - min) / binWidth);

            if (index >= numberBins) index = numberBins - 1;

            frequencies[index]++;
        }

        // Densidad del histograma.
        double[] densities = new double[numberBins];

        double maxY = 0;

        for (int i = 0; i < numberBins; i++)
        {
            densities[i] = frequencies[i] /(data.Length * binWidth);

            maxY = System.Math.Max(maxY, densities[i]);
        }

        // Densidad de la distribución normal teórica.
        double[] curve = new double[101];

        for (int i = 0; i <= 100; i++)
        {
            double x = min + (max - min) * i / 100.0;

            double z = (x - mean) / sd;

            curve[i] = System.Math.Exp(-0.5 * z * z) /(sd * System.Math.Sqrt(2 * System.Math.PI));

            maxY = System.Math.Max(maxY, curve[i]);
        }

        if (maxY <= 0)return;

        // Dibujar barras.
        for (int i = 0; i < numberBins; i++)
        {
            float xMin = rect.xMin +rect.width * i / numberBins;

            float xMax = rect.xMin +rect.width * (i + 1) / numberBins;

            float barHeight = (float)(densities[i] / maxY * rect.height);

            float gap = rect.width / numberBins * 0.04f;

            AddQuad(vh,new Vector2(xMin + gap, rect.yMin),new Vector2(xMax - gap, rect.yMin + barHeight),histogramColor);
        }

        // Dibujar curva normal.
        for (int i = 0; i < 100; i++)
        {
            float x1 = rect.xMin + rect.width * i / 100f;
            float x2 = rect.xMin + rect.width * (i + 1) / 100f;

            float y1 = rect.yMin +(float)(curve[i] / maxY * rect.height);

            float y2 = rect.yMin +(float)(curve[i + 1] / maxY * rect.height);

            AddLine(vh,new Vector2(x1, y1),new Vector2(x2, y2),curveThickness,normalCurveColor);
        }
    }
    private void AddQuad(VertexHelper vh,Vector2 bottomLeft,Vector2 topRight,Color color)
    {
        int start = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = bottomLeft;
        vh.AddVert(vertex);

        vertex.position = new Vector2(topRight.x, bottomLeft.y);
        vh.AddVert(vertex);

        vertex.position = topRight;
        vh.AddVert(vertex);

        vertex.position = new Vector2(bottomLeft.x, topRight.y);
        vh.AddVert(vertex);

        vh.AddTriangle(start, start + 1, start + 2);
        vh.AddTriangle(start, start + 2, start + 3);
    }

    private void AddLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end,
        float thickness,
        Color color)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular = new Vector2(-direction.y, direction.x) * thickness * 0.5f;

        int index = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = start - perpendicular;
        vh.AddVert(vertex);

        vertex.position = start + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end - perpendicular;
        vh.AddVert(vertex);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
    
}
