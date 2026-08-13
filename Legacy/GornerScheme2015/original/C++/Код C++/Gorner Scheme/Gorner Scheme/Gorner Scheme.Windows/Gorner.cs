using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gorner_Scheme
{
    public class Gorner
    {
        public List<float> GornerMeth(List<float> divident, List<float> divider)
        {
            List<float> result = new List<float>();
            result.Insert(0, divident[0]);
            for (int i = 0; i < divident.Count - 1; i++)
            {
                float temp = result[i] * divider[1] + divident[i + 1];
                result.Add(temp);
            }
            return result;
        }
    }
}
