namespace LinearAlgebra;

public static class Eigenvector
{
    /// <summary>
    /// 対称行列 A の最大固有値と、それに対応する単位固有ベクトルをべき乗法で求める
    /// </summary>
    public static (double Eigenvalue, double[] Eigenvector) Solve(double[,] A, int maxIterations = 1000, double tol = 1e-10)
    {
        int n = A.GetLength(0);
        var rand = new Random(42);
        var x = new double[n];

        double norm = 0.0;
        for (int i = 0; i < n; i++)
        {
            x[i] = rand.NextDouble() + 0.1;
            norm += x[i] * x[i];
        }
        norm = Math.Sqrt(norm);
        for (int i = 0; i < n; i++)
        {
            x[i] /= norm;
        }

        double lambda = 0.0;

        for (int iter = 0; iter < maxIterations; iter++)
        {
            // y = A * x
            var y = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < n; j++)
                {
                    sum += A[i, j] * x[j];
                }
                y[i] = sum;
            }

            // y のノルムを計算
            double yNorm = 0.0;
            for (int i = 0; i < n; i++)
            {
                yNorm += y[i] * y[i];
            }
            yNorm = Math.Sqrt(yNorm);

            if (yNorm < 1e-15)
            {
                return (0.0, new double[n]);
            }

            // 次の単位ベクトル xNext = y / ||y||
            var xNext = new double[n];
            for (int i = 0; i < n; i++)
            {
                xNext[i] = y[i] / yNorm;
            }

            // レイリー商 xNext^T * A * xNext で固有値を計算
            var AxNext = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < n; j++)
                {
                    sum += A[i, j] * xNext[j];
                }
                AxNext[i] = sum;
            }

            double nextLambda = 0.0;
            double diff = 0.0;
            for (int i = 0; i < n; i++)
            {
                nextLambda += xNext[i] * AxNext[i];
                double d = xNext[i] - x[i];
                diff += d * d;
            }

            x = xNext;
            lambda = nextLambda;

            if (Math.Sqrt(diff) < tol)
            {
                break;
            }
        }

        return (lambda, x);
    }
}