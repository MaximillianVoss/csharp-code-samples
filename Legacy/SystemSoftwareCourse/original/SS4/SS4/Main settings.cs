using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SS4
{
    class Main_settings
    {
        public static char[] Separators = { ' ','\r','\n',','};

        public static string[] Special_Keys = { ":=", "(",")","{","}",";","=","<",">"};
        public static string[] Comments = {"//","$" };

        public static string[] Operators = { "for", "do" };
        public static string[] Header       = { "for", "do", ":=", "(", ")", ";", "<", ">", "=", "a", "\r","_","E"};
        public static string[] FOR =            { "=", "=", " ", "<", "<", "<", " ", " ", " ", " ", " ", "<", "=" };
        public static string[] DO =             { "=", "=", "<", "<", ">", "<", " ", " ", " ", "<", " ", " ", "=" };
        public static string[] EQ =             { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] Open_Backet =    { " ", "<", "<", "<", "=", "<", "<", "<", "<", "<", " ", " ", "=" };
        public static string[] Close_Braket =   { " ", ">", ">", " ", "=", "=", ">", ">", ">", ">", " ", " ", "=" };
        public static string[] Semicolon =      { " ", ">", "=", "=", "=", "=", "=", "=", "=", "=", " ", " ", "=" };
        public static string[] Smaller =        { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] Bigger =         { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] EQ2 =            { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] A =              { " ", " ", "<", " ", ">", ">", "<", "<", "<", "=", ">", "<", "=" };
        public static string[] End =            { "=", " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", "=", "=" };
        public static string[] Begin =          { "<", " ", " ", " ", " ", " ", " ", " ", " ", "<", "<", "=", "=" };
        public static string[] E =              { " ", "<", "<", "<", ">", "<", "<", "<", "<", "<", ">", "=","="  };
        
    }
}
