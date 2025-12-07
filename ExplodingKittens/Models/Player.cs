using System;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Xml.Linq;

namespace ExplodingKittens.Models
{
    internal class Player
    {
        private string _name;
        private ObservableCollection<Cards> discarded_;  // Change List to ObservableCollection
        private static bool isExplosive_;
        private ObservableCollection<Cards> hand_;        // Change List to ObservableCollection
        private bool _hasDrawnCard;
        private bool _hasPlayedCard;
        private int _isPlayerTurn;

        // Initialize the player 
        public Player(string name_)
        {
            _name = name_;
            IsExplosive = false;
            Discarded = new ObservableCollection<Cards>();   // Initialize as ObservableCollection
            Hand = new ObservableCollection<Cards>();         // Initialize as ObservableCollection
                                                              // SkipTurn = false;
            IsPlayerTurn = 1;
            HasDrawnCard = false;
            HasPlayedCard = false;
        }

        // Properties 
        public string Name { get => _name; }
        public  static bool IsExplosive { get => isExplosive_; set => isExplosive_ = value; }
        public ObservableCollection<Cards> Hand { get => hand_; set => hand_ = value; }
        public ObservableCollection<Cards> Discarded { get => discarded_; set => discarded_ = value; }
        public bool HasDrawnCard { get => _hasDrawnCard; set => _hasDrawnCard = value; }
        public bool HasPlayedCard { get => _hasPlayedCard; set => _hasPlayedCard = value; }
        public int IsPlayerTurn { get => _isPlayerTurn; set => _isPlayerTurn = value; }

        public void DrawCard(Deck deck)
        {
            Cards drawnCard = deck.DrawCard();
            Hand.Add(drawnCard);  // This will automatically update the UI if it's bound
        }

        public void DiscardCard(Cards card)
        {
            if (Hand.Contains(card))
            {
                Discarded.Add(card);
                Hand.Remove(card);
            }
            else
            {
                throw new Exception("Error, the card doesn't exist in player's hand");
            }

        }
        public void HandlePlayerTurn(Player currentPlayer, GameWindow window)
        {
            // If the player has drawn a card, pass control to the bot
            if (currentPlayer.HasDrawnCard || currentPlayer.IsPlayerTurn <= 0)
            {
                currentPlayer.HasDrawnCard = false; // Reset for next player's turn
                currentPlayer.IsPlayerTurn = 1;
                window.SimulateBotTurn(); // Start the bot's turn
            }
            
        }
        public static void InitializeCards(Deck gameDeck, Player player, Player bot, int numberDistributedCards) //distribute cards
        {
            List<Cards> defuseCards = new List<Cards>();
            List<Cards> explodingKittenCards = new List<Cards>();

            // Separate defuse cards and exploding kitten cards from the deck
            foreach (Cards card in gameDeck.Cards)
            {
                if (card.CardType == CardType.Defuse)
                    defuseCards.Add(card);
                else if (card.CardType == CardType.ExplodingKitten)
                    explodingKittenCards.Add(card);
            }

            // Remove defuse and exploding kitten cards from the deck for the time being
            List<Cards> filteredCards = new List<Cards>();
            foreach (Cards card in gameDeck.Cards)
            {
                if (card.CardType != CardType.Defuse && card.CardType != CardType.ExplodingKitten)
                {
                    filteredCards.Add(card);
                }
            }
            gameDeck.Cards = filteredCards;

            // Distribute 1 Defuse card to each player (if available)
            if (defuseCards.Count >= 2)
            {
                player.Hand.Add(defuseCards[0]);
                bot.Hand.Add(defuseCards[1]);
            }

            // Now distribute 4 additional cards to each player from the remaining deck
            for (int i = 0; i < 4; i++)  // 4 remaining cards for each player
            {
                if (gameDeck.Cards.Count > 0)
                {
                    player.Hand.Add(gameDeck.DrawCard());
                }
                if (gameDeck.Cards.Count > 0)
                {
                    bot.Hand.Add(gameDeck.DrawCard());
                }
            }

            // Add the Exploding Kitten cards and Defuse cards back to the deck randomly
            foreach (Cards card in explodingKittenCards)
            {
                gameDeck.InsertCardRandomly(card);
            }
            foreach (Cards card in defuseCards)
            {
                gameDeck.InsertCardRandomly(card);
            }
        }
    }
}
