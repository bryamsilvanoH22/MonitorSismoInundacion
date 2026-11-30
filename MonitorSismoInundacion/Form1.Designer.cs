using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MonitorSismoInundacion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();
            this.tlpMaestro = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tlpContadores = new System.Windows.Forms.TableLayoutPanel();
            this.grpVibracion = new System.Windows.Forms.GroupBox();
            this.btnRegistrarVib = new System.Windows.Forms.Button();
            this.numVibracion = new System.Windows.Forms.NumericUpDown();
            this.lblIngresoVib = new System.Windows.Forms.Label();
            this.lblContadorVib = new System.Windows.Forms.Label();
            this.pnlDerecho = new System.Windows.Forms.TableLayoutPanel();
            this.grpInundacion = new System.Windows.Forms.GroupBox();
            this.btnRegistrarInund = new System.Windows.Forms.Button();
            this.numInundacion = new System.Windows.Forms.NumericUpDown();
            this.lblIngresoInund = new System.Windows.Forms.Label();
            this.lblContadorInund = new System.Windows.Forms.Label();
            this.grpThingSpeak = new System.Windows.Forms.GroupBox();
            this.lblEstadoTS = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.grpGrafica = new System.Windows.Forms.GroupBox();
            this.chartPicos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tlpMaestro.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpContadores.SuspendLayout();
            this.grpVibracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVibracion)).BeginInit();
            this.pnlDerecho.SuspendLayout();
            this.grpInundacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInundacion)).BeginInit();
            this.grpThingSpeak.SuspendLayout();
            this.grpGrafica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPicos)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMaestro
            // 
            this.tlpMaestro.ColumnCount = 1;
            this.tlpMaestro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMaestro.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpMaestro.Controls.Add(this.tlpContadores, 0, 1);
            this.tlpMaestro.Controls.Add(this.grpGrafica, 0, 2);
            this.tlpMaestro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMaestro.Location = new System.Drawing.Point(0, 0);
            this.tlpMaestro.Name = "tlpMaestro";
            this.tlpMaestro.Padding = new System.Windows.Forms.Padding(20, 15, 20, 20);
            this.tlpMaestro.RowCount = 3;
            this.tlpMaestro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpMaestro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpMaestro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpMaestro.Size = new System.Drawing.Size(1184, 721);
            this.tlpMaestro.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnReiniciar);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(23, 18);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1138, 74);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(486, 40);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Monitoreo de Sismos e Inundación";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubtitulo.Location = new System.Drawing.Point(4, 43);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(345, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Lecturas simuladas con envío en tiempo real a ThingSpeak";
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReiniciar.BackColor = System.Drawing.Color.FromArgb(233, 238, 245);
            this.btnReiniciar.FlatAppearance.BorderSize = 0;
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.Location = new System.Drawing.Point(985, 15);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(150, 42);
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.Text = "Reiniciar Todo";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // tlpContadores
            // 
            this.tlpContadores.ColumnCount = 2;
            this.tlpContadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContadores.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContadores.Controls.Add(this.grpVibracion, 0, 0);
            this.tlpContadores.Controls.Add(this.pnlDerecho, 1, 0);
            this.tlpContadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContadores.Location = new System.Drawing.Point(23, 98);
            this.tlpContadores.Name = "tlpContadores";
            this.tlpContadores.RowCount = 1;
            this.tlpContadores.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContadores.Size = new System.Drawing.Size(1138, 272);
            this.tlpContadores.TabIndex = 1;
            // 
            // grpVibracion
            // 
            this.grpVibracion.BackColor = System.Drawing.Color.White;
            this.grpVibracion.Controls.Add(this.btnRegistrarVib);
            this.grpVibracion.Controls.Add(this.numVibracion);
            this.grpVibracion.Controls.Add(this.lblIngresoVib);
            this.grpVibracion.Controls.Add(this.lblContadorVib);
            this.grpVibracion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpVibracion.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.grpVibracion.Location = new System.Drawing.Point(3, 3);
            this.grpVibracion.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            this.grpVibracion.Name = "grpVibracion";
            this.grpVibracion.Size = new System.Drawing.Size(554, 266);
            this.grpVibracion.TabIndex = 0;
            this.grpVibracion.TabStop = false;
            this.grpVibracion.Text = "Contador de Vibración (Temblores)";
            // 
            // lblContadorVib
            // 
            this.lblContadorVib.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContadorVib.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.lblContadorVib.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblContadorVib.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblContadorVib.Location = new System.Drawing.Point(20, 32);
            this.lblContadorVib.Name = "lblContadorVib";
            this.lblContadorVib.Size = new System.Drawing.Size(514, 65);
            this.lblContadorVib.TabIndex = 0;
            this.lblContadorVib.Text = "Temblores detectados: 0";
            this.lblContadorVib.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIngresoVib
            // 
            this.lblIngresoVib.AutoSize = true;
            this.lblIngresoVib.Location = new System.Drawing.Point(20, 118);
            this.lblIngresoVib.Name = "lblIngresoVib";
            this.lblIngresoVib.Size = new System.Drawing.Size(222, 19);
            this.lblIngresoVib.TabIndex = 1;
            this.lblIngresoVib.Text = "Ingresar pico de vibración (0.0 - 10.0):";
            // 
            // numVibracion
            // 
            this.numVibracion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.numVibracion.DecimalPlaces = 2;
            this.numVibracion.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.numVibracion.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numVibracion.Location = new System.Drawing.Point(20, 145);
            this.numVibracion.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numVibracion.Name = "numVibracion";
            this.numVibracion.Size = new System.Drawing.Size(310, 31);
            this.numVibracion.TabIndex = 2;
            this.numVibracion.Value = new decimal(new int[] { 145, 0, 0, 131072 });
            // 
            // btnRegistrarVib
            // 
            this.btnRegistrarVib.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarVib.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnRegistrarVib.FlatAppearance.BorderSize = 0;
            this.btnRegistrarVib.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarVib.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarVib.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarVib.Location = new System.Drawing.Point(348, 140);
            this.btnRegistrarVib.Name = "btnRegistrarVib";
            this.btnRegistrarVib.Size = new System.Drawing.Size(186, 42);
            this.btnRegistrarVib.TabIndex = 3;
            this.btnRegistrarVib.Text = "Registrar Temblor";
            this.btnRegistrarVib.UseVisualStyleBackColor = false;
            this.btnRegistrarVib.Click += new System.EventHandler(this.btnRegistrarVib_Click);
            // 
            // pnlDerecho
            // 
            this.pnlDerecho.ColumnCount = 1;
            this.pnlDerecho.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlDerecho.Controls.Add(this.grpInundacion, 0, 0);
            this.pnlDerecho.Controls.Add(this.grpThingSpeak, 0, 1);
            this.pnlDerecho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDerecho.Location = new System.Drawing.Point(575, 0);
            this.pnlDerecho.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlDerecho.Name = "pnlDerecho";
            this.pnlDerecho.RowCount = 2;
            this.pnlDerecho.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.pnlDerecho.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.pnlDerecho.Size = new System.Drawing.Size(563, 272);
            this.pnlDerecho.TabIndex = 1;
            // 
            // grpInundacion
            // 
            this.grpInundacion.BackColor = System.Drawing.Color.White;
            this.grpInundacion.Controls.Add(this.btnRegistrarInund);
            this.grpInundacion.Controls.Add(this.numInundacion);
            this.grpInundacion.Controls.Add(this.lblIngresoInund);
            this.grpInundacion.Controls.Add(this.lblContadorInund);
            this.grpInundacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInundacion.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.grpInundacion.Location = new System.Drawing.Point(3, 3);
            this.grpInundacion.Name = "grpInundacion";
            this.grpInundacion.Size = new System.Drawing.Size(557, 162);
            this.grpInundacion.TabIndex = 0;
            this.grpInundacion.TabStop = false;
            this.grpInundacion.Text = "Contador de Inundación";
            // 
            // lblContadorInund
            // 
            this.lblContadorInund.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContadorInund.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.lblContadorInund.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblContadorInund.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.lblContadorInund.Location = new System.Drawing.Point(18, 26);
            this.lblContadorInund.Name = "lblContadorInund";
            this.lblContadorInund.Size = new System.Drawing.Size(521, 45);
            this.lblContadorInund.TabIndex = 0;
            this.lblContadorInund.Text = "Alertas de Inundación: 0";
            this.lblContadorInund.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIngresoInund
            // 
            this.lblIngresoInund.AutoSize = true;
            this.lblIngresoInund.Location = new System.Drawing.Point(18, 82);
            this.lblIngresoInund.Name = "lblIngresoInund";
            this.lblIngresoInund.Size = new System.Drawing.Size(173, 19);
            this.lblIngresoInund.TabIndex = 1;
            this.lblIngresoInund.Text = "Ingresar nivel de agua (%):";
            // 
            // numInundacion
            // 
            this.numInundacion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.numInundacion.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numInundacion.Location = new System.Drawing.Point(18, 106);
            this.numInundacion.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numInundacion.Name = "numInundacion";
            this.numInundacion.Size = new System.Drawing.Size(315, 29);
            this.numInundacion.TabIndex = 2;
            this.numInundacion.Value = new decimal(new int[] { 85, 0, 0, 0 });
            // 
            // btnRegistrarInund
            // 
            this.btnRegistrarInund.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrarInund.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnRegistrarInund.FlatAppearance.BorderSize = 0;
            this.btnRegistrarInund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarInund.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrarInund.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarInund.Location = new System.Drawing.Point(350, 103);
            this.btnRegistrarInund.Name = "btnRegistrarInund";
            this.btnRegistrarInund.Size = new System.Drawing.Size(189, 36);
            this.btnRegistrarInund.TabIndex = 3;
            this.btnRegistrarInund.Text = "Registrar Inundación";
            this.btnRegistrarInund.UseVisualStyleBackColor = false;
            this.btnRegistrarInund.Click += new System.EventHandler(this.btnRegistrarInund_Click);
            // 
            // grpThingSpeak
            // 
            this.grpThingSpeak.BackColor = System.Drawing.Color.White;
            this.grpThingSpeak.Controls.Add(this.lblEstadoTS);
            this.grpThingSpeak.Controls.Add(this.txtApiKey);
            this.grpThingSpeak.Controls.Add(this.lblApiKey);
            this.grpThingSpeak.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThingSpeak.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpThingSpeak.Location = new System.Drawing.Point(3, 171);
            this.grpThingSpeak.Name = "grpThingSpeak";
            this.grpThingSpeak.Size = new System.Drawing.Size(557, 98);
            this.grpThingSpeak.TabIndex = 1;
            this.grpThingSpeak.TabStop = false;
            this.grpThingSpeak.Text = "Conexión con ThingSpeak";
            // 
            // lblApiKey
            // 
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Location = new System.Drawing.Point(18, 26);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Size = new System.Drawing.Size(185, 19);
            this.lblApiKey.TabIndex = 0;
            this.lblApiKey.Text = "Escriba la Write API Key:";
            // 
            // txtApiKey
            // 
            this.txtApiKey.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtApiKey.Location = new System.Drawing.Point(18, 50);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.Size = new System.Drawing.Size(240, 26);
            this.txtApiKey.TabIndex = 1;
            // 
            // lblEstadoTS
            // 
            this.lblEstadoTS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstadoTS.BackColor = System.Drawing.Color.FromArgb(233, 238, 245);
            this.lblEstadoTS.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTS.Location = new System.Drawing.Point(270, 48);
            this.lblEstadoTS.Name = "lblEstadoTS";
            this.lblEstadoTS.Size = new System.Drawing.Size(269, 30);
            this.lblEstadoTS.TabIndex = 2;
            this.lblEstadoTS.Text = "SIN ENVÍO";
            this.lblEstadoTS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpGrafica
            // 
            this.grpGrafica.BackColor = System.Drawing.Color.White;
            this.grpGrafica.Controls.Add(this.chartPicos);
            this.grpGrafica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGrafica.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpGrafica.Location = new System.Drawing.Point(23, 376);
            this.grpGrafica.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.grpGrafica.Name = "grpGrafica";
            this.grpGrafica.Padding = new System.Windows.Forms.Padding(12);
            this.grpGrafica.Size = new System.Drawing.Size(1138, 322);
            this.grpGrafica.TabIndex = 2;
            this.grpGrafica.TabStop = false;
            this.grpGrafica.Text = "Gráfica de Picos de Vibración (Temblores)";
            // 
            // chartPicos
            // 
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;
            chartArea1.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.AxisX.Title = "Tiempo (s)";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.Title = "Amplitud de Vibración";
            chartArea1.BackColor = System.Drawing.Color.FromArgb(232, 236, 229);
            chartArea1.BorderColor = System.Drawing.Color.Black;
            chartArea1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.BorderWidth = 2;
            chartArea1.Name = "ChartArea1";
            this.chartPicos.ChartAreas.Add(chartArea1);
            this.chartPicos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartPicos.Location = new System.Drawing.Point(12, 31);
            this.chartPicos.Name = "chartPicos";
            series1.BorderColor = System.Drawing.Color.FromArgb(204, 34, 34);
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;
            series1.Color = System.Drawing.Color.FromArgb(145, 235, 87, 87);
            series1.Name = "Vibracion";
            this.chartPicos.Series.Add(series1);
            this.chartPicos.Size = new System.Drawing.Size(1114, 279);
            this.chartPicos.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 248, 251);
            this.ClientSize = new System.Drawing.Size(1184, 721);
            this.Controls.Add(this.tlpMaestro);
            this.ForeColor = System.Drawing.Color.FromArgb(24, 39, 56);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Panel de Monitoreo Sísmico e Inundación";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tlpMaestro.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpContadores.ResumeLayout(false);
            this.grpVibracion.ResumeLayout(false);
            this.grpVibracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVibracion)).EndInit();
            this.pnlDerecho.ResumeLayout(false);
            this.grpInundacion.ResumeLayout(false);
            this.grpInundacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInundacion)).EndInit();
            this.grpThingSpeak.ResumeLayout(false);
            this.grpThingSpeak.PerformLayout();
            this.grpGrafica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPicos)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMaestro;
        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnReiniciar;
        private TableLayoutPanel tlpContadores;
        private GroupBox grpVibracion;
        private Label lblContadorVib;
        private Label lblIngresoVib;
        private NumericUpDown numVibracion;
        private Button btnRegistrarVib;
        private TableLayoutPanel pnlDerecho;
        private GroupBox grpInundacion;
        private Label lblContadorInund;
        private Label lblIngresoInund;
        private NumericUpDown numInundacion;
        private Button btnRegistrarInund;
        private GroupBox grpThingSpeak;
        private Label lblApiKey;
        private TextBox txtApiKey;
        private Label lblEstadoTS;
        private GroupBox grpGrafica;
        private Chart chartPicos;
    }
}