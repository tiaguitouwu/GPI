using GPI.Models;
using GPI.Repositories;
using GPI.Models;
using GPI.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GPI.Views
{
    /// <summary>
    /// Lógica de interacción para FacultadesView.xaml
    /// </summary>
    public partial class FacultadesView : UserControl
    {
        FacultadRepository repo = new FacultadRepository();
        private int? idEdicion = null;

        public FacultadesView()
        {
            InitializeComponent();
            Cargar();
        }
        private async void Cargar()
        {
            dgFacultades.ItemsSource = await repo.GetAll();
        }
        private async void Agregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre");
                return;
            }
            try
            {
                if (idEdicion == null)
                {
                    // AGREGAR
                    await repo.Create(new Facultad { Nombre = txtNombre.Text });
                }
                else
                {
                    // ACTUALIZAR
                    await repo.Update(new Facultad
                    {
                        Id_Facultad = idEdicion.Value,
                        Nombre = txtNombre.Text
                    });

                    idEdicion = null;
                    btnAgregar.Content = "Agregar";
                }

                txtNombre.Clear();
                Cargar();
            }
            catch (Exception ex) {
                MessageBox.Show($"Error al procesar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Modificar_Click(object sender, RoutedEventArgs e)
        {
            var facultad = (sender as FrameworkElement)?.DataContext as Facultad;

            if (facultad != null)
            {
                idEdicion = facultad.Id_Facultad;

                txtNombre.Text = facultad.Nombre;

                btnAgregar.Content = "Actualizar";
            }
        }
        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            var facultad = (sender as FrameworkElement)?.DataContext as Facultad;

            if (facultad != null)
            {
                var confirm = MessageBox.Show(
                    $"¿Eliminar la facultad '{facultad.Nombre}'?",
                    "Confirmación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        await repo.Delete(facultad.Id_Facultad);
                        Cargar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void Info_Click(object sender, RoutedEventArgs e)
        {
            string mensaje =
                "📘 TUTORIAL - Gestión de Facultades\n\n" +
                "1️⃣ Ingrese el nombre de la facultad en el campo de texto.\n" +
                "2️⃣ Haga clic en 'Agregar' para registrarla.\n" +
                "3️⃣ En la lista inferior puede:\n" +
                "   • Modificar: Cambiar el nombre de una facultad.\n" +
                "   • Eliminar: Quitar la facultad seleccionada.\n\n" +
                "✔ Todo se actualiza automáticamente en el sistema.";

            MessageBox.Show(mensaje, "Tutorial", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
