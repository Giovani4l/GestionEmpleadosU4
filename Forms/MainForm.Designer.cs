using System.Drawing;
using System.Windows.Forms;

namespace GestionEmpleados.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Layout
        private Panel panelTop, panelLeft, panelRight, panelStatus;
        private TabControl tabControl;

        // Top
        private Label lblTitulo, lblSubtitulo;
        private Button btnAgregar, btnEditar, btnEliminar, btnDemo, btnNomina, btnValidar, btnLimpiar;
        private ComboBox cmbFiltroTipo;
        private Label lblFiltro;

        // Left — lista de empleados
        private ListView lvEmpleados;
        private ColumnHeader colId, colNombre, colTipo, colDepto, colSalario;

        // Right — tabs
        private TabPage tabFormulario, tabReporte, tabNomina, tabArquitectura;
        private RichTextBox rtbReporte, rtbNomina, rtbArquitectura;

        // Formulario de alta/edición
        private GroupBox grpDatos, grpTipo, grpEspecificos;
        private Label lblNombre, lblApellido, lblDepto, lblFechaIngreso, lblEmail, lblTipoEmp;
        private TextBox txtNombre, txtApellido, txtDepto, txtEmail;
        private DateTimePicker dtpFechaIngreso;
        private RadioButton rbTiempoCompleto, rbPorHoras, rbComisionista, rbContratista;
        private Panel pnlTiempoCompleto, pnlPorHoras, pnlComisionista, pnlContratista;

        // Campos TiempoCompleto
        private Label lSalBase, lBonoPunt, lDescISR, lDescIMSS;
        private NumericUpDown nSalBase, nBonoPunt, nDescISR, nDescIMSS;
        private CheckBox chkSeguro;

        // Campos PorHoras
        private Label lTarifa, lHorasN, lHorasE, lMultiEx, lDiasLab;
        private NumericUpDown nTarifa, nHorasN, nHorasE, nMultiEx, nDiasLab;

        // Campos Comisionista
        private Label lSalMin, lVentas, lComis, lMeta, lBonus, lRegion;
        private NumericUpDown nSalMin, nVentas, nComis, nMeta, nBonus;
        private TextBox txtRegion;

        // Campos Contratista
        private Label lMonto, lDuracion, lAvance, lRetenc, lProyecto;
        private NumericUpDown nMonto, nDuracion, nAvance, nRetenc;
        private TextBox txtProyecto;
        private CheckBox chkAprobada;

        private Button btnGuardar, btnCancelar;
        private Label lblSalarioPreview;

        // Status
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            var cFondo   = Color.FromArgb(10, 12, 22);
            var cPanel   = Color.FromArgb(16, 18, 34);
            var cCard    = Color.FromArgb(22, 24, 44);
            var cAccent  = Color.FromArgb(139, 92,  246);   // violeta
            var cAccent2 = Color.FromArgb(34,  197, 94);    // verde
            var cAmbar   = Color.FromArgb(251, 191, 36);
            var cCyan    = Color.FromArgb(34,  211, 238);
            var cRojo    = Color.FromArgb(239, 68,  68);
            var cTexto   = Color.FromArgb(226, 232, 240);
            var cSub     = Color.FromArgb(148, 163, 184);
            var cBorde   = Color.FromArgb(36,  40,  72);
            var cBoton   = Color.FromArgb(46,  50,  90);
            var fTitulo  = new Font("Segoe UI", 17f, FontStyle.Bold);
            var fBoton   = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            var fSub     = new Font("Segoe UI", 9f);
            var fMono    = new Font("Consolas", 8.5f);
            var fLabel   = new Font("Segoe UI", 8f);

            SuspendLayout();
            Text = "👥 Sistema de Gestión de Empleados — Clases Abstractas";
            Size = new Size(1350, 830);
            MinimumSize = new Size(1100, 720);
            BackColor = cFondo; ForeColor = cTexto; StartPosition = FormStartPosition.CenterScreen; Font = fSub;

            // ── TOP ──
            panelTop = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = cPanel };
            lblTitulo = new Label { Text = "👥 Gestión de Empleados", Font = fTitulo, ForeColor = cAccent, AutoSize = true, Location = new Point(14, 12) };
            lblSubtitulo = new Label { Text = "Clase Abstracta EmpleadoBase → EmpleadoTiempoCompleto | EmpleadoPorHoras | EmpleadoComisionista | EmpleadoContratista", Font = new Font("Segoe UI", 8f), ForeColor = cSub, AutoSize = true, Location = new Point(14, 50) };

            int x = 520;
            btnDemo     = Btn("📦 Demo",    x, 14, Color.FromArgb(79, 70, 229), fBoton, 90); x += 100;
            btnAgregar  = Btn("＋ Agregar", x, 14, cAccent2, fBoton, 100); x += 110;
            btnEditar   = Btn("✎ Editar",  x, 14, cBoton,   fBoton, 95);  x += 105;
            btnEliminar = Btn("✕ Eliminar",x, 14, cRojo,    fBoton, 100); x += 110;
            btnNomina   = Btn("📊 Nómina", x, 14, cCyan,    fBoton, 95);  x += 105;
            btnValidar  = Btn("✔ Validar", x, 14, cAmbar,   fBoton, 95);  x += 105;
            btnLimpiar  = Btn("↺ Limpiar", x, 14, cBoton,   fBoton, 90);  x += 100;

            lblFiltro = new Label { Text = "Filtrar:", Location = new Point(x, 20), AutoSize = true, ForeColor = cSub, Font = fLabel };
            cmbFiltroTipo = new ComboBox { Location = new Point(x + 50, 17), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = cBorde, ForeColor = cTexto, Font = fSub };
            cmbFiltroTipo.Items.AddRange(new object[] { "Todos", "Tiempo Completo", "Por Horas", "Comisionista", "Contratista" });
            cmbFiltroTipo.SelectedIndex = 0;

            panelTop.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo, btnDemo, btnAgregar, btnEditar, btnEliminar, btnNomina, btnValidar, btnLimpiar, lblFiltro, cmbFiltroTipo });

            // ── STATUS ──
            panelStatus = new Panel { Dock = DockStyle.Bottom, Height = 26, BackColor = cPanel };
            lblStatus = new Label { AutoSize = true, ForeColor = cAccent2, Font = new Font("Segoe UI", 8f), Location = new Point(10, 6) };
            panelStatus.Controls.Add(lblStatus);

            // ── LEFT — ListView ──
            panelLeft = new Panel { Dock = DockStyle.Left, Width = 460, BackColor = cFondo, Padding = new Padding(8) };
            lvEmpleados = new ListView
            {
                Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                GridLines = false, BackColor = cCard, ForeColor = cTexto,
                BorderStyle = BorderStyle.None, Font = fSub,
                HeaderStyle = ColumnHeaderStyle.Nonclickable
            };
            lvEmpleados.DefaultCellStyle();
            colId      = new ColumnHeader { Text = "ID",       Width = 42 };
            colNombre  = new ColumnHeader { Text = "Nombre",   Width = 150 };
            colTipo    = new ColumnHeader { Text = "Tipo",     Width = 115 };
            colDepto   = new ColumnHeader { Text = "Depto",    Width = 90 };
            colSalario = new ColumnHeader { Text = "Salario",  Width = 90 };
            lvEmpleados.Columns.AddRange(new[] { colId, colNombre, colTipo, colDepto, colSalario });
            lvEmpleados.ColumnHeadersDefaultCellStyle(cPanel, cAccent);
            panelLeft.Controls.Add(lvEmpleados);

            // ── RIGHT — Tabs ──
            panelRight = new Panel { Dock = DockStyle.Fill, BackColor = cFondo, Padding = new Padding(6) };
            tabControl = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

            tabFormulario  = new TabPage("📝 Formulario") { BackColor = cFondo };
            tabReporte     = new TabPage("📋 Reporte")    { BackColor = cFondo };
            tabNomina      = new TabPage("💰 Nómina")     { BackColor = cFondo };
            tabArquitectura= new TabPage("🏗 Arquitectura") { BackColor = cFondo };

            // ── TAB FORMULARIO ──
            BuildFormularioTab(tabFormulario, cCard, cAccent, cTexto, cSub, cBorde, cBoton, cAccent2, cRojo, cAmbar, fSub, fLabel, fBoton);

            rtbReporte     = RTB(cCard, cTexto, fMono);
            rtbNomina      = RTB(cCard, cTexto, fMono);
            rtbArquitectura= RTB(cCard, cTexto, fMono);

            tabReporte.Controls.Add(rtbReporte);
            tabNomina.Controls.Add(rtbNomina);
            tabArquitectura.Controls.Add(rtbArquitectura);
            tabControl.TabPages.AddRange(new[] { tabFormulario, tabReporte, tabNomina, tabArquitectura });
            panelRight.Controls.Add(tabControl);

            Controls.AddRange(new Control[] { panelRight, panelLeft, panelTop, panelStatus });
            ResumeLayout(false);
        }

        private void BuildFormularioTab(TabPage tab, Color cCard, Color cAccent, Color cTexto, Color cSub, Color cBorde, Color cBoton, Color cVerde, Color cRojo, Color cAmbar, Font fSub, Font fLabel, Font fBoton)
        {
            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            // Datos comunes
            grpDatos = GBox("Datos comunes (heredados de EmpleadoBase)", 8, 8, 860, 152, cAccent, fBoton, cCard);
            int x = 10, y = 22;
            lblNombre = Lbl("Nombre:", x, y, cSub, fLabel); y += 16;
            txtNombre = Txt(x, y, 190, cBorde, cTexto, fSub); x += 205; y -= 16;
            lblApellido = Lbl("Apellido:", x, y, cSub, fLabel); y += 16;
            txtApellido = Txt(x, y, 190, cBorde, cTexto, fSub); x += 205; y -= 16;
            lblDepto = Lbl("Departamento:", x, y, cSub, fLabel); y += 16;
            txtDepto = Txt(x, y, 150, cBorde, cTexto, fSub); x += 165; y -= 16;
            lblFechaIngreso = Lbl("Fecha ingreso:", x, y, cSub, fLabel); y += 16;
            dtpFechaIngreso = new DateTimePicker { Location = new Point(x, y), Width = 140, Format = DateTimePickerFormat.Short, BackColor = cBorde, ForeColor = cTexto, Font = fSub };

            x = 10; y = 78;
            lblEmail = Lbl("Email:", x, y, cSub, fLabel); y += 16;
            txtEmail = Txt(x, y, 250, cBorde, cTexto, fSub);

            lblSalarioPreview = new Label { Text = "Salario estimado: $0.00", Location = new Point(400, 95), AutoSize = true, ForeColor = cAmbar, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };

            grpDatos.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblApellido, txtApellido, lblDepto, txtDepto, lblFechaIngreso, dtpFechaIngreso, lblEmail, txtEmail, lblSalarioPreview });

            // Tipo de empleado
            grpTipo = GBox("Tipo de empleado (selecciona la clase derivada)", 8, 168, 860, 60, cAccent, fBoton, cCard);
            rbTiempoCompleto = Rb("💼 Tiempo Completo", 10, 24, cTexto, fSub);
            rbPorHoras       = Rb("⏱ Por Horas",        185, 24, cTexto, fSub);
            rbComisionista   = Rb("💹 Comisionista",     340, 24, cTexto, fSub);
            rbContratista    = Rb("📋 Contratista",      490, 24, cTexto, fSub);
            rbTiempoCompleto.Checked = true;
            grpTipo.Controls.AddRange(new Control[] { rbTiempoCompleto, rbPorHoras, rbComisionista, rbContratista });

            // Panel específicos (cambia según tipo)
            grpEspecificos = GBox("Datos específicos (implementación de métodos abstractos por clase)", 8, 236, 860, 240, cAccent, fBoton, cCard);

            // -- TiempoCompleto --
            pnlTiempoCompleto = Pnl(cCard);
            lSalBase = Lbl("Salario base ($):", 0, 4, cSub, fLabel); nSalBase = Num(140, 2, 120, 0, 999999, 2, 45000, cBorde, cTexto, fSub);
            lBonoPunt= Lbl("Bono puntualidad:", 280, 4, cSub, fLabel); nBonoPunt= Num(420, 2, 100, 0, 50000, 2, 0, cBorde, cTexto, fSub);
            lDescISR = Lbl("Descuento ISR ($):", 0, 36, cSub, fLabel); nDescISR = Num(140, 34, 120, 0, 99999, 2, 0, cBorde, cTexto, fSub);
            lDescIMSS= Lbl("Descuento IMSS ($):", 280, 36, cSub, fLabel); nDescIMSS= Num(420, 34, 100, 0, 9999, 2, 0, cBorde, cTexto, fSub);
            chkSeguro = new CheckBox { Text = "Seguro médico incluido", Location = new Point(0, 68), Checked = true, ForeColor = cTexto, Font = fSub, BackColor = cCard };
            pnlTiempoCompleto.Controls.AddRange(new Control[] { lSalBase, nSalBase, lBonoPunt, nBonoPunt, lDescISR, nDescISR, lDescIMSS, nDescIMSS, chkSeguro });

            // -- PorHoras --
            pnlPorHoras = Pnl(cCard);
            lTarifa = Lbl("Tarifa/hora ($):", 0, 4, cSub, fLabel); nTarifa = Num(130, 2, 100, 0, 9999, 2, 200, cBorde, cTexto, fSub);
            lHorasN = Lbl("Horas normales:", 250, 4, cSub, fLabel); nHorasN = Num(380, 2, 90, 0, 300, 1, 160, cBorde, cTexto, fSub);
            lHorasE = Lbl("Horas extra:", 0, 36, cSub, fLabel); nHorasE = Num(130, 34, 90, 0, 100, 1, 0, cBorde, cTexto, fSub);
            lMultiEx= Lbl("Multiplicador extra:", 250, 36, cSub, fLabel); nMultiEx= Num(400, 34, 80, 1, 3, 1, 1.5m, cBorde, cTexto, fSub);
            lDiasLab= Lbl("Días laborados:", 0, 68, cSub, fLabel); nDiasLab= Num(130, 66, 80, 0, 31, 0, 22, cBorde, cTexto, fSub);
            pnlPorHoras.Controls.AddRange(new Control[] { lTarifa, nTarifa, lHorasN, nHorasN, lHorasE, nHorasE, lMultiEx, nMultiEx, lDiasLab, nDiasLab });

            // -- Comisionista --
            pnlComisionista = Pnl(cCard);
            lSalMin = Lbl("Salario mínimo ($):", 0, 4, cSub, fLabel); nSalMin = Num(150, 2, 110, 0, 99999, 2, 15000, cBorde, cTexto, fSub);
            lVentas = Lbl("Ventas del período:", 290, 4, cSub, fLabel); nVentas = Num(440, 2, 120, 0, 9999999, 2, 0, cBorde, cTexto, fSub);
            lComis  = Lbl("% Comisión:", 0, 36, cSub, fLabel); nComis  = Num(150, 34, 90, 0, 50, 1, 5, cBorde, cTexto, fSub);
            lMeta   = Lbl("Meta mensual ($):", 290, 36, cSub, fLabel); nMeta   = Num(440, 34, 120, 0, 9999999, 2, 0, cBorde, cTexto, fSub);
            lBonus  = Lbl("Bonus por meta ($):", 0, 68, cSub, fLabel); nBonus  = Num(150, 66, 110, 0, 99999, 2, 0, cBorde, cTexto, fSub);
            lRegion = Lbl("Región:", 290, 68, cSub, fLabel); txtRegion = Txt2(440, 66, 150, cBorde, cTexto, fSub);
            pnlComisionista.Controls.AddRange(new Control[] { lSalMin, nSalMin, lVentas, nVentas, lComis, nComis, lMeta, nMeta, lBonus, nBonus, lRegion, txtRegion });

            // -- Contratista --
            pnlContratista = Pnl(cCard);
            lMonto   = Lbl("Monto contrato ($):", 0, 4, cSub, fLabel); nMonto   = Num(155, 2, 120, 0, 9999999, 2, 100000, cBorde, cTexto, fSub);
            lDuracion= Lbl("Duración (meses):", 305, 4, cSub, fLabel); nDuracion= Num(455, 2, 80, 1, 60, 0, 6, cBorde, cTexto, fSub);
            lAvance  = Lbl("Avance (%):", 0, 36, cSub, fLabel); nAvance  = Num(155, 34, 90, 0, 100, 1, 0, cBorde, cTexto, fSub);
            lRetenc  = Lbl("Retención imp. (%):", 305, 36, cSub, fLabel); nRetenc  = Num(455, 34, 80, 0, 40, 1, 10, cBorde, cTexto, fSub);
            lProyecto= Lbl("Proyecto:", 0, 68, cSub, fLabel); txtProyecto= Txt2(80, 66, 280, cBorde, cTexto, fSub);
            chkAprobada = new CheckBox { Text = "Entrega aprobada", Location = new Point(380, 68), ForeColor = cTexto, Font = fSub, BackColor = cCard };
            pnlContratista.Controls.AddRange(new Control[] { lMonto, nMonto, lDuracion, nDuracion, lAvance, nAvance, lRetenc, nRetenc, lProyecto, txtProyecto, chkAprobada });

            grpEspecificos.Controls.AddRange(new Control[] { pnlTiempoCompleto, pnlPorHoras, pnlComisionista, pnlContratista });

            // Botones guardar/cancelar
            btnGuardar  = Btn("💾 Guardar Empleado", 8, 484, Color.FromArgb(79, 70, 229), fBoton, 175);
            btnCancelar = Btn("✕ Cancelar", 193, 484, cRojo, fBoton, 100);

            scroll.Controls.AddRange(new Control[] { grpDatos, grpTipo, grpEspecificos, btnGuardar, btnCancelar });
            tab.Controls.Add(scroll);
        }

        // ── Helpers ──
        private static Panel Pnl(Color back) => new Panel { Dock = DockStyle.Fill, BackColor = back };
        private static Label Lbl(string t, int x, int y, Color c, Font f) => new Label { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = c, Font = f };
        private static Button Btn(string t, int x, int y, Color back, Font f, int w) => new Button { Text = t, Location = new Point(x, y), Size = new Size(w, 34), BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = f, Cursor = Cursors.Hand };
        private static TextBox Txt(int x, int y, int w, Color back, Color fore, Font f) => new TextBox { Location = new Point(x, y), Width = w, BackColor = back, ForeColor = fore, Font = f, BorderStyle = BorderStyle.FixedSingle };
        private static TextBox Txt2(int x, int y, int w, Color back, Color fore, Font f) => new TextBox { Location = new Point(x, y), Width = w, BackColor = back, ForeColor = fore, Font = f, BorderStyle = BorderStyle.FixedSingle };
        private static NumericUpDown Num(int x, int y, int w, decimal mn, decimal mx, int dec, decimal val, Color back, Color fore, Font f) => new NumericUpDown { Location = new Point(x, y), Width = w, Minimum = mn, Maximum = mx, DecimalPlaces = dec, Value = val, BackColor = back, ForeColor = fore, Font = f, BorderStyle = BorderStyle.FixedSingle };
        private static RadioButton Rb(string t, int x, int y, Color c, Font f) => new RadioButton { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = c, Font = f, BackColor = Color.Transparent };
        private static GroupBox GBox(string t, int x, int y, int w, int h, Color fore, Font f, Color back) => new GroupBox { Text = t, Location = new Point(x, y), Size = new Size(w, h), ForeColor = fore, Font = f, BackColor = back };
        private static RichTextBox RTB(Color back, Color fore, Font f) => new RichTextBox { Dock = DockStyle.Fill, BackColor = back, ForeColor = fore, Font = f, ReadOnly = true, BorderStyle = BorderStyle.None };
    }

    // Extension helpers para ListView styling
    internal static class Ext
    {
        internal static void DefaultCellStyle(this ListView lv) { }
        internal static void ColumnHeadersDefaultCellStyle(this ListView lv, Color back, Color fore) { }
    }
}
