using System.Windows;

namespace ExplodingKittens
{
    public partial class CustomMessageBox : Window
    {
        public bool Result { get; private set; } //stores the result for Yes/No (true for Yes, false for No)

        // Constructor for OK message box (no Yes/No)
        public CustomMessageBox(string message, bool showYesNo = false)
        {
            InitializeComponent();

            //dynamically calculate position based on screen size
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;

            //position the window at the center of the screen
            this.Left = (screenWidth - this.Width) / 2; //center horizontally
            this.Top = (screenHeight - this.Height) / 2; //center vertically

            MessageText.Text = message;

            if (showYesNo)
            {
                YesButton.Visibility = Visibility.Visible;
                NoButton.Visibility = Visibility.Visible;
            }
            else
            {
                OKButton.Visibility = Visibility.Visible;
            }
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); 
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            Result = true; 
            this.Close(); 
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            this.Close(); 
        }
        public static void ShowMessage(string message)
        {
            CustomMessageBox messageBox = new CustomMessageBox(message);
            messageBox.ShowDialog();
        }

        public static bool ShowMessageYesNo(string message)
        {
            CustomMessageBox messageBox = new CustomMessageBox(message, showYesNo: true);
            messageBox.ShowDialog();
            return messageBox.Result; //return the result of the user choice (true for Yes, false for No)
        }
    }
}
