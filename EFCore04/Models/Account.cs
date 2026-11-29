using EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore04.Models
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public AccountType AccountType { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime OpenDate { get; set; }
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    }
}
