using BlockChain_p31.Services;
using BlockChain_p31.Models;

var blockChainService = new BlockChainService();
var blockChainDisplayService = new BlockChainDisplayService();

List<Transaction> transactions = new List<Transaction>();

var walletService = new WalletService();
var transactionService = new TransactionService();

var aliceWallet = walletService.CreateWallet("Alice");
var bobWallet = walletService.CreateWallet("Bob");

bool IsDz = true;

if (IsDz)
{
    Console.WriteLine("Рівень 1. Атака Крадіжка особистості");
    try
    {
        var identityTheftTx = new Transaction
        {
            Id = Guid.NewGuid().ToString(),
            From = aliceWallet.Address,
            To = bobWallet.Address,
            Amout = 500,
            TimeStamp = DateTime.UtcNow,
            SenderPublicKey = bobWallet.PublicKey
        };
        identityTheftTx.Signature = bobWallet.Sign(identityTheftTx.GetDataToSign());

        blockChainService.AddBlock(new List<Transaction> { identityTheftTx });

        Console.WriteLine("НЕБЕЗПЕКА: атаку не відбито, транзакція потрапила в блокчейн");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Атаку відбито: {ex.Message}");
    }
    Console.WriteLine(new string('=', 50));

    Console.WriteLine("Рівень 2. Захист від підміни ключа (Spoofing Attack)");
    try
    {
        var hackerWallet = walletService.CreateWallet("Hacker");
        var spoofingTx = new Transaction
        {
            Id = Guid.NewGuid().ToString(),
            From = aliceWallet.Address,
            To = hackerWallet.Address,
            Amout = 1000,
            TimeStamp = DateTime.UtcNow,
            SenderPublicKey = hackerWallet.PublicKey
        };
        spoofingTx.Signature = hackerWallet.Sign(spoofingTx.GetDataToSign());

        blockChainService.AddBlock(new List<Transaction> { spoofingTx });

        Console.WriteLine("НЕБЕЗПЕКА: Spoofing-атаку не відбито");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Spoofing-атаку заблоковано: {ex.Message}");
    }
    Console.WriteLine(new string('=', 50));
}

while (true)
{
    /*
    blockChainService.AddBlock("Alice send Bob 100 Coins");
    blockChainService.AddBlock("Bob send Marta 50 Coins");

    blockChainDisplayService.ShowBlockChain(blockChainService.Chain);
    blockChainDisplayService.ShowValidationResult(blockChainService.isValid());
    */

    Console.WriteLine("Menu");
    Console.WriteLine("1. Add Block");
    Console.WriteLine("2. Show BlockChain");
    Console.WriteLine("3. Validate BlockChain");
    Console.WriteLine("4. Change Diff ++");
    Console.WriteLine("5. Change Diff --");
    Console.WriteLine("6. Add Transaction Alice Send bob 100");
    Console.WriteLine("7. Show Transactions Buffer");
    Console.WriteLine("8. Exit");

    var select = Console.ReadLine();
    Console.Clear();

    switch (select)
    {
        case "1":
            Console.WriteLine("block aded");
            //var data = Console.ReadLine();
            blockChainService.AddBlock(transactions);
            transactions.Clear();
            break;

        case "2":
            blockChainDisplayService.ShowBlockChain(blockChainService.Chain);
            break;

        case "3":
            blockChainDisplayService.ShowValidationResult(blockChainService.isValid());
            break;

        case "4":
            blockChainService.Difficulty++;
            Console.WriteLine($"Diff - {blockChainService.Difficulty}");
            break;

        case "5":
            if (blockChainService.Difficulty > 1)
            {
                blockChainService.Difficulty--;
                Console.WriteLine($"Diff - {blockChainService.Difficulty}");
            }
            else
            {
                Console.WriteLine("Diff == 0");
            }
            break;


        case "6":
            //transactions.Add(new Transaction("Alice", "Bob", 100));
            var newTransaction = transactionService.CreteTransaction(aliceWallet.Address, bobWallet.Address, 100, aliceWallet);
            transactions.Add(newTransaction);
            break;

        case "7":
            blockChainDisplayService.ShowTransactions(transactions);
            break;

        case "8":
            Environment.Exit(0);
            break;

        default:
            Console.WriteLine("invalid");
            break;
    }
}