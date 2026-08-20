using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;

namespace BlockChain_p31.Models
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime TimeStamp { get; set; }
        //public string Data { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public string Hash { get; set; } = string.Empty;
        public string PrevHash { get; set; }
        public int Nonce { get; set; }
        public double MiningDuration { get; set; }
        public int Difficulty { get; set; }

        public Block(int index, DateTime timeStamp, List<Transaction> transactions, string prevHash, int difficulty)
        {
            Index = index;
            TimeStamp = timeStamp;
            Transactions = transactions; 
            PrevHash = prevHash;
            Difficulty = difficulty;
        }
    }
}
