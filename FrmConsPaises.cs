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
        CtrlPaises aCtrlPaises;

        public FrmConsPaises()
        {
            InitializeComponent();
        }

        public override void Pesquisar()
        {

        }
        public override void Incluir()
        {
            oFrmCadPaises.LimparTxt();
            oFrmCadPaises.ConhecaObj(oPais, aCtrlPaises);
            oFrmCadPaises.CarregarTxt();
            oFrmCadPaises.ShowDialog();
            this.CarregaLV();
        }
        public override void Excluir()
        {

            string aux;
            
            oFrmCadPaises.ConhecaObj(oPais, aCtrlPaises);
            oFrmCadPaises.ShowDialog();
            oFrmCadPaises.LimparTxt();
            oFrmCadPaises.CarregarTxt();
            oFrmCadPaises.BloquearTxt();
            aux = oFrmCadPaises.btnSalvar.Text;
            oFrmCadPaises.btnSalvar.Text = "Excluir";
            oFrmCadPaises.ShowDialog();
            oFrmCadPaises.DesbloquearTxt();
            oFrmCadPaises.btnSalvar.Text = aux;    
        }
        public  override void Alterar()
        {
            oFrmCadPaises.ConhecaObj(oPais, aCtrlPaises);
                
            oFrmCadPaises.ShowDialog();
        }

        public override void CarregaLV()
        {
            foreach (var oPais in aCtrlPaises.Listar ());
            { 
            ListViewItem item = new ListViewItem(Convert.ToString(oPais.codigo));
            item.SubItems.Add(oPais.Pais);
            item.SubItems.Add(oPais.Sigla);
            item.SubItems.Add(oPais.Ddi);
            item.SubItems.Add(oPais.Moeda);
            this.ListV.Items.Add(item);
            }
        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null )
            {
                oFrmCadPaises = (FrmCadPaises) obj; 
            }
        }

        public override void ConhecaObj(object obj, object ctrl)
        {
            if(obj != null )
            {
                oPais = (Paises)obj;
            if (ctrl != null)
            {
                    aCtrlPaises = (CtrlPaises)ctrl;
            }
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
