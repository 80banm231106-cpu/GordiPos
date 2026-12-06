using System;
using System.Collections.Generic;
using System.Diagnostics;
using interfaz_de_caja_registradora;
using Xunit;

namespace GordiPos.Tests
{
    /// <summary>
    /// Pruebas unitarias de la lógica de la caja. Cada prueba lleva su identificador (PU-xx)
    /// para enlazarla con la tabla de casos de prueba del reporte.
    /// </summary>
    public class CajaLogicaTests
    {
        // ---------- Total de la venta ----------
        [Fact(DisplayName = "PU-01 Suma de tres productos"), Trait("Categoria", "Humo")]
        public void PU01_SumarTotal_TresProductos()
        {
            Assert.Equal(105m, CajaLogica.SumarTotal(new[] { 35m, 40m, 30m }));
        }

        [Fact(DisplayName = "PU-02 Venta vacia da total cero")]
        public void PU02_SumarTotal_Vacia()
        {
            Assert.Equal(0m, CajaLogica.SumarTotal(new List<decimal>()));
        }

        [Fact(DisplayName = "PU-03 Lista nula lanza excepcion")]
        public void PU03_SumarTotal_Nula()
        {
            Assert.Throws<ArgumentNullException>(() => CajaLogica.SumarTotal(null));
        }

        // ---------- Conversion de moneda ----------
        [Fact(DisplayName = "PU-04 Pago en pesos no se convierte")]
        public void PU04_Convertir_Pesos()
        {
            Assert.Equal(100m, CajaLogica.ConvertirAPesos(100m, false));
        }

        [Fact(DisplayName = "PU-05 Pago en dolares se multiplica por 20")]
        public void PU05_Convertir_Dolares()
        {
            Assert.Equal(100m, CajaLogica.ConvertirAPesos(5m, true));
        }

        [Fact(DisplayName = "PU-06 Monto negativo lanza excepcion")]
        public void PU06_Convertir_Negativo()
        {
            Assert.Throws<ArgumentException>(() => CajaLogica.ConvertirAPesos(-1m, false));
        }

        [Fact(DisplayName = "PU-07 Tipo de cambio cero lanza excepcion")]
        public void PU07_Convertir_TipoCambioCero()
        {
            Assert.Throws<ArgumentException>(() => CajaLogica.ConvertirAPesos(5m, true, 0m));
        }

        // ---------- Cambio ----------
        [Fact(DisplayName = "PU-08 Cambio correcto"), Trait("Categoria", "Humo")]
        public void PU08_Cambio_Correcto()
        {
            Assert.Equal(45m, CajaLogica.CalcularCambio(150m, 105m));
        }

        [Fact(DisplayName = "PU-09 Pago exacto da cambio cero")]
        public void PU09_Cambio_PagoExacto()
        {
            Assert.Equal(0m, CajaLogica.CalcularCambio(105m, 105m));
        }

        [Fact(DisplayName = "PU-10 Pago insuficiente lanza excepcion")]
        public void PU10_Cambio_Insuficiente()
        {
            Assert.Throws<InvalidOperationException>(() => CajaLogica.CalcularCambio(100m, 105m));
        }

        [Theory(DisplayName = "PU-11 PagoSuficiente con varios valores")]
        [InlineData(100, 100, true)]
        [InlineData(101, 100, true)]
        [InlineData(99.99, 100, false)]
        public void PU11_PagoSuficiente(double pago, double total, bool esperado)
        {
            Assert.Equal(esperado, CajaLogica.PagoSuficiente((decimal)pago, (decimal)total));
        }

        // ---------- Formato ----------
        [Fact(DisplayName = "PU-12 Formato del total con dos decimales")]
        public void PU12_FormatearTotal()
        {
            Assert.Equal("Total: $105.00", CajaLogica.FormatearTotal(105m));
        }

        // ---------- Extraer precio de la lista ----------
        [Fact(DisplayName = "PU-13 Extrae precio de 'Banderilla - $35'")]
        public void PU13_ExtraerPrecio_Valido()
        {
            Assert.True(CajaLogica.TryExtraerPrecio("Banderilla - $35", out decimal precio));
            Assert.Equal(35m, precio);
        }

        [Theory(DisplayName = "PU-14 Texto invalido no devuelve precio")]
        [InlineData("")]
        [InlineData("Banderilla sin precio")]
        [InlineData("Banderilla - $")]
        [InlineData("Banderilla - $abc")]
        public void PU14_ExtraerPrecio_Invalido(string linea)
        {
            Assert.False(CajaLogica.TryExtraerPrecio(linea, out _));
        }

