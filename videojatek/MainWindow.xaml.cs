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

namespace videojatek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Jatekok> jatekok;
		public string ConnString =
			"server=localhost;port=3306;database=videojatek_bolt;user id=root;password=;";
		public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
			jatekok = new List<Jatekok>();
			try
			{
				Db db = new Db();
				jatekok = db.JatekokLekerdezes();
			}
			catch (Exception ex)
			{
				Console.WriteLine("No adatbázis: " + ex.Message);
				Application.Current.Shutdown();
			}
            gameDataGame.ItemsSource = jatekok;
		}

		private void deleteButtonClick(object sender, RoutedEventArgs e)
		{
			MessageBoxResult mresult = MessageBox.Show("Biztosan törölsz?","Megerősítő",MessageBoxButton.YesNo,MessageBoxImage.Question);
			if (mresult == MessageBoxResult.Yes)
			{
				try
				{
					var selected = gameDataGame.SelectedItem as Jatekok;
					if (selected == null)
					{
						MessageBox.Show("Válaszon ki egy adatot a törléshez", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}
					MySqlConnection conn = new MySqlConnection(ConnString);
					conn.Open();
					List<Jatekok> result = new List<Jatekok>();

					string sql = $"DELETE FROM `jatekok` WHERE `id`=@Id;";
					MySqlCommand com = new MySqlCommand(sql, conn);
					com.Parameters.AddWithValue("@Id", selected.Id);
					//MessageBox.Show(sql);
					
					var done = com.ExecuteReader();
					if (done != null)
					{
						MessageBox.Show("Sikeres törlés");
					}
					else
					{
						MessageBox.Show("Törlés sikertelen", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
					}

				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
					Application.Current.Shutdown();
				}
				LoadData();
			}
		}
	}
}