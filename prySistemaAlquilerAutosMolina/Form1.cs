using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prySistemaAlquilerAutosMolina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void aquilerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAlquiler frmAlquiler = new frmAlquiler();
            frmAlquiler.ShowDialog();
        }

        private void vehiculosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVehiculos frmVehiculos = new frmVehiculos();
            frmVehiculos.ShowDialog();
        }

        private void choferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChoferes frmChoferes = new frmChoferes();
            frmChoferes.ShowDialog();
        }

        private void cobrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCobros frmCobros = new frmCobros();
            frmCobros.ShowDialog();
        }

        private void flotaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFlota frmFlota = new frmFlota();
            frmFlota.ShowDialog();
        }
    }
}
