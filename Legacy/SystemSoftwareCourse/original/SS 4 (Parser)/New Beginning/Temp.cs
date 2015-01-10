using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace New_Beginning
{
    class Temp
    {
        public static int temp =0;
        public static string [] Rule_F_container = new string[1];
        public static int Cut = 0;
        public static int List_Number = 0;

        public static string [] Main  = new string [1];
        public static string [] First = new string [1];
        public static string [] Second = new string [1];
        public static string [] Third = new string [1];
        public static string[] Optimisation = new string[1];
        public static string[] Lexem_Array = new string[0];
        public static string[] Lexem_Array_Copy = new string[0];
        public static string[] Variables = new string[0];
        public static string[] Temp_Lex_Array = new string[0];
        public static bool Should_Refresh = false;
        public static int Variable_Item_Number =0;

        public static string First_Variale = "";
        public static string Second_Variable = "";
        ////
        public class Operator
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Comment { get; set; }
        }

        public class OperatorGroup
        {
            public string GroupName { get; set; }
            public ObservableCollection<Operator> Operator { get; set; }
            public OperatorGroup()
            {
                Operator = new ObservableCollection<Operator>();
            }
        }

        public static ObservableCollection<OperatorGroup> OptimisationGroup;
    }
}
