using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Beginning
{
    class Rules
    {
        public class Rule_F
        {
            public static string For {get; set;}
            public static string T {get; set;}
            public static string DO {get; set;}
            public static string F2 {get; set;}
        }
        public class Rule_T
        {  
            public static string  First { get; set;}
            public static string Second {get;set;}
            public static string Third { get ;set;}

        }

        public static string Master_Rule = "F1";
        public static string [] Slave_Rule = {"F2","E7"};

        public static string[]  Main_Rule= {"E"};
        public static string[] First_Collection = { "F1","F2","E7"};
        public static string[] Second_Collection = {"T1","T2","T3","T4","T5","T6","T7","T8"};
        public static string[] Third_Collestion = { "E1", "E2", "E3", "E4", "E5", "E6","E7", "F2" };


        public static string[] F1 = {"for","E","do","E"};
        public static string[] F2 = { "a",":=", "a" };
        public static string[] T1 = { "(", "E",";","E",";","E", ")" };
        public static string[] T2 = { "(",  ";",  ";", ")" };
        public static string[] T3 = { "(", "E", ";", "E", ";",  ")" };
        public static string[] T4 = { "(", ";", "E", ";", "E",  ")" };
        public static string[] T5 = { "(", ";", "E", ";", ")" };
        public static string[] T6 = { "(", "E",";",  ";", ")" };
        public static string[] T7 = { "(", "E", ";", ";","E", ")" };
        public static string[] T8 = { "(",";", ";", "E", ")" };
        public static string[] E1 = {"a","<","a"};
        public static string[] E2 = { "a", "=", "a" };
        public static string[] E3 = { "a", ">", "a" };
        public static string[] E4 = { "a", "<", "0" };
        public static string[] E5 = { "a", "=", "0" };
        public static string[] E6 = { "a", ">", "0" };
        public static string[] E7 = { "a", ":=", "0" };
    }
}
