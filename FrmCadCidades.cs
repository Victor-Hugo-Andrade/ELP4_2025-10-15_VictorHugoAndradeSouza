using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ELP4PAISESS
{
    public partial class FrmCadCidades : ELP4PAISESS.FrmCadastros
    {
        FrmConsEstados ofrmConsEstados;
        public FrmCadCidades()
        {
            InitializeComponent();
        }
        public void setFrmConsEstados(object obj)
        {
            if (obj != null)
            {
                ofrmConsEstados = (FrmConsEstados)obj;
            }
        }
    }
}
