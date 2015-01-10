using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using System.Collections.ObjectModel;
using Windows.UI.Popups;

// Шаблон элемента пустой страницы задокументирован по адресу http://go.microsoft.com/fwlink/?LinkId=234238

namespace New_Beginning
{
    /// <summary>
    /// Пустая страница, которую можно использовать саму по себе или для перехода внутри фрейма.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            this.NavigationCacheMode = Windows.UI.Xaml.Navigation.NavigationCacheMode.Enabled;
            Get_List();
        }

        /// <summary>
        /// Вызывается перед отображением этой страницы во фрейме.
        /// </summary>
        /// <param name="e">Данные о событиях, описывающие, каким образом была достигнута эта страница.  Свойство Parameter
        /// обычно используется для настройки страницы.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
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

        private string Array_to_string(string [] Array)
        {
            string Result = "";
            foreach (string Item in Array)
            {
                Result += Item;
            }
            return Result;
        }

        private string Get_Sample(char [] Array, int first,int last)
        {
            string Result = "";
            Temp.First_Variale = "";
            Temp.Second_Variable = "";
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

        private bool Special(char[] Array,ref string [] Main_Array ,string[] Keys, int i)
        {
            bool Result = false;
            foreach (string Item in Keys)
            {
                if (Item.Length <= Array.Count() - i && Item == Get_Sample(Array, i, Item.Length))
                {
                    Add_Item(Grid_Item,ref Main_Array);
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
                if (Item.Length <= Array.Count() - i && Item == Get_Sample(Array, i, Item.Length))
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

        private void Add_Item(string Item , ref string [] Main_Array)
        {
            if (Item != "")
            {
                //Temp.Lexem_Array = Add_To_Array(Temp.Lexem_Array, Item);
                Main_Array = Add_To_Array(Main_Array, Item);
                Grid_Item = "";
            }
        }

        #region Rules Classes
        public class Person
        {
           public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Comment { get; set; }
            private int _horizontalSize = 1;
            public int HorizontalSize
            {
                get { return _horizontalSize; }
                set { _horizontalSize = value; }
            }
            private int _verticalSize = 1;
            public int VerticalSize
            {
                get { return _verticalSize; }
                set { _verticalSize = value; }
            }
            int Grid_Color = 0;
            public int Color
            {
                get { return Grid_Color; }
                set {Grid_Color =value;}
            }
        }

        public class PersonGroup
        {
            public string GroupName { get; set; }
            public ObservableCollection<Person> Persons { get; set; }
            public PersonGroup()
            {
                Persons = new ObservableCollection<Person>();
            }
        }

        private ObservableCollection<PersonGroup> Groups;
        #endregion

        #region Lists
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
            Rules_List.Add(Rules.T6);
            Rules_List.Add(Rules.T7);
            Rules_List.Add(Rules.T8);
            Rules_List.Add(Rules.E1);
            Rules_List.Add(Rules.E2);
            Rules_List.Add(Rules.E3);
            Rules_List.Add(Rules.E4);
            Rules_List.Add(Rules.E5);
            Rules_List.Add(Rules.E6);
            Rules_List.Add(Rules.E7);
            return Rules_List;
        }

        private List<string[]> Get_Rules_List()
        {
            List<string[]> Rules_Collection = new List<string[]>();
            Rules_Collection.Add(Rules.F1);
            Rules_Collection.Add(Rules.F2);
            Rules_Collection.Add(Rules.E7);
            Rules_Collection.Add(Rules.T1);
            Rules_Collection.Add(Rules.T2);
            Rules_Collection.Add(Rules.T3);
            Rules_Collection.Add(Rules.T4);
            Rules_Collection.Add(Rules.T5);
            Rules_Collection.Add(Rules.T6);
            Rules_Collection.Add(Rules.T7);
            Rules_Collection.Add(Rules.T8);
            Rules_Collection.Add(Rules.E1);
            Rules_Collection.Add(Rules.E2);
            Rules_Collection.Add(Rules.E3);
            Rules_Collection.Add(Rules.E4);
            Rules_Collection.Add(Rules.E5);
            Rules_Collection.Add(Rules.E6);
            return Rules_Collection;
        }

        private List<string[]> Get_Rules_Name_List()
        {
            List<string[]> Rules_Names = new List<string[]>();
            Rules_Names.Add(Rules.First_Collection);
            Rules_Names.Add(Rules.Second_Collection);
            Rules_Names.Add(Rules.Third_Collestion);
            return Rules_Names;
        }

        private List<string[]> Get_Hierachy_List(string[] Sample)
        {
            List<string[]> Result = new List<string[]>();
            string Temp_Main_Rule = "";
            string Previous_Rule = "";
            if (Sample.Length > 0)
            {
                //Previous_Rule = Sample[0];
            }
            string[] Stack = new string[0];
            foreach (string Item in Sample)
            {
                if (Is_List_List_Member(Rules.First_Collection, Item) == true)
                {
                    Temp_Main_Rule = Item;
                    if (Item == Rules.Master_Rule)
                    {
                        Previous_Rule = Item;
                        Stack = Add_To_Array(Stack, Item);
                        Result.Add(Stack);
                        Array.Resize(ref Stack, 0);
                        //Stack = Add_To_Array(Stack, Item);
                    }
                    else if (Is_List_List_Member(Rules.Slave_Rule, Item) == true && Previous_Rule == Rules.Master_Rule)
                    {
                        Previous_Rule = Item;
                        Stack = Add_To_Array(Stack, Item);
                        Result.Add(Stack);
                        Array.Resize(ref Stack, 0);
                    }
                    else if (Is_List_List_Member(Rules.Slave_Rule, Item) == true && Previous_Rule == Item)
                    {
                        Previous_Rule = Item;
                        if (Stack.Length > 0)
                        {
                            Result.Add(Stack);
                        }
                        Array.Resize(ref Stack, 0);
                        Stack = Add_To_Array(Stack, Item);
                        Result.Add(Stack);
                        Array.Resize(ref Stack, 0);
                    }
                    else
                    {
                        Previous_Rule = Item;
                        Stack = Add_To_Array(Stack, Item);
                    }
                }
                else
                {
                    Stack = Add_To_Array(Stack, Item);
                    Previous_Rule = Item;
                }
            }
            for (int i = 0; i < Result.Count; i++)
            {
                Result[i] = Get_Rules_Queue(Result[i]);
            }
            return Result;
        }

        private List<string[]> Get_Hierachy_List_2()
        {
            List<string[]> Result = new List<string[]>();
            Result.Add(Main_settings.F1);
            Result.Add(Main_settings.F2);
            Result.Add(Main_settings.T1);
            Result.Add(Main_settings.T2);
            Result.Add(Main_settings.T3);
            Result.Add(Main_settings.T4);
            Result.Add(Main_settings.T5);
            Result.Add(Main_settings.T6);
            Result.Add(Main_settings.T7);
            Result.Add(Main_settings.T8);
            Result.Add(Main_settings.E1);
            Result.Add(Main_settings.E2);
            Result.Add(Main_settings.E3);
            Result.Add(Main_settings.E4);
            Result.Add(Main_settings.E5);
            Result.Add(Main_settings.E6);
            Result.Add(Main_settings.E7);
            return Result;
        }

        bool T_Rule_Privacy(string[] Sample_Array,int I)
        {
            bool Result = false;
            if (Sample_Array.Length - I>1)
            {
                if (Is_List_List_Member(Rules.Second_Collection, Sample_Array[I + 1]) == true)
                {
                    Result = true;
                }
            }
            if (Sample_Array.Length - I > 2)
            {
                if (Is_List_List_Member(Rules.Second_Collection, Sample_Array[I + 2]) == true)
                {
                    Result = true;
                }
            }
            if (Sample_Array.Length - I > 3)
            {
                if (Is_List_List_Member(Rules.Second_Collection, Sample_Array[I + 3]) == true)
                {
                    Result = true;
                }
            }
            return Result;
        }

        bool Do_Rule_Privacy(string[] Sample_Array, int I)
        {
            bool Result = false;
            if (Sample_Array.Length == 1)
            {
                Result = false;
            }
            else
            {
                if (Is_List_List_Member(Rules.First_Collection, Sample_Array[I - 1]) == true)
                {
                    Result = true;
                }
            }
            return Result;
        }

        private List<string[]>  Get_hierarhy_List_2(string [] Sample)
        {
            List<string[]> Result = new List<string[]>();
            string[] Stack = new string[0];
            if (Sample.Length>0)
            {
                //Stack = Add_To_Array(Stack, Sample[0]);
  
            for (int i=0; i<Sample.Length;i++)
            {
                //int I = Get_Index(Main_settings.Rules_Header, Stack[CountfoSamples(Stack) - 1]); 
                int I = 0;
                int J = 0;
                if (i==0)
                {
                    I = Get_Index(Main_settings.Rules_Header, Sample[i]);
                    Stack = Add_To_Array(Stack, Sample[i]);
                }
                else
                {
                    I = Get_Index(Main_settings.Rules_Header, Stack[CountfoSamples(Stack) - 1]);
                }

                J = Get_Index(Main_settings.Rules_Header, Sample[i]);

                string Pointer = Get_Table(Get_Hierachy_List_2())[I,J];
                if (Pointer=="<")
                {
                    if (Stack[CountfoSamples(Stack)-1]!=Sample[i] || Sample[i]!= "F2")
                    {
                   Stack = Add_To_Array(Stack, Sample[i]);
                    }
                }
                else if (Pointer == ">")
                {
                    Stack = Add_To_Array(Stack, Sample[i]);
                    Result.Add(Stack);
                    Array.Resize(ref Stack, 0);
                    if (i+1<Sample.Length)
                    {
                        Stack = Add_To_Array(Stack, Sample[i+1]);
                    }
                }
                else if (Pointer == "!" && T_Rule_Privacy(Sample,i)!= true)
                {
                    //Result.Add(Stack);
                    Array.Resize(ref Stack, 0);
                    Stack = Add_To_Array(Stack, Sample[i]);
                    Result.Add(Stack);
                    //Array.Resize(ref Stack, 0);
                }
                if (i==Sample.Length-1)
                {
                    Array.Resize(ref Stack, 0);
                }
            }
            }
            for (int j = 0; j < Result.Count; j++)
            {
                Result[j] = Reverse_Array(Result[j]);
            }
            return Result;
        }


        private string[,] Get_Table(List<string[]> Arrays)
        {
            int Colomns = 1;
            int Rows = Arrays.Count;
            foreach (string[] Item in Arrays)
            {
                if (Item.Length > Colomns)
                {
                    Colomns = Item.Length;
                }
            }
            string[,] Result = new string[Rows, Colomns];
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

        #endregion

        #region Variable_Set
        bool Is_Constant(string Sample)
        {
            bool Result = false;
            int Compare_Index = 0;
            for (int i = 0; i < Sample.Length; i++)
            {
                if (Is_List_List_Member(Main_settings.Decimial, Sample.Substring(i, 1)) == true)
                {
                    Compare_Index++;
                }
            }
            if (Compare_Index == Sample.Length)
            {
                Result = true;
            }
            return Result;
        }

        bool Is_Variable(string Item)
        {
            bool Result = false;
            if (Item != null)
            {
                if (Is_List_List_Member(Main_settings.Decimial, Item.Substring(0, 1)) != true && Is_List_List_Member(Main_settings.Comments, Item) != true
                          && Is_List_List_Member(Main_settings.Operators, Item) != true && Is_List_List_Member(Main_settings.Special_Keys, Item) != true && Is_List_CharList_Member(Main_settings.Separators, Item) != true
                          && Item != "E" || Is_Constant(Item) == true)
                {
                    Result = true;
                }
            }
            return Result;
        }

        string Set_Variables(ref  string[] Source, ref int Step)
        {
            string Result = "";
            if (Step > Source.Length - 1)
            {
                Step = 0;
            }
            Result = Source[Step];
            Step++;
            return Result;
        }
        #endregion

        #region Analyzer module
        string Grid_Item = "";
        string[] Queue = new string[0];
        int Cut_Length = 0;
        string[] Wrapped_Content = new string[1];
        string[] Variable_Content = new string[0];
        int Rule_step;

        private string[] Get_Array(ref string [] Array_Sample,ref  string [] Array_Copy, ref string [] Variable_Stack)
        {
            string[] Result = Array_Sample;
            Array.Resize(ref Temp.Variables,0);
            Array.Resize(ref Variable_Stack, 0);
            Result = Add_To_Array(Result, "\r");
            foreach (string Item in Array_Sample)
            {
                if (Is_Variable(Item) == true)
                {
                   Variable_Stack = Add_To_Array(Variable_Stack, Item);
                }
            }
            for (int i=0;i<Result.Length;i++)
            {
                if (Is_Variable(Result[i]) == true)
                {
                    Result[i] = "a";
                }
            }
            Array_Copy = Result;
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
                    Result = "T6";
                    break;
                case "E8":
                    Result = "T7";
                    break;
                case "E9":
                    Result = "T8";
                    break;
                case "E10":
                    Result = "E1";
                    break;
                case "E11":
                    Result = "E2";
                    break;
                case "E12":
                    Result = "E3";
                    break;
                case "E13":
                    Result = "E4";
                    break;
                case "E14":
                    Result = "E5";
                    break;
                case "E15":
                    Result = "E6";
                    break;
                case "E16":
                    Result = "E7";
                    break;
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

        private string[] Wrap(string[] Sample_Array)
        {

            Cut_Length = 0;
            string[] Result = new string[Sample_Array.Length];
            string Last_One = Get_Value_Stack(Sample_Array)[Get_Value_Stack(Sample_Array).Length - 1];
            string[] Temp = new string[1];
            string  List = "";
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
                    List = Get_Rule(Result[Result.Length -1] +Rule_step.ToString());
                    if (List!="")
                    {
                    Queue = Add_To_Array(Queue, List);
                    }
                    foreach (string Word in  Item)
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
            return Result;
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
            Arrays.Add(Main_settings.Zero);
            return Arrays;
        }
        /*
        private void Oracle_Update(string[] Sample)
        {
            
            //textBlock5.Text = "expected symbols: ";
            if (Switcher.IsOn == false)
            {
                Switcher.Header = "Expected symbols: ";
                foreach (string Item in Sample)
                {
                    if (Item != null && Item != "\r" && Item != "\n")
                    {
                        //textBlock5.Text += Item + ", ";
                        Switcher.Header += Item + ", ";
                    }
                }
            }
            else
            {
                Switcher.Header = "Tool tips disabled";
            }
        }
        */
        string[] Oracle(int J)
        {
            string[] Result = new string[0];
            Result = Table()[J];
            string[] Temp4 = new string[Result.Length];
            for (int l = 0; l < Main_settings.Header.Length; l++)
            {
                if (Result[l] != " ")
                {
                    Temp4[l] = Main_settings.Header[l];
                }
            }
            Result = Temp4;
            return Result;
        }

        bool Is_List_CharList_Member(char [] Array ,string Sample)
        {
            bool Result = false;
            foreach (char Item in Array)
            {
                if (Item.ToString()==Sample)
                {
                    Result = true;
                    break;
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

        private string[] Analyzer(string[] Array_First)
        {
            string[] Stack = new string[1];
            Array.Resize(ref Temp.Lexem_Array, 0);
            int step = 0;
            Stack[0] = "_";         
            for (int i = 0; i < Array_First.Count(); i++)
            {
                int I = Get_Index(Main_settings.Header,Array_First[i]);
                int J = Get_Index(Main_settings.Header,Stack[(CountfoSamples(Stack) - 1)]);
                if (i > 0)
                {
                    int Oracle_Eye = Get_Index(Main_settings.Header,Array_First[i - 1]);                    
                    //List_Update(Oracle(Oracle_Eye),1);
                    //Oracle_Update(Oracle(Oracle_Eye));
                }
                if (J == -1 || I == -1)
                {
                    //textBox4.Text = "error";                   
                    break;
                }
                else
                {
                    //textBox4.Text = "correct";
                    string Pointer = Get_Table(Table())[J, I];
                    if (Pointer == "<" || Pointer == "=")
                    {
                        Array.Resize(ref Stack, Stack.Length + 1);
                        Stack[step] = Array_First[i];
                        step++;
                    }
                    else if (Pointer == ">")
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

        #endregion 

        
        private string [] Get_Rules_Queue (string[] Sample)
        {
            string[] Result = new string[0];
            for (int i = Sample.Length-1; i >= 0; i--)
            {
                if (Sample[i]!= null)
                {
                //Result[Result.Length - 1 - i] = Sample[i].ToString();
                    Result = Add_To_Array(Result, Sample[i]);
                }
            }
            return Result;
        }      

        private string Get_String(string[] Sample)
        {
            string Result = "";
            //Temp.First_Variale = "";
            //Temp.Second_Variable = "";
            foreach (string Item in Sample)
            {
                if (Is_Variable(Item) == true)
                {
                    Result += Set_Variables(ref Temp.Variables,ref Temp.Variable_Item_Number);
                }
                else
                {
                    Result += Item;
                }
            }
            return Result;
        }

        private string Get_Item(string Sample)
        {
            string Result = "";
            if (Is_Variable(Sample)==true)
            {
                Result = Set_Variables(ref Temp.Variables, ref Temp.Variable_Item_Number);
            }
            else
            {
                Result = Sample;
            }
            return Result;
        }

        #region Tree View
        private bool Is_List_List_Member(string [] Sample_Array, string Sample)
        {
            bool Result = false;
            foreach (string Item in Sample_Array)
            {
                if (Item == Sample)
                {
                    Result = true;
                    break;
                }
            }
            return Result;
        }

        private string [] Rest_of_the_Rules (string [] Rules_Sample)
        {
            string[] Result = new string[CountfoSamples(Rules_Sample)];
            if (Rules_Sample.Length>1)
            {
            int Counter = 0;
            for (int i = Rules_Sample.Length-1; i >= 1; i--)
            {
                if (Rules_Sample[i]!=null && Rules_Sample[i]!="")
                {
                Result[Counter] = Rules_Sample[i];
                Counter++;
                }
            }
            Array.Resize(ref Result, CountfoSamples(Result));
            }
            return Result;
        }

        private string[] Rest_of_The_Rules2(string[] Rules_Sample)
        {
            string [] Result = new string[0];
            for (int i = Rules_Sample.Length - 1; i >= 0; i--)
            {
                if (Rules_Sample[i]!=null && Rules_Sample[i]!="")
                {
                    Result = Add_To_Array(Result, Rules_Sample[i]);
                }
            }
            return Result;
        }

        private string[] Get_Hierachical_T_Rule_View(string [] Rules_Stack)
        {
            string[] Result = new string[0];
            int step =0;
            for (int i = 0; i < Rules_Stack.Length; i++)
            {
                if (Rules_Stack[i].Substring(0, 1) == "T")
                {
                    break;
                }
                else
                {
                    Array.Resize(ref Result, Result.Length + 1);
                    Result[step] = Rules_Stack[i];
                    step++;
                }
            }
            return Result;
        }

        private bool Quick_Search(string [] Sample, string Item)
        {
            bool Result = false;
            foreach (string Item2 in Sample)
            {
                if (Item2== Item)
                {
                    Result = true;
                    break;
                }
            }
            return Result;
        }

        private string[] Cut_Rules_List(string [] Sample,string [] Cut_Part)
        {
            string[] Result = new string[0];
            string Divisor = "";
            foreach (string Item in Rules.Second_Collection)
            {
                if (Quick_Search(Sample,Item)==true)
                {
                    Divisor = Item;
                    break;
                }
            }
            int step = 0;
            bool Divisor_Found = false;
            foreach (string Item in Sample)
            {
                if (Quick_Search(Cut_Part,Item)!= true || Divisor_Found == true)
                {
                if (Item == Divisor)
                {
                    Divisor_Found = true;
                }
                    Array.Resize(ref Result, Result.Length + 1);
                    Result[step] = Item;
                    step++;                    
                }
               
            }
           return Result;
        }

        private string[] Make_Array(List<string[]> Sample)
        {
            string[] Result = new string[1];
            foreach (string[] Item in Sample)
            {
                foreach (string Item2 in Item)
                {
                    Array.Resize(ref Result, CountfoSamples(Result) + 1);
                    Result[Result.Length - 1] = Item2;
                }
            }
            return Result;
        }

        private string[] Get_Array_By_Name(List<string[]> Rules_names, List<string[]> Collection, string Sample)
        {
            string[] Result = new string[1];
            int Index = 0;
            foreach (string Item in Make_Array(Rules_names))
            {
                if (Sample == Item)
                {
                    Result = Collection[Index];
                    break;
                }
                Index++;
            }
            return Result;
        }

        private void Set_Tree(List<string[]> Sample_List)
        {
            Groups = new ObservableCollection<PersonGroup>();
            var Groupped_Persons = new PersonGroup {GroupName =""};
            Temp.Variable_Item_Number = 0;
            foreach (string[] Sample in Sample_List)
            {
                string[] Hierarcical = new string[0];
                string[] Rules_Stack = Rest_of_the_Rules(Sample);
                Rest_of_The_Rules2(Sample);
                if (Rules_Stack.Length > 1)
                {
                    Hierarcical = Get_Hierachical_T_Rule_View(Rest_of_the_Rules(Sample));
                    Rules_Stack = Cut_Rules_List(Rules_Stack, Hierarcical);
                }

                int counter = 0;
                int counter1 = 0;
                //Temp.Variable_Item_Number = 0;
                string[] First_Rule = new string[1];
                foreach (string Item in Sample)
                {
                    if (Is_List_List_Member(Rules.First_Collection, Item) == true && Is_List_List_Member(Rules_Stack, Item) == false)
                    {
                        string[] Temp3 = Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Item);
                        First_Rule[0] = Item;
                        foreach (string Item2 in Temp3)
                        {
                            Groupped_Persons = new PersonGroup { GroupName = Get_Item(Item2) };
                            Groups.Add(Groupped_Persons);
                            if (Item2 == "E")
                            {
                                foreach (string Item3 in Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Rules_Stack[counter]))
                                {
                                    if (Item3 == "E")
                                    {
                                        string Third_Level_String = Get_String(Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Hierarcical[counter1])); 
                                        Groupped_Persons.Persons.Add(new Person { FirstName = Item3, LastName = Third_Level_String });
                                        counter1++;
                                    }
                                    else
                                    {
                                        Groupped_Persons.Persons.Add(new Person { FirstName = Get_Item(Item3) });
                                    }
                                }
                                counter++;
                            }
                        }
                    }
                }
                Temp.Should_Refresh = true;
                cvsMain.Source = Groups;
                gvZoomedOut.ItemsSource = cvsMain.View.CollectionGroups;
            }
        }
        #endregion

        #region Code optimisation
        private string Constant_Get(string [] Sample_Array,string [] Operator)
        {
            string Result = "";
            if (Sample_Array.Length>2)
            {
                if (Is_List_List_Member(Operator,Sample_Array[1]) && Is_Constant(Sample_Array[2])==true)
                {
                    Result = Sample_Array[2];
                }
            }
            return Result;
            /*
            string Result = "";
            string Temp1 = Sample_Array.Substring(1, 2);
          if (Is_Constant(Sample_Array.Substring(3,1))==true && Sample_Array.Substring(1,2) ==":=")
          {
              Result = Sample_Array.Substring(3,Sample_Array.Length-3);
          }
          return Result;
           */
        }
        private string Eq_Operator_get (string [] Sample_Array,string [] Operator)
        {
            string Result = "";
            if (Sample_Array.Length>=2)
            {
                if (Is_Variable(Sample_Array[0]) ==true && (Is_List_List_Member(Operator,Sample_Array[1])))
                {
                    Result = Sample_Array[0];
                }
            }
            return Result;
            /*
            string Result = "";
            if (Is_Variable(Sample_Array.Substring(0,1)) == true && Sample_Array.Substring(1,2) == ":=")
            {
                Result = Sample_Array.Substring(0,1);
            }
            return Result;
            */
        }
        private string [] Replacement (string [] Sample,string Replace_Element,int Replace_Index)
    {
        string[] Result = new string[0];
        for (int i=0; i<Sample.Length;i++)
        {
            if (i == Replace_Index)
            {
                Result = Add_To_Array(Result, Replace_Element);
            }
            else
            {
                Result = Add_To_Array(Result, Sample[i]);
            }
        }
        return Result;
    }


        string operation(string []  Sample)
        {
            string Result = "";
            return Result;
        }

        private void Optimisation_2(List<string[]> Sample_List)
        {
            Temp.OptimisationGroup = new ObservableCollection<Temp.OperatorGroup>();
            var Groupped_Items = new Temp.OperatorGroup { GroupName = "" };
            string Replace_Item = "";
            string Alredy_Known = "";
            foreach (string[] Sample in Sample_List)
            {
                string[] Hierarcical = new string[0];
                string[] Rules_Stack = Rest_of_the_Rules(Sample);
                Rest_of_The_Rules2(Sample);
                if (Rules_Stack.Length > 1)
                {
                    Hierarcical = Get_Hierachical_T_Rule_View(Rest_of_the_Rules(Sample));
                    Rules_Stack = Cut_Rules_List(Rules_Stack, Hierarcical);
                }
                int counter = 0;
                int counter1 = 0;
                int counter3 = 0;
                string[] First_Rule = new string[1];
                string[] Operational_array = new string [0];
                string[] Previous_triad = new string[0];
                bool First_Time = true;
                foreach (string Item in Sample)
                {
                    First_Rule[0] = Item;
                    if (Is_List_List_Member(Rules.First_Collection, Item) == true && Is_List_List_Member(Rules_Stack, Item) == false && First_Rule[0]!="F2")
                    {
                        string[] Temp3 = Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Item);
                        foreach (string Item2 in Temp3)
                        {
                            if (Is_List_List_Member(Main_settings.Operators, Item2) == true)
                            {
                                Groupped_Items = new Temp.OperatorGroup { GroupName = Get_Item(Item2)};
                                Temp.OptimisationGroup.Add(Groupped_Items);
                                string[] Equation_Array = Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Rules_Stack[counter]);
                                if (Is_List_List_Member(Equation_Array,"E")==true)
                                {
                                   foreach (string Item3 in Equation_Array)
                                   {
                                    if (Item3 == "E")
                                    {
                                        string[] Temp_Array = Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Hierarcical[counter1]);
                                        //string Third_Level_String = Get_String(Temp_Array);
                                        string[] Triad = new string[0];
                                        Triad = Lex_analyzer(Get_String(Temp_Array).ToCharArray(), ref Temp.Temp_Lex_Array);
                                        if (Is_List_List_Member(Main_settings.Eq_Oparetors,Triad[1])==true)
                                        {
                                            Alredy_Known = Constant_Get(Triad,Main_settings.Eq_Oparetors);
                                            Replace_Item = Eq_Operator_get(Triad,Main_settings.Eq_Oparetors);
                                        }
                                        if (Array_Compare(Previous_triad,Triad)!=true)
                                        {
                                            Previous_triad = Triad;
                                            if (Replace_Item == "" || Triad[0]!= Replace_Item)
                                            {
                                                Groupped_Items.Operator.Add(new Temp.Operator { FirstName = (counter1 + 1).ToString(), LastName =  Array_to_string(Triad) });
                                            }
                                            else if (Triad[0] == Replace_Item && Is_List_List_Member(Main_settings.Eq_Oparetors, Triad[1]) == false)
                                            {
                                                Groupped_Items.Operator.Add(new Temp.Operator { FirstName = (counter1 + 1).ToString(), LastName =Array_to_string(Replacement(Triad,Alredy_Known,0)) });
                                            }
                                            else if (Triad[0] == Replace_Item && Is_List_List_Member(Main_settings.Eq_Oparetors,Triad[1])==true)
                                            {
                                                Groupped_Items.Operator.Add(new Temp.Operator { FirstName = (counter1 + 1).ToString(), LastName = Array_to_string(Triad) });
                                            }
                                            Operational_array = Add_To_Array(Operational_array, Array_to_string(Previous_triad));
                                        }
                                        else
                                        {
                                            Groupped_Items.Operator.Add(new Temp.Operator { FirstName = (counter1+1).ToString() , LastName = "Same as " + (counter1).ToString() });
                                        }
                                        counter1++;
                                    }
                                    else if (Is_List_List_Member(Rules.T1, Item3) != true )
                                    {
                                        Groupped_Items.Operator.Add(new Temp.Operator { FirstName = Get_Item(Item3) });
                                    }                                   
                                  }
                                }
                                else
                                {
                                    counter1++;
                                    string Third_Level_String = Get_String(Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Rules_Stack[counter]));
                                    if (Is_List_List_Member(Operational_array,Third_Level_String)!= true)
                                    {
                                    Groupped_Items.Operator.Add(new Temp.Operator { FirstName =counter1.ToString(), LastName = Third_Level_String });
                                    }
                                    else
                                    {
                                    string test =Get_String(Equation_Array);
                                    Groupped_Items.Operator.Add(new Temp.Operator { FirstName =counter1.ToString(), LastName = "same as " + (Get_Index(Operational_array,test) + 1).ToString() });
                                    }
                                }
                                counter++;
                            }
                        }
                    }
                    else if (First_Rule[0] == "F2" && T_Rule_Privacy(Sample,counter3)==false && Do_Rule_Privacy(Sample,Sample.Length - counter3)==false)
                    {
                        string[] Temp3 = Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), First_Rule[0]);
                        Groupped_Items = new Temp.OperatorGroup { GroupName =Get_String( Operator_Searcher(Temp3)) };
                        Temp.OptimisationGroup.Add(Groupped_Items);
                        Groupped_Items.Operator.Add(new Temp.Operator { FirstName = "1", LastName = Get_String (Temp3) });

                    }
                    counter3++;
                }
            }
        }

        private string[] Add_To_Array(string [] Sample_Array,string Sample)
        {
           string [] Result = new string[0];
           Array.Resize(ref Sample_Array, CountfoSamples(Sample_Array)+1);
           Sample_Array[CountfoSamples(Sample_Array)] = Sample;
           Result = Sample_Array;
           return Result;
        }

        private string[] Reverse_Array(string[] Sample)
        {
            string[] Result = new string[0];
            for (int i = Sample.Length-1; i >= 0; i--)
            {
                Result = Add_To_Array(Result, Sample[i]);
            }
            return Result;
        }

        private string [] Operator_Searcher (string [] Sample)
        {
            string[] Result = new string[0];

            foreach (string Item in Sample)
            {
                if ((Is_List_List_Member(Main_settings.Special_Keys,Item) == true || Is_List_List_Member(Main_settings.Operators,Item)==true) && Is_List_List_Member(Rules.T1,Item)!= true)
                {
                    Result = Add_To_Array(Result, Item);
                }
            }
            return Result;
        }

         private string[] Code_Optimisator(string [] Sample)
        {
            string[] Result = new string[0];
            foreach (string Item in Sample)
            {
                if (Is_List_List_Member(Rules.Second_Collection,Item) != true)
                {
                    foreach (string Item2 in Operator_Searcher(Get_Array_By_Name(Get_Rules_Name_List(), Get_Rules_List(), Item)))
                    {
                        Result = Add_To_Array(Result, Item2);
                    }
                }
            }
            return Result;
        }
        #endregion


         private string [] Lex_analyzer(char [] Sample_Array,ref string [] Lex_Array)
         {
             string[] Result = new string[0];
             Grid_Item = "";
             Array.Resize(ref Lex_Array, 0);
             for (int i = 0; i < Sample_Array.Count(); i++)
             {
                 if (Compare(Sample_Array[i], Main_settings.Separators) == true)
                 {
                     Add_Item(Grid_Item,ref Lex_Array);
                 }
                 else if (Special(Sample_Array,ref Lex_Array, Main_settings.Special_Keys, i) == true)
                 {
                     i = i + Grid_Item.Length - 1;
                     Add_Item(Grid_Item,ref Lex_Array);

                 }
                 else if (Comment(Sample_Array, Main_settings.Comments, i) == true)
                 {
                     Add_Item(Grid_Item,ref Lex_Array);
                     i += Wrap_Comments(Sample_Array, i);
                 }
                 else if (i == Sample_Array.Length - 1)
                 {
                     Grid_Item += Sample_Array[i];
                     Add_Item(Grid_Item, ref Lex_Array);
                     break;
                 }
                 else
                 {
                     Grid_Item += Sample_Array[i];
                 }
             }
             Result = Lex_Array;
             return Result;
         }

        private void RichEditBox_TextChanged(object sender, RoutedEventArgs e)
        {
            Rule_step = 0;
            Array.Resize(ref Wrapped_Content, 1);
            Wrapped_Content[0] = null;
            string Text;
            Array.Resize(ref Queue, 0);
            //ListView1.Items.Clear();
            RichEditBox.Document.GetText(Windows.UI.Text.TextGetOptions.None, out Text);
            char[] Temp_array = Text.ToCharArray();
            Lex_analyzer(Temp_array,ref Temp.Lexem_Array);
           Analyzer(Get_Array(ref Temp.Lexem_Array, ref Temp.Lexem_Array_Copy, ref Temp.Variables));
           Set_Tree(Get_hierarhy_List_2(Queue));
           Optimisation_2(Get_hierarhy_List_2(Queue));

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

        private void List_Update(string[] Array, int Number_of_list_view)
        {
            switch (Number_of_list_view)
            {
                case 1:
                    //ListView1.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null && Item!= "\r")
                        {
                            //ListView1.Items.Add(Item);
                        }
                    }
                    break;
                case 2:
                    //ListView2.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if (Item != null)
                        {
                            //ListView2.Items.Add(Item);
                        }
                    }
                    break;
                case 3:
                    //ListView3.Items.Clear();
                    foreach (string Item in Array)
                    {
                        if(Item!=null)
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
       
        #region Buttons
        private void Button2_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void Button1_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(Code_optimisation));
            /*
            var MsgBox = new MessageDialog("English characters only", "Warning");
            MsgBox.Commands.Add(new UICommand("Ok", (UICommandInvokedHandler) =>
            {
                Application.Current.Exit();
            }));
            MsgBox.Commands.Add(new UICommand("No"));
            await MsgBox.ShowAsync();
             */
        }
        #endregion 
        /*
        private void Switcher_Toggled(object sender, RoutedEventArgs e)
        {
            if (Switcher.IsOn == true)
            {
                Switcher.Header = "Tool tips disabled";
            }
        }
         * */
    }
}
