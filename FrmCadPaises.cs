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
        CtrlPaises aCtrlPaises;
        public FrmCadPaises()
        {
            InitializeComponent();
        }

        
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)    
                oPais = (Paises)obj;
             if (ctrl != null)
            {
                aCtrlPaises = (CtrlPaises)ctrl;
            }
        }
        public override void Salvar()
        {
            oPais.codigo = Convert.ToInt32(this.txtCodigo.Text);
            oPais.Pais = this.txtPais.Text;
            oPais.Sigla = this.txtSigla.Text;
            oPais.Ddi = this.txtDDI.Text;
            oPais.Moeda = this.txtMoeda.Text;
            MessageBox.Show( aCtrlPaises.Salvar(oPais));
            

        }

        public override void CarregarTxt()
        {
            this.txtCodigo.Text = "0"; 
            this.txtPais.Text = oPais.Pais;
            this.txtSigla.Text = oPais.Sigla;
            this.txtDDI.Text = oPais.Ddi;
            this.txtMoeda.Text = oPais.Moeda;
        }
        public override void LimparTxt()
        {
            this.txtCodigo.Clear();
            this.txtPais.Clear();
            this.txtSigla.Clear();
            this.txtDDI.Clear();
            this.txtMoeda.Clear();
        }
        public override void BloquearTxt()
        {
           
            this.txtPais.Enabled = false;
            this.txtSigla.Enabled = false;
            this.txtDDI.Enabled = false;
            this.txtMoeda.Enabled = false;
        }
        public override void DesbloquearTxt()
        {
            this.txtPais.Enabled = true;
            this.txtSigla.Enabled = true;
            this.txtDDI.Enabled = true;
            this.txtMoeda.Enabled = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {

        }
    }
}
