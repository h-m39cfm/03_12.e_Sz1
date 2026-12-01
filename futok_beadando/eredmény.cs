using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace futok
{
    public partial class eredmény : Form
    {
       
        
            List<futok1> rendezettLista;


        public eredmény(List<eredmény> lista)
        {
                InitializeComponent();

             
                

                foreach (futok1 f in rendezettLista)
                {
                    
                    richTextBox1.AppendText($"{f.Nev} - {f.Idoeredmeny}");
                }
            }

            private void listBox1_MouseDown(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    List<string> kimenet = new List<string>();
                    foreach (var item in richTextBox1.Lines)
                    {
                        kimenet.Add(item.ToString());
                    }

                    File.WriteAllLines("futok.txt", kimenet);
                    MessageBox.Show("A lista mentése sikeres az futok.txt fájlba!", "Mentés");
                }
            }
        }
    }




