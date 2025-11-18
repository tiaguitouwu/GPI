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
    /// Lógica de interacción para CarrerasView.xaml
    /// </summary>
    public partial class CarrerasView : UserControl
    {
        CarreraRepository repo = new CarreraRepository();
        FacultadRepository facultadRepo = new FacultadRepository();

        private int? idEdicion = null;

        public CarrerasView()
        {
            InitializeComponent();
            CargarFacultades();
            CargarCarreras();
        }

        private async void CargarFacultades()
        {
            cbFacultad.ItemsSource = await facultadRepo.GetAll();
        }

        private async void CargarCarreras()
        {
            dgCarreras.ItemsSource = await repo.GetAll();
        }

        private async void Agregar_Click(object sender, RoutedEventArgs e)
        {
            var fac = cbFacultad.SelectedItem as Facultad;
            if (fac == null)
            {
                MessageBox.Show("Seleccione una facultad.");
                return;
            }

            if (!int.TryParse(txtAnios.Text, out int anios))
            {
                MessageBox.Show("Ingrese un número válido para años.");
                return;
            }
            try
            {
                if (idEdicion == null)
                {
                    await repo.Create(new Carrera
                    {
                        Nombre = txtNombre.Text,
                        Duracion_Anios = anios,
                        Id_Facultad = fac.Id_Facultad
                    });
                }
                else
                {
                    await repo.Update(new Carrera
                    {
                        Id_Carrera = idEdicion.Value,
                        Nombre = txtNombre.Text,
                        Duracion_Anios = anios,
                        Id_Facultad = fac.Id_Facultad
                    });

                    idEdicion = null; // salir de modo edición
                    btnAgregar.Content = "Agregar"; // cambiar texto del botón
                }

                txtNombre.Clear();
                txtAnios.Clear();

                CargarCarreras();
            }
            catch (Exception ex) {
                MessageBox.Show($"Error al procesar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Modificar_Click(object sender, RoutedEventArgs e)
        {
            dynamic carrera = (sender as FrameworkElement)?.DataContext;

            if (carrera != null)
            {
                idEdicion = carrera.id_carrera;

                txtNombre.Text = carrera.nombre;
                txtAnios.Text = carrera.duracion_anios.ToString();

                // Obtener lista de facultades (SIN BLOQUEAR LA UI)
                var facultades = await facultadRepo.GetAll();

                cbFacultad.SelectedValue = carrera.id_facultad;

                btnAgregar.Content = "Actualizar";
            }
        }


        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            dynamic carrera = (sender as FrameworkElement)?.DataContext;

            if (carrera != null)
            {
                var confirm = MessageBox.Show(
                    $"¿Eliminar la carrera '{carrera.nombre}'?",
                    "Confirmación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (confirm == MessageBoxResult.Yes)
                {
                    try {
                        await repo.Delete(carrera.id_carrera);
                        CargarCarreras();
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
                "📘 TUTORIAL - Gestión de Carreras\n\n" +
                "1️⃣ Seleccione una facultad del listado desplegable.\n" +
                "2️⃣ Ingrese el nombre de la carrera.\n" +
                "3️⃣ Ingrese los años de duración.\n" +
                "4️⃣ Presione el botón 'Agregar' para registrar la carrera.\n\n" +
                "📋 En la tabla inferior usted puede:\n" +
                "   • Modificar: Editar los datos de la carrera.\n" +
                "   • Eliminar: Quitar la carrera del sistema.\n\n" +
                "✔ Los cambios se actualizan automáticamente.";

            MessageBox.Show(mensaje, "Tutorial", MessageBoxButton.OK, MessageBoxImage.Information);
        }

    }
}
