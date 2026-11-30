using System;
using System.Drawing;
using System.Windows.Forms;

namespace MonitorSismoInundacion
{
    public partial class Form1 : Form
    {
        private readonly ClienteThingSpeak clienteTS = new ClienteThingSpeak();
        private int contadorTemblores = 0;
        private int contadorInundaciones = 0;
        private double tiempo = 0.0;

        public Form1()
        {
            InitializeComponent();
            ReiniciarGrafica();
        }

        private void ReiniciarGrafica()
        {
            chartPicos.Series["Vibracion"].Points.Clear();
            chartPicos.Series["Vibracion"].Points.AddXY(0, 0);
        }

        // BOTÓN IZQUIERDO: Registra vibración, dibuja pico y manda a ThingSpeak
        private async void btnRegistrarVib_Click(object sender, EventArgs e)
        {
            double picoVibracion = (double)numVibracion.Value;

            // Cualquier vibración mayor a 0 aumenta el contador de temblores
            if (picoVibracion > 0)
            {
                contadorTemblores++;
                lblContadorVib.Text = $"Temblores detectados: {contadorTemblores}";
            }

            // Dibujar pico agudo en la gráfica y regresar a 0
            tiempo += 0.05;
            chartPicos.Series["Vibracion"].Points.AddXY(Math.Round(tiempo, 2), picoVibracion);

            tiempo += 0.05;
            chartPicos.Series["Vibracion"].Points.AddXY(Math.Round(tiempo, 2), 0);

            // Desplazar la gráfica si hay más de 50 puntos
            if (chartPicos.Series["Vibracion"].Points.Count > 50)
            {
                chartPicos.Series["Vibracion"].Points.RemoveAt(0);
                chartPicos.ChartAreas[0].RecalculateAxesScale();
            }

            // Enviar los datos a ThingSpeak
            lblEstadoTS.Text = "Enviando...";
            lblEstadoTS.BackColor = Color.FromArgb(219, 234, 254);

            string respuesta = await clienteTS.EnviarDatosAsync(
                txtApiKey.Text,
                picoVibracion,
                contadorTemblores,
                (double)numInundacion.Value,
                contadorInundaciones
            );

            ActualizarColorEstado(respuesta);
        }

        // BOTÓN DERECHO: Registra nivel de inundación y manda a ThingSpeak
        private async void btnRegistrarInund_Click(object sender, EventArgs e)
        {
            double nivelAgua = (double)numInundacion.Value;

            // Si el nivel de agua es mayor a 0 aumenta el contador de inundaciones
            if (nivelAgua > 0)
            {
                contadorInundaciones++;
                lblContadorInund.Text = $"Alertas de Inundación: {contadorInundaciones}";
            }

            lblEstadoTS.Text = "Enviando...";
            lblEstadoTS.BackColor = Color.FromArgb(219, 234, 254);

            string respuesta = await clienteTS.EnviarDatosAsync(
                txtApiKey.Text,
                (double)numVibracion.Value,
                contadorTemblores,
                nivelAgua,
                contadorInundaciones
            );

            ActualizarColorEstado(respuesta);
        }

        private void ActualizarColorEstado(string mensaje)
        {
            lblEstadoTS.Text = mensaje;
            if (mensaje.StartsWith("Enviado"))
            {
                lblEstadoTS.BackColor = Color.FromArgb(220, 252, 231); // Verde
            }
            else if (mensaje.StartsWith("Aviso"))
            {
                lblEstadoTS.BackColor = Color.FromArgb(254, 243, 199); // Amarillo
            }
            else
            {
                lblEstadoTS.BackColor = Color.FromArgb(254, 226, 226); // Rojo
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            contadorTemblores = 0;
            contadorInundaciones = 0;
            tiempo = 0.0;

            lblContadorVib.Text = "Temblores detectados: 0";
            lblContadorInund.Text = "Alertas de Inundación: 0";
            numVibracion.Value = 1.45M;
            numInundacion.Value = 85;

            ReiniciarGrafica();

            lblEstadoTS.Text = "SIN ENVÍO";
            lblEstadoTS.BackColor = Color.FromArgb(233, 238, 245);
        }
    }
}