namespace ProjetoCardapio
{
    partial class Pedido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pedido));
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            bntClose = new Button();
            bntAcompanhamento = new Button();
            bntBebidas = new Button();
            bntSobremesas = new Button();
            bntLanches = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            bntLimpar = new Button();
            bntCancelar = new Button();
            bntNovo = new Button();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(bntClose);
            panel1.Controls.Add(bntAcompanhamento);
            panel1.Controls.Add(bntBebidas);
            panel1.Controls.Add(bntSobremesas);
            panel1.Controls.Add(bntLanches);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(3, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(197, 581);
            panel1.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Burger clássico", "Cheeseburger", "Chicken crispy", "Batata frita", "Onion rings", "Refrigerante", "Milk-shake", "Sorvete", "Brownie" });
            comboBox1.Location = new Point(15, 131);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(148, 23);
            comboBox1.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 110);
            label5.Name = "label5";
            label5.Size = new Size(96, 18);
            label5.TabIndex = 4;
            label5.Text = "Buscar item";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 174);
            label3.Name = "label3";
            label3.Size = new Size(135, 19);
            label3.TabIndex = 3;
            label3.Text = "Menu Principal";
            // 
            // bntClose
            // 
            bntClose.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bntClose.Location = new Point(15, 539);
            bntClose.Name = "bntClose";
            bntClose.Size = new Size(154, 30);
            bntClose.TabIndex = 2;
            bntClose.Text = "Sair";
            bntClose.UseVisualStyleBackColor = true;
            bntClose.Click += bntClose_Click;
            // 
            // bntAcompanhamento
            // 
            bntAcompanhamento.BackColor = Color.Transparent;
            bntAcompanhamento.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntAcompanhamento.ForeColor = SystemColors.ActiveCaptionText;
            bntAcompanhamento.Location = new Point(9, 317);
            bntAcompanhamento.Name = "bntAcompanhamento";
            bntAcompanhamento.Size = new Size(154, 30);
            bntAcompanhamento.TabIndex = 2;
            bntAcompanhamento.Text = "Acompanhamento";
            bntAcompanhamento.UseVisualStyleBackColor = false;
            // 
            // bntBebidas
            // 
            bntBebidas.BackColor = Color.Transparent;
            bntBebidas.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntBebidas.ForeColor = SystemColors.ActiveCaptionText;
            bntBebidas.Location = new Point(9, 282);
            bntBebidas.Name = "bntBebidas";
            bntBebidas.Size = new Size(154, 30);
            bntBebidas.TabIndex = 2;
            bntBebidas.Text = "Bebidas";
            bntBebidas.UseVisualStyleBackColor = false;
            // 
            // bntSobremesas
            // 
            bntSobremesas.BackColor = Color.Transparent;
            bntSobremesas.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntSobremesas.ForeColor = SystemColors.ActiveCaptionText;
            bntSobremesas.Location = new Point(9, 246);
            bntSobremesas.Name = "bntSobremesas";
            bntSobremesas.Size = new Size(154, 30);
            bntSobremesas.TabIndex = 2;
            bntSobremesas.Text = "Sobremesas";
            bntSobremesas.UseVisualStyleBackColor = false;
            // 
            // bntLanches
            // 
            bntLanches.BackColor = Color.Transparent;
            bntLanches.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntLanches.ForeColor = SystemColors.ActiveCaptionText;
            bntLanches.Location = new Point(9, 206);
            bntLanches.Name = "bntLanches";
            bntLanches.Size = new Size(154, 30);
            bntLanches.TabIndex = 2;
            bntLanches.Text = "Lanches";
            bntLanches.TextImageRelation = TextImageRelation.ImageBeforeText;
            bntLanches.UseVisualStyleBackColor = false;
            bntLanches.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(55, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 75);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Location = new Point(206, 61);
            panel2.Name = "panel2";
            panel2.Size = new Size(707, 483);
            panel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(216, 9);
            label2.Name = "label2";
            label2.Size = new Size(154, 24);
            label2.TabIndex = 2;
            label2.Text = "Restaurante ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(275, 33);
            label1.Name = "label1";
            label1.Size = new Size(0, 18);
            label1.TabIndex = 4;
            // 
            // bntLimpar
            // 
            bntLimpar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntLimpar.Location = new Point(578, 560);
            bntLimpar.Name = "bntLimpar";
            bntLimpar.Size = new Size(150, 27);
            bntLimpar.TabIndex = 5;
            bntLimpar.Text = "Limpar pedido";
            bntLimpar.UseVisualStyleBackColor = true;
            // 
            // bntCancelar
            // 
            bntCancelar.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntCancelar.Location = new Point(751, 560);
            bntCancelar.Name = "bntCancelar";
            bntCancelar.Size = new Size(150, 27);
            bntCancelar.TabIndex = 5;
            bntCancelar.Text = "Cancelar Pedido";
            bntCancelar.UseVisualStyleBackColor = true;
            bntCancelar.Click += bntCancelar_Click;
            // 
            // bntNovo
            // 
            bntNovo.Font = new Font("Consolas", 11.25F, FontStyle.Bold);
            bntNovo.Location = new Point(402, 560);
            bntNovo.Margin = new Padding(10);
            bntNovo.Name = "bntNovo";
            bntNovo.Size = new Size(150, 27);
            bntNovo.TabIndex = 5;
            bntNovo.Text = "Novo Pedido";
            bntNovo.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(220, 36);
            label4.Name = "label4";
            label4.Size = new Size(72, 18);
            label4.TabIndex = 6;
            label4.Text = "Cardapio";
            // 
            // Pedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 34);
            ClientSize = new Size(928, 599);
            Controls.Add(label4);
            Controls.Add(bntCancelar);
            Controls.Add(bntLimpar);
            Controls.Add(bntNovo);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Pedido";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label2;
        private Label label3;
        private Button bntClose;
        private Button bntAcompanhamento;
        private Button bntBebidas;
        private Button bntSobremesas;
        private Button bntLanches;
        private Label label1;
        private Button bntLimpar;
        private Button bntCancelar;
        private Button bntNovo;
        private Label label4;
        private ComboBox comboBox1;
        private Label label5;
    }
}
