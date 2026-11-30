# Bank Console App

A simple console banking application written in **C# (.NET)**. It was built as a practice project to apply core C# and OOP concepts: creating accounts, depositing, withdrawing, transferring money, and viewing transaction history, all through a text menu.

## Features

- Create an account with an owner name and an initial balance
- Deposit and withdraw money (with validation)
- Transfer money between two accounts
- View an account's transaction history
- Event notifications when the balance changes or becomes low (under 100)
- Input validation: invalid input never crashes the app

## Menu

```
1. Create Account
2. Deposit
3. Withdraw
4. Transfer
5. Show Transactions
6. Exit
```

## C# Concepts Used

| Concept | Where |
|---|---|
| Enums | `AccountType`, `TransactionType` |
| Struct and operator overloading | `Money` (`+`, `-`, `<`, `>`) |
| Fields, constants, static members | `Account` (`MinBalance`, `nextId`) |
| Properties | `Account` (`Id`, `OwnerName`, `Balance`) |
| Constructors and constructor chaining | `Account` (`this(...)`) |
| Indexers | `account[i]` (transactions), `bank[id]` (accounts) |
| Nested types | `Account.Transaction` |
| Methods with `out` | `Account.TryGetBalance` |
| Delegates | `TransactionFilter` used by `GetTransactions` |
| Events (publisher/subscriber) | `BalanceChanged` and `LowBalance` in `Account` |
| Lambda expressions | Filtering transactions (`t => t.Amount > 500`) |
| Arrays | Fixed-size `Account[10]` in `Bank` |
| Collections | `List<Transaction>` |
| Type conversion | `int.TryParse` and `decimal.TryParse` for user input |
| Control flow | `while` loop and `switch` for the menu |

## Project Structure

```
Bank_Console_App/
├── Program.cs              # Menu and user interaction
├── Enums/
│   ├── AccountType.cs
│   └── TransactionType.cs
├── Models/
│   ├── Account.cs          # Publisher of the events
│   ├── Bank.cs             # Stores accounts (fixed-size array)
│   └── Money.cs
└── Services/
    ├── ConsoleLogger.cs    # Subscriber: logs balance changes
    └── AlertService.cs     # Subscriber: low balance warning
```

`Account` does not know anything about `ConsoleLogger` or `AlertService`. It only raises events, and the services subscribe to them.

## How to Run

Requirements: [.NET SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/<your-username>/Bank_Console_App.git
cd Bank_Console_App
dotnet run
```

## Possible Improvements

- Use `Money` instead of `decimal` for balances
- Save accounts to a file (JSON)
- Add unit tests
- Replace the fixed-size array with a database
