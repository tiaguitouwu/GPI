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
    /// Lógica de interacción para MateriasView.xaml
    /// </summary>
    public partial class MateriasView : UserControl
    {
        MateriaRepository repo = new MateriaRepository();
        private int? idEdicion = null;


        public MateriasView()
        {
            InitializeComponent();
            Cargar();
        }

        private async void Cargar()
        {
            dgMaterias.ItemsSource = await repo.GetAll();
        }

        private async void Agregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCreditos.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            if (!int.TryParse(txtCreditos.Text, out int creditos))
            {
                MessageBox.Show("Créditos debe ser un número válido.");
                return;
            }

            if (idEdicion == null)
            {
                await repo.Create(new Materia
                {
                    Codigo = txtCodigo.Text,
                    Nombre = txtNombre.Text,
                    Creditos = creditos
                });
            }
            else
            {
                await repo.Update(new Materia
                {
                    Id_Materia = idEdicion.Value,
                    Codigo = txtCodigo.Text,
                    Nombre = txtNombre.Text,
                    Creditos = creditos
                });

                idEdicion = null;
                btnAgregar.Content = "Agregar"; 
            }

            txtCodigo.Clear();
            txtNombre.Clear();
            txtCreditos.Clear();

            Cargar(); 
        }
        private void Modificar_Click(object sender, RoutedEventArgs e)
        {
            var materia = (sender as FrameworkElement)?.DataContext as Materia;

            if (materia != null)
            {
                idEdicion = materia.Id_Materia;

                txtCodigo.Text = materia.Codigo;
                txtNombre.Text = materia.Nombre;
                txtCreditos.Text = materia.Creditos.ToString();

                btnAgregar.Content = "Actualizar";
            }
        }
        private async void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            var materia = (sender as FrameworkElement)?.DataContext as Materia;

            if (materia != null) {
                var confirm = MessageBox.Show(
                    $"¿Eliminar esta materia '{materia.Nombre}'?",
                    "Confirmación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );
                if (confirm == MessageBoxResult.Yes)
                {
                    try {
                        await repo.Delete(materia.Id_Materia);
                        Cargar();
                    }
                    catch ( Exception ex )
                    {
                        MessageBox.Show($"Error al eliminar,'{ex.Message}'", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

            }
            
        }


    }
}
