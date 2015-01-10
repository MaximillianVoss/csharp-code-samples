using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SS_5
{
    class MainSettings
    {
        public static char[] Separators =       { ' ', '\r', '\n' };
        public static string[] Special_Keys =   {"(", ")", "{", "}", ";", "=", "<", ">",":","[","]" ,","};
        public static string[] Comments =       { "//", "$" };
        public static string[] Operators =      { "of","array","type","var" };
        public static string[] Decimial =       { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        public static string[] Types =          {"char","int" };
        public static string[] Header =         { "_", "type", "var", ";", "t", ":", ",", "a", "[", "]", "c", "array", "of", "d","=", "\r" };
        public static string[] Beginning =      { " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " "};
        public static string[] Type =           { " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", "<", " ", " ", " ", " " };
        public static string[] Var =            { " ", " ", " ", " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] Semicolon =      { " ", " ", "<", " ", "<", " ", " ", "<", " ", " ", " ", " ", " ", " ", " ", "<" };
        public static string[] T =              { " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "<", " " };
        public static string[] colon =          { " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", "<", "<", " ", " ", " ", " " };
        public static string[] comma =          { " ", " ", " ", " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", "<", " ", " " };
        public static string[] A =              { " ", " ", " ", " ", " ", "<", "<", " ", " ", " ", " ", " ", " ", " ", " ", "<" };
        public static string[] Open_Braket =    { " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "<", " ", " " };
        public static string[] Close_Braket =   { " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", ">", " ", " ", " " };
        public static string[] C =              { " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
        public static string[] ARRAY =          { " ", " ", " ", " ", " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", " ", " " };
        public static string[] OF =             { " ", " ", " ", " ", "<", " ", " ", " ", " ", " ", "<", " ", " ", " ", " ", " " };
        public static string[] D =              { " ", " ", " ", " ", " ", " ", "<", " ", " ", "<", " ", " ", " ", " ", " ", " " };
        public static string[] EQ =             { " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "<", "<", " ", " ", " ", " " };
        public static string[] End =            { " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", " ", "<" };

        public static string[] Samples =        {"type M1= int ;M2 = int  ;M3=char ; var adsad:M1 ; bbvcb:array[6,8] of M1  FFF:array[13,44] of M3;","type M1= int ;M2 = char ; var adsad:M1" };
        public static string Selected_Item = "";
    }
}