        // ---------- Pedido a cocina ----------
        [Fact(DisplayName = "PU-15 Texto del pedido para cocina"), Trait("Categoria", "Humo")]
        public void PU15_ArmarTextoPedido()
        {
            string texto = CajaLogica.ArmarTextoPedido(3, new[] { "Banderilla - $35", "Nuggets - $40" });
            Assert.Equal("Pedido #3: Banderilla | Nuggets | ", texto);
        }

        // ---------- Corte de caja ----------
        [Fact(DisplayName = "PU-16 Total esperado del corte")]
        public void PU16_TotalEsperado()
        {
            Assert.Equal(1500m, CajaLogica.TotalEsperadoCorte(500m, 1000m));
        }

        [Theory(DisplayName = "PU-17 Diferencia del corte (sobrante/faltante)")]
        [InlineData(1600, 1500, 100)]
        [InlineData(1400, 1500, -100)]
        [InlineData(1500, 1500, 0)]
        public void PU17_DiferenciaCorte(double contado, double esperado, double diferencia)
        {
            Assert.Equal((decimal)diferencia, CajaLogica.DiferenciaCorte((decimal)contado, (decimal)esperado));
        }
    }

    /// <summary>Pruebas de componente del "pizarron" de cocina (DatosCocina).</summary>
    [Collection("Cocina")]
    public class DatosCocinaTests
    {
        [Fact(DisplayName = "PC-01 Agregar pedido a la lista de espera")]
        public void PC01_AgregarPedido()
        {
            DatosCocina.PedidosEnEspera.Clear();
            DatosCocina.PedidosEnEspera.Add("Pedido #1: Banderilla | ");
            Assert.Single(DatosCocina.PedidosEnEspera);
        }

        [Fact(DisplayName = "PC-02 Quitar pedido al pasarlo a preparacion")]
        public void PC02_QuitarPedido()
        {
            DatosCocina.PedidosEnEspera.Clear();
            DatosCocina.PedidosEnEspera.Add("Pedido #1: Banderilla | ");
            DatosCocina.PedidosEnEspera.Remove("Pedido #1: Banderilla | ");
            Assert.Empty(DatosCocina.PedidosEnEspera);
        }
    }

    /// <summary>Prueba de sistema automatizada: una venta completa encadenando varios pasos.</summary>
    [Collection("Cocina")]
    public class SistemaTests
    {
        [Fact(DisplayName = "PS-01 Venta completa: total, pago en dolares, cambio y pedido a cocina")]
        public void PS01_VentaCompleta()
        {
            var lineas = new List<string> { "Banderilla - $35", "Nuggets - $40", "Hamburguesa - $30" };

            // 1. Total a partir de los textos de la lista de venta
            var precios = new List<decimal>();
            foreach (string l in lineas)
            {
                Assert.True(CajaLogica.TryExtraerPrecio(l, out decimal p));
                precios.Add(p);
            }
            decimal total = CajaLogica.SumarTotal(precios);
            Assert.Equal(105m, total);

            // 2. Pago de 6 dolares convertido a pesos y cambio
            decimal pagoPesos = CajaLogica.ConvertirAPesos(6m, true);
            Assert.Equal(120m, pagoPesos);
            Assert.Equal(15m, CajaLogica.CalcularCambio(pagoPesos, total));

            // 3. El pedido llega al pizarron de cocina
            DatosCocina.PedidosEnEspera.Clear();
            DatosCocina.PedidosEnEspera.Add(CajaLogica.ArmarTextoPedido(1, lineas));
            Assert.Single(DatosCocina.PedidosEnEspera);
            Assert.Contains("Banderilla", DatosCocina.PedidosEnEspera[0]);
        }
    }

    /// <summary>Prueba no funcional de rendimiento.</summary>
    public class RendimientoTests
    {
        [Fact(DisplayName = "PN-01 100,000 cambios en menos de 1 segundo")]
        public void PN01_Rendimiento_CalcularCambio()
        {
            var reloj = Stopwatch.StartNew();
            for (int i = 0; i < 100000; i++)
            {
                CajaLogica.CalcularCambio(200m, 105m);
            }
            reloj.Stop();
            Assert.True(reloj.ElapsedMilliseconds < 1000, "Tardo " + reloj.ElapsedMilliseconds + " ms");
        }
    }
}
