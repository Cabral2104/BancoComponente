using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace BancoComponente
{
    // 1. Definimos la Interfaz del Componente (El contrato)
    [Guid("EAA4976A-45C3-4BC5-BC0B-E474F4C3C83F")]
    [ComVisible(true)]
    public interface IBanco
    {
        double Depositar(double cantidad);
        double Retirar(double cantidad);
        double ConsultarSaldo();
    }

    // 2. Implementamos la Clase del Componente (La lógica)
    [Guid("0D53A3E8-E51A-49C7-944E-E72A2064F938")]
    [ClassInterface(ClassInterfaceType.None)] // Exponer solo la interfaz
    [ComVisible(true)]
    public class BancoOperaciones : IBanco
    {
        private double saldo = 1000; // Saldo inicial ficticio

        public double Depositar(double cantidad)
        {
            if (cantidad > 0)
            {
                saldo += cantidad;
                return saldo;
            }
            return -1;
        }

        public double Retirar(double cantidad)
        {
            if (cantidad <= saldo && cantidad > 0)
            {
                saldo -= cantidad;
                return saldo;
            }
            return -1; // Código de error
        }

        public double ConsultarSaldo()
        {
            return saldo;
        }
    }
}
