using System;
using System.Linq;
using Dominio;
using Xunit;

namespace Pruebas
{
    public class ReservasTests
    {
        [Fact]
        public void MesasDisponibles_DevuelveMesasLibresEnHorario()
        {
            var rest = new Restaurante();
            var m10 = new Mesa(10, 10, 4);
            var m11 = new Mesa(11, 11, 2);
            rest.AgregarMesa(m10);
            rest.AgregarMesa(m11);

            var cliente = new Cliente(1, "Ana", "", "", false);
            var fecha = DateTime.Today.AddHours(19);

            var r = rest.CrearReserva(1, fecha, 2, 10, cliente);
            r.confirmar();

            var disponibles = rest.MesasDisponibles(fecha).ToList();

            Assert.DoesNotContain(disponibles, m => m.Numero == 10); // ocupada
            Assert.Contains(disponibles, m => m.Numero == 11);       // libre
        }

        [Fact]
        public void CrearReserva_LanzaSiSuperaCapacidadOMesaInactiva()
        {
            var rest = new Restaurante();
            var mesa = new Mesa(20, 20, 2);
            rest.AgregarMesa(mesa);
            var cliente = new Cliente(1, "Ana", "", "", false);
            var fecha = DateTime.Today.AddHours(13);

            Assert.Throws<InvalidOperationException>(() =>
                rest.CrearReserva(1, fecha, 5, 20, cliente)); // excede capacidad

            mesa.inactivar();
            Assert.Throws<InvalidOperationException>(() =>
                rest.CrearReserva(2, fecha, 2, 20, cliente)); // mesa inactiva
        }
    }
}
