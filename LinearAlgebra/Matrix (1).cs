using Statistics;

namespace LinearAlgebra;

///<summary>基本的な行列計算</summary>
public static class Matrix
{
    ///<summary>単位行列を作成</summary>
    public static double[,] Eye(int n)
    {
        var res = new double[n, n];
        for (int i = 0; i < n; i++) res[i, i] = 1.0;
        return res;
    }

    ///<summary>要素がすべて1の行列</summary>
    public static double[,] Ones(int m, int n)
    {
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = 1.0;
        return res;
    }

    ///<summary>要素がすべて1のベクトル</summary>
    public static double[] Ones(int n)
    {
        var res = new double[n];
        for (int i = 0; i < n; i++) res[i] = 1.0;
        return res;
    }

    /// <summary>一様分布で初期化された行列を生成</summary>
    public static double[,] Uniform(int m, int n, Random rand)
    {
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = rand.NextDouble();
        return res;
    }

    /// <summary>一様分布で初期化されたベクトルを生成</summary>
    public static double[] Uniform(int n, Random rand)
    {
        var res = new double[n];
        for (int i = 0; i < n; i++) res[i] = rand.NextDouble();
        return res;
    }

    /// <summary>正規分布で初期化された行列を生成</summary>
    public static double[,] Normal(int m, int n, Random rand)
    {
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = NextGaussian(rand);
        return res;
    }

    /// <summary>正規分布で初期化されたベクトルを生成</summary>
    public static double[] Normal(int n, Random rand)
    {
        var res = new double[n];
        for (int i = 0; i < n; i++) res[i] = NextGaussian(rand);
        return res;
    }

    private static double NextGaussian(Random rand)
    {
        double u1 = 1.0 - rand.NextDouble();
        double u2 = 1.0 - rand.NextDouble();
        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
    }

