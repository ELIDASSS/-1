using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр1
{

    public class NotEnoughMoneyException : Exception
    {
        public decimal Balance { get; }
        public decimal Amount { get; }

        public NotEnoughMoneyException(decimal balance, decimal amount)
            : base($"Недостаточно средств! Баланс: {balance}, нужно: {amount}")
        {
            Balance = balance;
            Amount = amount;
        }
    }

    public class WrongPinException : Exception
    {
        public int AttemptsLeft { get; }

        public WrongPinException(int attemptsLeft)
            : base($"Неверный PIN! Осталось попыток: {attemptsLeft}")
        {
            AttemptsLeft = attemptsLeft;
        }
    }

    public class CardBlockedException : Exception
    {
        public CardBlockedException() : base("Карта заблокирована!") { }
    }

    public class ATM
    {
        private decimal balance;
        private const int CorrectPin = 1234;
        private int attemptsLeft = 3;
        private bool isBlocked = false;

        public ATM(decimal initialBalance)
        {
            balance = initialBalance;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                throw new NotEnoughMoneyException(balance, amount);
            }

            balance -= amount;
            Console.WriteLine($"Снято: {amount}. Остаток: {balance}");
        }

        public void EnterPin(int pin)
        {
            if (isBlocked)
            {
                throw new CardBlockedException();
            }

            if (pin != CorrectPin)
            {
                attemptsLeft--;

                if (attemptsLeft <= 0)
                {
                    isBlocked = true;
                    throw new CardBlockedException();
                }

                throw new WrongPinException(attemptsLeft);
            }

            Console.WriteLine("PIN верный! Доступ разрешен.");
            attemptsLeft = 3;
        }
    }

    class Program
    {
        static void Main()
        {
            ATM atm = new ATM(500);

            Console.WriteLine("Баланс: 500");
            Console.WriteLine("Снимаем 1000...");

            try
            {
                atm.Withdraw(1000);
            }
            catch (NotEnoughMoneyException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nВвод PIN: 0000");
            try
            {
                atm.EnterPin(0000);
            }
            catch (WrongPinException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
            catch (CardBlockedException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nВвод PIN: 1111");
            try
            {
                atm.EnterPin(1111);
            }
            catch (WrongPinException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
            catch (CardBlockedException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nВвод PIN: 9999");
            try
            {
                atm.EnterPin(9999);
            }
            catch (WrongPinException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
            catch (CardBlockedException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }

}
