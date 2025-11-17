using GPI;
using GPI.Views;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace GPI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnFacultades_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new FacultadesView();
        }

        private void BtnCarreras_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CarrerasView();
        }

        private void BtnMaterias_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new MateriasView();
        }

        private void BtnMalla_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new MallaView();
        }
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Minimizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Maximizar_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}
