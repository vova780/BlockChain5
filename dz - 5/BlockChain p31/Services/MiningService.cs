using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class MiningService
    {
        private readonly HashingService _hashingService;

        public MiningService (HashingService hashingService)
        {
            _hashingService = hashingService;
        }

        public long MineBlock(Block block, int difficiulty)
        {
            string target = new string('0', difficiulty);
            var startTime = Stopwatch.StartNew();
            while (block.Hash.StartsWith(target) != true)
            {
                block.Nonce++;
                block.Hash = _hashingService.ComputeHash(block);

                if (block.Nonce % 100000 == 0) {
                    Console.Write(",");
                }
            }
            startTime.Stop();
            block.MiningDuration = startTime.ElapsedMilliseconds;
            Console.WriteLine(startTime.ElapsedMilliseconds);
            return block.Nonce;
        }
    }
}
