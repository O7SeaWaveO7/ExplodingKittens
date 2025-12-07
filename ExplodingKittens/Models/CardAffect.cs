using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using ExplodingKittens.Models;
using System.Windows.Controls;

namespace ExplodingKittens
{
    internal static class CardAffect
    {
        public static void ApplyEffect(Player player, Player opponent, Deck deck, Cards card, GameWindow gameWindow, bool isBotTurn, List<Cards> cardsPlayedOrDrew)
        {
            switch (card.CardType)
            {
                case CardType.ExplodingKitten:
                    ExplodingKitten(player, deck, gameWindow);
                    break;
                case CardType.Attack:
                    Attack(player, opponent, isBotTurn);
                    break;
                case CardType.Skip:
                    Skip(player, gameWindow);
                    break;
                case CardType.Favor:
                    Favor(player, opponent, gameWindow, isBotTurn);
                    break;
                case CardType.Nope:
                    Nope(opponent, player, card, cardsPlayedOrDrew);
                    break;
                case CardType.Shuffle:
                    Shuffle(deck);
                    break;
                case CardType.SeeTheFuture:
                    if (player.Name == "Bot")
                        return;
                    SeeTheFuture(deck, gameWindow);
                    break;
                default:
                    throw new Exception("Unknown card type");
            }
        }

        private static void Defuse(Player player, Deck deck, GameWindow gamewindow)
        {
            //check if the player's hand contains an exploding kitten card
            Cards explodingKitten = null;

            foreach (Cards card in player.Hand)
            {
                if (card.CardType == CardType.ExplodingKitten)
                {
                    explodingKitten = card;
                    break; 
                }
            }

            if (explodingKitten != null)
            {
                //find the defuse card in the player's hand
                Cards defuseCard = null;

                foreach (Cards card in player.Hand)
                {
                    if (card.CardType == CardType.Defuse)
                    {
                        defuseCard = card;
                        break; //exit loop once match is found
                    }
                }

                if (defuseCard != null)
                {
                    //remove the exploding kitten and defuse cards from the player's hand
                    player.Hand.Remove(explodingKitten);
                    deck.DiscardPile.Add(defuseCard);
                    player.Hand.Remove(defuseCard);

                    //shuffle the exploding kitten back into the deck
                    deck.InsertCardRandomly(explodingKitten);
                    gamewindow.PlayerHand.Items.Refresh();
                    CustomMessageBox.ShowMessage("You successfully defused the Exploding Kitten! It has been shuffled back into the deck. Defuse successful!!!");
                }
            }
        }

        //Exploding kittens methods
        public static void ExplodingKitten(Player player, Deck deck, GameWindow gameWindow)
        {
            Cards explodingKitten = null;

            foreach (Cards card in player.Hand)
            {
                if (card.CardType == CardType.ExplodingKitten)
                {
                    explodingKitten = card;
                    break; 
                }
            }

            if (explodingKitten != null)
            {
                Cards defuseCard = null;

                foreach (Cards card in player.Hand)
                {
                    if (card.CardType == CardType.Defuse)
                    {
                        defuseCard = card;
                        break; 
                    }
                }

                if (defuseCard != null)
                {
                    Defuse(player, deck, gameWindow);
                }

                if (defuseCard == null)
                {
                    CustomMessageBox.ShowMessage("BOOM! You drew an Exploding Kitten and have no Defuse card. You lose the game! Game Over");
                    Player.IsExplosive = true;
                    gameWindow.ShowEndGameOverlay();
                }
            }
        }

        private static void Favor(Player player, Player opponent, GameWindow gameWindow, bool isBotTurn)
        {
            if (opponent.Hand != null && opponent.Hand.Count > 0) //check if opponent has cards to give
            {
                Random random = new Random();
                int index = random.Next(opponent.Hand.Count); //get random card from opponent hand
                Cards givenCard = opponent.Hand[index];

                opponent.Hand.RemoveAt(index);
                player.Hand.Add(givenCard);

                gameWindow.PlayerHand.Items.Refresh();

                if (isBotTurn)
                    CustomMessageBox.ShowMessage($"The bot played Favor! You gave the bot: {givenCard.CardName}");
                else
                    CustomMessageBox.ShowMessage($"You played Favor! The bot gave you: {givenCard.CardName}");
            }
            else
            {
                string giverName = isBotTurn ? "You" : "The opponent";
                CustomMessageBox.ShowMessage($"{giverName} has no cards to give.");
            }
        }

