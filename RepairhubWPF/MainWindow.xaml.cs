using MySqlConnector;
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

namespace RepairhubWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            try
            {
                LoadWorkOrder();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Adatbázis hiba. Nem érhető el az adatbázis vagy hibás a kapcsolat!\n\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
				MessageBox.Show("Váratlan hiba történt!\n\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				Application.Current.Shutdown();
			}
        }

        public void LoadWorkOrder() 
        {
            Grid.ItemsSource = Db.GetWorkOrders();
        }

		private void DeleteButtonClick(object sender, RoutedEventArgs e)
		{
            if (Grid.SelectedItem is not WordOrder selected)
            {
                MessageBox.Show("Törléshez előbb jelölj ki valamit", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show("Biztosan törlöni szeretné?", "Megerősítés", MessageBoxButton.OK, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }
            
            try
			{
                var sikeresenTorolve = Db.DeleteWorkOrder(selected.Id);
                if (sikeresenTorolve > 0)
                {
                    MessageBox.Show("Sikeres törlés");
                    LoadWorkOrder();
                }
                else
                {
                    MessageBox.Show("Sikertelen törlés");
                }
			}
			catch (MySqlException ex)
			{
				MessageBox.Show("Adatbázis hiba. NEm érhető el az adatbázis vagy hibás a kapcsolat!\n\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				Application.Current.Shutdown();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Váratlan hiba történt!\n\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				Application.Current.Shutdown();
			}
		}
	}
}