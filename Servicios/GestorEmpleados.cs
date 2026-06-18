using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GestionEmpleados.Abstractas;
using GestionEmpleados.Derivadas;

namespace GestionEmpleados.Servicios
{
    /// <summary>
    /// Servicio central que demuestra el uso polimórfico de la clase abstracta.
    /// Opera con referencias a EmpleadoBase — nunca con los tipos concretos.
    /// </summary>
    public class GestorEmpleados
    {
        // Lista heterogénea de referencias a la clase ABSTRACTA
        // Puede contener cualquier clase derivada sin importar el tipo concreto.
        private readonly List<EmpleadoBase> _empleados = new();
        private int _siguienteId = 1;

        public IReadOnlyList<EmpleadoBase> Empleados => _empleados;

        // ── CRUD ───────────────────────────────────────────────────────────

        /// <summary>Agrega cualquier tipo de empleado como EmpleadoBase.</summary>
        public ResultadoOperacion Agregar(EmpleadoBase empleado)
        {
            // Polimorfismo: ValidarDatos() llama la implementación correcta
            var errores = empleado.ValidarDatos();
            if (errores.Count > 0)
                return new(false, string.Join(", ", errores));

            empleado.Id = _siguienteId++;
            _empleados.Add(empleado);
            return new(true, $"Empleado '{empleado.NombreCompleto}' ({empleado.ObtenerTipo()}) agregado con ID {empleado.Id}.");
        }

        public bool Eliminar(int id)
        {
            var emp = _empleados.FirstOrDefault(e => e.Id == id);
            if (emp == null) return false;
            _empleados.Remove(emp);
            return true;
        }

        public EmpleadoBase? BuscarPorId(int id) =>
            _empleados.FirstOrDefault(e => e.Id == id);

        public List<EmpleadoBase> BuscarPorDepartamento(string dept) =>
            _empleados.Where(e => e.Departamento.Contains(dept, StringComparison.OrdinalIgnoreCase)).ToList();

        // ── INFORMES POLIMÓRFICOS ──────────────────────────────────────────

        /// <summary>
        /// Genera el reporte individual de un empleado.
        /// Polimorfismo: llama GenerarReporte() abstracto.
        /// </summary>
        public string GenerarReporteIndividual(EmpleadoBase empleado)
            => empleado.GenerarReporte();   // dispatch dinámico

        /// <summary>
        /// Genera el informe completo de nómina de todos los empleados.
        /// Itera EmpleadoBase[] y llama métodos abstractos de cada uno.
        /// </summary>
        public string GenerarInformeNomina()
        {
            if (!_empleados.Any()) return "No hay empleados registrados.";

            var sb = new StringBuilder();
            sb.AppendLine("╔══════════════════════════════════════════════════════╗");
            sb.AppendLine("║          INFORME GENERAL DE NÓMINA                  ║");
            sb.AppendLine($"║          Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}                     ║");
            sb.AppendLine("╚══════════════════════════════════════════════════════╝\n");

            // Agrupar por tipo (usando ObtenerTipo() abstracto)
            var porTipo = _empleados.GroupBy(e => e.ObtenerTipo()).OrderBy(g => g.Key);

            foreach (var grupo in porTipo)
            {
                sb.AppendLine($"── {grupo.Key.ToUpper()} ({grupo.Count()} empleado(s)) ──────────────────────");
                sb.AppendLine($"{"ID",-5} {"Nombre",-25} {"Depto",-15} {"Salario",12} {"Costo Emp.",12}");
                sb.AppendLine(new string('─', 72));

                foreach (var e in grupo.OrderBy(x => x.Apellido))
                {
                    // Polimorfismo: CalcularSalario() y CalcularCostoEmpresa() son abstractos
                    sb.AppendLine($"{e.Id,-5} {e.NombreCompleto,-25} {e.Departamento,-15} " +
                                  $"${e.CalcularSalario(),10:N2}  ${e.CalcularCostoEmpresa(),10:N2}");
                }

                decimal totalSalarios  = grupo.Sum(e => e.CalcularSalario());
                decimal totalCostos    = grupo.Sum(e => e.CalcularCostoEmpresa());
                sb.AppendLine(new string('─', 72));
                sb.AppendLine($"{"SUBTOTAL",-46} ${totalSalarios,10:N2}  ${totalCostos,10:N2}");
                sb.AppendLine();
            }

            // Totales globales
            decimal sumaSalarios = _empleados.Sum(e => e.CalcularSalario());
            decimal sumaCostos   = _empleados.Sum(e => e.CalcularCostoEmpresa());
            decimal sumaBonos    = _empleados.Sum(e => e.CalcularBonoAntiguedad());

            sb.AppendLine("══════════════════════════════════════════════════════════");
            sb.AppendLine($"  Total empleados         : {_empleados.Count}");
            sb.AppendLine($"  Total nómina neta        : ${sumaSalarios:N2}");
            sb.AppendLine($"  Total costo empresa      : ${sumaCostos:N2}");
            sb.AppendLine($"  Total bonos antigüedad   : ${sumaBonos:N2}");
            sb.AppendLine($"  Nómina + bonos           : ${sumaSalarios + sumaBonos:N2}");

            // Estadísticas usando métodos abstractos
            var masAlto = _empleados.OrderByDescending(e => e.CalcularSalario()).First();
            var masBajo = _empleados.OrderBy(e => e.CalcularSalario()).First();
            sb.AppendLine($"\n  Salario más alto : {masAlto.NombreCompleto} — ${masAlto.CalcularSalario():N2} ({masAlto.ObtenerTipo()})");
            sb.AppendLine($"  Salario más bajo : {masBajo.NombreCompleto} — ${masBajo.CalcularSalario():N2} ({masBajo.ObtenerTipo()})");
            sb.AppendLine($"  Promedio nómina  : ${_empleados.Average(e => e.CalcularSalario()):N2}");

            return sb.ToString();
        }