        public static bool Nope(Player bot, Player player, Cards chosenCard, List<Cards> cardsPlayedOrDrew) 
        {
            //check if the bot has a nope card
            Cards nopeCard = null;

            foreach (Cards card in bot.Hand)
            {
                if (card.CardType == CardType.Nope)
                    nopeCard = card;
            }

            if (nopeCard != null)
            {
                CustomMessageBox.ShowMessage("Bot is making a decision...");

                Thread.Sleep(1000);

                List<CardType> cardsForNope = new List<CardType>
                {
                    CardType.Attack,
                    CardType.Favor,
                    CardType.SeeTheFuture,
                    CardType.Skip,
                    CardType.Shuffle
                };

                List<Cards> inPlayerHand = new List<Cards>(); //list to hold cards found in the player hand

                foreach (Cards card in player.Hand)
                {
                    foreach (CardType type in cardsForNope) //check if the card's type matches any of the types in cardsForNope 
                    {
                        if (card.CardType == type)
                        {
                            inPlayerHand.Add(card);
                            break; //exit
                        }
                    }
                }

                if (inPlayerHand.Count > 0)
                {
                    CustomMessageBox.ShowMessage("Bot played a nope card, action canceled");

                    bot.Hand.Remove(nopeCard);
                    cardsPlayedOrDrew.Add(nopeCard);

                    player.Hand.Remove(chosenCard);
                    cardsPlayedOrDrew.Add(chosenCard);

                    player.HasDrawnCard = false;
                    player.HasPlayedCard = true;
                    return true;

                }
                return false;
            }
            return false;
        }

        private static void Attack(Player player, Player opponent, bool isbotturn)
        {
            opponent.IsPlayerTurn += 1; //add an extra turn to opponent
            player.HasPlayedCard = true;

            CustomMessageBox.ShowMessage(isbotturn ?
                "the bot played an attack card! you must take 2 turns in a row!" :
                "you played an attack card! the bot must take 2 turns in a row!");
        }

        private static void Shuffle(Deck deck)
        {
            deck.ShuffleDeck();
        }

        private static List<Cards> GetTopCards(Deck gameDeck)
        {
            List<Cards> topcards = new List<Cards>();
            for (int i = 0; i < 3; i++)
            {
                topcards.Add(gameDeck.Cards[i]);
            }
            return topcards;
        }

        private static void SeeTheFuture(Deck deck, GameWindow gameWindow)
        {
            List<Cards> cards = GetTopCards(deck);

            if (cards == null || cards.Count == 0) return; //make sure the list is not empty

            gameWindow.SeeTheFutureDisplay.Children.Clear(); //clear the displayed cards 

            foreach (Cards card in cards)
            {
                Image cardImage = new Image
                {
                    Source = new BitmapImage(new Uri(card.ImagePath, UriKind.RelativeOrAbsolute)),
                    Width = 150,
                    Height = 200,
                    Margin = new Thickness(5)
                };

                gameWindow.SeeTheFutureDisplay.Children.Add(cardImage);
            }

            gameWindow.SeeTheFutureDisplay.Visibility = Visibility.Visible; //make visible

            Task.Run(() => //show cards for 5 seconds
            {
                System.Threading.Thread.Sleep(5000); 

                //hide display on the UI thread
                Application.Current.Dispatcher.Invoke(() =>
                {
                    gameWindow.SeeTheFutureDisplay.Visibility = Visibility.Collapsed;
                });
            });
        }

        public static void Skip(Player player, GameWindow gameWindow)
        {
            if (player.Name == "Player")
            {
                player.HasDrawnCard = true; //since its not supposed to draw a card mark already as drawn
                player.HasPlayedCard = true;
            }

            player.HandlePlayerTurn(player, gameWindow);
        }
    }
}
