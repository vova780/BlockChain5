using BlockChain_p31.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlockChain_p31.Services
{
    public class BlockChainDisplayService
    {
        public void ShowBlockChain(List<Block> chain) {

            foreach (var block in chain) {
                Console.WriteLine($"Index: {block.Index}");
                Console.WriteLine($"TimeStamp: {block.TimeStamp}");
                //Console.WriteLine($"Data: {block.Data}");
                Console.WriteLine($"Hash: {block.Hash}");
                Console.WriteLine($"Nonce: {block.Nonce}");
                Console.WriteLine($"Prev Hash: {block.PrevHash}");
                Console.WriteLine($"Diff: {block.Difficulty}");

                Console.WriteLine("Transaction");
                ShowTransactions(block.Transactions);
                Console.WriteLine(new string('-', 50));

            }
        }

        public void ShowTransactions(List<Transaction> transactions) {
            foreach (var transaction in transactions) { 
                Console.WriteLine($"Transaction ID: {transaction.Id}");
                Console.WriteLine($"From: {transaction.From}");
                Console.WriteLine($"To {transaction.To}");
                Console.WriteLine($"Ammount {transaction.Amout}");
                Console.WriteLine($"TimeStap: {transaction.TimeStamp}");
                Console.WriteLine(new string('-', 30));
            }
        }

        public void ShowValidationResult(bool isValid) {
            if (isValid) { Console.WriteLine("The blockchain is valid"); }
            else { Console.WriteLine("the blockchain is NOT VALID"); }
        
        }
    }

}