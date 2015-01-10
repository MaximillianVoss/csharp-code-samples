using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace New_Beginning
{
    class Main_settings
    {
        public static char[] Separators = { ' ','\r','\n',','};
        public static string[] Special_Keys = { ":=", "(",")","{","}",";","=","<",">"};
        public static string[] Comments = {"//","$" };
        public static string[] Operators = { "for", "do" };
        public static string[] Decimial = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        public static string[] Eq_Oparetors = {":=" , "="};

        public static string[] Header =         {"for", "do", ":=", "(", ")", ";", "<", ">", "=", "a", "\r","_","E","0"};
        public static string[] FOR =            { " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", "="," " };
        public static string[] DO =             { " ", " ", " ", " ", " ", " ", " ", " ", " ", "<", " ", " ", "="," " };
        public static string[] EQ =             { " ", " ", " ", " ", " ", " ", " ", " ", " ", "<", " ", " ", " ","<" };
        public static string[] Open_Backet =    { " ", " ", " ", " ", "=", "<", " ", " ", " ", "<", " ", " ", "="," " };
        public static string[] Close_Braket =   { " ", ">", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "," " };
        public static string[] Semicolon =      { " ", " ", " ", " ", "<", "<", " ", " ", " ", "<", " ", " ", "="," " };
        public static string[] Smaller =        { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", " ","<" };
        public static string[] Bigger =         { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", " ","<" };
        public static string[] EQ2 =            { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", " ","<" };
        public static string[] A =              { ">", " ", "<", " ", ">", ">", "<", "<", "<", ">", ">", "<", "="," " };
        public static string[] End =            { "=", " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", "=", "=","<" };
        public static string[] Begin =          { "<", " ", " ", " ", " ", " ", " ", " ", " ", "<", "<", "=", "=","<" };
        public static string[] E =              { ">", "<", " ", " ", ">", "<", " ", " ", " ", ">", ">", "=", "=","<"  };
        public static string[] Zero =           { ">", " ", " ", " ", ">", ">", " ", " ", " ", ">", ">", "<", "="," " };

        public static string[] Rules_Header =   {"F1","F2","T1","T2","T3","T4","T5","T6","T7","T8","E1","E2","E3","E4","E5","E6","E7"};
        public static string[] F1 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "};
        public static string[] F2 =             { ">", "!", "<", "<", "<", "<", "<", "<", "<", " ", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] T1 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T2 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T3 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T4 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " "," ", " ", " ", " ", " ", " " };
        public static string[] T5 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T6 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T7 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] T8 =             { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] E1 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E2 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E3 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E4 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E5 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E6 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        public static string[] E7 =             { " ", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<", "<" };
        /*
        public static string[] Header = { "for", "do", ":=", "(", ")", ";", "<", ">", "=", "a", "\r", "_", "E" };
        public static string[] FOR = { "=", "=", " ", "<", "<", "<", " ", " ", " ", " ", " ", "<", "=" };
        public static string[] DO = { "=", "=", "<", "<", ">", "<", " ", " ", " ", "<", " ", " ", "=" };
        public static string[] EQ = { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] Open_Backet = { " ", "<", "<", "<", "=", "<", "<", "<", "<", "<", " ", " ", "=" };
        public static string[] Close_Braket = { " ", ">", ">", " ", "=", "=", ">", ">", ">", ">", " ", " ", "=" };
        public static string[] Semicolon = { " ", ">", "=", "=", "=", "=", "=", "=", "=", "=", " ", " ", "=" };
        public static string[] Smaller = { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] Bigger = { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] EQ2 = { " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", " ", " ", "=" };
        public static string[] A = { " ", " ", "<", " ", ">", ">", "<", "<", "<", "=", ">", "<", "=" };
        public static string[] End = { "=", " ", " ", " ", " ", " ", " ", " ", " ", " ", "=", "=", "=" };
        public static string[] Begin = { "<", " ", " ", " ", " ", " ", " ", " ", " ", "<", "<", "=", "=" };
        public static string[] E = { " ", "<", "<", "<", ">", "<", "<", "<", "<", "<", ">", "=", "=" };
        */
    }
}
