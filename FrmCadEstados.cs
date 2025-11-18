using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
    public partial class FrmCadEstados : ELP4PAISESS.FrmCadastros
    {
        FrmConsPaises ofrmConsPaises;
        Estados oEstado;
        Controller aCtrl;

        public FrmCadEstados()
        {
            InitializeComponent();
        }

        public void setFrmConsPaises(object obj)
        {
            if (obj != null)
            {
                ofrmConsPaises = (FrmConsPaises)obj;
            }
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            oEstado = (Estados)obj;
            aCtrl = (Controller)ctrl;
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string obtnSair = ofrmConsPaises.btnSair.Text;
            ofrmConsPaises.btnSair.Text = "Selecionar";
            ofrmConsPaises.ConhecaObj(oEstado.oPais, aCtrl);
            ofrmConsPaises.ShowDialog();
            this.txtCodigoPais.Text = Convert.ToString(oEstado.oPais.Pais);
            this.txtPais.Text = oEstado.oPais.Pais.ToString();
            ofrmConsPaises.btnSair.Text = obtnSair;
        }
    }
}
