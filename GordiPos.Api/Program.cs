using interfaz_de_caja_registradora;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// GET /api/salud -> el servicio esta vivo
app.MapGet("/api/salud", () => Results.Ok(new { estado = "ok", servicio = "GordiPos.Api", hora = DateTime.Now }));

// POST /api/cobro -> total, pago en pesos y cambio
app.MapPost("/api/cobro", (CobroSolicitud s) =>
{
    if (s == null || s.Precios == null || s.Precios.Length == 0 || s.Precios.Any(p => p < 0))
        return Results.BadRequest(new { error = "Envie una lista de precios validos (no negativos)." });
    if (s.Pago < 0)
        return Results.BadRequest(new { error = "El pago no puede ser negativo." });

    string moneda = (s.Moneda ?? "MXN").ToUpperInvariant();
    if (moneda != "MXN" && moneda != "USD")
        return Results.BadRequest(new { error = "Moneda no valida. Use MXN o USD." });

    decimal total = CajaLogica.SumarTotal(s.Precios);
    decimal pagoEnPesos = CajaLogica.ConvertirAPesos(s.Pago, moneda == "USD");

    if (!CajaLogica.PagoSuficiente(pagoEnPesos, total))
        return Results.BadRequest(new { error = "Pago insuficiente.", total, pagoEnPesos });

    decimal cambio = CajaLogica.CalcularCambio(pagoEnPesos, total);
    return Results.Ok(new { total, pagoEnPesos, cambio });
});

// POST /api/pedido -> texto del pedido para cocina
app.MapPost("/api/pedido", (PedidoSolicitud s) =>
{
    if (s == null || s.Numero <= 0 || s.Productos == null || s.Productos.Length == 0)
        return Results.BadRequest(new { error = "Envie un numero de pedido mayor a cero y al menos un producto." });

    return Results.Ok(new { pedido = CajaLogica.ArmarTextoPedido(s.Numero, s.Productos) });
});

// Escucha en todas las interfaces para que el equipo anfitrion pueda llegar a la maquina virtual
app.Run("http://0.0.0.0:5000");

public record CobroSolicitud(decimal[] Precios, decimal Pago, string Moneda);
public record PedidoSolicitud(int Numero, string[] Productos);
