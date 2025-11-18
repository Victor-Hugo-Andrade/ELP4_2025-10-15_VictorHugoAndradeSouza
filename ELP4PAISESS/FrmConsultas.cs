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

        protected virtual void Pesquisar()
        {

        }
        protected virtual void Incluir ()
        {
        }
        protected virtual void Excluir()
        {
        }
        protected virtual void Alterar()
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
    }
}
