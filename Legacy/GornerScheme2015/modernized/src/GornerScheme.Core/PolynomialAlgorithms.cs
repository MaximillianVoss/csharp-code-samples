namespace CodeSamples.Numerics;

/// <summary>
/// Result of dividing a polynomial by <c>x - root</c>.
/// </summary>
public readonly record struct SyntheticDivisionResult(
    IReadOnlyList<double> Quotient,
    double Remainder);

/// <summary>
/// A root approximation together with its residual and iteration count.
/// </summary>
public readonly record struct RootResult(
    double Root,
    double FunctionValue,
    int Iterations);

/// <summary>
/// Algorithms for polynomials whose coefficients are ordered from the highest
/// degree to the constant term.
/// </summary>
public static class PolynomialAlgorithms
{
    public static double Evaluate(IReadOnlyList<double> coefficients, double x)
    {
        ValidateCoefficients(coefficients);
        ValidateFinite(x, nameof(x));

        var value = coefficients[0];
        for (var index = 1; index < coefficients.Count; index++)
        {
            value = (value * x) + coefficients[index];
            if (!double.IsFinite(value))
            {
                throw new ArithmeticException("Polynomial evaluation produced a non-finite value.");
            }
        }

        return value;
    }

    public static SyntheticDivisionResult SyntheticDivide(
        IReadOnlyList<double> coefficients,
        double root)
    {
        ValidateCoefficients(coefficients);
        ValidateFinite(root, nameof(root));

        var quotient = new double[Math.Max(0, coefficients.Count - 1)];
        var accumulated = coefficients[0];

        for (var index = 1; index < coefficients.Count; index++)
        {
            quotient[index - 1] = accumulated;
            accumulated = (accumulated * root) + coefficients[index];
            if (!double.IsFinite(accumulated))
            {
                throw new ArithmeticException("Synthetic division produced a non-finite value.");
            }
        }

        return new SyntheticDivisionResult(quotient, accumulated);
    }

    public static double[] Multiply(
        IReadOnlyList<double> left,
        IReadOnlyList<double> right)
    {
        ValidateCoefficients(left, nameof(left));
        ValidateCoefficients(right, nameof(right));

        var result = new double[left.Count + right.Count - 1];
        for (var leftIndex = 0; leftIndex < left.Count; leftIndex++)
        {
            for (var rightIndex = 0; rightIndex < right.Count; rightIndex++)
            {
                var resultIndex = leftIndex + rightIndex;
                result[resultIndex] += left[leftIndex] * right[rightIndex];
                if (!double.IsFinite(result[resultIndex]))
                {
                    throw new ArithmeticException("Polynomial multiplication produced a non-finite value.");
                }
            }
        }

        return result;
    }

    public static RootResult FindRootByBisection(
        IReadOnlyList<double> coefficients,
        double lowerBound,
        double upperBound,
        double tolerance = 1e-10,
        int maxIterations = 256)
    {
        ValidateCoefficients(coefficients);
        ValidateFinite(lowerBound, nameof(lowerBound));
        ValidateFinite(upperBound, nameof(upperBound));
        ValidateFinite(tolerance, nameof(tolerance));

        if (lowerBound >= upperBound)
        {
            throw new ArgumentException("The lower bound must be less than the upper bound.");
        }

        if (tolerance <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance must be positive.");
        }

        if (maxIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Iteration limit must be positive.");
        }

        var lowerValue = Evaluate(coefficients, lowerBound);
        var upperValue = Evaluate(coefficients, upperBound);

        if (Math.Abs(lowerValue) <= tolerance)
        {
            return new RootResult(lowerBound, lowerValue, 0);
        }

        if (Math.Abs(upperValue) <= tolerance)
        {
            return new RootResult(upperBound, upperValue, 0);
        }

        if (HaveSameSign(lowerValue, upperValue))
        {
            throw new ArgumentException(
                "The polynomial must have opposite signs at the interval boundaries.");
        }

        for (var iteration = 1; iteration <= maxIterations; iteration++)
        {
            var midpoint = lowerBound + ((upperBound - lowerBound) / 2.0);
            var midpointValue = Evaluate(coefficients, midpoint);

            if (Math.Abs(midpointValue) <= tolerance ||
                (upperBound - lowerBound) / 2.0 <= tolerance ||
                midpoint == lowerBound ||
                midpoint == upperBound)
            {
                return new RootResult(midpoint, midpointValue, iteration);
            }

            if (HaveSameSign(lowerValue, midpointValue))
            {
                lowerBound = midpoint;
                lowerValue = midpointValue;
            }
            else
            {
                upperBound = midpoint;
                upperValue = midpointValue;
            }
        }

        throw new InvalidOperationException(
            $"Bisection did not converge within {maxIterations} iterations.");
    }

    private static bool HaveSameSign(double left, double right) =>
        (left < 0.0 && right < 0.0) || (left > 0.0 && right > 0.0);

    private static void ValidateCoefficients(
        IReadOnlyList<double> coefficients,
        string parameterName = "coefficients")
    {
        ArgumentNullException.ThrowIfNull(coefficients, parameterName);
        if (coefficients.Count == 0)
        {
            throw new ArgumentException("At least one coefficient is required.", parameterName);
        }

        for (var index = 0; index < coefficients.Count; index++)
        {
            if (!double.IsFinite(coefficients[index]))
            {
                throw new ArgumentException(
                    $"Coefficient at index {index} is not finite.",
                    parameterName);
            }
        }
    }

    private static void ValidateFinite(double value, string parameterName)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(parameterName, "Value must be finite.");
        }
    }
}
