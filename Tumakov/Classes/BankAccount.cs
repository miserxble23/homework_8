using Enums;
using System;
namespace BankAccount
{
    public class BankAccount1
    {
        // Статическая переменная для генерации уникального номера счета
        private static int nextAccNumber1 = 1;
        private string accountNumber1 = "";
        private decimal balance1 = 0m;
        private AccType accountType1 = AccType.Tekushchiy;
        // Конструктор по умолчанию
        public BankAccount1()
        {
            accountNumber1 = GenerateAccountNumber1();
        }
        // Конструктор для заполнения поля баланс
        public BankAccount1(decimal balance)
        {
            accountNumber1=GenerateAccountNumber1();
            balance1 = balance;
        }
        // Конструктор для заполнения поля тип банковского счета
        public BankAccount1(AccType type)
        {
            accountNumber1 = GenerateAccountNumber1();
            accountType1 = type;
        }
        // Конструктор для заполнения баланса и типа банковского счета
        public BankAccount1(decimal balance, AccType type)
        {
            accountNumber1 = GenerateAccountNumber1();
            balance1 = balance;
            accountType1 = type;
        }
        // Метод для генерации уникального номера счета
        private string GenerateAccountNumber1()
        {
            string newNumber = nextAccNumber1.ToString();
            nextAccNumber1++;
            return newNumber;
        }
        public string GetAccountNumber1()
        {
            return accountNumber1;
        }
        public decimal GetBalance1()
        {
            return balance1;
        }
        public AccType GetAccountType1()
        {
            return accountType1;
        }
        public void Put(decimal sum)
        {
            if (sum > 0)
            {
                balance1 += sum;
                Console.WriteLine($"Счет пополнен на {sum} руб. Новый баланс: {balance1} руб.");
            }
            else
            {
                Console.WriteLine("Сумма пополнения должна быть положительной!");
            }
        }
        public void Withdraw(decimal sum)
        {
            if (sum > 0 && sum <= balance1)
            {
                balance1 -= sum;
                Console.WriteLine($"Со счета снято {sum} руб. Новый баланс: {balance1} руб.");
            }
            else if (sum <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }
        }
        // Метод для перевода денег между счетами
        public void Translate(BankAccount1 targetAccount, decimal sum)
        {
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: целевой счет не существует!");
                return;
            }
            if (sum <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть положительной!");
                return;
            }
            if (sum > balance1)
            {
                Console.WriteLine($"Недостаточно средств для перевода! Доступно: {balance1} руб., запрошено: {sum} руб.");
                return;
            }
            // Используем методы для операций вместо прямого доступа к полям
            balance1 -= sum;// Снимаем с текущего счета
            targetAccount.balance1 += sum;// Пополняем целевой счет
            Console.WriteLine($"Успешно переведено {sum} руб. со счета {accountNumber1} на счет {targetAccount.GetAccountNumber1()}");
            Console.WriteLine($"Ваш новый баланс: {balance1} руб.");
        }
    }
}
