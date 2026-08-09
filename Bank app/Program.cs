using System;

class BankAccount
{
    // Account information
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    // Default PIN
    private const string PIN = "3479";

    // Constructor
    public BankAccount(string accountName, string accountNumber, decimal balance)
    {
        AccountName = accountName;
        AccountNumber = accountNumber;
        Balance = balance;
    }

    // Main account program
    public void Start()
    {
        bool running = true;

        Console.WriteLine("======================================");
        Console.WriteLine("      WELCOME TO YOUR BANK ACCOUNT");
        Console.WriteLine("======================================");
        Console.WriteLine($"Welcome {AccountName} to your account.");
        Console.WriteLine();

        while (running)
        {
            // Display menu
            Console.WriteLine("What action would you like to perform?");
            Console.WriteLine();
            Console.WriteLine("1) View account balance");
            Console.WriteLine("2) Make a deposit");
            Console.WriteLine("3) Withdraw money");
            Console.WriteLine();

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            // Check whether the menu choice is valid
            if (choice != "1" && choice != "2" && choice != "3")
            {
                Console.WriteLine();
                Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
                Console.WriteLine();
                continue;
            }

            // Ask for PIN
            bool pinCorrect = CheckPin();

            // If PIN is incorrect after all attempts, close program
            if (!pinCorrect)
            {
                Console.WriteLine();
                Console.WriteLine(
                    "Password incorrect. You have been logged out of the system. " +
                    "Head to your nearest bank branch to rectify the issue."
                );

                break;
            }

            Console.WriteLine();
            Console.WriteLine("Password entered correctly.");
            Console.WriteLine();

            // Perform selected action
            if (choice == "1")
            {
                ViewBalance();
            }
            else if (choice == "2")
            {
                MakeDeposit();
            }
            else if (choice == "3")
            {
                bool withdrawalSuccessful = MakeWithdrawal();

                // If withdrawal is unsuccessful because amount is too high,
                // go back to the menu.
                if (!withdrawalSuccessful)
                {
                    Console.WriteLine();
                    Console.WriteLine("Returning to the main menu...");
                    Console.WriteLine();
                    continue;
                }
            }

            // Ask if user wants another transaction
            running = AskForAnotherTransaction();
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using your bank account.");
        Console.WriteLine("Goodbye!");
        Console.ReadKey();
    }

    // PIN validation
    private bool CheckPin()
    {
        int attemptsLeft = 3;

        while (attemptsLeft > 0)
        {
            Console.Write("Enter your PIN: ");
            string enteredPin = Console.ReadLine();

            if (enteredPin == PIN)
            {
                return true;
            }

            attemptsLeft--;

            if (attemptsLeft > 0)
            {
                Console.WriteLine();

                if (attemptsLeft == 1)
                {
                    Console.WriteLine(
                        "Incorrect password. Reenter your password and try again. " +
                        "You have 1 more trial."
                    );
                }
                else
                {
                    Console.WriteLine(
                        $"Incorrect password. Reenter your password and try again. " +
                        $"You have {attemptsLeft} more trials."
                    );
                }

                Console.WriteLine();
            }
        }

        return false;
    }

    // View account balance
    private void ViewBalance()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("          ACCOUNT BALANCE");
        Console.WriteLine("======================================");

        Console.WriteLine($"Account Name: {AccountName}");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Current Balance: ₦{Balance:N2}");

        Console.WriteLine();
        Console.WriteLine("Account balance viewed successfully.");
        Console.WriteLine();
    }

    // Deposit money
    private void MakeDeposit()
    {
        Console.Write("Enter the amount you want to deposit: ");

        string input = Console.ReadLine();

        decimal amount;

        while (!decimal.TryParse(input, out amount))
        {
            Console.WriteLine();
            Console.WriteLine("Invalid amount. Please enter numbers only.");
            Console.Write("Enter the amount you want to deposit: ");

            input = Console.ReadLine();
        }

        if (amount <= 0)
        {
            Console.WriteLine();
            Console.WriteLine("Deposit amount must be greater than zero.");
            Console.WriteLine();
            return;
        }

        Balance += amount;

        Console.WriteLine();
        Console.WriteLine("Deposit successful.");
        Console.WriteLine($"Amount deposited: ₦{amount:N2}");
        Console.WriteLine($"New account balance: ₦{Balance:N2}");
        Console.WriteLine();
    }

    // Withdraw money
    private bool MakeWithdrawal()
    {
        Console.Write("Enter the amount you want to withdraw: ");

        string input = Console.ReadLine();

        decimal amount;

        while (!decimal.TryParse(input, out amount))
        {
            Console.WriteLine();
            Console.WriteLine("Invalid amount. Please enter numbers only.");
            Console.Write("Enter the amount you want to withdraw: ");

            input = Console.ReadLine();
        }

        if (amount <= 0)
        {
            Console.WriteLine();
            Console.WriteLine("Withdrawal amount must be greater than zero.");
            Console.WriteLine();

            return false;
        }

        // Check whether user has enough money
        if (amount > Balance)
        {
            Console.WriteLine();
            Console.WriteLine(
                "Haba! You are trying to remove more than you have. " +
                "Please try something smaller."
            );
            Console.WriteLine();

            return false;
        }

        // Remove money from account
        Balance -= amount;

        Console.WriteLine();
        Console.WriteLine("Withdrawal successful.");
        Console.WriteLine($"Amount withdrawn: ₦{amount:N2}");
        Console.WriteLine($"New account balance: ₦{Balance:N2}");
        Console.WriteLine();

        return true;
    }

    // Ask whether user wants another transaction
    private bool AskForAnotherTransaction()
    {
        while (true)
        {
            Console.Write("Would you like to make another transaction? (Y/N): ");

            string answer = Console.ReadLine();

            if (answer != null)
            {
                answer = answer.Trim().ToUpper();
            }

            if (answer == "Y")
            {
                Console.WriteLine();
                return true;
            }

            if (answer == "N")
            {
                Console.WriteLine();
                return false;
            }

            Console.WriteLine();
            Console.WriteLine("Wrong input. Please enter Y or N.");
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create the bank account
        BankAccount account = new BankAccount(
            "Mr Aina Adesola",
            "1234567890",
            152346789
        );

        // Start the bank account system
        account.Start();
    }
}