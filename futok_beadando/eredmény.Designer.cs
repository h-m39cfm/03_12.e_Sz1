namespace futok
{
    partial class eredmény
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DeepPink;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point);
            label1.Location = new Point(150, 44);
            label1.Name = "label1";
            label1.Size = new Size(462, 54);
            label1.TabIndex = 0;
            label1.Text = "Verseny eredmény lista";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(230, 118);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(318, 258);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // eredmény
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DeepPink;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(label1);
            ForeColor = SystemColors.ButtonFace;
            Name = "eredmény";
            Text = "eredmény";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox richTextBox1;
    }
}