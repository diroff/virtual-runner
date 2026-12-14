using Reflex.Attributes;
using Services;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class WalletTextView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        [Inject] private WalletService _wallet;

        private void OnEnable()
        {
            _wallet.OnBalanceChanged += HandleBalanceChanged;
            _text.text = _wallet.Balance.ToString();
        }

        private void OnDisable()
        {
            _wallet.OnBalanceChanged -= HandleBalanceChanged;
        }

        private void HandleBalanceChanged(long previousBalance, long currentBalance)
        {
            _text.text = currentBalance.ToString();
        }
    }
}
