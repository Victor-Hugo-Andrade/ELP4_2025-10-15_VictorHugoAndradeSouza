using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
    public partial class FrmCadastros : ELP4PAISESS.Frm
    {
        public FrmCadastros()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }

        protected virtual void Salvar()
        {

        }

        protected virtual void CarregarTxt()
        {

        }
        protected virtual void LimparTxt()
        {
        }
        protected virtual void BloquearTxt()
        {
        }
        protected virtual void DesbloquearTxt()
        {
        }

    }
}
