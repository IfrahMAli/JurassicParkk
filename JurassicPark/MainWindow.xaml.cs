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
using static System.Net.Mime.MediaTypeNames;


namespace JurassicPark
{
    public partial class MainWindow : Window
    {
        private Park _park;

        public MainWindow()
        {
            InitializeComponent();

            _park = new Park();

            EnclosuresListBox.ItemsSource = _park.Enclosures;

            
            DinosaursListBox.ItemsSource = _park.GetAllDinosaurs();
        }

        private void EnclosuresListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Enclosure enclosure = EnclosuresListBox.SelectedItem as Enclosure;

            if (enclosure == null)
                return;

            DinosaursListBox.ItemsSource = null;
            DinosaursListBox.ItemsSource = enclosure.Animals;

            ClearInfo();
        }

        private void DinosaursListBox_SelectionChanged(Object sender, SelectionChangedEventArgs e)
        {

            Dinosaur dino = DinosaursListBox.SelectedItem as Dinosaur;

            if (dino == null)
            {
                ClearInfo();
                return;
            }

            NameTextBox.Text = dino.DisplayName;
            TypeTextBox.Text = dino.TypeName;
            WeightTextBox.Text = dino.Weight.ToString();
            SpeedTextBox.Text = dino.Speed.ToString();

            if (dino.DangerLevel == 1) DangerTextBox.Text = "Låg";
            else if (dino.DangerLevel == 2) DangerTextBox.Text = "Mellan";
            else DangerTextBox.Text = "Hög";

            SoundTextBox.Text = dino.MakeSound();

            if (dino.DangerLevel == 1) TypeTextBox.Background = Brushes.LightGreen;
            else if (dino.DangerLevel == 2) TypeTextBox.Background = Brushes.Orange;
            else TypeTextBox.Background = Brushes.Red;


            TypeTextBox.Text = dino.TypeName;
        }

        private void ClearInfo()
        {
            NameTextBox.Text = "";
            TypeTextBox.Text = "";
            WeightTextBox.Text = "";
            SpeedTextBox.Text = "";
            DangerTextBox.Text = "";
            SoundTextBox.Text = "";
            TypeTextBox.Background = Brushes.White;

            TypeTextBox.Text = "";
        }

        private void PowerOutageButton_Click(object sender, RoutedEventArgs e)
        {


            var escaped = _park.PowerOutage();

            if (escaped.Count == 0)
            {
                MessageBox.Show("Inga dinosaurier flydde!");
            }
            else
            {
                string text = "Följande dinosaurier flydde \n";

                foreach (var dino in escaped)
                {
                    text += dino.DisplayName + "\n";
                }

                MessageBox.Show(text);
            }
        }
    }
}
        