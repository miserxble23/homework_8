using System;
using System.Collections;
using System.Collections.Generic;
namespace BankApplication
{
    public class BankTransaction
    {
        public readonly DateTime TransactionDate; // readonly означает, что значение можно присвоить только в конструкторе, и после этого оно не может быть изменено
        public readonly decimal Amount;

        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
        }
    }

    public class BankAccount
    {
        private decimal balance;
        private Queue<BankTransaction> transactions = new Queue<BankTransaction>(); // Хранилище операций Queue - FIFO

        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
            Console.WriteLine($"Создан счет с начальным балансом: {balance} руб.");
        }

        public decimal Balance
        {
            get { return balance; } // get (получение) позволяет другим классам читать значение баланса.
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }

            balance += amount;

            transactions.Enqueue(new BankTransaction(amount));
            Console.WriteLine($"Пополнение: +{amount} руб. Новый баланс: {balance} руб.");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств на счете!");
                return;
            }

            balance -= amount;

            // Создаем транзакцию и добавляем в коллекцию transactions
            // Создаем новый объект транзакции с отрицательной суммой (снятие)
            BankTransaction transaction = new BankTransaction(-amount);
            // Добавляем созданную транзакцию в конец очереди.
            transactions.Enqueue(transaction);
            Console.WriteLine($"Снятие: -{amount} руб. Новый баланс: {balance} руб.");
        }
    }
}
