using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaBancario.Servicios;

namespace SistemaBancario
{
    public partial class Form1 : Form
    {
        CuentaService servicio = new CuentaService();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            string titular = txtTitular.Text;

            if (!string.IsNullOrWhiteSpace(titular))
            {
                servicio.CrearCuenta(titular);
                CargarGrilla();
                txtTitular.Clear();
            }
            else
            {
                MessageBox.Show("Ingrese un titular válido");
            }
        }
        private void CargarGrilla()
        {
            dgvCuentas.DataSource = null;
            dgvCuentas.DataSource = servicio.ObtenerCuentas();
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow != null)
            {
                int id = (int)dgvCuentas.CurrentRow.Cells["Id"].Value;

                if (decimal.TryParse(txtMonto.Text, out decimal monto))
                {
                    if (servicio.Depositar(id, monto))
                    {
                        CargarGrilla();
                        txtMonto.Clear();
                        MessageBox.Show("Depósito realizado correctamente");
                    }
                    else
                    {
                        MessageBox.Show("Error al depositar");
                    }
                }
                else
                {
                    MessageBox.Show("Monto inválido");
                }
            }
        
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow != null)
            {
                int id = (int)dgvCuentas.CurrentRow.Cells["Id"].Value;

                if (decimal.TryParse(txtMonto.Text, out decimal monto))
                {
                    if (servicio.Retirar(id, monto))
                    {
                        CargarGrilla();
                        txtMonto.Clear();
                        MessageBox.Show("Extracción realizada correctamente");
                    }
                    else
                    {
                        MessageBox.Show("Saldo insuficiente o monto inválido");
                    }
                }
                else
                {
                    MessageBox.Show("Monto inválido");
                }
            }
        
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
