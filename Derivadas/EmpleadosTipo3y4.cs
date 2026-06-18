using System;
using System.Collections.Generic;
using GestionEmpleados.Abstractas;

namespace GestionEmpleados.Derivadas
{
    // ════════════════════════════════════════════════════════════════════════
    // CLASE DERIVADA 3: EmpleadoComisionista
    // Hereda de EmpleadoBase e implementa TODOS los métodos abstractos.
    // Representación: vendedor con salario mínimo garantizado + comisiones.
    // ════════════════════════════════════════════════════════════════════════
    public class EmpleadoComisionista : EmpleadoBase
    {
        // Atributos específicos de ventas
        public decimal SalarioMinimo    { get; set; }        // garantizado
        public decimal TotalVentas      { get; set; } = 0m;  // ventas del período
        public decimal PorcentajeComision { get; set; } = 5m; // % sobre ventas
        public decimal MetaMensual      { get; set; } = 0m;  // meta de ventas
        public decimal BonusMeta        { get; set; } = 0m;  // bono si supera la meta
        public string  Region           { get; set; } = string.Empty;

        // Comisión calculada (propiedad derivada)
        public decimal Comision => TotalVentas * PorcentajeComision / 100m;
        public bool    SuperaMeta => TotalVentas >= MetaMensual && MetaMensual > 0;

        public EmpleadoComisionista(int id, string nombre, string apellido,
            string departamento, DateTime fechaIngreso, decimal salarioMinimo)
            : base(id, nombre, apellido, departamento, fechaIngreso)
        {
            SalarioMinimo = salarioMinimo;
        }

        // ── IMPLEMENTACIÓN DE MÉTODOS ABSTRACTOS ─────────────────────────

        /// <summary>
        /// Fórmula: Max(SalarioMinimo, SalarioMinimo + Comision) + BonusMeta (si supera meta)
        /// El salario mínimo siempre está garantizado.
        /// </summary>
        public override decimal CalcularSalario()
        {
            decimal base_ = SalarioMinimo + Comision;
            decimal total = Math.Max(SalarioMinimo, base_);
            if (SuperaMeta) total += BonusMeta;
            return total;
        }

        public override string ObtenerTipo() => "Comisionista";

        public override string GenerarReporte()
        {
            return GenerarEncabezadoReporte() +
                $"  DATOS DE VENTAS Y COMISIONES\n" +
                $"  Región               : {(string.IsNullOrEmpty(Region) ? "—" : Region)}\n" +
                $"  Salario mínimo gar.  : ${SalarioMinimo:N2}\n" +
                $"  Ventas del período   : ${TotalVentas:N2}\n" +
                $"  % Comisión           : {PorcentajeComision:F1}%\n" +
                $"  Comisión calculada   : ${Comision:N2}\n" +
                $"  Meta mensual         : ${MetaMensual:N2}\n" +
                $"  Supera meta          : {(SuperaMeta ? "SÍ ✔" : "No ✗")}\n" +
                $"  Bonus por meta       : ${(SuperaMeta ? BonusMeta : 0):N2}\n" +
                $"  ─────────────────────────────────────────\n" +
                $"  SALARIO TOTAL        : ${CalcularSalario():N2}\n" +
                $"  Bono antigüedad      : ${CalcularBonoAntiguedad():N2}\n" +
                $"  Costo empresa        : ${CalcularCostoEmpresa():N2}\n" +
                $"══════════════════════════════════════════════════\n";
        }

        public override List<string> ValidarDatos()
        {
            var errores = ValidarDatosComunes();
            if (SalarioMinimo <= 0)
                errores.Add("El salario mínimo garantizado debe ser mayor a cero.");
            if (TotalVentas < 0)
                errores.Add("El total de ventas no puede ser negativo.");
            if (PorcentajeComision <= 0 || PorcentajeComision > 50)
                errores.Add("El porcentaje de comisión debe estar entre 0.1% y 50%.");
            if (MetaMensual < 0)
                errores.Add("La meta mensual no puede ser negativa.");
            if (BonusMeta < 0)
                errores.Add("El bonus de meta no puede ser negativo.");
            return errores;
        }

