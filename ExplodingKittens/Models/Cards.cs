using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplodingKittens.Models
{
    public class Cards
    {
        private CardType _cardType;
        private string _cardName;
        private string _imagePath;

        public CardType CardType
        {
            get { return _cardType; }
            set { _cardType = value; }
        }

        public string CardName
        {
            get { return _cardName; }
            set { _cardName = value; }
        }
        public string ImagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; }
        }
        public Cards(CardType cardType, string cardName, string imagePath)
        {
            CardType = cardType;
            CardName = cardName;
            ImagePath = imagePath;
        }
    }
}
