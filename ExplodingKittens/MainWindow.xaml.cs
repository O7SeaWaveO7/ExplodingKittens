using ExplodingKittens.Models;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;

namespace ExplodingKittens
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Maximized;
        }

        private void BeginButton_Click(object sender, RoutedEventArgs e)
        {
            //open the new game window
            GameWindow gameWindow = new GameWindow();
            gameWindow.Show();

            //close the current window
            this.Close();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Title = "Select Save File",
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string filePath = openFileDialog.FileName;

                    List<Cards> playerCards = new List<Cards>();
                    List<Cards> botCards = new List<Cards>();

                    LoadHandsFromCsv(filePath, playerCards, botCards);

                    GameWindow gameWindow = new GameWindow(playerCards, botCards);
                    gameWindow.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("No file selected.", "Load Game", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load the game: {ex.Message}", "Load Game", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadHandsFromCsv(string filePath, List<Cards> playerHand, List<Cards> botHand)
        {
            bool isPlayerSection = true;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) 
                    continue;

                if (line.StartsWith("Player's Hand:"))
                {
                    isPlayerSection = true;
                    continue;
                }

                if (line.StartsWith("Bot's Hand:"))
                {
                    isPlayerSection = false;
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length != 3)
                {
                    throw new FormatException($"Invalid format in CSV line: {line}");
                }

                string cardTypeString = parts[1].Trim().Replace(" ", "");
                string cardName = parts[0].Trim();
                string imagePath = parts[2].Trim();

                CardType cardType;

                if (Enum.TryParse(cardTypeString, true, out cardType))
                {
                    Cards card = new Cards(cardType, cardName, imagePath);

                    if (isPlayerSection)
                    {
                        playerHand.Add(card);
                    }
                    else
                    {
                        botHand.Add(card);
                    }
                }
                else
                {
                    throw new FormatException($"Invalid card type in CSV line: {cardTypeString}");
                }
            }
        }
    }
}