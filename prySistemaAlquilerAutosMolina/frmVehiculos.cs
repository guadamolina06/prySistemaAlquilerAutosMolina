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
    public partial class frmVehiculos : Form
    {
        public frmVehiculos()
        {
            InitializeComponent();
        }

        private void btnGuardarV_Click(object sender, EventArgs e)
        {
            string marca = txtmarca.Text.Trim();
            string patente = txtPatente.Text.Trim();
            string nroSeguro = txtnroseguro.Text.Trim();

            if (string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(patente) || string.IsNullOrEmpty(nroSeguro))
            {
                MessageBox.Show("Complete todos los campos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clsVehiculo.PatenteExiste(patente))
            {
                MessageBox.Show("La patente ya existe.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsVehiculo v = new clsVehiculo(marca, patente, nroSeguro);
            try
            {
                v.GuardarVehiculo(v); // Cambiado a instancia en vez de estático
                MessageBox.Show("Vehículo guardado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtmarca.Clear();
                txtPatente.Clear();
                txtnroseguro.Clear();
                txtmarca.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
