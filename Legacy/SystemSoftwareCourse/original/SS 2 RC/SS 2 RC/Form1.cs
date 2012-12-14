using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace SS_2_RC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }       
        private void button1_Click(object sender, EventArgs e)
        {
            Stream StreamOne = null;
            string Path= "";
            OpenFileDialog OpenFileRightNow = new OpenFileDialog();
            OpenFileRightNow.InitialDirectory =  "C:\\Users\\Alex\\Desktop";
            OpenFileRightNow.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            OpenFileRightNow.FilterIndex = 1;
            OpenFileRightNow.RestoreDirectory = true;

            if (OpenFileRightNow.ShowDialog()== DialogResult.OK)
            {
                try
                {
                    if ((StreamOne = OpenFileRightNow.OpenFile()) != null)
                    {
                        Path = OpenFileRightNow.FileName;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка открытия файла. Попробуйте еще раз " + ex.Message);
                }
            }
            richTextBox1.Text = System.IO.File.ReadAllText(Path);
            //dataGridView1.Rows.Add(150);
            Main_Module(true);
        }
        char [] One_symbol_Alpha = new char[] {'a','b','c','d','f','g','h','i','k','m','n','o','p','s','t','r','q','w','e','y','u','j','z','x','v','l'};
        char[] One_Symbol_Decimial = new char[] { '1','2','3','4','5','6','7','8','9','0','.','E'};
        char[] Separators = new char[] { '(', ')','{','}', ';', ' ','\n','/',':','=','<','>', '+','-','*'};
        string[] Operators = new string[] { "for", "do","//",":=","then","if", "true", "false","xor","or","not","and"};
        string[] Special_Keys = new string[] {"<",">","=", ":="};
        int k = 0;
        int g = 0;
        private void Main_Module(bool FirstTime)
        {
            int auf = 0;
            if (FirstTime == true)
            {
            foreach (string Item in Find_streams())
            {
                if (Item != null)
                {
                dataGridView1.Rows.Add(1);
                dataGridView1.Rows[auf].Cells[0].Value = (auf+1).ToString();
                dataGridView1.Rows[auf].Cells[1].Value = Item;
                dataGridView1.Rows[auf].Cells[2].Value = Recognize_Words(Item);
                auf++;
                }
            }
            }
            else 
            {
                dataGridView1.Rows.Clear();
                foreach (string Item in Find_streams())
                {
                    if (Item != null)
                    {
                        dataGridView1.Rows.Add(1);
                        dataGridView1.Rows[auf].Cells[0].Value = (auf + 1).ToString();
                        dataGridView1.Rows[auf].Cells[1].Value = Item;
                        dataGridView1.Rows[auf].Cells[2].Value = Recognize_Words(Item);
                        auf++;
                    }
                }
            }
        }
        private string [] Find_streams()
        {

            char[] Temp = richTextBox1.Text.ToCharArray();
            string[] First_Array = new string [Temp.Count()];
            string Word = "";
            int g = 0;
            int k = 0;
            for (int i = 0; i < Temp.Count() - 1; i++)
            {

                if (Fast_Search(Temp[i], Separators) == false)
                {
                    Word += Temp[i];
                }
                else
                {
                    if (M1.Temp != ' ' && M1.Temp != '\n' && M1.Temp!=':' && M1.Temp!= '/')
                    {
                        if (Word != "")
                        {
                            First_Array[k] = Word;
                            k++;
                            Word = "";
                        }
                        First_Array[k] = M1.Temp.ToString();                       
                        k++;
                    }
                    if (M1.Temp == ':' || M1.Temp == '/')
                    {
                        if (Word != "")
                        {
                            First_Array[k] = Word;
                            k++;
                            Word = "";
                        }
                        First_Array[k] = Two_Symbols_separators(Temp[i], Temp[i + 1]);
                        i++;
                        k++;
                    }

                    if (Word != "")
                    {
                        First_Array[k] = Word;
                        k++;
                        Word = "";
                    }
                }
            }
            return First_Array;
           
        }
        private string Recognize_Words(string Item)
        {
            string Result = "";
            if(Item!= "")
            {
            Result = WholeWord(Item);
            if (Result == "" && Item.Count()== 1)
            {
            Result = One_Symbol(Item);  
            }
            if (Result == "")
            {
                Result = Varriable(Item);
            }
            if (Result == "")
            {
                Result = Unrecognized_Item(Item);
            }
            }
            return Result;
        }
        private int MaxCount(string [] Array)
        {
            int Result = 0;
            foreach (string Item in Array )
            {
                if (Item.Count() > Result)
                {
                    Result = Item.Count();
                }
            }
            return Result;
        }
        private string WholeWord(string Item)
        {
            string Result = "";
            foreach (string Item2 in Operators)
            {
                if (Item2 == Item)
                {
                    switch (Item2)
                    {
                        case ":=":
                            Result = "Знак присваивания";
                            break;
                        case "//":
                            Result = "Комментарий";
                            break;
                        case "true":
                            Result = "Константа";
                            break;
                        case "false":
                            Result = "Константа";
                            break;
                        default:
                            Result = "Ключевое слово";
                            break;

                    }
                }
            }
            return Result;
        }
        private string One_Symbol(string Item)
        {
            string Result = "";
            foreach (char Item2 in Separators)
            {
               if (Item2.ToString () == Item)
               {
                   switch (Item2)
                   {
                       case '(':
                           Result = "открывающаяся круглая скобка";
                           break;
                       case ')':
                           Result = "закрывающаяся круглая скобка";
                           break;
                       case ';':
                           Result = "точка с запятой";
                           break;
                       case '{':
                           Result = "открывающаяся фигурная скобка";
                           break;
                       case '}':
                           Result = "закрывающаяся фигурная скобка";
                           break;
                       case '+':
                           Result = "знак плюс";
                               break;
                       case '-':
                           Result = "Знак минус";
                           break;
                       case '=':
                           Result = "знак равентсва";
                           break;
                       case '<':
                           Result = "знак больше";
                           break;
                       case '>':
                           Result = "знак меньше";
                           break;
                       case '*':
                           Result = "знак умноженя";
                           break;
                   }
               }
            }
            return Result;
        }
        private string  Varriable(string Item)
        {
            string Result = "";
            bool One = false;
            bool Two = true;
            foreach (char Character in One_symbol_Alpha)
            {
                if (Convert.ToString(Character).Substring(0, 1) == Item.Substring(0, 1))
                {
                    One = true;
                    break;
                }
            }
            for (int i = 0; i < Item.Count(); i++)
            {
                if (Item.Substring(i, 1) == ('.').ToString())
                {
                    Two = false;
                    break;
                }
            }
            if (One == true && Two == true)
            {
                Result = "Переменная";
            }
            if (Result != "Переменная")
            {
            Result = Constant(Item);
            }
            return Result;
        }
        private string Constant(string Item)
        {
            string Result = "";
            int k = 0;
            int Fehler = 0;
            for (int j = 0; j < Item.Count(); j++)
            {
                string KL = Item.Substring(j, 1);
                if (KL == ".")
                {
                    Fehler++;
                }
            }
            for (int i =0 ; i< Item.Count();i++)
            {
             for (int j =0 ; j < One_Symbol_Decimial.Count();j++)
             {
                 if (Item.Substring(i,1) == One_Symbol_Decimial[j].ToString().Substring(0,1))
                 {
                     k++;
                     break;
                 }
             }
             
                if (Fehler >=2)
                {
                    Result = "Ошибка при объявлении константы";
                }
                else if (k== Item.Count())
                {
                    Result = "Константа";
                }
            }

            return Result;
        }
        private string Unrecognized_Item(string Item)
        {
            string Result = "";
            bool One = false;
            bool Two = false;
            foreach (char Dec in One_Symbol_Decimial)
            {
                if (Dec.ToString() == Item.Substring(0,1))
                {
                    One = true;
                }
            }

            Two = AnyCharacters(Item);

            if (Two == true && One == true)
            {
                Result = "Ошибка при объявлении лексемы!";
            }
            return Result;
        }
        private bool AnyCharacters(string Item)
        {
            bool Result = false;
            int k = 0;
            for (int i = 0; i < Item.Count(); i++)
            {
                for (int j = 0; j < One_symbol_Alpha.Count();j++)
                {
                    if (Item.Substring(i, 1) == One_symbol_Alpha[j].ToString().Substring(0, 1))
                    {
                        k++;
                        break;
                    }
                }
                if (k >=1)
                {
                    Result = true;
                }
            }

           return Result;
        }
        public static class M1
        {
            public static char Temp = ' ';
            public static string Temp2 = "";
            public static string Operator = "";
            public static string[] T_Array = new string[15];
            public static string[] M_Array = new string[15];
        }
        private bool Fast_Search(char Temp, char [] Array)
        {
            bool result = false;
            foreach (char Item in Array)
            {
                if (Item == Temp)
                {
                    result = true;
                    M1.Temp = Item;
                    break;
                }               
                else
                {
                    result = false;
                }
            }
            return result;
        }
        private string Two_Symbols_separators(char S, char S1)
        {
            string Result="";
            if (S.ToString() == "/"&& S1.ToString() == "/")
            {
                Result = "//";
            }
            else if (S.ToString() == ":" && S1.ToString() == "=")
            {
                Result = ":=";
            }
            return Result;
        }
        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {

        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            Main_Module(false);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            treeView1.BeginUpdate();
            treeView1.Nodes.Add("S");
            foreach (string Item in Find_streams ())
            {
                Rule_F (Item);
            }
            treeView1.EndUpdate();
            treeView1.ExpandAll ();
        }
        private void Rule_F (string Item)
        {
            if (Item == "for" || Item == ")" || Item == "(")
            {
                if (Item == "for")
                {
                    treeView1.Nodes[0].Nodes.Add ("F");
                    treeView1.Nodes[0].Nodes[0].Nodes.Add (Item);
                }
               /* if (Item == "(" || Item == ")")
                {
                    treeView1.Nodes[0].Nodes[step1].Nodes[0].Nodes.Add (Item);
                }  */
                else
                {
                    treeView1.Nodes[0].Nodes[step1].Nodes.Add (Item);
                }
            }
            else if (Item == "do")
            {
                treeView1.Nodes[0].Nodes[step1].Nodes.Add (Item);
                step1++;
            }
            else if (Find_Var (Item,One_symbol_Alpha) == true || Find_Var2(Item,Special_Keys) || Item =="(" || Item == "(")
            {   if (step2 ==0)
            {
                treeView1.Nodes[0].Nodes[0].Nodes[0].Nodes.Add ("T");  
            }
                treeView1.Nodes[0].Nodes[0].Nodes[0].Nodes[step3].Nodes.Add (Item);
                step2++;
                    if (step2>2)
                    {
                step2 = 0;
                step3++;
                    }
              
            } 

        }
        string[] TEMP3 = new string[3];
        int step1 = 0;
        int step2 = 0;
        int step3 = 0;
        bool variable = false;
        int varcount = 0;
        int TEMP_CHARACTER = 0;
        private void T_for (string Item)
        {
            
           
        }
        private void T_var ()
        {

        }
        private bool Find_Var(string Item, char [] Array)
        {
            bool Is_VAriable = false;
            foreach (char A in Array)
            {
                if (Item == A.ToString())
                {
                    Is_VAriable = true;
                    break;
                }
            }
            return Is_VAriable;
        }
        private bool Find_Var2 (string Item, string[] Array)
        {
            bool Is_VAriable = false;
            foreach (string A in Array)
            {
                if (Item == A.ToString ())
                {
                    Is_VAriable = true;
                    break;
                }
            }
            return Is_VAriable;
        }
        private void richTextBox1_TextChanged_1(object sender, EventArgs e)
        {
            Main_Module(false);
        }       
    }
}
