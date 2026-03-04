namespace Kalkulatorv2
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
            l3 = new Label();
            l4 = new Label();
            l1 = new Label();
            l2 = new Label();
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // l3
            // 
            l3.AutoSize = true;
            l3.Location = new Point(12, 181);
            l3.Name = "l3";
            l3.Size = new Size(41, 15);
            l3.TabIndex = 0;
            l3.Text = "Pole =";
            // 
            // l4
            // 
            l4.AutoSize = true;
            l4.Location = new Point(59, 181);
            l4.Name = "l4";
            l4.Size = new Size(13, 15);
            l4.TabIndex = 1;
            l4.Text = "0";
            l4.Click += l4_Click;
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Location = new Point(12, 22);
            l1.Name = "l1";
            l1.Size = new Size(39, 15);
            l1.TabIndex = 2;
            l1.Text = "Bok 1:";
            l1.Click += label3_Click;
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Location = new Point(162, 22);
            l2.Name = "l2";
            l2.Size = new Size(76, 15);
            l2.TabIndex = 3;
            l2.Text = "Rodzaj figury";
            // 
            // button1
            // 
            button1.Location = new Point(162, 89);
            button1.Name = "button1";
            button1.Size = new Size(120, 23);
            button1.TabIndex = 5;
            button1.Text = "Oblicz";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Kwadrat", "Prostokąt", "Trójkąt", "Koło" });
            comboBox1.Location = new Point(162, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.SelectionChangeCommitted += comboBox1_SelectionChangeCommitted;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 40);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 89);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 71);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 9;
            label1.Text = "Bok 2:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 200);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 10;
            label2.Text = "Obwód =";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(75, 200);
            label3.Name = "label3";
            label3.Size = new Size(13, 15);
            label3.TabIndex = 11;
            label3.Text = "0";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(174, 121);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(109, 94);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(329, 224);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(l2);
            Controls.Add(l1);
            Controls.Add(l4);
            Controls.Add(l3);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label l3;
        private Label l4;
        private Label l1;
        private Label l2;
        private Button button1;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
    }
}
