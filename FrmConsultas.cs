using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
    public partial class FrmConsultas : ELP4PAISESS.Frm
    {
        public FrmConsultas()
        {
            InitializeComponent();
        }

        public virtual void Pesquisar()
        {

        }
        public virtual void Incluir ()
        {
        }
        public virtual void Excluir()
        {
        }
        public virtual void Alterar()
        {
        }

        public virtual void CarregaLV() 
        {
        }
        public  virtual void setFrmCadastro(object obj)
        {

        }
        protected void sair()
        {
            Close();
        }

        protected void btnIncluir_Click(object sender, EventArgs e)
        {
            Incluir();
        }

        protected void btnAlterar_Click(object sender, EventArgs e)
        {
            Alterar();
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        protected void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }

        private void ListV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
