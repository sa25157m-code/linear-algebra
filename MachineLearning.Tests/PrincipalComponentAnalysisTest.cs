namespace MachineLearning.Tests;

using static LinearAlgebra.Matrix;
using MachineLearning;
using ScottPlot;

[TestClass]
public class PrincipalComponentAnalysisTest
{
    readonly Random rand = new();

    [TestMethod]
    public void Test()
    {
        int m = 2000;
        int n = 2;

        double[,] UU = { { 1 / Math.Sqrt(2), -1 / Math.Sqrt(2) }, { 1 / Math.Sqrt(2), 1 / Math.Sqrt(2) } };
        double[] LLam = [10, 1];
        double[] bb = [5, -2];

        var X = new double[m, n];
        for (int i = 0; i < m; i++)
        {
            var z = CwiseMultiply(Normal(n, rand), CwiseFunction(LLam, Math.Sqrt));
            SetRow(X, i, 0, Add(Multiply(UU, z), bb));
        }

        var (U, Lam, b) = PrincipalComponentAnalysis.Fit(X);

        var plt = new Plot();
        var x0 = Enumerable.Range(0, m).Select(i => X[i, 0]).ToArray();
        var y0 = Enumerable.Range(0, m).Select(i => X[i, 1]).ToArray();
        var scData = plt.Add.Scatter(x0, y0);
        scData.LineWidth = 0;
        scData.MarkerShape = MarkerShape.FilledCircle;
        var scU0 = plt.Add.Scatter(
            new double[] { b[0] + Math.Sqrt(Lam[0] / (m - 1)) * U[0, 0], b[0] - Math.Sqrt(Lam[0] / (m - 1)) * U[0, 0] },
            new double[] { b[1] + Math.Sqrt(Lam[0] / (m - 1)) * U[1, 0], b[1] - Math.Sqrt(Lam[0] / (m - 1)) * U[1, 0] });
        scU0.MarkerSize = 0;
        scU0.LineWidth = 5;
        var scU1 = plt.Add.Scatter(
            new double[] { b[0] + Math.Sqrt(Lam[1] / (m - 1)) * U[0, 1], b[0] - Math.Sqrt(Lam[1] / (m - 1)) * U[0, 1] },
            new double[] { b[1] + Math.Sqrt(Lam[1] / (m - 1)) * U[1, 1], b[1] - Math.Sqrt(Lam[1] / (m - 1)) * U[1, 1] });
        scU1.MarkerSize = 0;
        scU1.LineWidth = 5;
        plt.Axes.SquareUnits();
        plt.SavePng("../../../../PrincipalComponentAnalysisTest.png", 800, 600);
        
        for (int i = 0; i < n; i++)
        {
            Assert.AreEqual(1, Lam[i] / (m - 1) / LLam[i], 1e-1);
        }

        for (int i = 0; i < n; i++)
        {
            Assert.AreEqual(1, b[i] / bb[i], 1e-1);
        }

        for (int i = 0; i < n; i++)
        {
            var u = GetColumn(U, i, 0, n);
            if(u[i] < 0)
            {
                u = Scalar(u, -1.0);
            }
            for(int j = 0; j < n; j++)
            {
                Assert.AreEqual(1, u[j] / UU[j, i], 1e-1);
            }
        }
    }
}