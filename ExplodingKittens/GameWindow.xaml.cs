using System;
using System.Text;
using System.IO; 
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using ExplodingKittens.Models;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ExplodingKittens
{
    public partial class GameWindow : Window
    {
        //Global class within only GameWindow to track constant variable usage in mutiple functions 
        private Deck gameDeck;
        private Player player;
        private Player bot;
        private List<Cards> cardsPlayedOrDrew = new List<Cards>();
        private string saveLocation; 

        public GameWindow(List<Cards> loadedPlayerHand = null, List<Cards> loadedBotHand = null)
        {
            InitializeComponent();
            InitializeGame(loadedPlayerHand, loadedBotHand);
            this.WindowState = WindowState.Maximized;
        }

        private void InitializeGame(List<Cards> loadedPlayerHand = null, List<Cards> loadedBotHand = null)
        {
            gameDeck = new Deck();
            player = new Player("Player");
            bot = new Player("Bot");

            if (loadedPlayerHand != null)
            {
                // Use loaded hand for the player
                player.Hand = new ObservableCollection<Cards>(loadedPlayerHand);
                bot.Hand = new ObservableCollection<Cards>(loadedBotHand);
            }
            else
            {
                Player.InitializeCards(gameDeck, player, bot, 5);
            }
           

            // Bind the player's hand to the PlayerHand ItemsControl
            PlayerHand.ItemsSource = player.Hand;

            // Bind the bot's hand to the BotHandDisplay WrapPanel
            BotHandDisplay.ItemsSource = bot.Hand;
        }

        // This is players Action 
        private void Card_Clicked(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (player.HasPlayedCard) //player can only play one card per turn unless precised otherwise
                {
                    CustomMessageBox.ShowMessage("You can only play one card per turn!");
                    return;
                }

                if (sender is FrameworkElement element && element.DataContext is Cards chosenCard)
                {
                    if (chosenCard != null)
                    {

                        if (chosenCard.CardType == CardType.Defuse) //player can only play defuse card when an exploding kitten is in their hand, if tried to click will display error message
                        {
                            CustomMessageBox.ShowMessage("You can only play the Defuse card when an Exploding Kitten is in your hand!");
                            return;
                        }

                        if (CardAffect.Nope(bot, player, chosenCard, cardsPlayedOrDrew))
                            return;

                        // Remove the chosen card from player's hand and add to discard pile
                        player.Hand.Remove(chosenCard);
                        cardsPlayedOrDrew.Add(chosenCard);

                        UpdatecardsPlayedOrDrewUI();
                        CardAffect.ApplyEffect(player, bot, gameDeck, chosenCard, this, isBotTurn: false, cardsPlayedOrDrew);

                        // Mark that the player has played a card
                        if (player.IsPlayerTurn <= 0)
                            player.HasPlayedCard = true;

                        // Refresh the player’s hand after playing the card
                        PlayerHand.Items.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                CustomMessageBox.ShowMessage(ex.Message);
            }
        }

        //When the player draws a card
        private void DeckPile_Clicked(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (player.IsPlayerTurn <= 0) //Here when the player has no turns left bot plays its turn 
                {
                    CustomMessageBox.ShowMessage("You have no turns left!");
                    player.HandlePlayerTurn(player, this); //go to bot turn 
                    return;
                }

                if (player.HasDrawnCard) //when the player draw a card without having the sufficient amount of turn then erorr message
                {
                    CustomMessageBox.ShowMessage("You can only draw one card per turn!");
                    return;
                }

                if (gameDeck.Cards.Count > 0) // if the cards count is greater than zero continue deck logic
                {
                    Cards drawnCard = gameDeck.DrawCard();
                    player.Hand.Add(drawnCard);
                    PlayerHand.Items.Refresh();

                    CardAffect.ExplodingKitten(player, gameDeck, this);
                    if (Player.IsExplosive == true)
                        return; 

                    player.HasDrawnCard = true; // set to true when player draws
                    player.IsPlayerTurn--; // removes a turn whenever the player draws a card  

                    if (player.IsPlayerTurn > 0)
                    {
                        player.HasDrawnCard = false; //reset HasDrawnCard for the next turn
                        CustomMessageBox.ShowMessage($"You have {player.IsPlayerTurn} turn(s) remaining.");
                    }
                    else
                    {
                        CustomMessageBox.ShowMessage("Your turns are over! Passing to the bot...");
                        player.HandlePlayerTurn(player, this); //go to bot turn 
                    }
                }
                else
                {
                    CustomMessageBox.ShowMessage("No more cards left in the deck!");
                }
            }
            catch (Exception ex)
            {
                CustomMessageBox.ShowMessage($"Error while drawing from the deck: {ex.Message}");
            }
        }

        private void UpdatecardsPlayedOrDrewUI()
        {
            if (cardsPlayedOrDrew.Count > 0)
            {
                Cards topCard = cardsPlayedOrDrew[cardsPlayedOrDrew.Count - 1]; // Display top card
                DiscardPileTopCard.Source = new BitmapImage(new Uri(topCard.ImagePath, UriKind.Relative));
            }
        }


        //This handles the bot logic and decision making 
        public void SimulateBotTurn()
        {
            while (bot.IsPlayerTurn > 0)
            {
                Thread.Sleep(1000); //delay to simulate bot thinking
                CustomMessageBox.ShowMessage("Bot deciding which card to play...");

                Cards botCard = ChosenBotCard(); // Bot chooses card to play


                if (botCard != null)
                {
                    if (CheckForPlayerNope(botCard))
                    {
                        BotDraw();
                        continue;
                    }

                    bot.Hand.Remove(botCard);
                    cardsPlayedOrDrew.Add(botCard);
                    UpdatecardsPlayedOrDrewUI();

                    CardAffect.ApplyEffect(bot, player, gameDeck, botCard, this, isBotTurn: true, cardsPlayedOrDrew);

                    CustomMessageBox.ShowMessage($"Bot played: {botCard.CardName}");

                    //if bot plays skip card
                    if (botCard.CardType == CardType.Skip)
                    {
                        CustomMessageBox.ShowMessage("the bot used a skip card to end its turn! doesn't draw card!");

                        //end bot turn and pass to player
                        bot.IsPlayerTurn = 1; //set player turn
                        player.HasPlayedCard = false; //reset for player to play a card
                        return;
                    }
                }

                BotDraw();

                if (Player.IsExplosive == true)
                {
                    CustomMessageBox.ShowMessage("Boom! the bot drew an exploding kitten and has no defuse card. Bot loses the game! Game Over");
                    ShowEndGameOverlay();
                    return; 
                }
            }

            // After the bot's turn, the game continues with the next player's turn
            player.HasPlayedCard = false; //reset to allow the next player to play a card
            bot.IsPlayerTurn = 1;

            // Update the hands and the UI
            PlayerHand.Items.Refresh();
            BotHandDisplay.ItemsSource = bot.Hand;
        }
        private void BotDraw()
        {
            Cards newCard = gameDeck.DrawCard();

            // Draw a card for the bot after it played a card
            bot.Hand.Add(newCard);
            CustomMessageBox.ShowMessage("Bot drew a card, Your turn!");

            CardAffect.ExplodingKitten(bot, gameDeck, this);

            bot.IsPlayerTurn--;
        }

        private bool CheckForPlayerNope(Cards botCard) //Whenever the bot plays a card then ask user if they want to negate the action card
        {
            Cards nopeCard = null;
            foreach (Cards card in player.Hand)
            {
                if (card.CardType == CardType.Nope)
                    nopeCard = card;
            }

            if (nopeCard != null)
            {
                CustomMessageBox.ShowMessage($"Bot pick: {botCard.CardName}");
                bool useNopeCard = CustomMessageBox.ShowMessageYesNo("Would like to play a nope card");

                if (useNopeCard)
                {
                    player.Hand.Remove(nopeCard);
                    cardsPlayedOrDrew.Add(nopeCard);
                    bot.Hand.Remove(botCard);
                    cardsPlayedOrDrew.Add(botCard);
                    return true;
                }
                return false;
            }
            return false;
        }

        private Cards ChosenBotCard()
        {
            // Filter out Defuse cards from the bot's hand
            List<Cards> filteredHand = new List<Cards>();

            foreach (Cards card in bot.Hand)
            {
                if (card.CardType != CardType.Defuse && card.CardType != CardType.Nope)
                {
                    filteredHand.Add(card);
                }
            }

            // Ensure that the filtered hand is not empty
            if (filteredHand.Count > 0)
            {
                Random rand = new Random();

                // Return a random card from the filtered hand
                return filteredHand[rand.Next(filteredHand.Count)];
            }
            return null;
        }




        //Handles save and load logic
        private void BtnSave_CardPlayed(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(saveLocation))
            {
                SaveFileDialog saveFileDiaog = new SaveFileDialog();
                saveFileDiaog.Filter = "CSV Files|*.csv";

                if (saveFileDiaog.ShowDialog() == true)
                {
                    saveLocation = saveFileDiaog.FileName;
                }
            }

            if (!string.IsNullOrEmpty(saveLocation))
            {
                WriteDataToDisk();
            }
        }
        private void WriteDataToDisk()
        {
            try
            {
                StringBuilder allCards = new StringBuilder();

                allCards.AppendLine("Player's Hand:");

                foreach (Cards card in player.Hand)
                {
                    allCards.AppendLine($"{card.CardName},{card.CardType},{card.ImagePath}");
                }

                allCards.AppendLine();
                allCards.AppendLine("Bot's Hand:");

                foreach (Cards card in bot.Hand)
                {
                    allCards.AppendLine($"{card.CardName},{card.CardType},{card.ImagePath}");
                }

                File.WriteAllText(saveLocation, allCards.ToString());

                CustomMessageBox.ShowMessage("Cards have BeenSaved!");
            }
            catch (Exception ex)
            {
                CustomMessageBox.ShowMessage($"Error saving data to file. \n{ex.Message}");
            }
        }


        //deals with end game overlay 
        public void ShowEndGameOverlay()
        {
            EndGameOverlay.Visibility = Visibility.Visible;
        }

        public void HideEndGameOverlay()
        {
            EndGameOverlay.Visibility = Visibility.Collapsed;
        }

        public void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainMenu = new MainWindow();
            mainMenu.Show();
            this.Close();
        }

        public void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
