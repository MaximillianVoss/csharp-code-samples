using CodeSamples.Numerics;

var tests = new (string Name, Action Run)[]
{
    ("Evaluate uses Horner's method", () =>
        AssertClose(3.0, PolynomialAlgorithms.Evaluate([2.0, -3.0, 1.0], 2.0))),
    ("Synthetic division returns quotient and remainder", () =>
    {
        var result = PolynomialAlgorithms.SyntheticDivide([1.0, -6.0, 11.0, -6.0], 2.0);
        AssertSequence([1.0, -4.0, 3.0], result.Quotient);
        AssertClose(0.0, result.Remainder);
    }),
    ("Bisection finds square root of two", () =>
    {
        var result = PolynomialAlgorithms.FindRootByBisection([1.0, 0.0, -2.0], 1.0, 2.0);
        AssertClose(Math.Sqrt(2.0), result.Root, 1e-9);
        AssertTrue(Math.Abs(result.FunctionValue) <= 1e-10, "Residual exceeds tolerance.");
        AssertTrue(result.Iterations > 0, "Expected at least one iteration.");
    }),
    ("Bisection accepts a root at an interval endpoint", () =>
    {
        var result = PolynomialAlgorithms.FindRootByBisection([1.0, -2.0], 2.0, 4.0);
        AssertClose(2.0, result.Root);
        AssertTrue(result.Iterations == 0, "Endpoint root must not consume iterations.");
    }),
    ("Bisection rejects an interval without a sign change", () =>
        AssertThrows<ArgumentException>(() =>
            PolynomialAlgorithms.FindRootByBisection([1.0, 0.0, 1.0], -1.0, 1.0))),
    ("Bisection validates tolerance and iteration limit", () =>
    {
        AssertThrows<ArgumentOutOfRangeException>(() =>
            PolynomialAlgorithms.FindRootByBisection([1.0, -1.0], 0.0, 2.0, 0.0));
        AssertThrows<ArgumentOutOfRangeException>(() =>
            PolynomialAlgorithms.FindRootByBisection([1.0, -1.0], 0.0, 2.0, 1e-10, 0));
    }),
    ("Bisection reports exhausted iterations", () =>
        AssertThrows<InvalidOperationException>(() =>
            PolynomialAlgorithms.FindRootByBisection([1.0, 0.0, -2.0], 1.0, 2.0, 1e-30, 1))),
    ("Polynomial multiplication does not mutate inputs", () =>
    {
        var left = new[] { 1.0, 1.0 };
        var right = new[] { 1.0, -1.0 };
        AssertSequence([1.0, 0.0, -1.0], PolynomialAlgorithms.Multiply(left, right));
        AssertSequence([1.0, 1.0], left);
        AssertSequence([1.0, -1.0], right);
    }),
    ("Algorithms reject missing or non-finite coefficients", () =>
    {
        AssertThrows<ArgumentException>(() => PolynomialAlgorithms.Evaluate([], 1.0));
        AssertThrows<ArgumentException>(() => PolynomialAlgorithms.Evaluate([1.0, double.NaN], 1.0));
        AssertThrows<ArgumentOutOfRangeException>(() => PolynomialAlgorithms.Evaluate([1.0], double.PositiveInfinity));
    })
};

var failures = new List<string>();
foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception exception)
    {
        failures.Add($"FAIL {test.Name}: {exception.Message}");
    }
}

foreach (var failure in failures)
{
    Console.Error.WriteLine(failure);
}

Console.WriteLine($"{tests.Length - failures.Count}/{tests.Length} tests passed.");
return failures.Count == 0 ? 0 : 1;

static void AssertClose(double expected, double actual, double tolerance = 1e-12)
{
    if (!double.IsFinite(actual) || Math.Abs(expected - actual) > tolerance)
    {
        throw new InvalidOperationException($"Expected {expected:R}, got {actual:R}.");
    }
}

static void AssertSequence(IReadOnlyList<double> expected, IReadOnlyList<double> actual)
{
    if (expected.Count != actual.Count)
    {
        throw new InvalidOperationException($"Expected {expected.Count} items, got {actual.Count}.");
    }

    for (var index = 0; index < expected.Count; index++)
    {
        AssertClose(expected[index], actual[index]);
    }
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertThrows<TException>(Action action)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}
