using System;
using UnityEngine;
using Gameplay.Mechanics.Collectables;

namespace Gameplay.Components.Interaction
{
    public class CoinCollector : MonoBehaviour
    {
        public event Action<Coin> OnCoinCollected;
        public event Action<Coin, GameObject> OnCoinCollectedFrom;

        public void Collect(Coin coin) => Collect(coin, gameObject);

        public void Collect(Coin coin, GameObject origin)
        {
            if (coin == null)
                return;

            OnCoinCollectedFrom?.Invoke(coin, origin);
            OnCoinCollected?.Invoke(coin);
        }
    }
}