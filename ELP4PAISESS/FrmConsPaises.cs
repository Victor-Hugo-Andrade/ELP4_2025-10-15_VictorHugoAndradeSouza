using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
    public partial class FrmConsPaises : ELP4PAISESS.FrmConsultas
    {
        FrmCadPaises oFrmCadPaises;
        Paises oPais;

        public FrmConsPaises()
        {
            InitializeComponent();
        }

        protected override void Pesquisar()
        {

        }
        protected override void Incluir()
        {
            oFrmCadPaises.ConhecaObj(oPais, this);
            oFrmCadPaises.ShowDialog();
        }
        protected override void Excluir()
        {
            oFrmCadPaises.ShowDialog();
        }
        protected  override void Alterar()
        {
            oFrmCadPaises.ShowDialog();
        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null )
            {
                oFrmCadPaises = (FrmCadPaises) obj; 
            }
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
    }
}
