#  Sistema de Reservas y Pedidos — RestauranteApp

##  Descripción general
**RestauranteApp** es una aplicación de consola desarrollada en C# (.NET 9) que permite gestionar reservas en local y pedidos delivery de manera interactiva.  
El sistema implementa principios de Programación Orientada a Objetos (POO) como herencia, polimorfismo, encapsulamiento, interfaces y clases abstractas**. 

Cuenta con:
- Módulo de **reservas** con control de mesas disponibles y horarios.
- Módulo de **pedidos en local y delivery**, incluyendo cálculo de IVA (12%) y generación de factura.
- Módulo de **pagos** con simulación de procesamiento.
- **Pruebas unitarias** desarrolladas con **xUnit**.

---

## Estructura del proyecto
<pre>
RestauranteApp/
├── Dominio/ # Capa lógica (modelos y reglas del negocio)
│ ├── Persona.cs
│ ├── Cliente.cs
│ ├── Mesa.cs
│ ├── Reserva.cs
│ ├── Pedido.cs
│ ├── Pago.cs
│ ├── Factura.cs
│ ├── Envio.cs
│ ├── Restaurante.cs
│ ├── Rol.cs (enum)
│ └── IPagoProcesable.cs (interfaz)
│
├── Aplicacion/ # Capa de presentación (interfaz de consola)
│ ├── Program.cs
│ └── Aplicacion.csproj
│
├── Pruebas/ # Pruebas unitarias (xUnit)
│ ├── Pruebas.csproj
│ ├── ReservasTests.cs
│ └── PagosYFacturasTests.cs
│
├── RestauranteApp.sln # Archivo de solución
└── README.md # Documento actual
</pre>

##  Requisitos
- .NET SDK 8 o 9
- Visual Studio 2022
- Sistema operativo: Windows, macOS o Linux

---

##  Ejecución del programa

### Compilar y ejecutar la aplicación
Desde la raíz del proyecto, ejecuta:
<pre>
``` bash
dotnet run --project .\Aplicacion\Aplicacion.csproj</pre>

## Menú principal
<pre>` **Sistema Restaurante**
     
    1) Crear RESERVA (en local)
    2) Crear PEDIDO DELIVERY
    0) Salir
</pre>

## Flujo de delivery
- Ingresa nombre y dirección.
- Selecciona día y hora de entrega (5 opciones disponibles).
- Elige combo y cantidad.
- Se genera el resumen del pedido y la factura con IVA.
## Flujo de reserva

- Elige un día hábil (lunes a viernes).
- Selecciona una franja horaria: mañana, tarde o noche.
- Elige mesa disponible y número de personas (1–6).
- Selecciona combo y cantidad (1–6).
- Decide si pagar o salir del sistema.
##Ejemplo de factura
<pre>
🧾 Factura
  NúMero: F-00001
  Cliente: Andy
  DireccióN: Av. Calles Santa MartíN
  Repartidor: Repartidor Carlos
  Entrega: 2025-10-22 13:00
  Subtotal: $27.44  Iva: $3.29  Total: $30.73
  ¡Gracias Por Su Compra!
</pre>

## Pruebas unitarias
El proyecto incluye pruebas automáticas con xUnit para validar la lógica principal.

### Ejecutar pruebas
<pre>dotnet test .\Pruebas\Pruebas.csproj
</pre>
## Resultados esperados
<pre>Resumen de pruebas: total: 4; con errores: 0; correcto: 4; omitido: 0
</pre>
## Métodos probados
- MesasDisponibles() — verifica que no muestre mesas ya reservadas.
- CrearReserva() — valida capacidad y estado de mesa.
- ProcesarPagoYFacturar() — genera facturas con IVA correctamente.
- Pago.procesar()/reversar() — cambia correctamente los estados de pago.

## Principios POO aplicado
Concepto  | Implementación
------------- | -------------
Encapsulamiento   | Atributos privados con get/set y validaciones.
Herencia  | Cliente y Usuario heredan de Persona.
Polimorfismo | Redefinición de métodos como mostrarInfo().
Clase abstracta  | Persona define estructura base común.
Interfaz  | IPagoProcesable implementada en Pago.

## Tecnologías usadas
- C# (.NET 9)
- xUnit (pruebas unitarias)
- LINQ (consultas sobre colecciones)
- Patrón de diseño multicapa (Dominio / Aplicación)
- Principios SOLID (especialmente SRP e ISP)
