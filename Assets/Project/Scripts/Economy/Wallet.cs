using System;

namespace PotionWright.Economy
{
    public class Wallet
    {
        private int _balance;
        public int Balance => _balance;

        public event Action<int> OnBalanceChanged;

        public Wallet(int initialBalance)
        {
            if (initialBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");
            }
            _balance = initialBalance;
        }

        public void Add(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to add cannot be negative.");
            }

            if (amount == 0)
                return;

            _balance += amount;

            OnBalanceChanged?.Invoke(_balance);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to spend cannot be negative.");
            }
            if (_balance >= amount)
            {
                if (amount == 0)
                    return true;

                _balance -= amount;

                OnBalanceChanged?.Invoke(_balance);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}