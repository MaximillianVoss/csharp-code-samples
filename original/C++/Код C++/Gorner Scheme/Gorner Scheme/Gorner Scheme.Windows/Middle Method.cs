using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gorner_Scheme
{
    public class Middle_Method
    {
        public double GenerateFunction(List<float> array, double x)
        {
            double result = 0;
            int pow = array.Count - 1;
            for (int i = 0; i < array.Count; i++)
            {
                result += array[i] * Math.Pow(x, pow);
                pow--;
            }
            return result;
        }
        public double MidMethod(List<float> array, double start, double end, double accuracy)
        {
            double result = (start + end) / 2;

            while (Math.Abs(end - start) > accuracy && GenerateFunction(array, result) != 0)
            {
                if (GenerateFunction(array, start) * GenerateFunction(array, result) < 0)
                    end = result;
                else
                    start = result;
                result = (start + end) / 2;
            }
            return result;
        }
        public string FindRoot(List<float> array, double start, double end, double accuracy)
        {
            string result = "Корень не найден";
            double root = MidMethod(array, start, end, accuracy);
            if (GenerateFunction(array, root) == 0)
            {
                result = root.ToString();
            }
            return result;
        }
    }
}