    ///<summary>行列をコピーする</summary>
    public static double[,] Copy(double[,] X)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var Y = new double[m, n];
        Array.Copy(X, Y, X.Length);
        return Y;
    }

    ///<summary>ベクトルをコピーする</summary>
    public static double[] Copy(double[] x)
    {
        var y = new double[x.Length];
        Array.Copy(x, y, x.Length);
        return y;
    }

    ///<summary>行列をコピーする</summary>
    public static void Copy(double[,] X, double[,] Y) => Array.Copy(X, Y, X.Length);

    ///<summary>ベクトルをコピーする</summary>
    public static void Copy(double[] x, double[] y) => Array.Copy(x, y, x.Length);

    ///<summary>転置</summary>
    public static double[,] Transpose(double[,] X)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[n, m];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[j, i] = X[i, j];
        return res;
    }

    ///<summary>行列のスカラー倍: alpha*X</summary>
    public static double[,] Scalar(double[,] X, double alpha)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = X[i, j] * alpha;
        return res;
    }

    ///<summary>ベクトルのスカラー倍: alpha*x</summary>
    public static double[] Scalar(double[] x, double alpha)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = x[i] * alpha;
        return res;
    }

    ///<summary>行列の加算: X + Y</summary>
    public static double[,] Add(double[,] X, double[,] Y)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = X[i, j] + Y[i, j];
        return res;
    }

    ///<summary>ベクトルの加算: x + y</summary>
    public static double[] Add(double[] x, double[] y)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = x[i] + y[i];
        return res;
    }

    /// <summary>行列Xの各成分にaを足す</summary>
    public static double[,] Add(double[,] X, double a)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = X[i, j] + a;
        return res;
    }

    /// <summary>ベクトルxの各成分にaを足す</summary>
    public static double[] Add(double[] x, double a)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = x[i] + a;
        return res;
    }

    ///<summary>行列の成分ごとの乗算</summary>
    public static double[,] CwiseMultiply(double[,] X, double[,] Y)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = X[i, j] * Y[i, j];
        return res;
    }

    /// <summary>ベクトルの成分ごとの乗算</summary>
    public static double[] CwiseMultiply(double[] x, double[] y)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = x[i] * y[i];
        return res;
    }

    /// <summary>行列の成分ごとの除算</summary>
    public static double[,] CwiseDivide(double[,] X, double[,] Y)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = X[i, j] / Y[i, j];
        return res;
    }

    /// <summary>ベクトルの成分ごとの除算</summary>
    public static double[] CwiseDivide(double[] x, double[] y)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = x[i] / y[i];
        return res;
    }

    ///<summary>行列の乗算: X * Y</summary>
    public static double[,] Multiply(double[,] X, double[,] Y)
    {
        int m = X.GetLength(0), k = X.GetLength(1), n = Y.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int p = 0; p < k; p++)
                for (int j = 0; j < n; j++)
                    res[i, j] += X[i, p] * Y[p, j];
        return res;
    }

    ///<summary>行列とベクトルの乗算: X * y</summary>
    public static double[] Multiply(double[,] X, double[] y)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m];
        for (int i = 0; i < m; i++)
        {
            double sum = 0.0;
            for (int j = 0; j < n; j++) sum += X[i, j] * y[j];
            res[i] = sum;
        }
        return res;
    }

    ///<summary>ベクトルと行列の乗算: x * Y</summary>
    public static double[] Multiply(double[] x, double[,] Y)
    {
        int m = Y.GetLength(0), n = Y.GetLength(1);
        var res = new double[n];
        for (int j = 0; j < n; j++)
        {
            double sum = 0.0;
            for (int i = 0; i < m; i++) sum += x[i] * Y[i, j];
            res[j] = sum;
        }
        return res;
    }

    ///<summary>内積</summary>
    public static double Inner(double[] x, double[] y)
    {
        double sum = 0.0;
        for (int i = 0; i < x.Length; i++) sum += x[i] * y[i];
        return sum;
    }

    ///<summary>外積</summary>
    public static double[,] Outer(double[] x, double[] y)
    {
        int m = x.Length, n = y.Length;
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = x[i] * y[j];
        return res;
    }

    ///<summary>行列から指定された列ベクトル取り出す: X[pos:pos+len,col]</summary>
    public static double[] GetColumn(double[,] X, int col, int pos, int len)
    {
        var res = new double[len];
        for (int i = 0; i < len; i++) res[i] = X[pos + i, col];
        return res;
    }

    ///<summary>行列の指定された列にベクトルを代入: X[pos:pos+len,col] = y</summary>
    public static void SetColumn(double[,] X, int col, int pos, double[] y)
    {
        for (int i = 0; i < y.Length; i++) X[pos + i, col] = y[i];
    }

    ///<summary>行列から指定された行ベクトル取り出す: X[row,pos:pos+len]</summary>
    public static double[] GetRow(double[,] X, int row, int pos, int len)
    {
        var res = new double[len];
        for (int j = 0; j < len; j++) res[j] = X[row, pos + j];
        return res;
    }

    ///<summary>行列の指定された行にベクトルを代入: X[row,pos:pos+len] = y</summary>
    public static void SetRow(double[,] X, int row, int pos, double[] y)
    {
        for (int j = 0; j < y.Length; j++) X[row, pos + j] = y[j];
    }

    ///<summary>ベクトルから指定された部分ベクトルを取り出す</summary>
    public static double[] GetSubvector(double[] x, int pos, int len)
    {
        var res = new double[len];
        Array.Copy(x, pos, res, 0, len);
        return res;
    }

    ///<summary>ベクトルの指定された部分に別のベクトルを代入</summary>
    public static void SetSubvector(double[] x, int pos, double[] y)
    {
        Array.Copy(y, 0, x, pos, y.Length);
    }

    ///<summary>行列の成分ごとに関数を適用</summary>
    public static double[,] CwiseFunction(double[,] X, Func<double, double> f)
    {
        int m = X.GetLength(0), n = X.GetLength(1);
        var res = new double[m, n];
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                res[i, j] = f(X[i, j]);
        return res;
    }

    ///<summary>ベクトルの成分ごとに関数を適用</summary>
    public static double[] CwiseFunction(double[] x, Func<double, double> f)
    {
        var res = new double[x.Length];
        for (int i = 0; i < x.Length; i++) res[i] = f(x[i]);
        return res;
    }
}
