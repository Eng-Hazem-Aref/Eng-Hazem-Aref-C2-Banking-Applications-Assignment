# Banking Applications Assignment

This repository contains two .NET 10 console applications developed for the Banking Applications assignment.

## Projects

- **BankAtm** — simulates a one-day ATM session for one customer.
- **SmartLoanManagement** — collects and assesses one financing application per run.

## Requirements

- .NET 10 SDK

## Run the applications

Run each project from the repository root:

```bash
dotnet run --project BankAtm/BankAtm.csproj
```

```bash
dotnet run --project SmartLoanManagement/SmartLoanManagement.csproj
```

## Bank ATM System

The ATM starts with a balance of 15,000 EGP and cash notes consisting of 20 notes of 200 EGP and 30 notes of 100 EGP. The customer enters a PIN to access the menu. The PIN is 1234, with three attempts allowed.

The menu supports:

- Checking the account balance.
- Withdrawing cash. The program checks the requested amount against the account balance, ATM cash, withdrawal amount rules, and available banknotes. It dispenses 200 EGP notes before 100 EGP notes and tracks withdrawals against the daily limit.
- Depositing cash by entering the number of notes and then the value of each note. The ATM accepts 100 EGP and 200 EGP notes and tracks the accepted deposits and ATM cash.
- Exiting the session.

When the customer exits, the program displays the opening balance, total withdrawn, total deposited, final balance, and whether the balance increased, decreased, or stayed unchanged. Account and ATM data are kept for the current run only.

## Smart Loan Management System

The loan application program handles one customer application per run. It asks for the application date, customer details, employment information, monthly income and expenses, existing debt payments, and the requested financing amount, term, and annual interest rate.

After collecting the information, the program validates the inputs and calculates the customer's age and completed employment duration. It then:

- Calculates the customer's financial position before and after financing.
- Compares a flat-interest plan with a reducing-balance plan.
- Calculates the updated debt-to-income ratio and remaining monthly income.
- Assigns a risk level and checks the financing eligibility policies, showing the reasons if the application is rejected.
- Prints a repayment schedule for approved applications using the reducing-balance plan.

The final report includes the customer and application details, financial calculations, plan comparison, risk classification, decision, and any rejection reasons. Approved applications also include the first and final payment dates and the monthly repayment schedule.

## Input format

Enter dates as `DD/MM/YYYY`. Enter amounts and interest rates as numbers in EGP and percent, and enter the financing term in months.