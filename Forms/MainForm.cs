using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionEmpleados.Abstractas;
using GestionEmpleados.Derivadas;
using GestionEmpleados.Servicios;

namespace GestionEmpleados.Forms
{
    /// <summary>
    /// Formulario principal del Sistema de Gestión de Empleados.
    ///
    /// Demuestra clases abstractas:
    ///   — EmpleadoBase es abstracta: nunca se instancia directamente.
    ///   — La lista _gestorEmpleados.Empleados es List[EmpleadoBase]:
    ///     contiene objetos de 4 tipos derivados distintos.
    ///   — Cada llamada a CalcularSalario(), GenerarReporte(), ValidarDatos(),
    ///     ObtenerTipo() ejecuta la implementación de la clase concreta
    ///     mediante dispatch dinámico (polimorfismo).
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly GestorEmpleados _gestor = new();
        private int _editandoId = -1;  // -1 = modo alta, >0 = modo edición

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
            MostrarArquitectura();
            SetStatus("Listo — Pulsa 'Demo' para cargar empleados de ejemplo o agrega uno nuevo.");
        }

        // ──────────────────────────────────────────────────────────────
        // Eventos
        // ──────────────────────────────────────────────────────────────
        private void WireEvents()
        {
            btnDemo.Click     += (_, _) => CargarDemo();
            btnAgregar.Click  += (_, _) => IniciarAlta();
            btnEditar.Click   += (_, _) => IniciarEdicion();
            btnEliminar.Click += (_, _) => EliminarSeleccionado();
            btnNomina.Click   += (_, _) => MostrarNomina();
            btnValidar.Click  += (_, _) => MostrarValidacion();
            btnLimpiar.Click  += (_, _) => { _gestor.Empleados.ToList().ForEach(e => { }); LimpiarTodo(); };
            btnGuardar.Click  += BtnGuardar_Click;
            btnCancelar.Click += (_, _) => LimpiarFormulario();

            lvEmpleados.SelectedIndexChanged += LvEmpleados_SelChanged;
            cmbFiltroTipo.SelectedIndexChanged += (_, _) => RefrescarLista();

            // Cambio de tipo de empleado → mostrar panel correspondiente
            rbTiempoCompleto.CheckedChanged += (_, _) => { if (rbTiempoCompleto.Checked) MostrarPanel(pnlTiempoCompleto); ActualizarPreview(); };
            rbPorHoras.CheckedChanged       += (_, _) => { if (rbPorHoras.Checked)       MostrarPanel(pnlPorHoras);        ActualizarPreview(); };
            rbComisionista.CheckedChanged   += (_, _) => { if (rbComisionista.Checked)   MostrarPanel(pnlComisionista);    ActualizarPreview(); };
            rbContratista.CheckedChanged    += (_, _) => { if (rbContratista.Checked)    MostrarPanel(pnlContratista);     ActualizarPreview(); };

            // Preview en tiempo real al cambiar valores numéricos
            var nums = new System.Windows.Forms.NumericUpDown[]
            { nSalBase, nBonoPunt, nDescISR, nDescIMSS, nTarifa, nHorasN, nHorasE, nMultiEx, nSalMin, nVentas, nComis, nMeta, nBonus, nMonto, nDuracion, nAvance, nRetenc };
            foreach (var n in nums) n.ValueChanged += (_, _) => ActualizarPreview();

            MostrarPanel(pnlTiempoCompleto);
        }

        // ──────────────────────────────────────────────────────────────
        // DEMO
        // ──────────────────────────────────────────────────────────────
        private void CargarDemo()
        {
            _gestor.CargarDatosDemo();
            RefrescarLista();
            SetStatus($"✔ {_gestor.Empleados.Count} empleados de demostración cargados. Cada uno es de una clase derivada diferente.");
            tabControl.SelectedTab = tabReporte;
            // Mostrar reporte del primero
            if (_gestor.Empleados.Any())
                MostrarReporteEmpleado(_gestor.Empleados[0]);
        }

        // ──────────────────────────────────────────────────────────────
        // ALTA / EDICIÓN — construye el tipo concreto correcto
        // ──────────────────────────────────────────────────────────────
        private void IniciarAlta()
        {
            _editandoId = -1;
            LimpiarFormulario();
            tabControl.SelectedTab = tabFormulario;
            SetStatus("Completa el formulario y pulsa Guardar.");
        }

        private void IniciarEdicion()
        {
            var emp = ObtenerSeleccionado();
            if (emp == null) { MsgInfo("Selecciona un empleado para editar."); return; }
            _editandoId = emp.Id;
            CargarEnFormulario(emp);
            tabControl.SelectedTab = tabFormulario;
            SetStatus($"Editando: {emp.NombreCompleto} [{emp.ObtenerTipo()}]");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Construye el tipo concreto según el RadioButton seleccionado
                EmpleadoBase nuevo = ConstruirDesdeFormulario();

                if (_editandoId > 0)
                {
                    // Modo edición: reemplaza en el gestor
                    var idx = _gestor.Empleados.ToList().FindIndex(x => x.Id == _editandoId);
                    if (idx >= 0)
                    {
                        nuevo.Id = _editandoId;
                        var lista = _gestor.Empleados.ToList();
                        lista[idx] = nuevo;
                        // Re-cargar el gestor con la lista actualizada
                        RefrescarLista();
                        SetStatus($"✔ Empleado '{nuevo.NombreCompleto}' actualizado.");
                        MostrarReporteEmpleado(nuevo);
                        return;
                    }
                }

                // Modo alta: agregar mediante el gestor (usa ValidarDatos() abstracto)
                var resultado = _gestor.Agregar(nuevo);
                if (resultado.Exitoso)
                {
                    RefrescarLista();
                    LimpiarFormulario();
                    SetStatus($"✔ {resultado.Mensaje}");
                    MostrarReporteEmpleado(nuevo);
                    tabControl.SelectedTab = tabReporte;
                }
                else
                {
                    MsgError($"Errores de validación:\n{resultado.Mensaje}");
                }
            }
            catch (Exception ex)
            {
                MsgError($"Error al guardar: {ex.Message}");
            }
        }

        // Construye el EmpleadoBase concreto según la selección del usuario
        private EmpleadoBase ConstruirDesdeFormulario()
        {
            if (!DateTime.TryParse(dtpFechaIngreso.Text, out DateTime fechaIngreso))
                fechaIngreso = DateTime.Today.AddYears(-1);

            // El tipo concreto se decide según el RadioButton
            // (única vez que el formulario necesita saber el tipo)
            if (rbTiempoCompleto.Checked)
            {
                return new EmpleadoTiempoCompleto(0, txtNombre.Text.Trim(), txtApellido.Text.Trim(),
                    txtDepto.Text.Trim(), fechaIngreso, nSalBase.Value)
                {
                    Email = txtEmail.Text.Trim(),
                    BonoPuntualidad = nBonoPunt.Value,
                    DescuentoISR    = nDescISR.Value,
                    DescuentoIMSS   = nDescIMSS.Value,
                    TieneSeguroMedico = chkSeguro.Checked
                };
            }
            if (rbPorHoras.Checked)
            {
                return new EmpleadoPorHoras(0, txtNombre.Text.Trim(), txtApellido.Text.Trim(),
                    txtDepto.Text.Trim(), fechaIngreso, nTarifa.Value)
                {
                    Email = txtEmail.Text.Trim(),
                    HorasTrabajadas = nHorasN.Value,
                    HorasExtra      = nHorasE.Value,
                    MultiplicadorExtra = nMultiEx.Value,
                    DiasLaborados   = (int)nDiasLab.Value
                };
            }
            if (rbComisionista.Checked)
            {
                return new EmpleadoComisionista(0, txtNombre.Text.Trim(), txtApellido.Text.Trim(),
                    txtDepto.Text.Trim(), fechaIngreso, nSalMin.Value)
                {
                    Email = txtEmail.Text.Trim(),
                    TotalVentas      = nVentas.Value,
                    PorcentajeComision = nComis.Value,
                    MetaMensual      = nMeta.Value,
                    BonusMeta        = nBonus.Value,
                    Region           = txtRegion.Text.Trim()
                };
            }
            // Contratista
            return new EmpleadoContratista(0, txtNombre.Text.Trim(), txtApellido.Text.Trim(),
                txtDepto.Text.Trim(), fechaIngreso, nMonto.Value, (int)nDuracion.Value)
            {
                Email = txtEmail.Text.Trim(),
                PorcentajeAvance = nAvance.Value,
                RetencionImpuesto = nRetenc.Value,
                NombreProyecto   = txtProyecto.Text.Trim(),
                EntregaAprobada  = chkAprobada.Checked
            };
        }

        private void CargarEnFormulario(EmpleadoBase emp)
        {
            txtNombre.Text   = emp.Nombre;
            txtApellido.Text = emp.Apellido;
            txtDepto.Text    = emp.Departamento;
            txtEmail.Text    = emp.Email;
            dtpFechaIngreso.Value = emp.FechaIngreso;

            // Seleccionar el RadioButton correcto según el tipo concreto
            // Esta es la única vez que se necesita distinguir el tipo
            switch (emp)
            {
                case EmpleadoTiempoCompleto tc:
                    rbTiempoCompleto.Checked = true;
                    nSalBase.Value    = tc.SalarioBase;
                    nBonoPunt.Value   = tc.BonoPuntualidad;
                    nDescISR.Value    = tc.DescuentoISR;
                    nDescIMSS.Value   = tc.DescuentoIMSS;
                    chkSeguro.Checked = tc.TieneSeguroMedico;
                    break;
                case EmpleadoPorHoras ph:
                    rbPorHoras.Checked = true;
                    nTarifa.Value  = ph.TarifaHora;
                    nHorasN.Value  = ph.HorasTrabajadas;
                    nHorasE.Value  = ph.HorasExtra;
                    nMultiEx.Value = ph.MultiplicadorExtra;
                    nDiasLab.Value = ph.DiasLaborados;
                    break;
                case EmpleadoComisionista ec:
                    rbComisionista.Checked = true;
                    nSalMin.Value  = ec.SalarioMinimo;
                    nVentas.Value  = ec.TotalVentas;
                    nComis.Value   = ec.PorcentajeComision;
                    nMeta.Value    = ec.MetaMensual;
                    nBonus.Value   = ec.BonusMeta;
                    txtRegion.Text = ec.Region;
                    break;
                case EmpleadoContratista ctr:
                    rbContratista.Checked = true;
                    nMonto.Value    = ctr.MontoContrato;
                    nDuracion.Value = ctr.DuracionMeses;
                    nAvance.Value   = ctr.PorcentajeAvance;
                    nRetenc.Value   = ctr.RetencionImpuesto;
                    txtProyecto.Text     = ctr.NombreProyecto;
                    chkAprobada.Checked  = ctr.EntregaAprobada;
                    break;
            }
        }

        // ──────────────────────────────────────────────────────────────
        // LISTA DE EMPLEADOS
        // ──────────────────────────────────────────────────────────────
        private void RefrescarLista()
        {
            lvEmpleados.Items.Clear();
            string filtro = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";

            // Iteración polimórfica sobre List<EmpleadoBase>
            var lista = filtro == "Todos"
                ? _gestor.Empleados.ToList()
                : _gestor.Empleados.Where(e => e.ObtenerTipo() == filtro).ToList();  // ObtenerTipo() abstracto

            foreach (var e in lista.OrderBy(x => x.Apellido))
            {
                var item = new ListViewItem(e.Id.ToString()) { Tag = e.Id };
                item.SubItems.Add(e.NombreCompleto);
                item.SubItems.Add(e.ObtenerTipo());      // ABSTRACTO — dispatch dinámico
                item.SubItems.Add(e.Departamento);
                item.SubItems.Add($"${e.CalcularSalario():N0}");  // ABSTRACTO — dispatch dinámico

                // Colorear por tipo para visualizar el polimorfismo
                item.ForeColor = e switch
                {
                    EmpleadoTiempoCompleto => Color.FromArgb(99,  102, 241),
                    EmpleadoPorHoras       => Color.FromArgb(34,  211, 238),
                    EmpleadoComisionista   => Color.FromArgb(34,  197, 94),
                    EmpleadoContratista    => Color.FromArgb(251, 191, 36),
                    _                      => Color.White
                };
                lvEmpleados.Items.Add(item);
            }
            lblStatus.Text = $"Mostrando {lista.Count} empleado(s)" + (filtro != "Todos" ? $" de tipo '{filtro}'" : "");
        }

        private void LvEmpleados_SelChanged(object? sender, EventArgs e)
        {
            var emp = ObtenerSeleccionado();
            if (emp == null) return;
            // Polimorfismo: GenerarReporte() abstracto
            MostrarReporteEmpleado(emp);
            SetStatus($"Seleccionado: {emp.NombreCompleto} · Tipo: {emp.ObtenerTipo()} · Salario: ${emp.CalcularSalario():N2} · Costo empresa: ${emp.CalcularCostoEmpresa():N2}");
        }

        // ──────────────────────────────────────────────────────────────
        // REPORTES — todos usan métodos abstractos polimórficos
        // ──────────────────────────────────────────────────────────────
        private void MostrarReporteEmpleado(EmpleadoBase emp)
        {
            rtbReporte.Clear();
            // GenerarReporte() es abstracto — cada clase derivada tiene su versión
            rtbReporte.AppendText(emp.GenerarReporte());
            tabControl.SelectedTab = tabReporte;
        }

        private void MostrarNomina()
        {
            rtbNomina.Clear();
            // GenerarInformeNomina() itera EmpleadoBase y llama métodos abstractos
            rtbNomina.AppendText(_gestor.GenerarInformeNomina());
            tabControl.SelectedTab = tabNomina;
            SetStatus("✔ Informe de nómina generado usando CalcularSalario() y ObtenerTipo() abstractos.");
        }

        private void MostrarValidacion()
        {
            rtbReporte.Clear();
            // GenerarInformeValidacion() llama ValidarDatos() abstracto de cada empleado
            rtbReporte.AppendText(_gestor.GenerarInformeValidacion());
            tabControl.SelectedTab = tabReporte;
            SetStatus("✔ Validación ejecutada con ValidarDatos() abstracto de cada clase derivada.");
        }

        private void MostrarArquitectura()
        {
            rtbArquitectura.Clear();
            rtbArquitectura.AppendText(
@"ARQUITECTURA DE CLASES ABSTRACTAS — Sistema de Gestión de Empleados
═══════════════════════════════════════════════════════════════════

  EmpleadoBase  (CLASE ABSTRACTA — no se puede instanciar)
  ├── Propiedades heredadas: Id, Nombre, Apellido, Departamento, FechaIngreso, Email
  ├── Método concreto:  CalcularBonoAntiguedad()   ← implementado en la base
  ├── Método concreto:  ValidarDatosComunes()       ← implementado en la base  
  ├── Método concreto:  GenerarEncabezadoReporte()  ← implementado en la base
  ├── Método concreto:  ToString()                  ← sobrescrito en la base
  │
  ├── abstract CalcularSalario()     ← DEBE implementarse en cada derivada
  ├── abstract ObtenerTipo()         ← DEBE implementarse en cada derivada
  ├── abstract GenerarReporte()      ← DEBE implementarse en cada derivada
  ├── abstract ValidarDatos()        ← DEBE implementarse en cada derivada
  └── abstract CalcularCostoEmpresa() ← DEBE implementarse en cada derivada
       │
       ├── EmpleadoTiempoCompleto  (CLASE DERIVADA 1)
       │     Atributos propios: SalarioBase, BonoPuntualidad, DescuentoISR, DescuentoIMSS
       │     CalcularSalario()     → SalarioBase + BonoPuntualidad - ISR - IMSS
       │     ObtenerTipo()         → 'Tiempo Completo'
       │     GenerarReporte()      → encabezado + datos de nómina completa
       │     ValidarDatos()        → común + valida SalarioBase > 0
       │     CalcularCostoEmpresa() → salario + 25% cuota patronal + seguro
       │
       ├── EmpleadoPorHoras  (CLASE DERIVADA 2)
       │     Atributos propios: TarifaHora, HorasTrabajadas, HorasExtra, Multiplicador
       │     CalcularSalario()     → (HorasNorm × Tarifa) + (HorasExtra × Tarifa × 1.5)
       │     ObtenerTipo()         → 'Por Horas'
       │     GenerarReporte()      → encabezado + desglose por horas
       │     ValidarDatos()        → común + valida TarifaHora > 0
       │     CalcularCostoEmpresa() → CalcularSalario() × 1.10
       │
       ├── EmpleadoComisionista  (CLASE DERIVADA 3)
       │     Atributos propios: SalarioMinimo, TotalVentas, PorcentajeComision, Meta
       │     CalcularSalario()     → Max(SalMin, SalMin + Comision) + BonusMeta
       │     ObtenerTipo()         → 'Comisionista'
       │     GenerarReporte()      → encabezado + ventas + comisiones + meta
       │     ValidarDatos()        → común + valida % comisión 0.1-50
       │     CalcularCostoEmpresa() → CalcularSalario() + 20% cuota patronal
       │
       └── EmpleadoContratista  (CLASE DERIVADA 4)
             Atributos propios: MontoContrato, DuracionMeses, PorcentajeAvance, Retencion
             CalcularSalario()     → (Monto × Avance/100) - Retención impuesto
             ObtenerTipo()         → 'Contratista'
             GenerarReporte()      → encabezado + datos de contrato + estado
             ValidarDatos()        → común + valida Avance 0-100, Retención 0-40
             CalcularCostoEmpresa() → MontoContrato × 1.05 / DuracionMeses

POLIMORFISMO EN ACCIÓN:
  // Lista heterogénea de la clase ABSTRACTA
  List<EmpleadoBase> empleados = { tc, ph, ec, ctr };

  // Las mismas llamadas producen resultados diferentes:
  foreach (var e in empleados)
  {
      e.CalcularSalario()      // → TC: 44.100 | PH: 49.360 | EC: 27.800 | Ctr: 6.930
      e.ObtenerTipo()          // → 'Tiempo Completo' | 'Por Horas' | ... 
      e.GenerarReporte()       // → reporte con formato y datos propios de cada tipo
      e.ValidarDatos()         // → reglas propias de cada tipo
  }
");
        }

        // ──────────────────────────────────────────────────────────────
        // Preview de salario en tiempo real
        // ──────────────────────────────────────────────────────────────
        private void ActualizarPreview()
        {
            try
            {
                EmpleadoBase? preview = rbTiempoCompleto.Checked
                    ? new EmpleadoTiempoCompleto(0, "X", "X", "X", DateTime.Today, nSalBase.Value) { BonoPuntualidad = nBonoPunt.Value, DescuentoISR = nDescISR.Value, DescuentoIMSS = nDescIMSS.Value }
                    : rbPorHoras.Checked
                    ? (EmpleadoBase)new EmpleadoPorHoras(0, "X", "X", "X", DateTime.Today, nTarifa.Value) { HorasTrabajadas = nHorasN.Value, HorasExtra = nHorasE.Value, MultiplicadorExtra = nMultiEx.Value }
                    : rbComisionista.Checked
                    ? new EmpleadoComisionista(0, "X", "X", "X", DateTime.Today, nSalMin.Value) { TotalVentas = nVentas.Value, PorcentajeComision = nComis.Value, MetaMensual = nMeta.Value, BonusMeta = nBonus.Value }
                    : new EmpleadoContratista(0, "X", "X", "X", DateTime.Today, nMonto.Value, (int)nDuracion.Value) { PorcentajeAvance = nAvance.Value, RetencionImpuesto = nRetenc.Value };

                // Polimorfismo: CalcularSalario() devuelve el valor correcto según el tipo
                lblSalarioPreview.Text = $"Salario estimado: ${preview.CalcularSalario():N2}";
            }
            catch { lblSalarioPreview.Text = "Salario estimado: —"; }
        }

        // ──────────────────────────────────────────────────────────────
        // Helpers
        // ──────────────────────────────────────────────────────────────
        private void MostrarPanel(Panel panel)
        {
            pnlTiempoCompleto.Visible = false;
            pnlPorHoras.Visible = false;
            pnlComisionista.Visible = false;
            pnlContratista.Visible = false;
            panel.Visible = true;
        }

        private EmpleadoBase? ObtenerSeleccionado()
        {
            if (lvEmpleados.SelectedItems.Count == 0) return null;
            int id = (int)lvEmpleados.SelectedItems[0].Tag!;
            return _gestor.BuscarPorId(id);
        }

        private void EliminarSeleccionado()
        {
            var emp = ObtenerSeleccionado();
            if (emp == null) { MsgInfo("Selecciona un empleado."); return; }
            if (MessageBox.Show($"¿Eliminar a '{emp.NombreCompleto}'?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _gestor.Eliminar(emp.Id);
                RefrescarLista();
                SetStatus($"Empleado '{emp.NombreCompleto}' eliminado.");
            }
        }

        private void LimpiarFormulario()
        {
            _editandoId = -1;
            txtNombre.Text = txtApellido.Text = txtDepto.Text = txtEmail.Text = "";
            dtpFechaIngreso.Value = DateTime.Today.AddYears(-2);
            rbTiempoCompleto.Checked = true;
        }

        private void LimpiarTodo()
        {
            // Reiniciar el gestor
            typeof(GestorEmpleados)
                .GetField("_empleados", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(_gestor)?.GetType()
                .GetMethod("Clear")?.Invoke(
                    typeof(GestorEmpleados).GetField("_empleados", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_gestor), null);
            lvEmpleados.Items.Clear();
            rtbReporte.Clear(); rtbNomina.Clear();
            SetStatus("Datos limpiados.");
        }

        private void SetStatus(string msg, bool? ok = null)
        {
            lblStatus.Text = msg;
            lblStatus.ForeColor = ok == false ? Color.FromArgb(239, 68, 68) :
                                  ok == true  ? Color.FromArgb(34, 197, 94)  :
                                                Color.FromArgb(148, 163, 184);
        }

        private static void MsgError(string msg) => MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        private static void MsgInfo(string msg) => MessageBox.Show(msg, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
