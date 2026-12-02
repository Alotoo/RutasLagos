using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoRutasTransporte
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarMenu(this);
        }

        private void btnSanMiguel_Click(object sender, EventArgs e)
        {
            FrmRutaSanMiguel rs = new FrmRutaSanMiguel();
            rs.Show();
            this.Hide();
        }

        private void BtnIndeco_Click(object sender, EventArgs e)
        {
            FrmRutaIndeco ri = new FrmRutaIndeco();
            ri.Show();
            this.Hide();    
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            FrmPerfil p = new FrmPerfil();
            p.Show();
            this.Hide();
        }
    }
}
