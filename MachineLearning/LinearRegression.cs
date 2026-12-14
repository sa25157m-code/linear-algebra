namespace MachineLearning;

using LinearAlgebra;
using static LinearAlgebra.Matrix;

///<summary>線形回帰(y = w0 + w^T x) (リッジ回帰)</summary>
public static class LinearRegression
{
    ///<summary>学習</summary>
    ///<param name="X">入力データ．(m,n)行列．各行はデータ点，各列は変数</param>
    ///<param name="y">出力値．m次元ベクトル</param>
    ///<param name="eta">正則化の重み</param>
    ///<returns>バイアス項 (double), n次元の回帰係数ベクトル (double[])</returns>
    public static (double, double[]) Fit(double[,] X, double[] y, double eta)
    {
        int m = X.GetLength(0);
        int n = X.GetLength(1);
        int dim = n + 1;

        // 先頭に 1 を並べた (m, n + 1) 行列 X_tilde を作成
        var xTilde = new double[m, dim];
        for (int i = 0; i < m; i++)
        {
            xTilde[i, 0] = 1.0;
            for (int j = 0; j < n; j++)
            {
                xTilde[i, j + 1] = X[i, j];
            }
        }

        // (X_tilde^T * X_tilde + diag(0, eta, ..., eta)) * theta = X_tilde^T * y
        var xt = Transpose(xTilde);
        var A = Multiply(xt, xTilde);
        var b = Multiply(xt, y);

        for (int k = 1; k < dim; k++)
        {
            A[k, k] += eta;
        }

        var x0 = new double[dim];
        var param = new LinearSystemParameters
        {
            Tolerance = 1e-10,
            MaxIterations = 1000
        };

        double[] theta = LinearSystem.Solve(A, b, x0, param).Solution;

        double w0 = theta[0];
        double[] w = new double[n];
        Array.Copy(theta, 1, w, 0, n);

        return (w0, w);
    }
}