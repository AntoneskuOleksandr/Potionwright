using System;
using TMPro;
using UnityEngine;

namespace PotionWright.UI
{
    public class WalletView : MonoBehaviour, IWalletView
    {
        [SerializeField] private TMP_Text balanceText;


        public void SetBalance(int balance)
        {
            balanceText.text = balance.ToString();
        }
    }
}
