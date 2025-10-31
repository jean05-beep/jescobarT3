using Microsoft.Maui.Controls;
using System;
using System.IO;

namespace jescobarT3.Views
{
    public partial class Resumen : ContentPage
    {
        public Resumen(string nombre, string apellido, string correo, string salario, string aporte, string fecha)
        {
            InitializeComponent();

            lblNombre.Text = nombre;
            lblApellido.Text = apellido;
            lblCorreo.Text = correo;
            lblSalario.Text = salario;
            lblIess.Text = aporte;
            lblFecha.Text = fecha;
        }

        private async void btnExportar_Clicked(object sender, EventArgs e)
        {
            string contenido = $"Nombre: {lblNombre.Text}\n" +
                               $"Apellido: {lblApellido.Text}\n" +
                               $"Fecha: {lblFecha.Text}\n" +
                               $"Correo: {lblCorreo.Text}\n" +
                               $"Salario: {lblSalario.Text}\n" +
                               $"Aporte IESS: {lblIess.Text}\n";

            string ruta = Path.Combine(FileSystem.AppDataDirectory, "ResumenDatos.txt");
            File.WriteAllText(ruta, contenido);

            await DisplayAlert("Exportación Exitosa", $"Archivo guardado en:\n{ruta}", "Aceptar");
        }
    }
}
