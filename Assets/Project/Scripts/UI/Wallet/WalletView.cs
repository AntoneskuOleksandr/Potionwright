using UnityEngine;
using TMPro;

namespace PotionWright.UI.Wallet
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
