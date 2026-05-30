namespace WinFormsApp6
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
            lblMass3 = new TextBox();
            radButtonAir = new RadioButton();
            radButtonAzot = new RadioButton();
            radButtonCO2 = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            lblMass = new Label();
            button1 = new Button();
            panel1 = new Panel();
            Pressure = new NumericUpDown();
            Temperature = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)Pressure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Temperature).BeginInit();
            SuspendLayout();
            // 
            // lblMass3
            // 
            lblMass3.Location = new Point(180, 195);
            lblMass3.Name = "lblMass3";
            lblMass3.Size = new Size(89, 23);
            lblMass3.TabIndex = 2;
            // 
            // radButtonAir
            // 
            radButtonAir.AutoSize = true;
            radButtonAir.Location = new Point(145, 35);
            radButtonAir.Name = "radButtonAir";
            radButtonAir.Size = new Size(68, 19);
            radButtonAir.TabIndex = 3;
            radButtonAir.TabStop = true;
            radButtonAir.Text = "Повітря";
            radButtonAir.UseVisualStyleBackColor = true;
            // 
            // radButtonAzot
            // 
            radButtonAzot.AutoSize = true;
            radButtonAzot.Location = new Point(145, 60);
            radButtonAzot.Name = "radButtonAzot";
            radButtonAzot.Size = new Size(50, 19);
            radButtonAzot.TabIndex = 4;
            radButtonAzot.TabStop = true;
            radButtonAzot.Text = "Азот";
            radButtonAzot.UseVisualStyleBackColor = true;
            // 
            // radButtonCO2
            // 
            radButtonCO2.AutoSize = true;
            radButtonCO2.Location = new Point(145, 85);
            radButtonCO2.Name = "radButtonCO2";
            radButtonCO2.Size = new Size(115, 19);
            radButtonCO2.TabIndex = 5;
            radButtonCO2.TabStop = true;
            radButtonCO2.Text = "Вуглекислий газ";
            radButtonCO2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 13);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 6;
            label1.Text = "Тиск";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 70);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 7;
            label2.Text = "Температура";
            // 
            // lblMass
            // 
            lblMass.AutoSize = true;
            lblMass.Location = new Point(180, 177);
            lblMass.Name = "lblMass";
            lblMass.Size = new Size(55, 15);
            lblMass.TabIndex = 8;
            lblMass.Text = "Маса КГ.";
            // 
            // button1
            // 
            button1.Location = new Point(57, 195);
            button1.Name = "button1";
            button1.Size = new Size(81, 23);
            button1.TabIndex = 9;
            button1.Text = "Обчислити";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(12, 128);
            panel1.Name = "panel1";
            panel1.Size = new Size(126, 33);
            panel1.TabIndex = 10;
            // 
            // Pressure
            // 
            Pressure.Location = new Point(18, 35);
            Pressure.Name = "Pressure";
            Pressure.Size = new Size(120, 23);
            Pressure.TabIndex = 11;
            // 
            // Temperature
            // 
            Temperature.Location = new Point(18, 88);
            Temperature.Name = "Temperature";
            Temperature.Size = new Size(120, 23);
            Temperature.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(281, 254);
            Controls.Add(Temperature);
            Controls.Add(Pressure);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(lblMass);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(radButtonCO2);
            Controls.Add(radButtonAzot);
            Controls.Add(radButtonAir);
            Controls.Add(lblMass3);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Pressure).EndInit();
            ((System.ComponentModel.ISupportInitialize)Temperature).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox lblMass3;
        private RadioButton radButtonAir;
        private RadioButton radButtonAzot;
        private RadioButton radButtonCO2;
        private Label label1;
        private Label label2;
        private Label lblMass;
        private Button button1;
        private Panel panel1;
        private NumericUpDown Pressure;
        private NumericUpDown Temperature;
    }
}
