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

namespace SS2_Main_module
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool Is_Get_String = false;
        string S = "";
        bool String_Ready = false;
        private void button1_Click(object sender, EventArgs e)
        {
           
        }
        private void Initialize()
        {
            string[] M1 = System.IO.File.ReadAllLines("C:\\Users\\Александр\\Desktop\\LT.txt");
            foreach (string Item in M1)
            {
                listBox1.Items.Add(Item);
            }
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

            char[] M1 = richTextBox1.Text.ToArray();
            Main_Module(M1);

        }
        private void Main_Module(char[] Array)
        {
            string[] Temp_Array = new string[Array.Count()];   
            for (int i = 0; i < Array.Count() - 1; i++)
            {
                Get_string(Array[i]);
                if (String_Ready == true)
                {
                    Temp_Array[i] = Get_string(Array[i]);
                }
            }
            OutPut(Temp_Array, 2);
        }
        private string Get_string(char Array_Item)
        {
            string Temp = S;
            if (Array_Item != ' ')
            {
                S += Array_Item;
                String_Ready = false;
            }
            else
            {
                Temp = S;
                String_Ready = true;
            }
            return Temp;
        }



        private void Cleaner()
        {
            for (int i=0;i<dataGridView1.Rows.Count;i++)
            {
                for (int j = 0; j < dataGridView1.Rows[i].Cells.Count;j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = "";
                }
            }
        }
        private void OutPut(string[] Array,int Cells)
        {
            for (int i = 0; i < Array.Count(); i++)
            {
                if (Array[i] != " " && Array[i]!= null && Array[i]!="")
                {
                dataGridView1.Rows[i].Cells[Cells].Value = Array[i];
                }
                else if (Array.Count() == 0)
                {
                    break;
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Initialize();
            dataGridView1.Rows.Add(15);
        }

    }
}
