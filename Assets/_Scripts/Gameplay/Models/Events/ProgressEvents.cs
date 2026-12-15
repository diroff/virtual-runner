using Gameplay.Mechanics.Collectables;
using Gameplay.Mechanics.PowerUps;
using UnityEngine;

namespace Gameplay.Models.Events
{
    public readonly struct CoinsCollected
    {
        public long Amount { get; }
        public CoinsCollected(long amount) => Amount = amount;
    }

    public readonly struct DistanceAdvanced
    {
        public float Meters { get; }
        public DistanceAdvanced(float meters) => Meters = meters;
    }

    public readonly struct PowerUpCollected
    {
        public PowerUpBase PowerUp { get; }
        public PowerUpCollected(PowerUpBase powerUp) => PowerUp = powerUp;
    }

    public readonly struct PlayerProjectileTargetDestroyed
    {
        public GameObject Target { get; }
        public GameObject Sender { get; }

        public PlayerProjectileTargetDestroyed(GameObject target, GameObject sender)
        {
            Target = target;
            Sender = sender;
        }
    }

    public readonly struct ShieldDamagePrevented
    {
        public float Amount { get; }
        public GameObject Sender { get; }

        public ShieldDamagePrevented(float amount, GameObject sender)
        {
            Amount = amount;
            Sender = sender;
        }
    }

    public readonly struct MagnetCoinCollected
    {
        public Coin Coin { get; }
        public GameObject Attractor { get; }

        public MagnetCoinCollected(Coin coin, GameObject attractor)
        {
            Coin = coin;
            Attractor = attractor;
        }
    }

    public readonly struct ScoreEarned
    {
        public long Amount { get; }
        public ScoreEarned(long amount) => Amount = amount;
    }
}
