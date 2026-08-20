using System;
using System.Collections.Generic;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Models
{
    public class Transaction
    {
        public string Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public decimal Amout { get; set; }
        public DateTime TimeStamp { get; set; }
        public byte[] SenderPublicKey { get; set; }
        public byte[] Signature { get; set; }

        public Transaction(string from, string to, decimal amout)
        {
            Id = Guid.NewGuid().ToString();
            From = from;
            To = to;
            Amout = amout;
            TimeStamp = DateTime.UtcNow;
        }

        public Transaction() { 
        
        }

        public string ToRowString() {
            //var signatureHex = Signature != null ? Convert.ToHexString(Signature) : "null";
            return $"{Id}\t{From}\t{Amout}\t{TimeStamp}";
        }

        public byte[] GetDataToSign() {
            var data = ToRowString();
            return Encoding.UTF8.GetBytes(data);
        }
    }
}
