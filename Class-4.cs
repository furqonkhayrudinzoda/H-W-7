// using System;

// namespace Task4;
// public class BankAccount
// {
//     private int _accountId {get; set;}
//     private decimal _balance {get; set;}
//     public string _OwnerName {get; set;}
//     private bool _isFrozen {get; set;}
//     public BankAccount(int accountId, decimal balance, string OwnerName)
//     {
//         _accountId = accountId;
//         _balance = balance;
//         _OwnerName = OwnerName;
//     }
//     public void Deposit(decimal amount)
//     {
//         if (amount <= 0 )
//         {
//             Console.WriteLine("Amount must be positive!");
//             return;
//         }
//         if (_isFrozen)
//         {
//         Console.WriteLine("Account is closed!");
//         return;
//         }
//         _balance += amount;
//         Console.WriteLine("Deposit successful!");
//     }
//     public void Withdraw(decimal amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Amount must be positive!");
//             return;
//         }
//         if (_isFrozen)
//         {
//             Console.WriteLine("Account is frozen!");
//             return;
//         }
//         if (amount > _balance)
//         {
//             Console.WriteLine("Insufficient funds!");
//             return;
//         }
//         _balance -= amount;
//         Console.WriteLine("Withdraw successful!");
//     }
//     public void FreezeAccount()
//     {
//         _isFrozen = true;
//         Console.WriteLine("Account freezen!");
//     }
//     public void UnfreezeAccount()
//     {
//         _isFrozen = false;
//         Console.WriteLine("Account unfreezen!");
//     }
// }
