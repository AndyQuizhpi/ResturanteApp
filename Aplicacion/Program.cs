using System;
using System.Globalization;
using System.Linq;
using Dominio;

class Program
{
    // ======= Configuración =======
    const decimal IVA_RATE = 0.12m;

    static readonly (string Nombre, decimal Precio)[] COMBOS =
    {
        ("Combo 1: Hamburguesa + Papas + Bebida", 7.50m),
        ("Combo 2: Pollo + Arroz + Ensalada",      6.80m),
        ("Combo 3: Pizza personal + Bebida",       8.20m)
    };

    static readonly TimeSpan HORA_MANANA = new(10, 0, 0);
    static readonly TimeSpan HORA_TARDE  = new(13, 0, 0);
    static readonly TimeSpan HORA_NOCHE  = new(19, 0, 0);

    static readonly TimeSpan[] HORAS_DELIVERY = {
        new(12,0,0), new(13,0,0), new(14,0,0), new(18,0,0), new(20,0,0)
    };

    // ======= Estado en memoria =======
    static Restaurante rest = new Restaurante();

    // ======= Contadores =======
    static int nextReservaId = 1;
    static int nextPedidoId  = 1;
    static int nextPagoId    = 1;
    static int nextFacturaNum = 1;

    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        // Semilla de mesas
        rest.AgregarMesa(new Mesa(10, 10, 4));
        rest.AgregarMesa(new Mesa(11, 11, 2));
        rest.AgregarMesa(new Mesa(12, 12, 6));

