using System;
using System.Collections.Generic;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class TransactionService
    {

        private readonly WalletService walletService = new WalletService();

        public Transaction CreteTransaction(string from, string to, decimal amount, Wallet wallet)
        {
            var id = Guid.NewGuid().ToString();
            //return new Transaction(from, to, amount);
            var tx = new Transaction
            {
                To = to,
                From = from,
                Amout = amount,
                SenderPublicKey = wallet.PublicKey,
            };
            tx.Signature = wallet.Sign(tx.GetDataToSign());
            return tx;
        }

        public (bool isValid, string errorMessage) ValidateTransaction(Transaction transaction)
        {
            if (string.IsNullOrWhiteSpace(transaction.From)) {
                return (false, "sender adress is required");
            }
            if (string.IsNullOrWhiteSpace(transaction.To))
            {
                return (false, "recipient addres is required");
            }
            if (transaction.Amout <= 0) {
                return (false, "transaction ammoun must be greater than zero");
            }

            if (transaction.SenderPublicKey == null || transaction.SenderPublicKey.Length == 0) {
                return (false, "sender public key is required");
            }
            if (transaction.Signature == null || transaction.Signature.Length == 0) {
                return (false, "transaction signature is required");
            }
            if (!walletService.VerifySignature(transaction.GetDataToSign(), transaction.Signature, transaction.SenderPublicKey)) {
                return (false, "invalid transaction signature");
            }

            var expectedAddress = walletService.GetAddressFromPublicKey(transaction.SenderPublicKey);
            if (transaction.From != expectedAddress) {
                return (false, "Критична помилка: Публічний ключ не відповідає адресі відправника");
            }

            return (true, string.Empty);

        }



    }
}
