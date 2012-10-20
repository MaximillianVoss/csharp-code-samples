using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace System_software_step_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] Alphavite = new string [15] {"for","{","}","(",")",";","do","<",">",":=","=","if","or","then","and"};

        private void Form1_Load(object sender, EventArgs e)
        {
            richTextBox1.Text = System.IO.File.ReadAllText("C:\\Users\\Alex\\Desktop\\Code File.txt");
            dataGridView1.Rows.Add(Analyze_Module(Alphavite).Length);
        }
        private bool Search(string[] Alphavite, char Text)
        {
            bool Result = false;
            foreach (string Item in Alphavite)
            {
                if (Item.Length == 1 && Text == Convert.ToChar(Item))
                {
                    Result = true;
                }
            }
            return Result;
        }
        private string [] Analyze_Module(string [] Array)
        {
            char[] Text = richTextBox1.Text.ToCharArray();
            string[] Export = new string[Text.Length];
            string Temp = "";
           for (int i=0;i<Text.Count();i++)
           {
               if (Text[i] != ' ' && Text[i] != '\n')
               {                 
                   if (Text[i] == ':')
                   {
                       Export[i] = Temp;
                       Temp = "";
                       //Temp += Text[i];
                   }
                   if (Text[i] == '=')
                   {
                       Temp += Text[i];
                       Export[i] = Temp;
                       Temp = "";
                   }
                   else if (Text[i] != '=')
                   {
                       Temp += Text[i];
                   }
                   //Temp += Text[i];
               }
              
               else 
               {
                   Export[i] = Temp;
                   Temp = "";
               }
           }
           return Export;
        }
        private string One_Symbol(string Unit)
        {
            string Result = "";
            switch (Unit)
            {
                case "{":
                    Result = "открывающая фигурная скобка";
                    break;
                case "}":
                    Result = "закрывающая фигурная скобка";
                    break;
                case ">":
                    Result = "знак меньше";
                    break;
                case "<":
                    Result = "знак больше";
                    break;
                case "(":
                    Result = "открывающая кругля скобка";
                    break;
                case ")":
                    Result = "закрывающая кругля скобка";
                    break;
                case ";":
                    Result = "разделитель";
                    break;
                case "":
                    Result = "";
                    break;
                default:
                    string[] Array = new string [10] {"1","2","3","4","5","6","7","8","9","0" };
                    foreach (string Item in Array)
                    {
                        if (Unit == Item)
                        {
                            Result = "constant";
                            break;
                        }
                        else
                        {
                            Result = "valiable";
                        }
                    }
               
                    break;
            }
            return Result;
        }
        private int Max_Length(string[] Array)
        {
            int Length = 0;
            foreach (string Item in Array)
            {
                if (Item.Length > Length)
                {
                    Length = Item.Length;
                }
            }
            return Length;
        }     
        private string Main_Module(string Item, string[] Alphavite)
        {
            string Result = "";
            char[] Array = new char[10] { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };
            int k = 0;
                char [] Temp_Item = Item.ToCharArray();
                for (int i=0;i<Temp_Item.Count();i++)
                {
                    for (int j = 0; j < Array.Count();j++)
                    {
                        if (Temp_Item[i] == Array[j])
                        {
                            k++;
                        }
                    }
                }
                if (k == Item.Length)
                {
                    Result = "константа";
                }
                else if (k==0 || k<Item.Length)
                {
                    Result = "переменная";
                }

            

                foreach (string Character in Alphavite)
                {
                    if (Item == Character)
                    {
                        Result = Item;
                    }
                }
            
            return Result;
        }
        private string Item_Recognizer(string Item,string [] Alpavite1)
        {
            string Result = "";
            foreach (string Unit in Alpavite1)
            {
                if (Item.Length > 1)
                {
                    Result = Main_Module(Item, Alphavite);
                    //Result = "Think Module";
                }
                else if (Unit.Length == 1)
                {
                    Result = One_Symbol(Item);
                    //Result = "onr symbol";
                    //Result = One_Symbol(Unit);
                }
            }
            return Result;
        }       
        private void button1_Click(object sender, EventArgs e)
        {
           
           int i = 0;
            foreach (string Item in Analyze_Module(Alphavite))
            {                
               if (Item!= null)
               {
                dataGridView1.Rows[i].Cells[2].Value = Item;
                dataGridView1.Rows[i].Cells[1].Value = Item_Recognizer(Item, Alphavite);
                dataGridView1.Rows[i].Cells[0].Value = i.ToString();
                i++;
               }
            }
            label2.Text = "Таблица лексем (считано " + (i-1).ToString()+ " лексем)";
        }
    }
}
