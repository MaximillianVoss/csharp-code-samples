using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace SS4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public bool Character_Is_Last(char[] Array, int further, int Position)
        {
            bool Result = false;

            if (Array.Count() - Position >= further)
            {
                Result = true;
            }
            return Result;
        }

        private int Size(string[] Array, string Kind)
        {
            int Result = 0;
            bool First_Time = false;
            if (Kind == "Max")
            {
                foreach (string Item in Array)
                {
                    if (Item.Length > Result)
                    {
                        Result = Item.Length;
                    }
                }
            }
            else if (Kind == "Min")
            {
                foreach (string Item in Array)
                {
                    if (First_Time == false)
                    {
                        Result = Item.Length;
                        First_Time = true;
                    }
                    else if (Result > Item.Length)
                    {
                        Result = Item.Length;
                    }
                }
            }
            return Result;
        }

        private bool Compare(char Character, char[] Array)
        {
            bool Result = false;
            foreach (char Item in Array)
            {
                if (Item == Character)
                {
                    Result = true;
                    break;
                }
            }
            return Result;
        }

        private string Get_string(char[] Array, int first, int last)
        {
            string Result = "";
            if (Array.Count() > 1)
            {
                for (int i = first; i < first + last; i++)
                {
                    if (i < Array.Count())
                    {
                        Result += Array[i].ToString();
                    }
                }
            }
            else
            {
                Result = Array[first].ToString();
            }
            return Result;
        }

        private bool Special(char[] Array, string[] Keys, int i)
        {
            bool Result = false;
            foreach (string Item in Keys)
            {
                if (Item.Length <= Array.Count() - i && Item == Get_string(Array, i, Item.Length))
                {
                    Add_Item(Grid_Item);
                    Grid_Item += Item.ToString();
                    Result = true;
                }
            }
            return Result;
        }

        private bool Comment(char[] Array, string[] Comments, int i)
        {
            bool Result = false;
            foreach (string Item in Comments)
            {
                if (Item.Length <= Array.Count() - i && Item == Get_string(Array, i, Item.Length))
                {
                    Result = true;
                    Temp.temp = Item.Length;

                }
            }
            return Result;
        }

        private int Wrap_Comments(char[] Array, int i)
        {
            int Result = 0;
            i += Temp.temp;
            for (int j = i; j < Array.Count(); j++)
            {
                if (Temp.temp == 2 && Array[j] == '\n' || Array[j] == '\r')
                {
                    Result = j;
                    break;
                }
                else if (Temp.temp == 1 && Array[j].ToString() == Main_settings.Comments[1])
                {
                    Result = j - (i - Temp.temp);
                    break;
                }
            }
            return Result;
        }

        string[] Main_Array = new string[1];

        private void Add_Item(string Item)
        {
            if (Item != "")
            {
                //listBox1.Items.Add(Item);
                Array.Resize(ref Temp.Lexem_Analystic, CountfoSamples(Temp.Lexem_Analystic) + 1);
                Temp.Lexem_Analystic[CountfoSamples(Temp.Lexem_Analystic)] = Grid_Item;
                Grid_Item = "";
            }
        }

        private string[] Wrap(string[] Sample_Array)
        {
            Cut_Length = 0;
            string[] Result = new string[Sample_Array.Length];
            string Last_One = Get_Value_Stack(Sample_Array)[Get_Value_Stack(Sample_Array).Length - 1];
            string[] Temp = new string[1];
            int List = 0;
            Result = Sample_Array;
            int Rule_Index = 0;
            foreach (string[] Item in Get_List())
            {
                if (Array_Compare(Cut(Get_Value_Stack(Sample_Array), Item.Length), Item) == true)
                {
                    if (Result.Length > Item.Length)
                    {
                        Array.Resize(ref Result, (Result.Length - Item.Length));
                    }
                    else
                    {
                        Array.Resize(ref Result, (Result.Length - Item.Length + 1));
                    }
                    Result[Result.Length - 1] = "E";
                    Cut_Length = Item.Length;
                    Rule_step = Rule_Index;
                    Array.Resize(ref Wrapped_Content, Wrapped_Content.Length + 1);
                    Wrapped_Content[CountfoSamples(Wrapped_Content)] = Get_Rule(Result[Result.Length - 1] + Rule_step.ToString());
                    List = Search(Rules_Name_List(), Get_Rule(Result[Result.Length - 1] + Rule_step.ToString()));
                    foreach (string Word in Item)
                    {
                        Array.Resize(ref Wrapped_Content, Wrapped_Content.Length + 1);
                        Wrapped_Content[CountfoSamples(Wrapped_Content)] = Word;
                        Array.Resize(ref Temp, Temp.Length + 1);
                        Temp[CountfoSamples(Temp)] = Word;
                    }
                    break;
                }
                Rule_Index++;
            }
            //List_Update(Temp, List);
            return Result;
        }

        private string[] Analyzer(string[] Array_First)
        {
            string[] Stack = new string[1];
            int step = 0;
            Stack[0] = "_";
            for (int i = 0; i < Array_First.Count(); i++)
            {
                int I = Get_Index(Main_settings.Header, Array_First[i]);
                int J = Get_Index(Main_settings.Header, Stack[(CountfoSamples(Stack) - 1)]);
                if (J == -1 || I == -1)
                {
                    label1.Text = "error";
                    break;
                }
                else
                {
                    label1.Text = "correct";
                    string Temp = Get_Table(Table(), 13, 13)[J, I];
                    if (Temp == "<" || Temp == "=")
                    {
                        Array.Resize(ref Stack, Stack.Length + 1);
                        Stack[step] = Array_First[i];
                        step++;
                    }
                    else if (Temp == ">")
                    {
                        string[] Temp_Stack = Wrap(Stack);
                        if (Array_Compare(Stack, Temp_Stack) != true)
                        {
                            Stack = Temp_Stack;
                            Array.Resize(ref Stack, Stack.Length + 1);
                            step = step - Cut_Length + 1;
                            i--;
                        }
                        else
                        {
                            Array.Resize(ref Stack, Stack.Length + 1);
                            Stack[step] = Array_First[i];
                            step++;
                        }
                    }
                }
            }
            return Stack;
        }

        string Grid_Item = "";
        int Cut_Length = 0;
        string[] Wrapped_Content = new string[1];
        int Rule_step;
        TreeNodeCollection root;
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            Array.Resize(ref Temp.Lexem_Analystic, 0);
            Rule_step = 0;
            Array.Resize(ref Wrapped_Content, 1);
            Wrapped_Content[0] = null;
            //string Temp;
            //RichEditBox.Document.GetText(Windows.UI.Text.TextGetOptions.None, out Temp);
            char[] Temp_array = richTextBox1.Text.ToCharArray();
            for (int i = 0; i < Temp_array.Count(); i++)
            {
                if (Compare(Temp_array[i], Main_settings.Separators) == true)
                {
                    Add_Item(Grid_Item);
                }
                else if (Special(Temp_array, Main_settings.Special_Keys, i) == true)
                {
                    i = i + Grid_Item.Length - 1;
                    Add_Item(Grid_Item);

                }
                else if (Comment(Temp_array, Main_settings.Comments, i) == true)
                {
                    Add_Item(Grid_Item);
                    i += Wrap_Comments(Temp_array, i);
                }
                else if (i == Temp_array.Count() - 1)
                {
                    Grid_Item += Temp_array[i];
                    Add_Item(Grid_Item);
                }
                else
                {
                    Grid_Item += Temp_array[i];
                }
            }
            List_Update(Analyzer(Get_Array(Temp.Lexem_Analystic)), 1);
        }

        private List<string[]> Table()
        {
            List<string[]> Arrays = new List<string[]>();
            Arrays.Add(Main_settings.FOR);
            Arrays.Add(Main_settings.DO);
            Arrays.Add(Main_settings.EQ);
            Arrays.Add(Main_settings.Open_Backet);
            Arrays.Add(Main_settings.Close_Braket);
            Arrays.Add(Main_settings.Semicolon);
            Arrays.Add(Main_settings.Smaller);
            Arrays.Add(Main_settings.Bigger);
            Arrays.Add(Main_settings.EQ2);
            Arrays.Add(Main_settings.A);
            Arrays.Add(Main_settings.End);
            Arrays.Add(Main_settings.Begin);
            Arrays.Add(Main_settings.E);
            return Arrays;
        }

        private string[,] Get_Table(List<string[]> Arrays, int Rows, int Coloumns)
        {

            string[,] Result = new string[Rows, Coloumns];
            int i = 0;

            foreach (string[] Item in Arrays)
            {
                for (int j = 0; j < Item.Count(); j++)
                {
                    Result[i, j] = Item[j];
                }
                i++;
            }

            return Result;
        }

        private List<string[]> Get_List()
        {
            List<string[]> Rules_List = new List<string[]>();
            Rules_List.Add(Rules.F1);
            Rules_List.Add(Rules.F2);
            Rules_List.Add(Rules.T1);
            Rules_List.Add(Rules.T2);
            Rules_List.Add(Rules.T3);
            Rules_List.Add(Rules.T4);
            Rules_List.Add(Rules.T5);
            Rules_List.Add(Rules.E1);
            Rules_List.Add(Rules.E2);
            Rules_List.Add(Rules.E3);
            return Rules_List;
        }

        private string Get_Rule(string Sample)
        {
            string Result = "";
            switch (Sample)
            {
                case "E0":
                    Result = "F1";
                    break;
                case "E1":
                    Result = "F2";
                    break;
                case "E2":
                    Result = "T1";
                    break;
                case "E3":
                    Result = "T2";
                    break;
                case "E4":
                    Result = "T3";
                    break;
                case "E5":
                    Result = "T4";
                    break;
                case "E6":
                    Result = "T5";
                    break;
                case "E7":
                    Result = "E1";
                    break;
                case "E8":
                    Result = "E2";
                    break;
                case "E9":
                    Result = "E3";
                    break;
            }
            return Result;
        }

        private List<string[]> Get_Collections()
        {
            List<string[]> Rules_Collection = new List<string[]>();
            Rules_Collection.Add(Rules.Main_Rule);
            Rules_Collection.Add(Rules.First_Collection);
            Rules_Collection.Add(Rules.Second_Collection);
            Rules_Collection.Add(Rules.Third_Collestion);
            return Rules_Collection;
        }

        private string[] Get_Array(string[] Sample)
        {
            string[] Result = new string[Sample.Length];
            int i = 0;
            foreach (string Item in Sample)
            {
                if (i == Sample.Length - 1)
                {
                    Array.Resize(ref Result, Result.Length + 1);
                    Result[i] = Item;
                    i++;
                    Result[i] = "\r";
                    i++;
                }
                else
                {
                    Result[i] = Item;
                    i++;
                }
            }
            return Result;
        }

        private int CountfoSamples(string[] Array)
        {
            int Result = 0;
            foreach (string Item in Array)
            {
                if (Item != null)
                {
                    Result++;
                }
            }
            return Result;
        }

        private int Get_Index(string[] Array, string Sample)
        {
            int Result = -1;
            for (int i = 0; i < Array.Count(); i++)
            {
                if (Array[i] == Sample)
                {
                    Result = i;
                    break;
                }
            }
            return Result;
        }

        private bool Array_Compare(string[] Array1, string[] Array2)
        {
            bool Result = false;
            int Counter = 0;
            if (Array1.Count() == Array2.Count())
            {
                for (int i = 0; i < Array1.Count(); i++)
                {
                    if (Array1[i] == Array2[i])
                    {
                        Counter++;
                    }
                }
            }
            if (Counter == Array2.Length)
            {
                Result = true;
            }
            return Result;
        }

        private string[] Get_Value_Stack(string[] Stack)
        {
            string[] Result = new string[CountfoSamples(Stack)];
            for (int i = 0; i < Stack.Length; i++)
            {
                if (Stack[i] != null)
                {
                    Result[i] = Stack[i];
                }
            }
            return Result;
        }

        private string[] Cut(string[] Stack, int Length)
        {
            string[] Result = new string[Length];
            int step = 0;
            int first_index = Stack.Length - Length;
            if (Stack.Length >= Length)
            {
                for (int i = first_index; i < Stack.Length; i++)
                {
                    Result[step] = Stack[i];
                    step++;
                }
            }
            return Result;
        }

        private string[] Get_Wrap(string[] Item)
        {
            string[] Result = new string[1];
            int j = 0;
            Array.Resize(ref Result, Result.Length + Item.Length);
            for (int i = CountfoSamples(Result); i < Result.Length; i++)
            {
                Result[i] = Item[j];
                j++;

            }
            return Result;
        }

        private void List_Update(string[] Array, int Number_of_list_view)
        {
            switch (Number_of_list_view)
            {
                case 1:
                    listBox1.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            listBox1.Items.Add(Item);
                        }
                    }
                    break;
                case 2:
                    listBox2.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            listBox2.Items.Add(Item);
                        }
                    }
                    break;
                case 3:
                    //ListView3.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView3.Items.Add(Item);
                        }
                    }
                    break;
                case 4:
                    //ListView4.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView4.Items.Add(Item);
                        }
                    }
                    break;
            }
        }

        private List<string[]> Get_Temp_List()
        {
            List<string[]> Result = new List<string[]>();
            string[] Main = new string[1];
            string[] First = new string[1];
            string[] Second = new string[1];
            string[] Third = new string[1];
            Result.Add(Main);
            Result.Add(First);
            Result.Add(Second);
            Result.Add(Third);
            return Result;
        }

        private List<string[]> Rules_Name_List()
        {
            List<string[]> Result = new List<string[]>();
            //Result.Add(Rules.Main_Rule);
            Result.Add(Rules.First_Collection);
            Result.Add(Rules.Second_Collection);
            Result.Add(Rules.Third_Collestion);
            return Result;
        }

        private int Search(List<string[]> Arrays, string Sample)
        {
            int Result = 1;
            bool Close = false;
            foreach (string[] Item in Arrays)
            {
                if (Close != true)
                {
                    for (int i = 0; i < Item.Length; i++)
                    {
                        if (Item[i] == Sample)
                        {
                            Close = true;
                            break;
                        }
                    }
                }
                else
                {
                    break;
                }
                Result++;
            }
            return Result;
        }


        private void TreeView_Add(TreeNodeCollection CurrentNode, int k)
        {

        }

        //TEST///////////////////////////

        public class League
        {
            public League(string name)
            {
                _name = name;
                _divisions = new List<Division>();
            }


            string _name;

            public string Name { get { return _name; } }

            List<Division> _divisions;
            public List<Division> Divisions { get { return _divisions; } }

        }
        public class Division
        {
            public Division(string name)
            {
                _name = name;
                _teams = new List<Team>();

            }

            string _name;

            public string Name { get { return _name; } }

            List<Team> _teams;

            public List<Team> Teams { get { return _teams; } }

        }
        public class Team
        {
            public Team(string name)
            {
                _name = name;
            }

            string _name;

            public string Name { get { return _name; } }
        }

        private ObservableCollection<League> League_List;
        private ArrayList League_Array = new ArrayList();
       
        public class ListLegueList : ObservableCollection<League>
        {
            public ListLegueList()
            {
                League l;
                Division d;
                Add(l = new League("League A")); 
                l.Divisions.Add((d = new Division("Division A")));
                d.Teams.Add(new Team("Team I"));
                d.Teams.Add(new Team("Team II"));
                d.Teams.Add(new Team("Team III"));
                d.Teams.Add(new Team("Team IV"));
                d.Teams.Add(new Team("Team V"));
                l.Divisions.Add((d = new Division("Division B")));
                d.Teams.Add(new Team("Team Blue"));
                d.Teams.Add(new Team("Team Red"));
                d.Teams.Add(new Team("Team Yellow"));
                d.Teams.Add(new Team("Team Green"));
                d.Teams.Add(new Team("Team Orange"));
            }
            public League this[string name]
            {
                get
                {
                    foreach (League l in this)
                        if (l.Name == name)
                            return l;

                    return null;
                }
            }   
        }
        
        private void button1_Click(object sender, EventArgs e)
            {
              //  ListLegueList x = (ListLegueList)treeView1.;
            }                       
              
    }
}