        public override decimal CalcularCostoEmpresa()
        {
            // Base + comisión completa + cuota patronal sobre el mínimo
            return CalcularSalario() + SalarioMinimo * 0.20m;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // CLASE DERIVADA 4: EmpleadoContratista
    // Hereda de EmpleadoBase e implementa TODOS los métodos abstractos.
    // Representación: contratista externo que cobra por proyecto/entrega.
    // ════════════════════════════════════════════════════════════════════════
    public class EmpleadoContratista : EmpleadoBase
    {
        // Atributos específicos de contrato
        public decimal MontoContrato    { get; set; }
        public int     DuracionMeses    { get; set; } = 1;
        public decimal PorcentajeAvance { get; set; } = 0m;  // 0-100
        public string  NombreProyecto   { get; set; } = string.Empty;
        public DateTime FechaFin        { get; set; }
        public bool    EntregaAprobada  { get; set; } = false;
        public decimal RetencionImpuesto { get; set; } = 10m; // % retención

        public decimal SalarioMensual  => DuracionMeses > 0 ? MontoContrato / DuracionMeses : MontoContrato;
        public bool    ContratoVigente => DateTime.Today <= FechaFin;

        public EmpleadoContratista(int id, string nombre, string apellido,
            string departamento, DateTime fechaIngreso, decimal montoContrato, int duracionMeses)
            : base(id, nombre, apellido, departamento, fechaIngreso)
        {
            MontoContrato  = montoContrato;
            DuracionMeses  = duracionMeses;
            FechaFin       = fechaIngreso.AddMonths(duracionMeses);
        }

        // ── IMPLEMENTACIÓN DE MÉTODOS ABSTRACTOS ─────────────────────────

        /// <summary>
        /// Fórmula: (MontoContrato × AvancePorcentaje / 100) - retención impuesto.
        /// Solo paga si la entrega está aprobada o según el avance.
        /// </summary>
        public override decimal CalcularSalario()
        {
            decimal pagoBruto = MontoContrato * PorcentajeAvance / 100m;
            decimal retencion = pagoBruto * RetencionImpuesto / 100m;
            return pagoBruto - retencion;
        }

        public override string ObtenerTipo() => "Contratista";

        public override string GenerarReporte()
        {
            decimal pagoBruto = MontoContrato * PorcentajeAvance / 100m;
            decimal retencion = pagoBruto * RetencionImpuesto / 100m;

            return GenerarEncabezadoReporte() +
                $"  DATOS DEL CONTRATO\n" +
                $"  Proyecto             : {(string.IsNullOrEmpty(NombreProyecto) ? "—" : NombreProyecto)}\n" +
                $"  Monto total contrato : ${MontoContrato:N2}\n" +
                $"  Duración             : {DuracionMeses} mes(es)\n" +
                $"  Mensualidad equiv.   : ${SalarioMensual:N2}\n" +
                $"  Fecha fin contrato   : {FechaFin:dd/MM/yyyy}\n" +
                $"  Estado contrato      : {(ContratoVigente ? "Vigente ✔" : "Vencido ✗")}\n" +
                $"  Avance del proyecto  : {PorcentajeAvance:F1}%\n" +
                $"  Pago bruto calculado : ${pagoBruto:N2}\n" +
                $"  Retención impuesto   : {RetencionImpuesto:F1}%  → ${retencion:N2}\n" +
                $"  Entrega aprobada     : {(EntregaAprobada ? "SÍ ✔" : "Pendiente")}\n" +
                $"  ─────────────────────────────────────────\n" +
                $"  PAGO NETO ACTUAL     : ${CalcularSalario():N2}\n" +
                $"  Costo empresa        : ${CalcularCostoEmpresa():N2}\n" +
                $"══════════════════════════════════════════════════\n";
        }

        public override List<string> ValidarDatos()
        {
            var errores = ValidarDatosComunes();
            if (MontoContrato <= 0)
                errores.Add("El monto del contrato debe ser mayor a cero.");
            if (DuracionMeses <= 0 || DuracionMeses > 60)
                errores.Add("La duración del contrato debe ser entre 1 y 60 meses.");
            if (PorcentajeAvance < 0 || PorcentajeAvance > 100)
                errores.Add("El porcentaje de avance debe estar entre 0 y 100.");
            if (RetencionImpuesto < 0 || RetencionImpuesto > 40)
                errores.Add("La retención de impuesto debe estar entre 0% y 40%.");
            return errores;
        }

        public override decimal CalcularCostoEmpresa()
        {
            // Sin prestaciones — solo el monto del contrato más gastos administrativos (5%)
            return MontoContrato * 1.05m / DuracionMeses;
        }
    }
}