        /// <summary>
        /// Informe de validación masiva de todos los empleados.
        /// Usa ValidarDatos() abstracto de cada uno.
        /// </summary>
        public string GenerarInformeValidacion()
        {
            var sb = new StringBuilder();
            sb.AppendLine("╔══════════════════════════════════════════════════════╗");
            sb.AppendLine("║        INFORME DE VALIDACIÓN DE DATOS               ║");
            sb.AppendLine("╚══════════════════════════════════════════════════════╝\n");

            int conErrores = 0;
            foreach (var e in _empleados)
            {
                var errores = e.ValidarDatos();   // polimorfismo
                if (errores.Count > 0)
                {
                    conErrores++;
                    sb.AppendLine($"✗ ID {e.Id} — {e.NombreCompleto} [{e.ObtenerTipo()}]:");
                    foreach (var err in errores)
                        sb.AppendLine($"    • {err}");
                }
                else
                {
                    sb.AppendLine($"✔ ID {e.Id} — {e.NombreCompleto} [{e.ObtenerTipo()}]: OK");
                }
            }

            sb.AppendLine($"\nResumen: {_empleados.Count - conErrores}/{_empleados.Count} empleados sin errores.");
            return sb.ToString();
        }

        /// <summary>Carga datos de demostración usando todas las clases derivadas.</summary>
        public void CargarDatosDemo()
        {
            var demo = new List<EmpleadoBase>
            {
                new EmpleadoTiempoCompleto(0, "Ana", "García", "Ingeniería", new DateTime(2018, 3, 1), 45_000m)
                    { Email = "ana@empresa.com", BonoPuntualidad = 2000m, TieneSeguroMedico = true },

                new EmpleadoTiempoCompleto(0, "Carlos", "Mendoza", "Marketing", new DateTime(2020, 7, 15), 38_000m)
                    { Email = "carlos@empresa.com", BonoPuntualidad = 1500m },

                new EmpleadoPorHoras(0, "Laura", "Torres", "Diseño", new DateTime(2022, 1, 10), 280m)
                    { HorasTrabajadas = 160m, HorasExtra = 12m, DiasLaborados = 22 },

                new EmpleadoPorHoras(0, "Miguel", "Ramos", "Soporte", new DateTime(2023, 5, 1), 220m)
                    { HorasTrabajadas = 120m, HorasExtra = 0m, DiasLaborados = 15 },

                new EmpleadoComisionista(0, "Sofía", "Herrera", "Ventas", new DateTime(2019, 9, 1), 15_000m)
                    { TotalVentas = 320_000m, PorcentajeComision = 4m, MetaMensual = 250_000m, BonusMeta = 5_000m, Region = "Norte" },

                new EmpleadoComisionista(0, "Diego", "Flores", "Ventas", new DateTime(2021, 2, 14), 15_000m)
                    { TotalVentas = 180_000m, PorcentajeComision = 4m, MetaMensual = 250_000m, Region = "Sur" },

                new EmpleadoContratista(0, "Patricia", "Vega", "TI", new DateTime(2024, 1, 1), 120_000m, 6)
                    { NombreProyecto = "Portal Web v3.0", PorcentajeAvance = 65m, RetencionImpuesto = 10m },

                new EmpleadoContratista(0, "Roberto", "Salinas", "TI", new DateTime(2024, 3, 1), 85_000m, 4)
                    { NombreProyecto = "Migración BD", PorcentajeAvance = 100m, EntregaAprobada = true, RetencionImpuesto = 10m },
            };

            _siguienteId = 1;
            foreach (var e in demo)
            {
                e.Id = _siguienteId++;
                _empleados.Add(e);
            }
        }
    }

    public record ResultadoOperacion(bool Exitoso, string Mensaje);
}
