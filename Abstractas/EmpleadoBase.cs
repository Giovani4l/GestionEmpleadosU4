using System;
using System.Collections.Generic;

namespace GestionEmpleados.Abstractas
{
    /// <summary>
    /// CLASE ABSTRACTA BASE del sistema.
    ///
    /// Define la plantilla común para todos los tipos de empleado.
    /// Los métodos marcados con abstract DEBEN ser implementados
    /// por cada clase derivada con su propia lógica.
    ///
    /// No se puede instanciar directamente:
    ///   ✗  var e = new EmpleadoBase(...)  → Error de compilación
    ///   ✓  EmpleadoBase e = new EmpleadoTiempoCompleto(...)  → Polimorfismo
    /// </summary>
    public abstract class EmpleadoBase
    {
        // ── Propiedades comunes (heredadas por todas las clases derivadas) ──
        public int     Id          { get; set; }
        public string  Nombre      { get; set; } = string.Empty;
        public string  Apellido    { get; set; } = string.Empty;
        public string  Departamento{ get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public string  Email       { get; set; } = string.Empty;
        public bool    Activo      { get; set; } = true;

        // Propiedad calculada en la clase base (no abstracta)
        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
        public int AniosServicio => (int)((DateTime.Today - FechaIngreso).TotalDays / 365.25);

        // ── Constructor protegido (solo las clases derivadas pueden llamarlo) ──
        protected EmpleadoBase(int id, string nombre, string apellido,
                                string departamento, DateTime fechaIngreso)
        {
            Id           = id;
            Nombre       = nombre;
            Apellido     = apellido;
            Departamento = departamento;
            FechaIngreso = fechaIngreso;
        }

        // ══════════════════════════════════════════════════════════════
        // MÉTODOS ABSTRACTOS — cada clase derivada DEBE implementarlos
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Calcula el salario neto del empleado según su tipo de contrato.
        /// abstract: la fórmula varía completamente por tipo de empleado.
        /// </summary>
        public abstract decimal CalcularSalario();

        /// <summary>
        /// Retorna el tipo de empleado en texto legible.
        /// abstract: cada subclase conoce su propio tipo.
        /// </summary>
        public abstract string ObtenerTipo();

        /// <summary>
        /// Genera un reporte detallado del empleado con su información específica.
        /// abstract: el formato y los campos varían por tipo.
        /// </summary>
        public abstract string GenerarReporte();

        /// <summary>
        /// Valida que los datos propios de cada tipo de empleado sean correctos.
        /// abstract: las reglas de validación son distintas por tipo.
        /// Retorna lista de errores vacía si los datos son válidos.
        /// </summary>
        public abstract List<string> ValidarDatos();

        /// <summary>
        /// Calcula el costo total que el empleado representa para la empresa
        /// (incluye prestaciones, IMSS, etc.).
        /// abstract: la estructura de costos difiere por tipo de contrato.
        /// </summary>
        public abstract decimal CalcularCostoEmpresa();

        // ══════════════════════════════════════════════════════════════
        // MÉTODOS CONCRETOS — implementados en la clase base,
        // heredados por todas las clases derivadas
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Valida los datos comunes a todos los empleados.
        /// Las clases derivadas llaman base.ValidarDatosComunes() y agregan sus propias validaciones.
        /// </summary>
        protected List<string> ValidarDatosComunes()
        {
            var errores = new List<string>();
            if (string.IsNullOrWhiteSpace(Nombre))
                errores.Add("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(Apellido))
                errores.Add("El apellido es obligatorio.");
            if (string.IsNullOrWhiteSpace(Departamento))
                errores.Add("El departamento es obligatorio.");
            if (FechaIngreso > DateTime.Today)
                errores.Add("La fecha de ingreso no puede ser futura.");
            if (FechaIngreso < new DateTime(1950, 1, 1))
                errores.Add("La fecha de ingreso parece incorrecta.");
            if (!string.IsNullOrEmpty(Email) && !Email.Contains('@'))
                errores.Add("El email no tiene un formato válido.");
            return errores;
        }

        /// <summary>
        /// Calcula el bono de antigüedad (aplica a todos los tipos de empleado).
        /// Implementado en la clase base con lógica compartida.
        /// </summary>
        public decimal CalcularBonoAntiguedad()
        {
            decimal salario = CalcularSalario();  // llama al método abstracto (polimorfismo)
            return AniosServicio switch
            {
                >= 10 => salario * 0.15m,
                >= 5  => salario * 0.10m,
                >= 3  => salario * 0.05m,
                >= 1  => salario * 0.02m,
                _     => 0m
            };
        }

        /// <summary>
        /// Genera un encabezado estándar para todos los reportes.
        /// Las clases derivadas llaman este método y agregan su información específica.
        /// </summary>
        protected string GenerarEncabezadoReporte()
        {
            return
                $"══════════════════════════════════════════════════\n" +
                $"  REPORTE DE EMPLEADO — {ObtenerTipo().ToUpper()}\n" +  // polimorfismo
                $"══════════════════════════════════════════════════\n" +
                $"  ID            : {Id}\n" +
                $"  Nombre        : {NombreCompleto}\n" +
                $"  Departamento  : {Departamento}\n" +
                $"  Fecha ingreso : {FechaIngreso:dd/MM/yyyy}\n" +
                $"  Años servicio : {AniosServicio}\n" +
                $"  Email         : {(string.IsNullOrEmpty(Email) ? "—" : Email)}\n" +
                $"  Estado        : {(Activo ? "Activo" : "Inactivo")}\n" +
                $"──────────────────────────────────────────────────\n";
        }

        /// <summary>
        /// ToString() sobrescrito: muestra tipo + nombre + salario.
        /// Usa CalcularSalario() abstracto → polimorfismo.
        /// </summary>
        public override string ToString() =>
            $"[{ObtenerTipo()}] {NombreCompleto} · ${CalcularSalario():N2}/mes";
    }
}
