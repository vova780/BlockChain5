using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class WalletService
    {
        public Wallet CreateWallet(string name) {
            using (var ecdsa = System.Security.Cryptography.ECDsa.Create()) {
                var privateKey = ecdsa.ExportECPrivateKey();
                var publicKey = ecdsa.ExportSubjectPublicKeyInfo();
                var address = GetAddressFromPublicKey(publicKey);
                return new Wallet(name, address, publicKey, privateKey);
            }
        }

        public string GetAddressFromPublicKey(byte[] publicKey) {
            using (var sha256 = SHA256.Create()) {
                var hashBytes = sha256.ComputeHash(publicKey);
                var hex = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                return hex.Substring(0, 40);
            }
        }

        public bool VerifySignature(byte[] data, byte[] signature, byte[] publicKey) {
            using (var ecdsa = System.Security.Cryptography.ECDsa.Create()) {
                ecdsa.ImportSubjectPublicKeyInfo(publicKey, out _);
                return ecdsa.VerifyData(data, signature, System.Security.Cryptography.HashAlgorithmName.SHA256);
            }
        }
    }
}
