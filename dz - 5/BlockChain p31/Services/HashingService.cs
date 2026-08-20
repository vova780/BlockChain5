using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class HashingService
    {
        public string ComputeHash(Block block) {
            string transactionRow = string.Concat(block.Transactions.Select(t => t.ToRowString()));

            var input = $"{block.Index}{block.TimeStamp.ToString("o")}{transactionRow}{block.PrevHash}{block.Nonce}{block.Difficulty}";
            return ComputeHash(input);
        }

        public string ComputeHash(string input) {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hashBytes = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
