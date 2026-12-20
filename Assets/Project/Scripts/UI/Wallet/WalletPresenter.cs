using PotionWright.Economy;
using System;

namespace PotionWright.UI
{
    public class WalletPresenter : IDisposable
    {
        private readonly Wallet _wallet;
        private readonly IWalletView _view;

        public WalletPresenter(Wallet wallet, IWalletView view)
        {
            _wallet = wallet;
            _view = view;
        }

        public void Initialize()
        {
            _wallet.OnBalanceChanged += OnBalanceChanged;
            _view.SetBalance(_wallet.Balance);
        }

        private void OnBalanceChanged(int newBalance)
        {
            _view.SetBalance(newBalance);
        }

        public void Dispose()
        {
            _wallet.OnBalanceChanged -= OnBalanceChanged;
        }
    }
}