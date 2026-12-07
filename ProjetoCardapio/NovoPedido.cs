using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ProjetoCardapio
{
    public partial class NovoPedido : Form
    {
        public NovoPedido()
        {
            InitializeComponent();
        }

        private void bntNovo_Click(object sender, EventArgs e)
        {
            Pedido novoPedido = new Pedido();
            novoPedido.ShowDialog();
        }
        private void bntSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
