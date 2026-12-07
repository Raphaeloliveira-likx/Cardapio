namespace ProjetoCardapio
{
    partial class NovoPedido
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NovoPedido));
            pictureBox1 = new PictureBox();
            bntNovo = new Button();
            bntSair = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(210, 52);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(193, 194);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // bntNovo
            // 
            bntNovo.Location = new Point(210, 326);
            bntNovo.Name = "bntNovo";
            bntNovo.Size = new Size(193, 37);
            bntNovo.TabIndex = 1;
            bntNovo.Text = "Novo Pedido";
            bntNovo.UseVisualStyleBackColor = true;
            bntNovo.Click += bntNovo_Click;
            // 
            // bntSair
            // 
            bntSair.Location = new Point(476, 442);
            bntSair.Name = "bntSair";
            bntSair.Size = new Size(112, 29);
            bntSair.TabIndex = 2;
            bntSair.Text = "Sair";
            bntSair.UseVisualStyleBackColor = true;
            bntSair.Click += bntSair_Click;
            // 
            // NovoPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 34);
            ClientSize = new Size(600, 495);
            Controls.Add(bntSair);
            Controls.Add(bntNovo);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "NovoPedido";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NovoPedido";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button bntNovo;
        private Button bntSair;
    }
}