
using System;
using System.Linq;

public static class ShapiroWilk
{
    // Coeficientes del algoritmo AS R94 (Royston).
    private static readonly double[] C1 =
    {
        0.0, 0.221157, -0.147981, -2.07119,
        4.434685, -2.706056
    };

    private static readonly double[] C2 =
    {
        0.0, 0.042981, -0.293762, -1.752461,
        5.682633, -3.582633
    };

    private static readonly double[] C3 =
    {
        0.544, -0.39978, 0.025054, -6.714e-4
    };

    private static readonly double[] C4 =
    {
        1.3822, -0.77857, 0.062767, -0.0020322
    };

    private static readonly double[] C5 =
    {
        -1.5861, -0.31082, -0.083751, 0.0038915
    };

    private static readonly double[] C6 =
    {
        -0.4803, -0.082676, 0.0030302
    };

    private static readonly double[] G =
    {
        -2.273, 0.459
    };

    public static void Calculate(
        double[] values,
        out double W,
        out double pValue)
    {
        if (values == null || values.Length < 3 || values.Length > 5000)
            throw new ArgumentException("El tamaño debe estar entre 3 y 5000.");

        double[] x = values.OrderBy(v => v).ToArray();

        if (x.Any(v => double.IsNaN(v) || double.IsInfinity(v)))
            throw new ArgumentException("Los datos contienen valores no válidos.");

        int n = x.Length;
        int half = n / 2;

        double range = x[n - 1] - x[0];

        if (range <= 0)
            throw new ArgumentException("Todos los valores son iguales.");

        double[] a = new double[half + 1];

        // Generar coeficientes de Shapiro-Wilk.
        if (n == 3)
        {
            a[1] = Math.Sqrt(0.5);
        }
        else
        {
            double sum = 0;

            for (int i = 1; i <= half; i++)
            {
                a[i] = NormalQuantile(
                    (i - 0.375) / (n + 0.25));

                sum += a[i] * a[i];
            }

            sum *= 2.0;

            double norm = Math.Sqrt(sum);
            double rsn = 1.0 / Math.Sqrt(n);

            double a1 = Poly(C1, rsn) - a[1] / norm;

            double a2 = 0;
            int first;

            double factor;

            if (n > 5)
            {
                a2 = -a[2] / norm + Poly(C2, rsn);

                factor = Math.Sqrt(
                    (sum - 2 * a[1] * a[1] - 2 * a[2] * a[2]) /
                    (1 - 2 * a1 * a1 - 2 * a2 * a2));

                first = 3;
                a[2] = a2;
            }
            else
            {
                factor = Math.Sqrt(
                    (sum - 2 * a[1] * a[1]) /
                    (1 - 2 * a1 * a1));

                first = 2;
            }

            a[1] = a1;

            for (int i = first; i <= half; i++)
                a[i] /= -factor;
        }

        // Calcular W.
        double mean = x.Average();
        double denominator = 0;
        double numerator = 0;

        for (int i = 0; i < n; i++)
        {
            double deviation = x[i] - mean;
            denominator += deviation * deviation;

            if (i < half)
                numerator -= a[half - i] * x[i];
            else if (i >= n - half)
                numerator += a[i - (n - half) + 1] * x[i];
        }

        W = numerator * numerator / denominator;
        W = Math.Max(0, Math.Min(1, W));

        // Calcular p-value.
        if (n == 3)
        {
            pValue = (6.0 / Math.PI) *
                (Math.Asin(Math.Sqrt(W)) -
                Math.Asin(Math.Sqrt(0.75)));

            pValue = Math.Max(0, Math.Min(1, pValue));
            return;
        }

        double w1 = 1.0 - W;

        if (w1 <= 0)
        {
            pValue = 1.0;
            return;
        }

        double y = Math.Log(w1);
        double m;
        double s;

        if (n <= 11)
        {
            double gamma = Poly(G, n);

            if (y >= gamma)
            {
                pValue = 0;
                return;
            }

            y = -Math.Log(gamma - y);

            m = Poly(C3, n);
            s = Math.Exp(Poly(C4, n));
        }
        else
        {
            double logN = Math.Log(n);

            m = Poly(C5, logN);
            s = Math.Exp(Poly(C6, logN));
        }

        double z = (y - m) / s;

        // Cola superior de la distribución normal.
        pValue = NormalSurvival(z);
        pValue = Math.Max(0, Math.Min(1, pValue));
    }

    private static double Poly(double[] coefficients, double x)
    {
        double result = coefficients[coefficients.Length - 1];

        for (int i = coefficients.Length - 2; i >= 0; i--)
            result = result * x + coefficients[i];

        return result;
    }

    // Aproximación inversa de la distribución normal estándar.
    private static double NormalQuantile(double p)
    {
        double[] a =
        {
            -39.6968302866538, 220.946098424521,
            -275.928510446969, 138.357751867269,
            -30.6647980661472, 2.50662827745924
        };

        double[] b =
        {
            -54.4760987982241, 161.585836858041,
            -155.698979859887, 66.8013118877197,
            -13.2806815528857
        };

        double[] c =
        {
            -0.00778489400243029, -0.322396458041136,
            -2.40075827716184, -2.54973253934373,
            4.37466414146497, 2.93816398269878
        };

        double[] d =
        {
            0.00778469570904146, 0.32246712907004,
            2.445134137143, 3.75440866190742
        };

        if (p <= 0 || p >= 1)
            throw new ArgumentException("Probabilidad fuera de rango.");

        const double low = 0.02425;
        const double high = 1.0 - low;

        if (p < low)
        {
            double q = Math.Sqrt(-2 * Math.Log(p));

            return (((((c[0] * q + c[1]) * q + c[2]) * q +
                c[3]) * q + c[4]) * q + c[5]) /
                ((((d[0] * q + d[1]) * q + d[2]) * q +
                d[3]) * q + 1);
        }

        if (p > high)
        {
            double q = Math.Sqrt(-2 * Math.Log(1 - p));

            return -(((((c[0] * q + c[1]) * q + c[2]) * q +
                c[3]) * q + c[4]) * q + c[5]) /
                ((((d[0] * q + d[1]) * q + d[2]) * q +
                d[3]) * q + 1);
        }

        double r = p - 0.5;
        double r2 = r * r;

        return (((((a[0] * r2 + a[1]) * r2 + a[2]) * r2 +
            a[3]) * r2 + a[4]) * r2 + a[5]) * r /
            (((((b[0] * r2 + b[1]) * r2 + b[2]) * r2 +
            b[3]) * r2 + b[4]) * r2 + 1);
    }

    // Función de supervivencia: P(Z > z).
    private static double NormalSurvival(double z)
    {
        double t = 1.0 / (1.0 + 0.2316419 * Math.Abs(z));

        double density = 0.3989422804014327 *
            Math.Exp(-z * z / 2.0);

        double tail = density * t *
            (0.319381530 + t * (-0.356563782 +
            t * (1.781477937 + t * (-1.821255978 +
            t * 1.330274429))));

        return z >= 0 ? tail : 1.0 - tail;
    }
}

