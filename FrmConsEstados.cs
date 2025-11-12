using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
  
    public partial class FrmConsEstados : ELP4PAISESS.FrmConsultas
    {
        FrmCadEstados oFrmCadEstados;
        Estados oEstados;
        Controller aCtrl;
        public FrmConsEstados()
        {
            InitializeComponent();
        }
        public override void Pesquisar()
        {

        }
        public override void Incluir()
        {
            oFrmCadEstados.ConhecaObj(oEstados, aCtrl);
            oFrmCadEstados.ShowDialog();
        }
        public override void Excluir()
        {
            oFrmCadEstados.ConhecaObj(oEstados, aCtrl);
            oFrmCadEstados.ShowDialog();
        }
        public override void Alterar()
        {
            oFrmCadEstados.ConhecaObj(oEstados, aCtrl);
            oFrmCadEstados.ShowDialog();
        }
    }
}
