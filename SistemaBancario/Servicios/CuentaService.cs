using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaBancario.Modelos;

namespace SistemaBancario.Servicios
{
    public class CuentaService
    {
        private List<Cuenta> cuentas = new List<Cuenta>();
        private int ultimoId = 0;

        public void CrearCuenta(string titular)
        {
            ultimoId++;

            Cuenta cuenta = new Cuenta
            {
                Id = ultimoId,
                Titular = titular,
                Saldo = 0
            };

            cuentas.Add(cuenta);
        }

        public List<Cuenta> ObtenerCuentas()
        {
            return cuentas;
        }

        public bool Depositar(int id, decimal monto)
        {
            var cuenta = cuentas.FirstOrDefault(c => c.Id == id);

            if (cuenta != null && monto > 0)
            {
                cuenta.Saldo += monto;
                return true;
            }
            

            return false;
        }
        public bool Retirar(int id, decimal monto)
        {
            var cuenta = cuentas.FirstOrDefault(c => c.Id == id);

            if (cuenta != null && monto > 0 && cuenta.Saldo >= monto)
            {
                cuenta.Saldo -= monto;
                return true;
            }
            

            return false;
        }
    }
}
