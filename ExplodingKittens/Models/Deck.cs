using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKittens.Models
{
    internal class Deck
    {
        private Random _random = new Random();
        private List<Cards> _cards;
        private List<Cards> _discardPile;

        public List<Cards> Cards
        {
            get { return _cards; }
            set { _cards = value; }
        }

        public List<Cards> DiscardPile
        {
            get { return _discardPile; }
            set { _discardPile = value; }
        }

        public Random Random
        {
            get{ return _random; }
            set{ _random = value; }
        }

        // Constructor
        public Deck()
        {
            Random = new Random();
            Cards = new List<Cards>();
            DiscardPile = new List<Cards>();

            InitializeDeck(); 
            ShuffleDeck(); 
        }

        //method to draw card from the draw pile
        public Cards DrawCard()
        {
            if (Cards.Count > 0)
            {
                Cards card = Cards[0];
                DiscardPile.Add(card);
                Cards.RemoveAt(0);
                return card;
            }
            else
                throw new Exception("Error, there no cards left in the draw pile");
        }

        //shuffle deck will place all cards in random locatiom
        public void ShuffleDeck()
        {
            Random r = new Random();
            int randomIndex;

            for (int i = 0; i < Cards.Count; i++)
            {
                randomIndex = r.Next(i, Cards.Count);

                Cards temp = Cards[i];
                Cards[i] = Cards[randomIndex];
                Cards[randomIndex] = temp;
            }
        }

        public void InsertCardRandomly(Cards card) //insert card in random location
        {
            Random r = new Random();
            int cardPosition = Random.Next(0, Cards.Count + 1);
            Cards.Insert(cardPosition, card); 
        }

        private void InitializeDeck()
        {
            int favorCardCount = 10;
            int seeTheFutureCardCount = 10;
            int nopeCardCount = 10;
            int shuffleCardCount = 10;
            int explodingKittenCardCount = 1;
            int skipCardCount = 10;
            int attackCardCount = 10;
            int defuseCardCount = 6;

            //add cards 
            AddCards(CardType.Skip, "Skip", "Images/Skip-Crab-Walk-with-Some-Crabs.jpg", skipCardCount);
            AddCards(CardType.Attack, "Attack", "Images/Attack-Torture-Bunnies - Copy.jpg", attackCardCount);
            AddCards(CardType.Defuse, "Defuse", "Images/Defuse-Via-Turning-Into-Tuna.jpg", defuseCardCount);
            AddCards(CardType.Favor, "Favor", "Images/Favor-Get-Enslaved-by-Party-Squirrels.jpg", favorCardCount);
            AddCards(CardType.SeeTheFuture, "See The Future", "Images/See-the-Future-Deploy-the-Special-Ops-Bunnies.jpg", seeTheFutureCardCount);
            AddCards(CardType.Nope, "Nope", "Images/Nope-A-Jackanope-Bounds-into-the-Room.jpg", nopeCardCount);
            AddCards(CardType.ExplodingKitten, "Exploding Kitten", "Images/Exploding-Kitten-Nuclear-Bombs.jpg", explodingKittenCardCount);
            AddCards(CardType.Shuffle, "Shuffle", "Images/Shuffle-A-Plague-of-Bat-Farts.jpg", shuffleCardCount);

            ShuffleDeck();
        }

        private void AddCards(CardType type, string name, string imagePath, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Cards.Add(new Cards(type, name, imagePath));
            }
        }
    }
}
