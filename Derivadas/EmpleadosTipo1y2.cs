using System;
using System.Collections.Generic;
using GestionEmpleados.Abstractas;

namespace GestionEmpleados.Derivadas
{
    // ════════════════════════════════════════════════════════════════════════
    // CLASE DERIVADA 1: EmpleadoTiempoCompleto
    // Hereda de EmpleadoBase e implementa TODOS los métodos abstractos.
    // Representación: empleado con salario fijo mensual + prestaciones de ley.
    // ════════════════════════════════════════════════════════════════════════
    public class EmpleadoTiempoCompleto : EmpleadoBase
    {
        // Atributos propios de este tipo (NO están en la clase abstracta)
        public decimal SalarioBase      { get; set; }
        public decimal BonoPuntualidad  { get; set; } = 0m;
        public decimal DescuentoISR     { get; set; } = 0m;   // ISR estimado
        public decimal DescuentoIMSS    { get; set; } = 0m;   // cuota IMSS empleado
        public bool    TieneSeguroMedico{ get; set; } = true;

        public EmpleadoTiempoCompleto(int id, string nombre, string apellido,
            string departamento, DateTime fechaIngreso, decimal salarioBase)
            : base(id, nombre, apellido, departamento, fechaIngreso)
        {
            SalarioBase     = salarioBase;
            DescuentoISR    = salarioBase * 0.08m;   // 8% ISR estimado
            DescuentoIMSS   = salarioBase * 0.03m;   // 3% cuota IMSS
        }

        // ── IMPLEMENTACIÓN DE MÉTODOS ABSTRACTOS ─────────────────────────

        /// <summary>
        /// Implementación abstracta 1: Salario = base + bono - deducciones.
        /// Fórmula: SalarioBase + BonoPuntualidad - ISR - IMSS
        /// </summary>
        public override decimal CalcularSalario()
            => SalarioBase + BonoPuntualidad - DescuentoISR - DescuentoIMSS;

        /// <summary>Implementación abstracta 2: tipo de empleado.</summary>
        public override string ObtenerTipo() => "Tiempo Completo";

        /// <summary>
        /// Implementación abstracta 3: reporte con datos de tiempo completo.
        /// Llama al método concreto de la base GenerarEncabezadoReporte().
        /// </summary>
        public override string GenerarReporte()
        {
            decimal salarioNeto = CalcularSalario();
            decimal bono        = CalcularBonoAntiguedad();  // método concreto heredado

            return GenerarEncabezadoReporte() +               // herencia
                $"  DATOS DE NÓMINA\n" +
                $"  Salario base      : ${SalarioBase:N2}\n" +
                $"  Bono puntualidad  : ${BonoPuntualidad:N2}\n" +
                $"  Deducción ISR     : ${DescuentoISR:N2}\n" +
                $"  Deducción IMSS    : ${DescuentoIMSS:N2}\n" +
                $"  ─────────────────────────────────────────\n" +
                $"  SALARIO NETO      : ${salarioNeto:N2}\n" +
                $"  Bono antigüedad   : ${bono:N2}\n" +
                $"  Costo empresa     : ${CalcularCostoEmpresa():N2}\n" +
                $"  Seguro médico     : {(TieneSeguroMedico ? "Incluido" : "No incluido")}\n" +
                $"══════════════════════════════════════════════════\n";
        }

        /// <summary>
        /// Implementación abstracta 4: valida datos de tiempo completo.
        /// Extiende la validación común de la clase base.
        /// </summary>
        public override List<string> ValidarDatos()
        {
            var errores = ValidarDatosComunes();  // heredado: valida nombre, dpto, etc.
            if (SalarioBase <= 0)
                errores.Add("El salario base debe ser mayor a cero.");
            if (SalarioBase > 500_000m)
                errores.Add("El salario base parece exageradamente alto.");
            if (DescuentoISR < 0)
                errores.Add("El descuento ISR no puede ser negativo.");
            if (BonoPuntualidad < 0)
                errores.Add("El bono de puntualidad no puede ser negativo.");
            return errores;
        }

