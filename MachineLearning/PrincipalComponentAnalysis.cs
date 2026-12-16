namespace MachineLearning;

using LinearAlgebra;
using static LinearAlgebra.Matrix;

///<summary>主成分分析</summary>
public static class PrincipalComponentAnalysis
{
    public static (double[,], double[], double[]) Fit(double[,] X)
    {
        return Fit(X, X.GetLength(1));
    }

    ///<summary>主成分分析の実行．(X-\mu)^T(X-\mu)を固有値分解する</summary>
    ///<param name="X">データ．(m,n)行列．各行が各データ点に対応</param>
    ///<param name="k">主軸の数</param>
    ///<returns>主軸を横に並べた行列 (double[,], サイズ(n,k))．固有値を並べたベクトル (double[], サイズk)．データの平均ベクトル (double[], サイズn)</returns>
    public static (double[,], double[], double[]) Fit(double[,] X, int k)
    {
        int m = X.GetLength(0);
        int n = X.GetLength(1);

        // 1. 平均ベクトル mean を計算
        var mean = new double[n];
        for (int i = 0; i < m; i++)
        {
            mean = Add(mean, GetRow(X, i, 0, n));
        }
        mean = Scalar(mean, 1.0 / m);

        // 2. 中心化行列 X_tilde を作成
        var X_tilde = new double[m, n];
        for (int i = 0; i < m; i++)
        {
            var centeredRow = Add(GetRow(X, i, 0, n), Scalar(mean, -1.0));
            SetRow(X_tilde, i, 0, centeredRow);
        }

        // 3. A = X_tilde^T * X_tilde を計算
        var A = Multiply(Transpose(X_tilde), X_tilde);

        // 4. 固有値・固有ベクトルを k 個求める
        var U = new double[n, k];
        var eigenvalues = new double[k];

        for (int j = 0; j < k; j++)
        {
            var (lambda, u) = Eigenvector.Solve(A);
            eigenvalues[j] = lambda;
            SetColumn(U, j, 0, u);

            // A <- A - lambda * u * u^T
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    A[r, c] -= lambda * u[r] * u[c];
                }
            }
        }

        return (U, eigenvalues, mean);
    }
}