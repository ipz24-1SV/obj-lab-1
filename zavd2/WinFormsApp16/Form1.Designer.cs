namespace WinFormsApp16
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
            textBoxS = new TextBox();
            textBoxS1 = new TextBox();
            textBoxS2 = new TextBox();
            button1 = new Button();
            labelResult = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBoxS
            // 
            textBoxS.Font = new Font("Segoe UI", 12F);
            textBoxS.Location = new Point(12, 102);
            textBoxS.Multiline = true;
            textBoxS.Name = "textBoxS";
            textBoxS.Size = new Size(222, 89);
            textBoxS.TabIndex = 0;
            textBoxS.TextChanged += textBoxS_TextChanged;
            // 
            // textBoxS1
            // 
            textBoxS1.Font = new Font("Segoe UI", 12F);
            textBoxS1.Location = new Point(240, 102);
            textBoxS1.Multiline = true;
            textBoxS1.Name = "textBoxS1";
            textBoxS1.Size = new Size(222, 89);
            textBoxS1.TabIndex = 1;
            textBoxS1.TextChanged += textBoxS1_TextChanged;
            // 
            // textBoxS2
            // 
            textBoxS2.Font = new Font("Segoe UI", 12F);
            textBoxS2.Location = new Point(468, 102);
            textBoxS2.Multiline = true;
            textBoxS2.Name = "textBoxS2";
            textBoxS2.Size = new Size(222, 89);
            textBoxS2.TabIndex = 2;
            textBoxS2.TextChanged += textBoxS2_TextChanged;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = SystemColors.MenuHighlight;
            button1.Location = new Point(525, 253);
            button1.Name = "button1";
            button1.Size = new Size(165, 46);
            button1.TabIndex = 3;
            button1.Text = "Замінити";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 14F);
            labelResult.Location = new Point(12, 203);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(194, 25);
            labelResult.TabIndex = 4;
            labelResult.Text = "Поле для результату.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.MenuHighlight;
            label3.Location = new Point(560, 77);
            label3.Name = "label3";
            label3.Size = new Size(43, 21);
            label3.TabIndex = 7;
            label3.Text = "S2 =";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.ForeColor = SystemColors.MenuHighlight;
            label4.Location = new Point(12, 9);
            label4.Name = "label4";
            label4.Size = new Size(117, 25);
            label4.TabIndex = 8;
            label4.Text = "Завдання 2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(12, 34);
            label5.Name = "label5";
            label5.Size = new Size(685, 25);
            label5.TabIndex = 9;
            label5.Text = "Дано рядки S, S1, S2. Замінити в рядку S перше входження рядку S1 на рядок S2.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(339, 77);
            label1.Name = "label1";
            label1.Size = new Size(43, 21);
            label1.TabIndex = 7;
            label1.Text = "S1 =";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.MenuHighlight;
            label2.Location = new Point(91, 77);
            label2.Name = "label2";
            label2.Size = new Size(34, 21);
            label2.TabIndex = 7;
            label2.Text = "S =";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(699, 311);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(labelResult);
            Controls.Add(button1);
            Controls.Add(textBoxS2);
            Controls.Add(textBoxS1);
            Controls.Add(textBoxS);
            Name = "Form1";
            Text = "Лабораторна робота №1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxS;
        private TextBox textBoxS1;
        private TextBox textBoxS2;
        private Button button1;
        private Label labelResult;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label1;
        private Label label2;
    }
}
