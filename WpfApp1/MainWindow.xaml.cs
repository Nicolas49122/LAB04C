using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private string connectionString = @"Data Source=LAB411-030\SQLEXPRESS;Initial Catalog=Neptuno2025;Integrated Security=True;TrustServerCertificate=true;";

        public MainWindow()
        {
            InitializeComponent();
            CheckDatabaseConnection();
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Conexión exitosa a la base de datos", "Éxito",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task CargarDatosAsync(string procedureName, DataGrid dataGrid, TextBlock statusText, TextBlock countText, string tipoDatos)
        {
            try
            {
                statusText.Text = "Cargando...";
                dataGrid.ItemsSource = null;

                await Task.Run(() =>
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(procedureName, connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            DataTable table = new DataTable();
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                table.Load(reader);
                            }

                            Dispatcher.Invoke(() =>
                            {
                                dataGrid.ItemsSource = table.DefaultView;
                                countText.Text = $" | {table.Rows.Count} registros";
                                statusText.Text = "Carga completada ✅";
                            });
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                statusText.Text = "Error ❌";
                MessageBox.Show($"Error al cargar {tipoDatos}: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task CargarProveedoresFiltradosAsync()
        {
            try
            {
                txtStatusProveedores.Text = "Buscando...";
                dgProveedores.ItemsSource = null;

                string nombre = txtFiltroNombre.Text.Trim();
                string ciudad = txtFiltroCiudad.Text.Trim();

                await Task.Run(() =>
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand("USP_Listado_Proveedores_Filtro", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@NombreContacto", nombre);
                            command.Parameters.AddWithValue("@Ciudad", ciudad);

                            DataTable table = new DataTable();
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                table.Load(reader);
                            }

                            Dispatcher.Invoke(() =>
                            {
                                dgProveedores.ItemsSource = table.DefaultView;
                                txtContadorProveedores.Text = $" | {table.Rows.Count} registros encontrados";
                                txtStatusProveedores.Text = "Búsqueda completada ✅";
                            });
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                txtStatusProveedores.Text = "Error ❌";
                MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // EVENTOS que faltaban y causaban errores CS1061

        private void BtnCargarProductos_Click(object sender, RoutedEventArgs e)
        {
            _ = CargarDatosAsync("USP_Listado_Productos", dgProductos, txtStatusProductos, txtContadorProductos, "productos");
        }

        private void BtnCargarProveedores_Click(object sender, RoutedEventArgs e)
        {
            pnlFiltros.Visibility = Visibility.Collapsed;
            _ = CargarDatosAsync("USP_Listado_Proveedores", dgProveedores, txtStatusProveedores, txtContadorProveedores, "proveedores");
        }

        private void BtnBuscarProveedores_Click(object sender, RoutedEventArgs e)
        {
            pnlFiltros.Visibility = Visibility.Visible;
            txtFiltroNombre.Clear();
            txtFiltroCiudad.Clear();
        }

        private void BtnAplicarFiltros_Click(object sender, RoutedEventArgs e)
        {
            _ = CargarProveedoresFiltradosAsync();
        }

        private void BtnCargarCategorias_Click(object sender, RoutedEventArgs e)
        {
            _ = CargarDatosAsync("USP_Listado_Categorias", dgCategorias, txtStatusCategorias, txtContadorCategorias, "categorías");
        }

        private void Dg_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            // Alternar colores de fila para mejorar la legibilidad
            if (e.Row.GetIndex() % 2 == 0)
                e.Row.Background = Brushes.White;
            else
                e.Row.Background = Brushes.LightGray;
        }
    }
}
