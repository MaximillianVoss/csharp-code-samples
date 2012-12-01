using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace SystemSoftaware
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string Path;
        string [] MainArray;
        string[] TempArray;
        string[] SecondHashArray;
        string[] CollizionStack;
        string HASH_STEP1;
        string HASH_STEP2;
        string[] Append;
        int i = 0;
        int j = 0;
        bool Programm1 = false;
        bool Programm2 = false;
        bool Programm3 = false;
        private void OpenFile ()
        {
               OpenFileDialog openFileDialog1 = new OpenFileDialog();

    openFileDialog1.InitialDirectory = "C:\\" ;
    openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*" ;
    openFileDialog1.FilterIndex = 1 ;
    openFileDialog1.RestoreDirectory = false;

    if (openFileDialog1.ShowDialog () == DialogResult.OK)
        {
        Path = openFileDialog1.FileName;
        }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
          
        }
        private void GO()
        {
                        OpenFile ();
                        MainModule(); 
        }
        
        public void FormMyStack(string PATH,out string[] TempArray)
        {
            TempArray = System.IO.File.ReadAllLines(PATH); 
        }
        public void FillMyList(string[] TA)
        {
            foreach (string Item in TA)
            {
                listBox1.Items.Add(Item);
            }
        }        
        private int Random ()
        {
            int Result;
            Random R1 = new Random ();
            Result = R1.Next (250);
            return Result;
        }
        private string ByteEncodingFirstStep(string HASH1)
        {            
            byte[] b1;
            byte[] b2;
            string First= "";
            string Second = "";
            if (Programm1 == true)
            {
                if (HASH1.Length > 2)
                {
                    First = HASH1.Substring (0, 1);
                    Second = HASH1.Substring (HASH1.Length - 1, 1);
                }
                else
                {
                    First = HASH1.Substring (0, 1);
                    Second = HASH1.Substring (0, 1);
                }
            }
            else if (Programm2 == true)
            {
                if (HASH1.Length > 2)
                {
                    First = HASH1.Substring (0, 1);
                    Second = HASH1.Substring (1, 1);
                }
                else
                {
                    First = HASH1.Substring (0, 1);
                    Second = HASH1.Substring (0, 1);
                }
            }

            else if (Programm3 == true)
            {
                First = HASH1.Substring (0, 1);
                Second = HASH1.Substring (HASH1.Length - 1, 1);
            }           
            b1 = Encoding.Default.GetBytes(First);
            b2 = Encoding.Default.GetBytes(Second);
            HASH_STEP1 = (b1[0] + b2[0]).ToString();
            return HASH_STEP1;
        }
        private string ByteEncodingSecondStep(string HASH2)
        {
            if (HASH2.Length > 2)
            {
            byte[] b3;
            byte[] b4;
            string Fourth = "";
            string Fifth = "";
            string Temp = "";
            if (Programm1 == true || Programm2 == true)
                {
                Fourth = HASH2.Substring (1, 1);
                Fifth = HASH2.Substring (HASH2.Length - 2, 1);
                b3 = Encoding.Default.GetBytes (Fourth);
                b4 = Encoding.Default.GetBytes (Fifth);
                Temp = (b3[0] + b4[0]).ToString();
                }
            else if (Programm3 == true)
                {
                    Temp = Random ().ToString ();
                }

            HASH_STEP2 = Temp;
            }
            return HASH_STEP2;
        }
        private void MainModule()
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            FormMyStack(Path, out MainArray);
            FillMyList(MainArray);
            FirstHASHList(out TempArray);
            SecondHASHList(TempArray,out CollizionStack);
            CollisionSearch();
        }
        private void SecondModule()
        {
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            FirstHASHList(out TempArray);
            SecondHASHList(TempArray, out CollizionStack);
        }
        /*
        private void Calculate_Hash(ref string []TA)
        {
            for (int i = 0; i <= TA.Count(); i++)
            {
                for (int j = 0; j <= TA.Count(); j++)
                {
                    if (TA[i] == TA[j])
                    {
                        TA[j] = "1"/*ByteEncodingFirstStep(TA[j]);
                    }
                }
            }
            MainArray = TA;
        }
*/
        /*
private void SecondHASHList()
{
    for (int i = 0; i <= TempArray.Count(); i++)
    {
        for (int j = 0; j <= TempArray.Count(); j++)
        {
            if (TempArray[i] == TempArray[j])
            {
                TempArray[j] = ByteEncodingSecondStep(TA[j]);
            }
        }
    }
}
*/
        private void FirstHASHList(out string [] Array)
        {
            int i=0;
            Array = new string[listBox1.Items.Count];
            foreach (string Item in listBox1.Items)
            {
                Array[i] = ByteEncodingFirstStep(Item);
                i++;
            }
            foreach (string Item in Array)
            {
                listBox2.Items.Add(Item);
            }
        }        
        private void SecondHASHList(string[] Array, out string[] CollizionStack)
        {
            CollizionStack = new string[Array.Count()];
            for (int i = 0; i < Array.Count(); i++)
            {
                for (int j = i+1; j < Array.Count(); j++)
                {
                    if (Array[i] == Array[j])
                    {
                        Array[j] = ByteEncodingSecondStep(Array[j]) ;
                    }
                }
            }

            for (int i = 0; i < Array.Count(); i++)
            {
                for (int j = i + 1; j < Array.Count(); j++)
                {
                    if (Array[i] == Array[j])
                    {
                        Array[j] = "collizion";
                    }
                }
            }

            foreach (string Item in Array)
            {
                listBox3.Items.Add(Item);
            }
        }
        private void Search_And_Destroy(string [] Array, string Exchange_Value)
        {
            for (int i = 0; i < Array.Count(); i++)
            {
                for (int j = i + 1; j < Array.Count(); j++)
                {
                    if (Array[i] == Array[j])
                    {
                        Array[j] = Exchange_Value;
                    }
                }
            }
        }
        public void Output(ref string[] TA1, ref string[] TA2)
        {
            foreach (string Item in TA1)
            {
                listBox2.Items.Add(Item);
            }
            foreach (string Item in TA2)
            {
                listBox3.Items.Add(Item);
            }
        }
        public void CollisionSearch()
        {
            int i=0;
            int j = 0;
            string [] CollizionArray = new string [listBox3.Items.Count];
            foreach (string Item in listBox3.Items)
            {
                if(Item == "collizion")
                {
                    i++;
                }
                j++;
            }
            label3.Text = "Таблица рехеширования (" + i.ToString()+ " коллизии)";           
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
          /*  if (e.KeyCode == Keys.Enter)
            {
                string[] S = new string[1];
                if (textBox1.Text != "")
                {
                    S[0] =textBox1.Text.ToString();
                    System.IO.File.AppendAllLines(Path, S);
                }
                MainModule();
            } */
        } 
        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode==Keys.Delete)
            {
                if (listBox1.SelectedIndex != null)
                {
                    listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                    SecondModule();
                }
                else
                {
                    MessageBox.Show("Select Item at first");
                }
            }        
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }
        private void Search_and_Select(string Word)
        {
            for (int i=0; i<listBox1.Items.Count;i++)
            {
                if (listBox1.Items[i].ToString() == Word)
                {
                    listBox1.SelectedIndex = i;
                    break;
                }
                else
                {
                    listBox1.SelectedIndex = -1;
                }
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label4.Text = "";
            label5.Text = "";
            j = 0;
            Search_and_Select(textBox1.Text.ToString());
            foreach (string Item in listBox3.Items)
            {
                if (textBox1.Text != "")
                {
                    if (ByteEncodingFirstStep (textBox1.Text).ToString() == Item || ByteEncodingSecondStep(textBox1.Text).ToString()== Item)
                    {
                        
                        foreach (string Item2 in listBox1.Items)
                        {
                            if (Item2 == textBox1.Text)
                            {
                                label4.Text = " Элемент найден" + "\n количество итераций: " + (j+1).ToString();
                                break;
                            }
                            else
                                {
                                label4.Text = "Элемент не был найден (имеются совпадения по хэш-фукции)";
                                }
                        }
                        break;
                    }
                    else
                    {
                    label4.Text = "Искомый элемент не наден";
                        j++;
                    }
                }
            }

        }
        private int Index_of_Dat_Shit()
        {
            int M = 0;
            if (listBox3.SelectedIndex >= 0)
            {
                M = listBox3.SelectedIndex;
            }
            return M;
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int M = listBox1.SelectedIndex;
            listBox2.SelectedIndex = M;
            listBox3.SelectedIndex = M;
        }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int M = listBox2.SelectedIndex;
            listBox1.SelectedIndex = M;
            listBox3.SelectedIndex = M;
        }
        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            int M = listBox3.SelectedIndex;
            listBox2.SelectedIndex = M;
            listBox1.SelectedIndex = M;
        }
        private void списокСПростымПереборомToolStripMenuItem_Click(object sender, EventArgs e)
        {
        Programm1 = true;
        Programm2 = false;
        Programm3 = false;
        GO ();
        }
        private void простоеРехешированиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
        Programm2 = true;
        Programm1 = false;
        Programm3 = false;
        GO ();

        }
        private void рехешированиеСлучайнымиЧисламиToolStripMenuItem_Click(object sender, EventArgs e)
        {
        Programm3 = true;
        Programm2 = false;
        Programm1 = false;
        GO ();
        }
        

    }
}
