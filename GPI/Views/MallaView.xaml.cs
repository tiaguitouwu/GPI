using GPI.Models;
using GPI.Models.DTO;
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
    /// Lógica de interacción para MallaView.xaml
    /// </summary>
    public partial class MallaView : UserControl
    {
        MallaRepository repo = new MallaRepository();
        CarreraRepository carreraRepo = new CarreraRepository();
        MateriaRepository materiaRepo = new MateriaRepository();
        private MallaDTO mallaEnEdicion = null;


        public MallaView()
        {
            InitializeComponent();
            CargarCarreras();
            CargarMaterias();
        }

        private async void CargarCarreras()
        {
            var carreras = await carreraRepo.GetAll();
            cbCarrera.ItemsSource = carreras;

            if (carreras.Any())
            {
                cbCarrera.SelectedIndex = 0;
                CargarMalla();               
            }
        }

        private void dgMalla_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var m = dgMalla.SelectedItem as MallaDTO;
            if (m == null) return;

            mallaEnEdicion = m;
            txtSemestre.Text = m.Semestre.ToString();
            cbMateria.SelectedValue = m.Id_Materia;  // si configuras SelectedValuePath
            cbTipo.SelectedItem = cbTipo.Items.Cast<ComboBoxItem>()
                .First(i => (string)i.Content == m.Tipo);

            btnAgregar.Content = "Actualizar";
        }

        private async void Agregar_Click(object sender, RoutedEventArgs e)
        {
            var carrera = cbCarrera.SelectedItem;
            if (carrera == null) return;
            int idCarrera = (int)((dynamic)carrera).id_carrera;
            var materia = cbMateria.SelectedItem as Materia;
            var tipo = (cbTipo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (carrera == null || materia == null || tipo == null) return;

            if (!int.TryParse(txtSemestre.Text, out int semestre))
            {
                MessageBox.Show("Semestre no válido");
                return;
            }
            try
            {
                if (mallaEnEdicion == null)
                {
                    // Crear
                    await repo.Create(new Malla
                    {
                        Id_Carrera = idCarrera,
                        Id_Materia = materia.Id_Materia,
                        Semestre = semestre,
                        Tipo = tipo
                    });
                }
                else
                {
                    // Actualizar
                    mallaEnEdicion.Id_Carrera = idCarrera;
                    mallaEnEdicion.Id_Materia = materia.Id_Materia;
                    mallaEnEdicion.Semestre = semestre;
                    mallaEnEdicion.Tipo = tipo;

                    // Necesitas una sobrecarga o transformar DTO → entidad Malla
                    await repo.Update(new Malla
                    {
                        Id_Malla = mallaEnEdicion.Id_Malla,
                        Id_Carrera = mallaEnEdicion.Id_Carrera,
                        Id_Materia = mallaEnEdicion.Id_Materia,
                        Semestre = mallaEnEdicion.Semestre,
                        Tipo = mallaEnEdicion.Tipo
                    });

                    mallaEnEdicion = null;
                    btnAgregar.Content = "Agregar";
                }

                CargarMalla();
                txtSemestre.Clear();
                cbTipo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async void CargarMaterias()
        {
            cbMateria.ItemsSource = await materiaRepo.GetAll();
        }

        private async void CargarMalla()
        {
            var carreraSeleccionada = cbCarrera.SelectedItem; // esto es DapperRow
            if (carreraSeleccionada != null)
            {
                int idCarrera = (int)((dynamic)carreraSeleccionada).id_carrera;
                var mallas = await repo.GetByCarrera(idCarrera);
                dgMalla.ItemsSource = mallas;
            }
        }
        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            var malla = (sender as FrameworkElement)?.DataContext as MallaDTO;

            if (malla != null)
            {
                var confirm = MessageBox.Show(
                    $"¿Eliminar la malla?",
                    "Confirmación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        await repo.Delete(malla.Id_Malla);
                        CargarMalla();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void Modificar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is MallaDTO malla)
            {
                mallaEnEdicion = malla;
                txtSemestre.Text = malla.Semestre.ToString();
                cbMateria.SelectedValue = malla.Id_Materia;
                cbTipo.SelectedItem = cbTipo.Items.Cast<ComboBoxItem>()
                                   .FirstOrDefault(i => (string)i.Content == malla.Tipo);

                btnAgregar.Content = "Actualizar";
            }
        }
        private void Info_Click(object sender, RoutedEventArgs e)
        {
            string mensaje =
                "📘 TUTORIAL - Malla Curricular\n\n" +
                "1️⃣ Seleccione la carrera para la cual desea gestionar la malla.\n" +
                "2️⃣ Ingrese el semestre (número).\n" +
                "3️⃣ Elija la materia desde el listado.\n" +
                "4️⃣ Seleccione el tipo (Obligatoria o Electiva).\n" +
                "5️⃣ Presione el botón 'Agregar' para añadir la materia a la malla.\n\n" +
                "📋 En la tabla inferior puede:\n" +
                "   • Modificar: Cambiar los datos de un registro.\n" +
                "   • Eliminar: Quitar una materia de la malla.\n\n" +
                "✔ Los cambios se guardan automáticamente según su lógica de negocio.";

            MessageBox.Show(mensaje, "Tutorial", MessageBoxButton.OK, MessageBoxImage.Information);
        }

    }
}
