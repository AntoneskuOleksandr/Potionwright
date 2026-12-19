using PotionWright.Economy;

namespace PotionWright.UI
{
    public class WalletPresenter
    {
        private readonly Wallet _wallet;
        private readonly IWalletView _view;

        public WalletPresenter(Wallet wallet, IWalletView view)
        {
            _wallet = wallet;
            _view = view;

            _wallet.OnBalanceChanged += OnBalanceChanged;
            _view.SetBalance(_wallet.Balance);
        }

        private void OnBalanceChanged(int newBalance)
        {
            _view.SetBalance(newBalance);
        }
    }
}