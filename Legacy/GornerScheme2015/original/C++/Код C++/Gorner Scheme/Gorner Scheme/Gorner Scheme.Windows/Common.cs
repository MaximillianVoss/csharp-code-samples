using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gorner_Scheme
{
    public class Common
    {
        public string GetStringWithSign(float first, float second, int level)
        {
            string result = string.Empty;
            if (second >= 0)
            {
                result = String.Format("{0}x^{1} + ", first, level);
            }
            else
            {
                result = String.Format("{0}x^{1} ", first, level);
            }
            return result;
        }
        public string GetStrWithSign(string sample, float item)
        {
            if (item >= 0)
            {
                sample = String.Format("({0}) + {1}", sample, item.ToString());
            }
            else
            {
                sample = String.Format("({0}) {1}", sample, item.ToString());
            }
            return sample;
        }
        public string CreatePolynomStr(List<float> polynom)
        {
            string result = string.Empty;
            int k = polynom.Count - 1;
            for (int i = 0; i < polynom.Count; i++)
            {
                if (i != polynom.Count - 1)
                {
                    result += GetStringWithSign(polynom[i], polynom[i + 1], k);
                }
                else
                {
                    result += String.Format("{0}", polynom[i]);
                }
                k--;
            }
            return result;
        }
        public string CreatePolynomStr(List<int> polynom)
        {
            string result = string.Empty;
            int k = polynom.Count - 1;
            for (int i = 0; i < polynom.Count; i++)
            {
                if (i != polynom.Count - 1)
                {
                    result += GetStringWithSign(polynom[i], polynom[i + 1], k);
                }
                else
                {
                    result += String.Format("{0}", polynom[i]);
                }
                k--;
            }
            return result;
        }
        public string CreatePolynomResult(List<float> polynom)
        {
            string result = string.Empty;
            float lastItem = polynom[polynom.Count - 1];
            polynom.RemoveAt(polynom.Count - 1);
            result += CreatePolynomStr(polynom);
            result = GetStrWithSign(result, lastItem);
            return result;
        }
        public List<float> CreatePolynomMass(float level)
        {
            List<float> result = new List<float>();
            Random r1 = new Random();
            for (float i = 0; i <= level; i++)
            {
                result.Add(r1.Next(-10, 10));
            }
            return result;
        }
        public List<int> CreatePolynomMass(string sample)
        {
            List<int> result = new List<int>();
            string [] temp = sample.Split(',');
            foreach(var item in temp)
            {
                result.Add(Convert.ToInt32(item));
            }
            return result;
        }
    }
}
