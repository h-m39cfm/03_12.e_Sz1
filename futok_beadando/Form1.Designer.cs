namespace futok
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label1 = new Label();
            txtRajtszam = new Label();
            txtOrszag = new Label();
            txtIdoeredmeny = new Label();
            txtEletkor = new Label();
            button1 = new Button();
            label6 = new Label();
            button2 = new Button();
            menuStrip1 = new MenuStrip();
            fájlToolStripMenuItem = new ToolStripMenuItem();
            eredménylistaToolStripMenuItem = new ToolStripMenuItem();
            richTextBox1 = new RichTextBox();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(386, 255);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(211, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(386, 204);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(211, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(386, 152);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(211, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(386, 306);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(211, 27);
            textBox4.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(251, 47);
            label1.Name = "label1";
            label1.Size = new Size(454, 48);
            label1.TabIndex = 4;
            label1.Text = "Maratoni futóverseny";
            // 
            // txtRajtszam
            // 
            txtRajtszam.AutoSize = true;
            txtRajtszam.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            txtRajtszam.ForeColor = SystemColors.ButtonFace;
            txtRajtszam.Location = new Point(256, 148);
            txtRajtszam.Name = "txtRajtszam";
            txtRajtszam.Size = new Size(93, 28);
            txtRajtszam.TabIndex = 5;
            txtRajtszam.Text = "Rajtszám";
            // 
            // txtOrszag
            // 
            txtOrszag.AutoSize = true;
            txtOrszag.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            txtOrszag.ForeColor = SystemColors.ButtonFace;
            txtOrszag.Location = new Point(256, 200);
            txtOrszag.Name = "txtOrszag";
            txtOrszag.Size = new Size(70, 28);
            txtOrszag.TabIndex = 6;
            txtOrszag.Text = "ország";
            // 
            // txtIdoeredmeny
            // 
            txtIdoeredmeny.AutoSize = true;
            txtIdoeredmeny.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            txtIdoeredmeny.ForeColor = SystemColors.ButtonFace;
            txtIdoeredmeny.Location = new Point(251, 254);
            txtIdoeredmeny.Name = "txtIdoeredmeny";
            txtIdoeredmeny.Size = new Size(129, 28);
            txtIdoeredmeny.TabIndex = 7;
            txtIdoeredmeny.Text = "időeredmény";
            // 
            // txtEletkor
            // 
            txtEletkor.AutoSize = true;
            txtEletkor.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            txtEletkor.ForeColor = SystemColors.ButtonFace;
            txtEletkor.Location = new Point(251, 306);
            txtEletkor.Name = "txtEletkor";
            txtEletkor.Size = new Size(75, 28);
            txtEletkor.TabIndex = 8;
            txtEletkor.Text = "életkór";
            // 
            // button1
            // 
            button1.Location = new Point(612, 306);
            button1.Name = "button1";
            button1.Size = new Size(150, 28);
            button1.TabIndex = 9;
            button1.Text = "Bezár";
            button1.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(21, 47);
            label6.Name = "label6";
            label6.Size = new Size(156, 38);
            label6.TabIndex = 10;
            label6.Text = "Résztvevők";
            // 
            // button2
            // 
            button2.Location = new Point(21, 88);
            button2.Name = "button2";
            button2.Size = new Size(147, 31);
            button2.TabIndex = 11;
            button2.Text = "Button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fájlToolStripMenuItem, eredménylistaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 12;
            menuStrip1.Text = "menuStrip1";
            // 
            // fájlToolStripMenuItem
            // 
            fájlToolStripMenuItem.Name = "fájlToolStripMenuItem";
            fájlToolStripMenuItem.Size = new Size(44, 24);
            fájlToolStripMenuItem.Text = "fájl";
            // 
            // eredménylistaToolStripMenuItem
            // 
            eredménylistaToolStripMenuItem.Name = "eredménylistaToolStripMenuItem";
            eredménylistaToolStripMenuItem.Size = new Size(116, 24);
            eredménylistaToolStripMenuItem.Text = "eredménylista";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(21, 125);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(202, 209);
            richTextBox1.TabIndex = 13;
            richTextBox1.Text = "";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DeepPink;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(txtEletkor);
            Controls.Add(txtIdoeredmeny);
            Controls.Add(txtOrszag);
            Controls.Add(txtRajtszam);
            Controls.Add(label1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(menuStrip1);
            Name = "Form1";
            Text = "futóverseny";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label1;
        private Label txtRajtszam;
        private Label txtOrszag;
        private Label txtIdoeredmeny;
        private Label txtEletkor;
        private Button button1;
        private Label label6;
        private Button button2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fájlToolStripMenuItem;
        private ToolStripMenuItem eredménylistaToolStripMenuItem;
        private RichTextBox richTextBox1;
        private OpenFileDialog openFileDialog1;
    }
}