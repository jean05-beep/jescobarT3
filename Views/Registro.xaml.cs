using Microsoft.Maui.Controls;
using System;

namespace jescobarT3.Views
{
    public partial class Registro : ContentPage
    {
        public Registro()
        {
            InitializeComponent();
        }

        private void OnIdentificacionChanged(object sender, TextChangedEventArgs e)
        {
            if (pickerIdentificacion.SelectedItem == null) return;

            string tipo = pickerIdentificacion.SelectedItem.ToString();
            string text = e.NewTextValue ?? "";

            if (tipo == "CI" && text.Length > 10)
                entryIdentificacion.Text = text.Substring(0, 10);

            if (tipo == "RUC" && text.Length > 13)
                entryIdentificacion.Text = text.Substring(0, 13);
        }

        private async void btnGuardar_Clicked(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(entryNombres.Text) ||
                string.IsNullOrWhiteSpace(entryApellidos.Text) ||
                string.IsNullOrWhiteSpace(entryCorreo.Text) ||
                string.IsNullOrWhiteSpace(entrySalario.Text))
            {
                await DisplayAlert("Error", "Por favor complete todos los campos antes de continuar.", "Aceptar");
                return;
            }

            // Procesamiento de datos
            double salario = double.TryParse(entrySalario.Text, out var s) ? s : 0;
            double aporteIess = salario * 0.0945; // 9.45% aporte al IESS
            string fecha = dateFecha.Date.ToShortDateString();

            // Crear instancia de la página de resumen con todos los datos
            var resumen = new Resumen(
                entryNombres.Text,
                entryApellidos.Text,
                entryCorreo.Text,
                salario.ToString("F2"),
                aporteIess.ToString("F2"),
                fecha
            );

            await Navigation.PushAsync(resumen);
        }
    }
}
