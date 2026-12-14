namespace MachineLearning.Tests;

using static LinearAlgebra.Matrix;
using MachineLearning;
using ScottPlot;

[TestClass]
public class LinearRegressionTest
{
    readonly Random rand = new();

    [TestMethod]
    public void Test()
    {
        int m = 100;
        int n = 3;
        double[] sol_w = [5.0, 10.0, 0.0];
        double sol_w0 = 11.0;
        var X = new double[m, n];

        var x = Uniform(m, rand);
        x = Scalar(x, 2.0);
        x = Add(x, -1.0);
        Array.Sort(x);
        for (int i = 0; i < m; i++)
        {
            X[i, 0] = x[i];
            X[i, 1] = x[i] * x[i];
            X[i, 2] = x[i] * x[i] * x[i];
        }

        var y = Multiply(X, sol_w);
        y = Add(y, sol_w0);
        y = Add(y, Scalar(Normal(m, rand), 0.5));

        var (w0, w) = LinearRegression.Fit(X, y, 1e-1);

        var dataX = Enumerable.Range(0, m).Select(i => X[i, 0]).ToArray();
        var dataY = y;
        var dataYPred = Enumerable.Range(0, m).Select(i => w0 + X[i, 0] * w[0] + X[i, 1] * w[1]).ToArray();
        var plt = new Plot();
        var scData = plt.Add.Scatter(dataX, dataY);
        scData.LineWidth = 0;
        var scPred = plt.Add.Scatter(dataX, dataYPred);
        scPred.MarkerSize = 0;
        scPred.Color = Colors.Black;
        plt.SavePng("../../../../LinearRegressionTest.png", 800, 600);

        for (int i = 0; i < n - 1; i++)
        {
            Assert.AreEqual(1.0, w[i] / sol_w[i], 1e-1);
        }
        Assert.AreEqual(0.0, w[n - 1], 1e-0);
        Assert.AreEqual(1.0, w0 / sol_w0, 1e-1);
    }
}