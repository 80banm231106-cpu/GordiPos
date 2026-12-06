using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace interfaz_de_caja_registradora
{
    /// <summary>
    /// Lógica de negocio de la caja registradora, separada de los formularios
    /// para poder probarla con pruebas unitarias (sin base de datos ni ventanas).
    /// </summary>
    public static class CajaLogica
    {
        /// <summary>Tipo de cambio usado por el sistema (pesos por dólar).</summary>
        public const decimal TipoDeCambioPorDefecto = 20.00m;

        /// <summary>Suma los precios de los productos de una venta.</summary>
        public static decimal SumarTotal(IEnumerable<decimal> precios)
        {
            if (precios == null) throw new ArgumentNullException(nameof(precios));
            return precios.Sum();
        }

        /// <summary>Convierte el pago ingresado a pesos (si viene en dólares aplica el tipo de cambio).</summary>
        public static decimal ConvertirAPesos(decimal monto, bool esDolares, decimal tipoDeCambio = TipoDeCambioPorDefecto)
        {
            if (monto < 0) throw new ArgumentException("El monto no puede ser negativo.", nameof(monto));
            if (tipoDeCambio <= 0) throw new ArgumentException("El tipo de cambio debe ser mayor que cero.", nameof(tipoDeCambio));
            return esDolares ? monto * tipoDeCambio : monto;
        }

        /// <summary>Indica si el pago (en pesos) cubre el total de la venta.</summary>
        public static bool PagoSuficiente(decimal pagoEnPesos, decimal total)
        {
            return pagoEnPesos >= total;
        }

        /// <summary>Calcula el cambio a devolver. Lanza excepción si el pago no alcanza.</summary>
        public static decimal CalcularCambio(decimal pagoEnPesos, decimal total)
        {
            if (!PagoSuficiente(pagoEnPesos, total))
                throw new InvalidOperationException("Pago insuficiente.");
            return pagoEnPesos - total;
        }

        /// <summary>Da formato monetario al total, por ejemplo "Total: $105.00".</summary>
        public static string FormatearTotal(decimal total)
        {
            return "Total: $" + total.ToString("0.00", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Extrae el precio de una línea de la venta con el formato "Nombre - $35".
        /// Devuelve false si el texto no tiene un precio válido.
        /// </summary>
        public static bool TryExtraerPrecio(string linea, out decimal precio)
        {
            precio = 0m;
            if (string.IsNullOrWhiteSpace(linea)) return false;
            int posicion = linea.LastIndexOf('$');
            if (posicion < 0 || posicion == linea.Length - 1) return false;
            return decimal.TryParse(linea.Substring(posicion + 1), NumberStyles.Number,
                                    CultureInfo.InvariantCulture, out precio) && precio >= 0;
        }

        /// <summary>Arma el texto del pedido que se envía al monitor de cocina.</summary>
        public static string ArmarTextoPedido(int numeroPedido, IEnumerable<string> lineasVenta)
        {
            if (lineasVenta == null) throw new ArgumentNullException(nameof(lineasVenta));
            string texto = "Pedido #" + numeroPedido + ": ";
            foreach (string linea in lineasVenta)
            {
                texto += linea.Split('-')[0].Trim() + " | ";
            }
            return texto;
        }

        /// <summary>Total que debería haber en caja: fondo inicial + ventas del día.</summary>
        public static decimal TotalEsperadoCorte(decimal fondoInicial, decimal ventasDelDia)
        {
            return fondoInicial + ventasDelDia;
        }

        /// <summary>Diferencia del corte: positivo = sobrante, negativo = faltante.</summary>
        public static decimal DiferenciaCorte(decimal efectivoContado, decimal totalEsperado)
        {
            return efectivoContado - totalEsperado;
        }
    }
}
