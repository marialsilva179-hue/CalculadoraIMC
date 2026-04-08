namespace CalculadoraIMC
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnCalcular = new Button();
            txtPeso = new TextBox();
            txtAltura = new TextBox();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 64);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 0;
            label1.Text = "Peso (kg):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 109);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 1;
            label2.Text = "Altura (m):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 155);
            label3.Name = "label3";
            label3.Size = new Size(94, 25);
            label3.TabIndex = 2;
            label3.Text = "Resultado:";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(129, 261);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(157, 40);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "CalculadoraIMC";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(157, 58);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(150, 31);
            txtPeso.TabIndex = 4;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(157, 109);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(150, 31);
            txtAltura.TabIndex = 5;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(157, 155);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(233, 25);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Click no botão para Calcular";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 444);
            Controls.Add(lblResultado);
            Controls.Add(txtAltura);
            Controls.Add(txtPeso);
            Controls.Add(btnCalcular);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "CalculadoraIMC";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCalcular;
        private TextBox txtPeso;
        private TextBox txtAltura;
        private Label lblResultado;
    }
}