        /// <summary>
        /// Implementación abstracta 5: costo total para la empresa.
        /// Incluye cuota patronal IMSS (aprox. 25%) + seguro médico si aplica.
        /// </summary>
        public override decimal CalcularCostoEmpresa()
        {
            decimal cuotaPatronal = SalarioBase * 0.25m;
            decimal seguro        = TieneSeguroMedico ? 800m : 0m;
            return SalarioBase + BonoPuntualidad + cuotaPatronal + seguro;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // CLASE DERIVADA 2: EmpleadoPorHoras
    // Hereda de EmpleadoBase e implementa TODOS los métodos abstractos.
    // Representación: empleado que cobra por hora trabajada (part-time).
    // ════════════════════════════════════════════════════════════════════════
    public class EmpleadoPorHoras : EmpleadoBase
    {
        // Atributos específicos de este tipo
        public decimal TarifaHora   { get; set; }
        public decimal HorasTrabajadas { get; set; }
        public decimal HorasExtra   { get; set; } = 0m;
        public decimal MultiplicadorExtra { get; set; } = 1.5m;  // tiempo y medio
        public int     DiasLaborados { get; set; } = 0;

        public EmpleadoPorHoras(int id, string nombre, string apellido,
            string departamento, DateTime fechaIngreso, decimal tarifaHora)
            : base(id, nombre, apellido, departamento, fechaIngreso)
        {
            TarifaHora = tarifaHora;
        }

        // ── IMPLEMENTACIÓN DE MÉTODOS ABSTRACTOS ─────────────────────────

        /// <summary>
        /// Fórmula: (HorasNormales × TarifaHora) + (HorasExtra × Tarifa × Multiplicador)
        /// </summary>
        public override decimal CalcularSalario()
        {
            decimal normalPago = HorasTrabajadas * TarifaHora;
            decimal extraPago  = HorasExtra * TarifaHora * MultiplicadorExtra;
            return normalPago + extraPago;
        }

        public override string ObtenerTipo() => "Por Horas";

        public override string GenerarReporte()
        {
            decimal salarioNeto  = CalcularSalario();
            decimal normalPago   = HorasTrabajadas * TarifaHora;
            decimal extraPago    = HorasExtra * TarifaHora * MultiplicadorExtra;
            decimal totalHoras   = HorasTrabajadas + HorasExtra;

            return GenerarEncabezadoReporte() +
                $"  DATOS DE NÓMINA POR HORAS\n" +
                $"  Tarifa por hora      : ${TarifaHora:N2}\n" +
                $"  Horas normales       : {HorasTrabajadas:F1}h  → ${normalPago:N2}\n" +
                $"  Horas extra (×{MultiplicadorExtra:F1})   : {HorasExtra:F1}h  → ${extraPago:N2}\n" +
                $"  Total horas          : {totalHoras:F1}h\n" +
                $"  Días laborados       : {DiasLaborados}\n" +
                $"  ─────────────────────────────────────────\n" +
                $"  SALARIO DEL PERÍODO  : ${salarioNeto:N2}\n" +
                $"  Bono antigüedad      : ${CalcularBonoAntiguedad():N2}\n" +
                $"  Costo empresa        : ${CalcularCostoEmpresa():N2}\n" +
                $"══════════════════════════════════════════════════\n";
        }

        public override List<string> ValidarDatos()
        {
            var errores = ValidarDatosComunes();
            if (TarifaHora <= 0)
                errores.Add("La tarifa por hora debe ser mayor a cero.");
            if (HorasTrabajadas < 0)
                errores.Add("Las horas trabajadas no pueden ser negativas.");
            if (HorasExtra < 0)
                errores.Add("Las horas extra no pueden ser negativas.");
            if (HorasTrabajadas + HorasExtra > 300m)
                errores.Add("El total de horas en el período parece excesivo (máx. 300h).");
            if (MultiplicadorExtra < 1.0m)
                errores.Add("El multiplicador de horas extra debe ser >= 1.0.");
            return errores;
        }

        public override decimal CalcularCostoEmpresa()
        {
            // Sin prestaciones de ley completas — solo pago de horas + pequeña carga patronal
            return CalcularSalario() * 1.10m;  // 10% de carga patronal simplificada
        }
    }
}
