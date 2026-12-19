using System;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class WalletView : MonoBehaviour, IWalletView
    {
        [SerializeField] private TMP_Text balanceText;

        private void Awake()
        {
            if(balanceText == null)
            {
                throw new InvalidOperationException("Balance text reference is not set in the inspector.");
            }
        }

        public void SetBalance(int balance)
        {
            balanceText.text = balance.ToString();
        }
    }
}