        while (true)
        {
            Console.WriteLine("\n=== Sistema Restaurante (Simple) ===");
            Console.WriteLine("1) Crear RESERVA (en local)");
            Console.WriteLine("2) Crear PEDIDO DELIVERY");
            Console.WriteLine("0) Salir");
            Console.Write("Opción: ");
            var op = (Console.ReadLine() ?? "").Trim();

            try
            {
                if (op == "1") FlujoReservaEnLocal();
                else if (op == "2") FlujoPedidoDelivery();
                else if (op == "0") return;
                else Console.WriteLine("Opción inválida.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Error: " + ex.Message);
            }
        }
    }

    // ==========================
    // FLUJO 1: RESERVA EN LOCAL
    // ==========================
    static void FlujoReservaEnLocal()
    {
        Console.Write("Tu nombre: ");
        var nombre = Console.ReadLine() ?? "Cliente";
        var cliente = new Cliente(new Random().Next(1, 1_000_000), nombre, "", "", esFrecuente: false);

        // Día (L-V) + franja (mañana/tarde/noche)
        var fecha = ElegirDiaHabil();
        var franja = ElegirFranjaHoraria();
        var fechaHora = fecha.Date + franja;

        // Mostrar y elegir mesa disponible por índice (reintenta si la mesa quedó ocupada)
        var mesaElegida = ElegirMesaDisponible(fechaHora);
        if (mesaElegida == null) { Console.WriteLine("No hay mesas disponibles para ese horario."); return; }

        int personas = LeerEntero("¿Cuántas personas? (1-6): ", 1, 6);

        var reserva = rest.CrearReserva(nextReservaId++, fechaHora, personas, mesaElegida.Numero, cliente);
        reserva.confirmar();
        Console.WriteLine($"\n✅ Reserva creada: {reserva}");

        var (combo, cantidad) = ElegirComboYCantidad();

        decimal subtotal = combo.Precio * cantidad;
        decimal iva = decimal.Round(subtotal * IVA_RATE, 2);
        decimal total = decimal.Round(subtotal + iva, 2);

        Console.WriteLine($"\nResumen de pedido en local:");
        Console.WriteLine($"- {combo.Nombre} x{cantidad}  Subtotal: ${subtotal:0.00}");
        Console.WriteLine($"- IVA (12%): ${iva:0.00}");
        Console.WriteLine($"= TOTAL: ${total:0.00}");

        var pedido = rest.CrearPedidoEnLocal(nextPedidoId++, DateTime.Now, cliente, total, reserva);
        pedido.enviarACocina(); pedido.marcarListo(); pedido.entregar();

        bool pagar = ConfirmarEstrictamente("¿Desea pagar ahora? (s = sí / n = salir): ");
        if (!pagar) SalirAplicacion();

        var pago = rest.CrearPago(nextPagoId++, MetodoPago.Tarjeta, total, pedido, propina: 0m);
        var nroFactura = "F-" + nextFacturaNum++.ToString("00000");
        var factura = rest.ProcesarPagoYFacturar(pago, nroFactura);

        Console.WriteLine("\n🧾 FACTURA");
        Console.WriteLine($"  Número: {factura.Numero}");
        Console.WriteLine($"  Cliente: {cliente.Nombre}");
        Console.WriteLine($"  Mesa: {mesaElegida.Numero}");
        Console.WriteLine($"  Subtotal: ${factura.Subtotal:0.00}  IVA: ${factura.Impuestos:0.00}  Total: ${factura.Total:0.00}");
        Console.WriteLine("  ¡Gracias por su compra!");
    }

    // ==========================
    // FLUJO 2: PEDIDO DELIVERY
    // ==========================
    static void FlujoPedidoDelivery()
    {
        Console.Write("Tu nombre: ");
        var nombre = Console.ReadLine() ?? "Cliente";
        Console.Write("Dirección (ej: Av. Jaime Ortiz 123): ");
        var direccion = Console.ReadLine() ?? "Sin dirección";

        var cliente = new Cliente(new Random().Next(1, 1_000_000), nombre, "", "", esFrecuente: false);

        // Día hábil + hora de entrega (5 opciones)
        var fecha = ElegirDiaHabil();
        var horaEntrega = ElegirHoraEntrega(fecha);
        var fechaEntrega = fecha.Date + horaEntrega;

        var (combo, cantidad) = ElegirComboYCantidad();

        decimal costoEnvio = 2.00m;
        var envio = new Envio(new Random().Next(1, 1_000_000), costoEnvio);
        envio.asignarRepartidor("Repartidor Carlos");
        envio.marcarEnRuta();

        decimal subtotalComida = combo.Precio * cantidad;
        decimal subtotal = subtotalComida + costoEnvio;
        decimal iva = decimal.Round(subtotal * IVA_RATE, 2);
        decimal total = decimal.Round(subtotal + iva, 2);

        Console.WriteLine($"\nResumen de pedido DELIVERY:");
        Console.WriteLine($"- {combo.Nombre} x{cantidad}  Subtotal comida: ${subtotalComida:0.00}");
        Console.WriteLine($"- Envío: ${costoEnvio:0.00}");
        Console.WriteLine($"- IVA (12%): ${iva:0.00}");
        Console.WriteLine($"= TOTAL: ${total:0.00}");

        // Usamos FechaHora del pedido como la hora de entrega elegida
        var pedido = new Pedido(nextPedidoId++, TipoPedido.Delivery, fechaEntrega, cliente, total, null);
        pedido.setEnvio(envio);
        // Registramos el pedido en el restaurante (para que lo conozca)
        rest.Pedidos.Add(pedido);

        bool pagar = ConfirmarEstrictamente("¿Desea pagar ahora? (s = sí / n = salir): ");
        if (!pagar) SalirAplicacion();

        var pago = rest.CrearPago(nextPagoId++, MetodoPago.Tarjeta, total, pedido, propina: 0m);
        var nroFactura = "F-" + nextFacturaNum++.ToString("00000");
        var factura = rest.ProcesarPagoYFacturar(pago, nroFactura);

        Console.WriteLine("\n🧾 FACTURA");
        Console.WriteLine($"  Número: {factura.Numero}");
        Console.WriteLine($"  Cliente: {cliente.Nombre}");
        Console.WriteLine($"  Dirección: {direccion}");
        Console.WriteLine($"  Repartidor: {envio.Repartidor ?? "No asignado"}");
        Console.WriteLine($"  Entrega: {fechaEntrega:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"  Subtotal: ${factura.Subtotal:0.00}  IVA: ${factura.Impuestos:0.00}  Total: ${factura.Total:0.00}");
        Console.WriteLine("  ¡Gracias por su compra!");
    }

    // ==========================
    // Helpers de interacción
    // ==========================
    // Muestra los próximos 5 días hábiles (L-V) para elegir
    static DateTime ElegirDiaHabil()
    {
        var dias = Enumerable.Range(0, 14) // mira 2 semanas hacia adelante
            .Select(offset => DateTime.Today.AddDays(offset))
            .Where(d => d.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
            .Take(5)
            .ToList();

        Console.WriteLine("\nElige un día (L-V):");
        for (int i = 0; i < dias.Count; i++)
            Console.WriteLine($"{i + 1}) {dias[i]:yyyy-MM-dd} ({dias[i].DayOfWeek})");

        int idx = LeerEntero("Opción de día: ", 1, dias.Count);
        return dias[idx - 1];
    }

    // Mañana / Tarde / Noche
    static TimeSpan ElegirFranjaHoraria()
    {
        Console.WriteLine("\nElige franja horaria:");
        Console.WriteLine("1) Mañana 10:00");
        Console.WriteLine("2) Tarde   13:00");
        Console.WriteLine("3) Noche   19:00");
        int idx = LeerEntero("Opción: ", 1, 3);
        return idx switch
        {
            1 => HORA_MANANA,
            2 => HORA_TARDE,
            _ => HORA_NOCHE
        };
    }

    // 5 opciones de hora de entrega; reintenta si ya está ocupada por otro delivery
    static TimeSpan ElegirHoraEntrega(DateTime dia)
    {
        while (true)
        {
            Console.WriteLine("\nElige hora de entrega:");
            for (int i = 0; i < HORAS_DELIVERY.Length; i++)
                Console.WriteLine($"{i + 1}) {HORAS_DELIVERY[i]:hh\\:mm}");

            int idx = LeerEntero("Opción: ", 1, HORAS_DELIVERY.Length);
            var hora = HORAS_DELIVERY[idx - 1];
            var slot = dia.Date + hora;

            // Evita duplicados exactos de entrega
            bool ocupado = rest.Pedidos.Any(p => p.Tipo == TipoPedido.Delivery && p.FechaHora == slot);
            if (!ocupado) return hora;

            Console.WriteLine("Esa hora de entrega no está disponible. Elija otra.");
        }
    }

    static Mesa? ElegirMesaDisponible(DateTime fechaHora)
    {
        while (true)
        {
            var disponibles = rest.MesasDisponibles(fechaHora).ToList();
            if (disponibles.Count == 0) return null;

            Console.WriteLine("\nMesas disponibles:");
            for (int i = 0; i < disponibles.Count; i++)
                Console.WriteLine($"{i + 1}) {disponibles[i]}");

            int idx = LeerEntero("Elige una mesa (número de la lista): ", 1, disponibles.Count);
            var mesa = disponibles[idx - 1];

            bool ocupada = rest.Reservas.Any(r =>
                r.Mesa.Numero == mesa.Numero &&
                r.FechaHora == fechaHora &&
                r.Estado != EstadoReserva.Cancelada);

            if (!ocupada) return mesa;

            Console.WriteLine("Esa mesa ya fue reservada para ese horario. Elija otra.");
        }
    }

    static ( (string Nombre, decimal Precio) Combo, int Cantidad ) ElegirComboYCantidad()
    {
        Console.WriteLine("\nElige un combo:");
        for (int i = 0; i < COMBOS.Length; i++)
            Console.WriteLine($"{i + 1}) {COMBOS[i].Nombre}  -  ${COMBOS[i].Precio:0.00}");

        int idx = LeerEntero("Opción de combo (1-3): ", 1, COMBOS.Length);
        int cantidad = LeerEntero("Cantidad (1-6): ", 1, 6);
        return (COMBOS[idx - 1], cantidad);
        }

    static int LeerEntero(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            var txt = Console.ReadLine();
            if (int.TryParse(txt, out int n) && n >= min && n <= max) return n;
            Console.WriteLine($"Valor inválido. Debe ser un número entre {min} y {max}.");
        }
    }

    // Solo acepta "s" o "n"; con "n" cierra el programa
    static bool ConfirmarEstrictamente(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var r = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (r == "si" || r == "sí") return true; // acepta si con o sin tilde
            if (r == "no") return false;
            Console.WriteLine("Respuesta inválida. Escribe exactamente 'si' o 'no'.");
        }
    }

    static void SalirAplicacion()
    {
        Console.WriteLine("Saliendo del sistema…");
        Environment.Exit(0);
    }
}
