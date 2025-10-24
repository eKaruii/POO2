using Microsoft.Data.SqlClient;
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BDWpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SqlConnection? conexao = null;


        public MainWindow()
        {
            InitializeComponent();

            string URL = "Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = DBEmpregadoGUI; Integrated Security = True; Connect Timeout = 30; Encrypt = False; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False";
            try
            {
                conexao = new(URL);
                conexao.Open();
                textoStatus.Content = "conexão OK";
            }
            catch (Exception e) {
                textoStatus.Content = "conexão NOT";
                Console.WriteLine(e.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void DataGrid_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }

        private void botaoSalvar_Click_1(object sender, RoutedEventArgs e)
        {
            Empregado emp = new()
            {
                Cpf = textocpf.Text,
                Nome = textoNome.Text,
                Endereco = textoEndereco.Text,
            }

            if (conexao != null && VerificarCampos()) {
                emp.Salvar(conexao);
                textoStatus.Content = "Salvo OK";
                LimarCampos();
            }
            else
            {
                textoStatus.Content = "Salvar Not";

            }
        }
    }
}