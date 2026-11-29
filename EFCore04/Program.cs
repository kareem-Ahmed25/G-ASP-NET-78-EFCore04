using EFCore04.Data;
using EFCore04.Enums;
using EFCore04.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore04
{
    internal class Program
    {
        static void ShowInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Keeps asking until the user types a valid whole number
        static int ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int number))
                    return number;

                ShowError("  Please enter a valid number.");
            }
        }

        // Keeps asking until the user types something (not empty)
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                ShowError("  This field cannot be empty.");
            }
        }


        static void AddCustomer(AppDbContext context)
        {
            Console.WriteLine("--- Add New Customer ---");

            string fullName = ReadText("Full Name      : ");

            string nationalId;
            while (true)
            {
                nationalId = ReadText("National ID     : ");

                if (!nationalId.All(char.IsDigit) || nationalId.Length < 8 || nationalId.Length > 20)
                    ShowError("  National ID must be digits only (8 to 20 digits).");
                else if (context.Customers.Any(c => c.NationalId == nationalId))
                    ShowError("  A customer with this National ID already exists.");
                else
                    break;
            }

            DateTime dateOfBirth;
            while (true)
            {
                string dobText = ReadText("Date of Birth  : (yyyy-MM-dd) ");

                if (!DateTime.TryParse(dobText, out dateOfBirth))
                    ShowError("  Invalid date. Use the format yyyy-MM-dd (example: 2000-01-25).");
                else if (dateOfBirth > DateTime.Today)
                    ShowError("  Date of birth cannot be in the future.");
                else if (dateOfBirth.Year < 1900)
                    ShowError("  Date of birth is too old.");
                else
                    break;
            }

            string email;
            while (true)
            {
                email = ReadText("Email          : ");

                if (email.Contains("@") && email.Contains(".") && !email.Contains(" "))
                    break;

                ShowError("  Invalid email (example: name@mail.com).");
            }

            string phone;
            while (true)
            {
                phone = ReadText("Phone          : ");

                if (phone.All(char.IsDigit) && phone.Length >= 10 && phone.Length <= 15)
                    break;

                ShowError("  Phone must be digits only (10 to 15 digits).");
            }

            string address = ReadText("Address        : ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("    1) Individual");
            Console.WriteLine("    2) Business");
            CustomerType customerType;
            while (true)
            {
                int typeChoice = ReadNumber("  Choice: ");

                if (typeChoice == 1)
                {
                    customerType = CustomerType.Individual;
                    break;
                }
                else if (typeChoice == 2)
                {
                    customerType = CustomerType.Business;
                    break;
                }

                ShowError("  Please choose 1 or 2.");
            }

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine();
            ShowSuccess($"Customer created successfully. CustomerId = {customer.Id}");
        }

        static void OpenAccount(AppDbContext context)
        {
            Console.WriteLine("--- Open New Account ---");

            int accountNumber;
            while (true)
            {
                accountNumber = ReadNumber("Account Number : ");

                if (accountNumber > 0)
                    break;

                ShowError("  Account number must be a positive number.");
            }
            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");
            AccountType accountType;
            while (true)
            {
                int typeChoice = ReadNumber("  Choice: ");

                if (typeChoice == 1) { accountType = AccountType.Savings; break; }
                else if (typeChoice == 2) { accountType = AccountType.Current; break; }
                else if (typeChoice == 3) { accountType = AccountType.Business; break; }

                ShowError("  Please choose 1, 2 or 3.");
            }

            string branchCode = ReadText("Branch Code    : ").ToUpper();
            int customerId = ReadNumber("Customer Id    : ");

            // Ownership role
            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");
            OwnershipType role;
            while (true)
            {
                int roleChoice = ReadNumber("  Choice: ");

                if (roleChoice == 1) { role = OwnershipType.Primary; break; }
                else if (roleChoice == 2) { role = OwnershipType.CoHolder; break; }

                ShowError("  Please choose 1 or 2.");
            }

            // Verify the branch and the customer exist
            ShowInfo($"Validating branch '{branchCode}' and customer #{customerId}...");

            var branch = context.Branches.Find(branchCode);
            if (branch == null)
            {
                ShowError($"Branch '{branchCode}' does not exist.");
                return;
            }

            var customer = context.Customers.Find(customerId);
            if (customer == null)
            {
                ShowError($"Customer #{customerId} does not exist.");
                return;
            }

            // Is this a new account or an existing one (joint account)?
            var account = context.Accounts.Find(accountNumber);

            if (account == null)
            {
                // New account: it must start with a Primary owner
                if (role != OwnershipType.Primary)
                {
                    ShowError("A new account must start with a Primary owner.");
                    return;
                }

                account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0,
                    OpenDate = DateTime.Today,
                    BranchCode = branchCode
                };
                context.Accounts.Add(account);
            }
            else
            {
                // Existing account: only allowed to add a CoHolder (joint account)
                if (account.BranchCode != branchCode)
                {
                    ShowError($"Account '{accountNumber}' already exists in another branch.");
                    return;
                }

                if (role == OwnershipType.Primary)
                {
                    ShowError($"Account '{accountNumber}' already exists. Choose CoHolder to add a joint holder.");
                    return;
                }
            }

            // Make sure this customer is not already linked to this account
            bool alreadyLinked = context.CustomerAccounts
                .Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);

            if (alreadyLinked)
            {
                ShowError($"Customer #{customerId} is already linked to account '{accountNumber}'.");
                return;
            }

            // Create the link between the customer and the account
            var link = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            };
            context.CustomerAccounts.Add(link);

            context.SaveChanges();

            ShowSuccess($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
        }

        static void UpdateAccountStatus(AppDbContext context)
        {
            Console.WriteLine("--- Update Account Status ---");

            int accountNumber = ReadNumber("Account Number : ");
            int customerId = ReadNumber("Customer Id    : ");

            // Find the link between this customer and this account
            var link = context.CustomerAccounts.Find(customerId, accountNumber);

            if (link == null)
            {
                ShowError($"Customer #{customerId} is not linked to account '{accountNumber}'.");
                return;
            }

            Console.WriteLine("New Status:");
            Console.WriteLine("    1) Active");
            Console.WriteLine("    2) Closed");
            AccountStatus newStatus;
            while (true)
            {
                int statusChoice = ReadNumber("  Choice: ");

                if (statusChoice == 1) { newStatus = AccountStatus.Active; break; }
                else if (statusChoice == 2) { newStatus = AccountStatus.Closed; break; }

                ShowError("  Please choose 1 or 2.");
            }

            if (link.AccountStatus == newStatus)
            {
                ShowInfo($"The status is already {newStatus}. Nothing changed.");
                return;
            }

            link.AccountStatus = newStatus;
            context.SaveChanges();

            ShowSuccess($"Status updated to {newStatus}.");
        }

        static void RemoveAccount(AppDbContext context)
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            int accountNumber = ReadNumber("Account Number : ");
            int customerId = ReadNumber("Customer Id    : ");

            // Find the link between this customer and this account
            var link = context.CustomerAccounts.Find(customerId, accountNumber);

            if (link == null)
            {
                ShowError($"Customer #{customerId} is not linked to account '{accountNumber}'.");
                return;
            }

            // Delete the link
            context.CustomerAccounts.Remove(link);

            // Does anyone else still own this account?
            bool hasOtherOwners = context.CustomerAccounts
                .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);

            bool accountRemoved = false;

            if (!hasOtherOwners)
            {
                // That was the last owner, so remove the account itself
                var account = context.Accounts.Find(accountNumber);
                if (account != null)
                {
                    context.Accounts.Remove(account);
                    accountRemoved = true;
                }
            }

            context.SaveChanges();

            Console.WriteLine();
            ShowSuccess("Ownership link deleted.");

            if (accountRemoved)
                ShowInfo($"That was the last owner - account '{accountNumber}' was also removed.");
        }

        static void ListCustomers(AppDbContext context)
        {
            Console.WriteLine("--- All Customers ---");
            Console.WriteLine();

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            if (customers.Count == 0)
            {
                ShowInfo("  No customers found.");
                return;
            }

            foreach (var customer in customers)
            {
                Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("      (no accounts)");
                    continue;
                }

                foreach (var link in customer.CustomerAccounts)
                {
                    var account = link.Account;

                    Console.WriteLine(
                        $"      {account.AccountNumber,-10} " +
                        $"{account.AccountType,-9} " +
                        $"Balance: {account.CurrentBalance,12:N2}  " +
                        $"{link.OwnershipType,-9} " +
                        $"{link.AccountStatus,-7} " +
                        $"@ {account.Branch.Name}");
                }
            }
        }
        static void Main(string[] args)
        {
            using var context = new AppDbContext();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    National Bank - Management");
                Console.WriteLine("========================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("----------------------------------------");
                Console.Write("  Enter choice: ");
                string choice = Console.ReadLine();
                Console.Clear();
                if (choice == "1")
                    AddCustomer(context);
                else if (choice == "2")
                    OpenAccount(context);
                else if (choice == "3")
                    UpdateAccountStatus(context);
                else if (choice == "4")
                    RemoveAccount(context);
                else if (choice == "5")
                    ListCustomers(context);
                else if (choice == "0")
                    break; // leaves the loop, then the context is disposed
                else
                    ShowError("Invalid choice. Please enter a number from 0 to 5.");

                Console.WriteLine();
                Console.Write("Press any key to return to the menu...");
                Console.ReadKey();

            }
        

        }
    }
}
