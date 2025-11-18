using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
     
    public partial class FrmCadPaises : ELP4PAISESS.FrmCadastros
    {
        FrmCadPaises oFrmCadPaises;
        Paises oPais;   
        public FrmCadPaises()
        {
            InitializeComponent();
        }

        
        public override void ConhecaObj(object obj, object ctrl)
        {
            oPais = (Paises)obj;
             
        } 
        protected override void Salvar()
        {
            oPais.codigo = Convert.ToInt32(this.txtCodigo.Text);
            oPais.Pais = this.txtPais.Text;
            oPais.Sigla = this.txtSigla.Text;
            oPais.Ddi = this.txtDDI.Text;
            oPais.Moeda = this.txtMoeda.Text;

        }

        protected override void CarregarTxt()
        {
            this.txtCodigo.Text = Convert.ToString(oPais.codigo);
            this.txtPais.Text = oPais.Pais;
            this.txtSigla.Text = oPais.Sigla;
            this.txtDDI.Text = oPais.Ddi;
            this.txtMoeda.Text = oPais.Moeda;
        }
        protected override void LimparTxt()
        {
            this.txtCodigo = '0' ;
            this.txtPais.Clear();
            this.txtSigla.Clear();
            this.txtDDI.Clear();
            this.txtMoeda.Clear();
        }
        protected override void BloquearTxt()
        {
            this.txtPais.Enabled = false;
            this.txtSigla.Enabled = false;
            this.txtDDI.Enabled = false;
            this.txtMoeda.Enabled = false;
        }
        protected override void DesbloquearTxt()
        {
            this.txtPais.Enabled = true;
            this.txtSigla.Enabled = true;
            this.txtDDI.Enabled = true;
            this.txtMoeda.Enabled = true;
        }
    }
}
