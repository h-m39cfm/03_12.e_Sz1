using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace futok
{
    public partial class Form1 : Form
    {
        List<futok1> futok = new List<futok1>();

        public Form1()
        {
            InitializeComponent();
        }

        private void megnyitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                futok.Clear();
                richTextBox1.Clear();

                string[] sorok = File.ReadAllLines(openFileDialog1.FileName);
                foreach (string sor in sorok)
                {
                    if (!string.IsNullOrWhiteSpace(sor))
                    {
                        futok1 f = new futok1(sor);
                        futok.Add(f);
                        richTextBox1.AppendText(f.Nev + Environment.NewLine);
                    }
                }
            }
        }

        private void rtbResztvevok_MouseClick(object sender, MouseEventArgs e)
        {
            // Find the line index where the user clicked
            int charIndex = richTextBox1.GetCharIndexFromPosition(e.Location);
            int lineIndex = richTextBox1.GetLineFromCharIndex(charIndex);

            // Ensure the clicked line corresponds to a valid runner in the list
            if (lineIndex >= 0 && lineIndex < futok.Count)
            {
                futok1 kivalasztott = futok[lineIndex];
                txtRajtszam.Text = kivalasztott.Rajtszam.ToString();
                txtOrszag.Text = kivalasztott.Orszag;
                txtIdoeredmeny.Text = kivalasztott.Idoeredmeny;
                txtEletkor.Text = kivalasztott.Eletkor.ToString();
            }
        }

        // Opens the second form and passes the loaded runners list
        private void eredménylistaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // Closes the application when "Bezár" is clicked
        private void btnBezar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}