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
        CtrlEstados aCtrlEstados;
        
        public FrmConsEstados()
        {
            InitializeComponent();
        }

        public override void Pesquisar()
        {

        }
        public override void Incluir()
        {
            oFrmCadEstados.LimparTxt();
            oFrmCadEstados.ConhecaObj(oEstados, aCtrlEstados);
            oFrmCadEstados.CarregarTxt();
            oFrmCadEstados.ShowDialog();
            this.CarregaLV();
        }
        public override void Excluir()
        {

            string aux;

            oFrmCadEstados.ConhecaObj(oEstados, aCtrlEstados);
            oFrmCadEstados.ShowDialog();
            oFrmCadEstados.LimparTxt();
            oFrmCadEstados.CarregarTxt();
            oFrmCadEstados.BloquearTxt();
            aux = oFrmCadEstados.btnSalvar.Text;
            oFrmCadEstados.btnSalvar.Text = "Excluir";
            oFrmCadEstados.ShowDialog();
            oFrmCadEstados.DesbloquearTxt();
            oFrmCadEstados.btnSalvar.Text = aux;
        }
        public override void Alterar()
        {
            oFrmCadEstados.ConhecaObj(oEstados, aCtrlEstados);

            oFrmCadEstados.ShowDialog();
        }
        
        

    }
}
