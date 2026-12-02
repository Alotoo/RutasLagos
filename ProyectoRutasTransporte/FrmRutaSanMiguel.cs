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
    public partial class FrmRutaSanMiguel : Form
    {
        public FrmRutaSanMiguel()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarRuta(this, true, btnPerfil_Click, btnInicio_Click, btnParadas_Click, btnRastreo_Click);

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            FrmMenuPrincipal m = new FrmMenuPrincipal();
            m.Show();
            this.Hide();

        }

        private void btnParadas_Click(object sender, EventArgs e)
        {
            FrmParadasSanMiguel m = new FrmParadasSanMiguel();
            m.Show();
            this.Hide();
        }

        private void btnRastreo_Click(object sender, EventArgs e)
        {
            FrmRastreoSanMiguel m = new FrmRastreoSanMiguel();
            m.Show();
            this.Hide();
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            FrmPerfil m = new FrmPerfil();
            m.Show();
            this.Hide();

        }
    }
}
