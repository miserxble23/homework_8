using System;
using Enums;
using BankAccount;
using BankApplication;
namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            Console.WriteLine("№1");
            // 1. Конструктор обыч
            Console.WriteLine("\n1. Конструктор по умолчанию:");
            var account1 = new BankAccount1();
            Console.WriteLine($"Номер счета: {account1.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account1.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account1.GetAccountType1()}");
            // 2. Конструктор с балансом
            Console.WriteLine("\n2. Конструктор с балансом:");
            var account2 = new BankAccount1(5000m);
            Console.WriteLine($"Номер счета: {account2.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account2.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account2.GetAccountType1()}");
            // 3. Конструктор с типом счета
            Console.WriteLine("\n3. Конструктор с типом счета:");
            var account3 = new BankAccount1(AccType.Sberegatelnyy);
            Console.WriteLine($"Номер счета: {account3.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account3.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account3.GetAccountType1()}");
            // 4. Конструктор с балансом и типом счета
            Console.WriteLine("\n4. Конструктор с балансом и типом счета:");
            var account4 = new BankAccount1(15000m, AccType.Depositnyy);
            Console.WriteLine($"Номер счета: {account4.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account4.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account4.GetAccountType1()}");
            // 5. Конструктор с другим типом счета
            Console.WriteLine("\n5. Конструктор с другим типом счета:");
            var account5 = new BankAccount1(AccType.Kreditnyy);
            Console.WriteLine($"Номер счета: {account5.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account5.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account5.GetAccountType1()}");
            // 6. Конструктор с нулевым балансом
            Console.WriteLine("\n6. Конструктор с нулевым балансом:");
            var account6 = new BankAccount1(0m);
            Console.WriteLine($"Номер счета: {account6.GetAccountNumber1()}");
            Console.WriteLine($"Баланс: {account6.GetBalance1()} руб.");
            Console.WriteLine($"Тип счета: {account6.GetAccountType1()}");
            // Пополнение счета
            Console.WriteLine("\nПополнение счета 1 на 2000 руб:");
            account1.Put(2000m);
            // Снятие со счета
            Console.WriteLine("\nСнятие со счета 2 1000 руб:");
            account2.Withdraw(1000m);
            // Перевод между счетами
            Console.WriteLine("\nПеревод 3000 руб со счета 4 на счет 3:");
            account4.Translate(account3, 3000m);
            Console.WriteLine($"\nИтоговый баланс счета 3: {account3.GetBalance1()} руб.");
            Console.WriteLine($"Итоговый баланс счета 4: {account4.GetBalance1()} руб.");
            // Попытка перевода недостаточных средств
            Console.WriteLine("\nПопытка перевода 50000 руб со счета 5 на счет 6:");
            account5.Translate(account6, 50000m);
            Console.WriteLine();
            // 2
            Console.WriteLine("№2");
            Console.WriteLine("=== Банковская система ===");
            var account = new BankApplication.BankAccount(1000);
            account.Deposit(500);
            account.Withdraw(200);
            account.Deposit(1000);
            //3
            Console.WriteLine("№3");
            Console.WriteLine("Не сделал");
            // DZ_1
            Console.WriteLine("DZ_1");
            Console.WriteLine("Не сделал");
        }
    }
}
