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

namespace SS_5
{
    /// <summary>
    /// Пустая страница, которую можно использовать саму по себе или для перехода внутри фрейма.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            bottomAppBar.IsOpen = true;
            //this.NavigationCacheMode = NavigationCacheMode.Enabled;
            Main_Process();
            //bottomAppBar.IsOpen = true;
        }

        /// <summary>
        /// Вызывается перед отображением этой страницы во фрейме.
        /// </summary>
        /// <param name="e">Данные о событиях, описывающие, каким образом была достигнута эта страница.  Свойство Parameter
        /// обычно используется для настройки страницы.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
        }
        /*
        void List_Update(string [] Sample, int N)
        {

            switch (N)
            {
                case 1:
                    {
                        ListView1.Items.Clear();
                        foreach (string Item in Sample)
                        {
                            if (Item != null)
                            {
                                ListView1.Items.Add(Item);
                            }
                        }
                    }
                    break;
                case 2:
                    {
                        ListView2.Items.Clear();
                        foreach (string Item in Sample)
                        {
                            if (Item!=null)
                            {
                            ListView2.Items.Add(Item);
                            }
                        }
                    }
                    break;
            }
        }
        */

        #region Lex_Analyzer
        string Grid_Item = "";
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

        private string[] Add_To_Array(string Sample,string[] Sample_Array)
        {
            string[] Result = new string[0];
            Array.Resize(ref Sample_Array, CountfoSamples(Sample_Array) + 1);
            Sample_Array[CountfoSamples(Sample_Array)] = Sample;
            Result = Sample_Array;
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

        private string Get_Sample(char[] Array, int first, int last)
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
                else if (Temp.temp == 1 && Array[j].ToString() == MainSettings.Comments[1])
                {
                    Result = j - (i - Temp.temp);
                    break;
                }
            }
            return Result;
        }

        private void Add_Item(string Item, ref string[] Main_Array)
        {
            if (Item != "")
            {
                //Temp.Lexem_Array = Add_To_Array(Temp.Lexem_Array, Item);
                Main_Array = Add_To_Array(Item, Main_Array);
                Grid_Item = "";
            }
        }

        private bool Special(char[] Array,ref string[] Main_Array, string[] Keys, int i)
        {
            bool Result = false;
            foreach (string Item in Keys)
            {
                if (Item.Length <= Array.Count() - i && Item == Get_Sample(Array, i, Item.Length))
                {
                    Add_Item(Grid_Item, ref Main_Array);
                    Grid_Item += Item.ToString();
                    Result = true;
                }
            }
            return Result;
        }
                
        string[] Lexem_Analyzer(char[] Sample_Array, ref string[] Lex_Array)
        {
            string[] Result = new string[0];
            Array.Resize(ref Lex_Array, 0);
            for (int i = 0; i < Sample_Array.Count(); i++)
            {
                if (Compare(Sample_Array[i], MainSettings.Separators) == true)
                {
                    Add_Item(Grid_Item, ref Result);
                }
                else if (Special(Sample_Array,ref Result, MainSettings.Special_Keys, i) == true)
                {
                    i = i + Grid_Item.Length - 1;
                    Add_Item(Grid_Item,ref Result);

                }
                else if (Comment(Sample_Array, MainSettings.Comments, i) == true)
                {
                    Add_Item(Grid_Item,ref Result);
                    i += Wrap_Comments(Sample_Array, i);
                }
                else if (i == Sample_Array.Length - 1)
                {
                    Grid_Item += Sample_Array[i];
                    Add_Item(Grid_Item,ref Result);
                    break;
                }
                else
                {
                    Grid_Item += Sample_Array[i];
                }
            }
            Lex_Array = Result;
            return Result;
        }
        #endregion

        #region Variable Check
        bool Is_Constant(string Sample)
        {
            bool Result = false;
            int Compare_Index = 0;
            for (int i = 0; i < Sample.Length; i++)
            {
                if (Is_List_List_Member(MainSettings.Decimial, Sample.Substring(i, 1)) == true)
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

        private bool Is_List_List_Member(string[] Sample_Array, string Sample)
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

        bool Is_List_CharList_Member(char[] Array, string Sample)
        {
            bool Result = false;
            foreach (char Item in Array)
            {
                if (Item.ToString() == Sample)
                {
                    Result = true;
                    break;
                }
            }
            return Result;
        }

        bool Is_Variable(string Item)
        {
            bool Result = false;
            if (Item != null)
            {
                if (Is_List_List_Member(MainSettings.Decimial, Item.Substring(0, 1)) != true && Is_List_List_Member(MainSettings.Comments, Item) != true
                          && Is_List_List_Member(MainSettings.Operators, Item) != true && Is_List_List_Member(MainSettings.Special_Keys, Item) != true && Is_List_CharList_Member(MainSettings.Separators, Item) != true
                          && Item != "E" && Is_List_List_Member(MainSettings.Types,Item)!=true /*|| Is_Constant(Item) == true*/)
                {
                    Result = true;
                }
            }
            return Result;
        }
        #endregion

        #region Oracle

        private List<string[]> Table()
        {
            List<string[]> Arrays = new List<string[]>();
            Arrays.Add(MainSettings.Beginning);
            Arrays.Add(MainSettings.Type);
            Arrays.Add(MainSettings.Var);
            Arrays.Add(MainSettings.Semicolon);
            Arrays.Add(MainSettings.T);
            Arrays.Add(MainSettings.colon);
            Arrays.Add(MainSettings.comma);
            Arrays.Add(MainSettings.A);
            Arrays.Add(MainSettings.Open_Braket);
            Arrays.Add(MainSettings.Close_Braket);
            Arrays.Add(MainSettings.C);
            Arrays.Add(MainSettings.ARRAY);
            Arrays.Add(MainSettings.OF);
            Arrays.Add(MainSettings.D);
            Arrays.Add(MainSettings.EQ);
            Arrays.Add(MainSettings.End);
            return Arrays;
        }

        string[] Oracle(int J)
        {
            string[] Result = new string[0];
            Result = Table()[J];
            string[] Temp4 = new string[Result.Length];
            for (int l = 0; l < MainSettings.Header.Length; l++)
            {
                if (Result[l] != " ")
                {
                    Temp4[l] = MainSettings.Header[l];
                }
            }
            Result = Temp4;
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

        private void Get_Array(ref string [] Sample)
        {
            Sample = Add_To_Array("\r", Sample);
        }

        private void Oracle_lIst_Upd(string [] Sample)
        {
            OracleLst.Items.Clear();
            foreach (string Item in Sample)
            {
                if (Item!= null & Item!="" && Item!= "\r" && Item!= "\n")
                {
                    OracleLst.Items.Add(Intepreneur(Item));
                }
            }
        }

        private string Intepreneur(string Sample)
        {
            string Result = "";
            switch (Sample)
            {
                case "t": Result = "тип данных";
                    break;
                case "c": Result = "скалярный тип";
                    break;
                case "d": Result = "десятичное число";
                    break;
                case "a": Result = "символ ',' или ']'";
                    break;
                case "var": Result = "переменная";
                    break;
                default: Result = Sample;
                    break;
            }
            return Result;
        }

        private string[] Analyzer(string [] Array_First)
        {
            string[] Stack = new string[0];
            Stack = Add_To_Array("_",Stack);
            for (int i = 0; i < Array_First.Length;i++)
            {
                //int I = Get_Index(MainSettings.Header, Array_First[i]);
                //int J = Get_Index(MainSettings.Header, Stack[(CountfoSamples(Stack)-1]);
                 if (i > 0)
                {
                    int Oracle_Eye = Get_Index(MainSettings.Header,Array_First[i - 1]);
                     if (Oracle_Eye!= -1)
                     {
                        Oracle_lIst_Upd( Oracle(Oracle_Eye));
                     }
                }
            }

            return Stack;
        }
        #endregion

        #region Types Collection
        public class Types
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public string Comment { get; set; }
        }
        public class Types_Group
        {
            public string GroupName { get; set; }
            public ObservableCollection<Types> Types_List { get; set; }
            public Types_Group()
            {
                Types_List = new ObservableCollection<Types>();
            }
        }

        private ObservableCollection<Types_Group> T_Group;
        #endregion

        #region Variables Collection
        public class Variables
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public string Comment { get; set; }
        }
        public class Variables_Groups
        {
            public string GroupName { get; set; }
            public ObservableCollection<Variables> Variables_List { get; set; }
            public Variables_Groups()
            {
                Variables_List = new ObservableCollection<Variables>();
            }
        }

        private ObservableCollection<Variables_Groups> V_Group;
        #endregion

        private string[] Types_Searcher(string [] Sample_Array)
        {
            T_Group = new ObservableCollection<Types_Group>();
            var Groupped_Types = new Types_Group { GroupName = "" };
            string[] Result = new string[0];
            string[] Temp_Cut = new string[0];
            string Prev_Item = "";
            //Groupped_Types = new Types_Group { GroupName = "Types" };
            foreach (string Item in Sample_Array)
            {
                if (Item != "var")
                {
                    Temp_Cut = Add_To_Array(Item, Temp_Cut);
                    Prev_Item = Item;                   
                }
                else
                {
                    break;
                }
            }
            foreach (string Item in Temp_Cut)
            {
                if (Is_Variable(Item) == true)
                {
                    Groupped_Types = new Types_Group { GroupName = Item };
                    T_Group.Add(Groupped_Types);
                }
                else if (Is_List_List_Member(MainSettings.Types,Item) == true)
                {
                    Groupped_Types.Types_List.Add(new Types { Name = Item });
                }
            }
           cvsMain.Source = T_Group;
           gvZoomedOut.ItemsSource = cvsMain.View.CollectionGroups;
            return Result;           
        }
        /*
        private string[] Types_List(ObservableCollection<Types_Group> Sample_Collection)
        {
            string[] Result = new string[0];
            foreach (var Item in Sample_Collection)
            {
                string T = Item.GroupName;
                foreach (var Item2 in Item.Types_List)
                {
                    string TT = Item2.Name;
                }
            }
            return Result;
        }
        */
        private string[] Types_List(ObservableCollection<Types_Group> Sample_Collection)
        {
            string[] Result = new string[0];
            foreach (var Item in Sample_Collection)
            {
                Result = Add_To_Array(Item.GroupName, Result);
            }
            return Result;
        }
        private string[] Get_Construction_Array(string [] Sample,int Index)
        {
            string[] Result = new string[0];
            for (int i = Index; i < Sample.Length; i++)
            {
                if (Is_List_List_Member(Types_List(T_Group), Sample[i]) == true)
                {
                    Result = Add_To_Array(Sample[i], Result);
                    break;
                }
                else
                {
                    Result = Add_To_Array(Sample[i], Result);
                }
            }
            return Result;
        }
        private int Type_Space(string Sample)
        {
            int Result = 0;
            switch (Sample)
            {
                case "int":
                    Result = 4;
                    break;
                case "char":
                    Result = 1;
                    break;
            }
            return Result;
        }
        private string Simple_Counter(string Sample, ObservableCollection<Types_Group> Sample_Collection)
        {
            string Result = "";
            foreach (var Item in Sample_Collection)
            {
                if (Item.GroupName == Sample)
                {
                    foreach (var Item2 in Item.Types_List)
                    {
                      Result = Item2.Name;
                    }
                }
            }
            return Result;
        }
        private int Complex_Counter(string[] Sample, ObservableCollection<Types_Group> Sample_Collection)
        {
            int Result = 0;
            string[] Temp = new string[0];
            int Type_Multiplier = 0;
            int Temp_Multiplier = 1;
            foreach (string Item in Sample)
            {
                if (Is_Constant(Item) ==true)
                {
                Temp = Add_To_Array(Item, Temp);
                }
                else if (Is_List_List_Member(Types_List(T_Group),Item)==true)
                {
                    Type_Multiplier = Type_Space(Simple_Counter(Item, T_Group));
                }
            }
            for (int i = 0; i < Temp.Length; i++)
            {
                    Temp_Multiplier = Temp_Multiplier * Convert.ToInt32(Temp[i]);
                
            }
            Result = Type_Multiplier * Temp_Multiplier;
            return Result;
        }
        private int Variables_Searcher(string[] Sample_Array)
        {
            V_Group = new ObservableCollection<Variables_Groups>();
            var Variables = new Variables_Groups { GroupName = "" };
            int Result = 0;
            bool Start = false;
            for (int i=0;i<Sample_Array.Length;i++)
            {
                if (Sample_Array[i] == "var")
                {
                    Start = true;
                }
                else if (Start == true && Is_Variable(Sample_Array[i]) == true && Is_List_List_Member(Types_List(T_Group), Sample_Array[i]) != true)
                {
                    //Result = Add_To_Array(Item,Result);
                    Variables = new Variables_Groups { GroupName = Sample_Array[i] };
                    V_Group.Add(Variables);
                }
                else if (Is_List_List_Member(Types_List(T_Group), Sample_Array[i]) == true)
                {
                    Variables.Variables_List.Add(new Variables { Name =Type_Space(Simple_Counter( Sample_Array[i],T_Group)).ToString() });
                    //Simple_Counter(Sample_Array[i], T_Group);
                }
                else if (Sample_Array[i] == "array")
                {
                   // Complex_Counter(Get_Construction_Array(Sample_Array, i), T_Group);
                    Variables.Variables_List.Add(new Variables { Name = Complex_Counter(Get_Construction_Array(Sample_Array, i), T_Group).ToString() });
                    i=i+Get_Construction_Array(Sample_Array, i).Length;
                }
            }
            foreach (var Item in V_Group)
            {
                foreach (var Item2 in Item.Variables_List)
                {
                    Result += Convert.ToInt32(Item2.Name);
                }
            }
            return Result;
        }
        private int Cuter(int Sample)
        {
            int Result = 0;
            if (Sample > 1024)
            {
               // Result
            }
            return Result;
        }
        bool First_time = true;
        private void RichEditBox_TextChanged(object sender, RoutedEventArgs e)
        {
            Main_Process();
        }
        private void  Main_Process()
        {
            char[] Temp_array;
            if (First_time == true &&  MainSettings.Selected_Item != "")
            {
                RichEditBox.Document.SetText(Windows.UI.Text.TextSetOptions.None, MainSettings.Selected_Item);
                Temp_array = MainSettings.Selected_Item.ToCharArray();
                First_time = false;
            }
            else
            {
                string Text;
                RichEditBox.Document.GetText(Windows.UI.Text.TextGetOptions.None, out Text);
                Temp_array = Text.ToCharArray();
            }
            Lexem_Analyzer(Temp_array, ref Temp.Lexem_Array);
            Types_Searcher(Temp.Lexem_Array);
            Count.Text = Variables_Searcher(Temp.Lexem_Array).ToString();
            Get_Array(ref Temp.Lexem_Array);
            Analyzer(Temp.Lexem_Array);
            
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(Samples_choose));        
            
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            bottomAppBar.IsOpen = false;
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            Main_Process();
            TopAppBar.IsOpen = false;
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            TopAppBar.IsOpen = false;
        }
    }
}
