using System;
using System.Collections.Generic;
using System.Globalization;

namespace Base_Console
{
    public class BaseConsole
    {
        public String GetStr(String message = "")
        {
            if (message != null && message != String.Empty)
            {
                Console.WriteLine(message);
            }

            return Console.ReadLine();
        }

        public int GetInt(String message = "")
        {
            while (true)
            {
                string str = this.ReadRequiredLine(message);
                if (Int32.TryParse(str, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value))
                {
                    return value;
                }
            }
        }

        public double GetDouble(String message = "")
        {
            while (true)
            {
                string str = this.ReadRequiredLine(message);
                if (Double.TryParse(str, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double value))
                {
                    return value;
                }
            }
        }

        public void Print<T>(T value, bool newLine = true)
        {
            string text = Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
            if (newLine)
            {
                Console.WriteLine(text);
            }
            else
            {
                Console.Write(text);
            }
        }

        public void Print<T>(T[] values, bool newLine = true)
        {
            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            foreach (T v in values)
            {
                this.Print(v, newLine);
            }
        }

        public void Print<T>(List<T> values, bool newLine = true)
        {
            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            foreach (T v in values)
            {
                this.Print(v, newLine);
            }
        }

        public void Print(String value, bool newLine = true)
        {
            this.Print<string>(value, newLine);
        }
        public void Pause(String message = "Press any key to continue...")
        {
            this.Print(message);
            _ = Console.ReadLine();
        }

        private string ReadRequiredLine(string message)
        {
            string value = this.GetStr(message);
            if (value == null)
            {
                // Console.ReadLine returns null after EOF; retrying would create an infinite prompt loop.
                throw new InvalidOperationException("The console input stream is closed.");
            }

            return value;
        }
    }
}
