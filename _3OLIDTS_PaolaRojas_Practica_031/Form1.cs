using System;
using System.Windows.Forms;

namespace _3OLIDTS_PaolaRojas_Practica_031
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Variables para almacenar los valores
            float celsius, fahrenheit, kelvin;

            try
            {
                // Si el usuario ingresó Celsius
                if (float.TryParse(tbCelsius.Text, out celsius))
                {
                    fahrenheit = CelsiusToFahrenheit(celsius);
                    kelvin = CelsiusToKelvin(celsius);
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                // Si el usuario ingresó Fahrenheit
                else if (float.TryParse(tbFahrenheit.Text, out fahrenheit))
                {
                    celsius = FahrenheitToCelsius(fahrenheit);
                    kelvin = CelsiusToKelvin(celsius);
                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                // Si el usuario ingresó Kelvin
                else if (float.TryParse(tbKelvin.Text, out kelvin))
                {
                    celsius = KelvinToCelsius(kelvin);
                    fahrenheit = CelsiusToFahrenheit(celsius);
                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico en algún TextBox.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }

        // Funciones de conversión
        private float CelsiusToFahrenheit(float c) => (c * 9f / 5f) + 32;
        private float CelsiusToKelvin(float c) => c + 273.15f;
        private float FahrenheitToCelsius(float f) => (f - 32) * 5f / 9f;
        private float KelvinToCelsius(float k) => k - 273.15f;
    }
}
