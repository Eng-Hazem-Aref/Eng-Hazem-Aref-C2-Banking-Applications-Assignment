Console.WriteLine("========== Enter Client Data ==========");

Console.Write("Application date (DD/MM/YYYY): ");
string applicationDateInput = Console.ReadLine();

Console.Write("Full name: ");
string fullNameInput = Console.ReadLine();

Console.Write("National ID: ");
string nationalIdInput = Console.ReadLine();

Console.Write("Email: ");
string emailInput = Console.ReadLine();

Console.Write("Date of birth (DD/MM/YYYY): ");
string dateOfBirthInput = Console.ReadLine();

Console.Write("Employment start date (DD/MM/YYYY): ");
string employmentStartDateInput = Console.ReadLine();

Console.Write("Monthly net income: ");
string monthlyNetIncomeInput = Console.ReadLine();

Console.Write("Monthly living expenses: ");
string monthlyLivingExpensesInput = Console.ReadLine();

Console.Write("Existing monthly debt payments: ");
string existingMonthlyDebtPaymentsInput = Console.ReadLine();

Console.Write("Requested financing amount: ");
string requestedFinancingAmountInput = Console.ReadLine();

Console.Write("Financing duration in months: ");
string financingDurationMonthsInput = Console.ReadLine();

Console.Write("Annual interest rate (%): ");
string annualInterestRateInput = Console.ReadLine();
applicationDateInput = applicationDateInput.Trim();
fullNameInput = fullNameInput.Trim();
nationalIdInput = nationalIdInput.Trim();
emailInput = emailInput.Trim();
dateOfBirthInput = dateOfBirthInput.Trim();
employmentStartDateInput = employmentStartDateInput.Trim();
monthlyNetIncomeInput = monthlyNetIncomeInput.Trim();
monthlyLivingExpensesInput = monthlyLivingExpensesInput.Trim();
existingMonthlyDebtPaymentsInput = existingMonthlyDebtPaymentsInput.Trim();
requestedFinancingAmountInput = requestedFinancingAmountInput.Trim();
financingDurationMonthsInput = financingDurationMonthsInput.Trim();
annualInterestRateInput = annualInterestRateInput.Trim();

fullNameInput = fullNameInput.ToLower();

string formattedFullName = "";
bool capitalizeNextLetter = true;

for (int i = 0; i < fullNameInput.Length; i++)
{
    char currentLetter = fullNameInput[i];

    if (currentLetter == ' ')
    {
        formattedFullName += currentLetter;
        capitalizeNextLetter = true;
    }
    else if (capitalizeNextLetter)
    {
        formattedFullName += char.ToUpper(currentLetter);
        capitalizeNextLetter = false;
    }
    else
    {
        formattedFullName += currentLetter;
    }
}

fullNameInput = formattedFullName;

bool applicationDateParsed =DateOnly.TryParseExact(applicationDateInput, "dd/MM/yyyy", out DateOnly applicationDate);

bool dateOfBirthParsed =DateOnly.TryParseExact(dateOfBirthInput, "dd/MM/yyyy", out DateOnly dateOfBirth);

bool employmentStartDateParsed =DateOnly.TryParseExact(employmentStartDateInput, "dd/MM/yyyy", out DateOnly employmentStartDate);

bool monthlyNetIncomeParsed = decimal.TryParse(monthlyNetIncomeInput, out decimal monthlyNetIncome);

bool monthlyLivingExpensesParsed = decimal.TryParse(monthlyLivingExpensesInput, out decimal monthlyLivingExpenses);

bool existingMonthlyDebtPaymentsParsed = decimal.TryParse( existingMonthlyDebtPaymentsInput, out decimal existingMonthlyDebtPayments);

bool requestedFinancingAmountParsed =decimal.TryParse(requestedFinancingAmountInput, out decimal requestedFinancingAmount);

bool financingDurationMonthsParsed =int.TryParse(financingDurationMonthsInput, out int financingDurationMonths);

bool annualInterestRateParsed =decimal.TryParse(annualInterestRateInput, out decimal annualInterestRate);

if (!applicationDateParsed ||
    !dateOfBirthParsed ||
    !employmentStartDateParsed ||
    !monthlyNetIncomeParsed ||
    !monthlyLivingExpensesParsed ||
    !existingMonthlyDebtPaymentsParsed ||
    !requestedFinancingAmountParsed ||
    !financingDurationMonthsParsed ||
    !annualInterestRateParsed)
{
    Console.WriteLine(
        "Invalid input format. Enter dates as DD/MM/YYYY and enter valid numbers.");
}
else
{
    bool nationalIdIsValid = nationalIdInput.Length == 14;

    for (int i = 0; i < nationalIdInput.Length; i++)
    {
        if (nationalIdInput[i] < '0' || nationalIdInput[i] > '9')
        {
            nationalIdIsValid = false;
        }
    }

    if (!nationalIdIsValid)
    {
        Console.WriteLine(
            "Error: National identification number must contain exactly 14 digits.");
    }
    else if (dateOfBirth > applicationDate)
    {
        Console.WriteLine("Error: Date of birth cannot be in the future.");
    }
    else if (employmentStartDate > applicationDate)
    {
        Console.WriteLine("Error: Employment start date cannot be in the future.");
    }
    else if (employmentStartDate < dateOfBirth)
    {
        Console.WriteLine(
            "Error: Employment start date cannot be earlier than the date of birth.");
    }
    else if (monthlyNetIncome <= 0)
    {
        Console.WriteLine("Error: Monthly net income must be greater than zero.");
    }
    else if (monthlyLivingExpenses < 0)
    {
        Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    }
    else if (existingMonthlyDebtPayments < 0)
    {
        Console.WriteLine(
            "Error: Existing monthly debt payments cannot be negative.");
    }
    else if (requestedFinancingAmount <= 0)
    {
        Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    }
    else if (financingDurationMonths <= 0)
    {
        Console.WriteLine("Error: Financing duration must be greater than zero.");
    }
    else if (annualInterestRate < 0)
    {
        Console.WriteLine("Error: Annual interest rate cannot be negative.");
    }
    else
    {
        
        int customerAgeYears = applicationDate.Year - dateOfBirth.Year;

        if (applicationDate.Month < dateOfBirth.Month ||
            (applicationDate.Month == dateOfBirth.Month &&
             applicationDate.Day < dateOfBirth.Day))
        {
            customerAgeYears--;
        }

        int employmentDurationMonths =
            (applicationDate.Year - employmentStartDate.Year) * 12
            + applicationDate.Month - employmentStartDate.Month;

        if (applicationDate.Day < employmentStartDate.Day)
        {
            employmentDurationMonths--;
        }

        string lastFourNationalIdDigits =
            nationalIdInput.Substring(nationalIdInput.Length - 4);

        string maskedNationalId =
            new string('*', nationalIdInput.Length - 4) + lastFourNationalIdDigits;

        string emailProvider =
            emailInput.Substring(emailInput.IndexOf('@') + 1);

        string customerReference =
            "LN-" + applicationDate.ToString("yyyyMMdd")
            + "-" + lastFourNationalIdDigits;

        
        decimal monthlyInterestRate =
            annualInterestRate / 100m / 12m;

        decimal annualInterestRateAsDecimal =
            annualInterestRate / 100m;

        
        decimal flatTotalInterest =
            Math.Round(
                requestedFinancingAmount *
                annualInterestRateAsDecimal *
                financingDurationMonths / 12m,
                2,
                MidpointRounding.AwayFromZero);

        decimal flatMonthlyInstallment =
            Math.Round(
                (requestedFinancingAmount + flatTotalInterest)
                / financingDurationMonths,
                2,
                MidpointRounding.AwayFromZero);

        decimal flatTotalRepayment =
            Math.Round(
                requestedFinancingAmount + flatTotalInterest,
                2,
                MidpointRounding.AwayFromZero);

        
        decimal reducingMonthlyInstallment;

        if (annualInterestRate == 0)
        {
            reducingMonthlyInstallment =
                Math.Round(
                    requestedFinancingAmount / financingDurationMonths,
                    2,
                    MidpointRounding.AwayFromZero);
        }
        else
        {
            decimal powerFactor =
                (decimal)Math.Pow(
                    (double)(1m + monthlyInterestRate),
                    financingDurationMonths);

            reducingMonthlyInstallment =
                Math.Round(
                    requestedFinancingAmount *
                    monthlyInterestRate *
                    powerFactor /
                    (powerFactor - 1m),
                    2,
                    MidpointRounding.AwayFromZero);
        }

        decimal reducingTotalInterest =
            Math.Round(
                reducingMonthlyInstallment * financingDurationMonths
                - requestedFinancingAmount,
                2,
                MidpointRounding.AwayFromZero);

        decimal reducingTotalRepayment =
            Math.Round(
                requestedFinancingAmount + reducingTotalInterest,
                2,
                MidpointRounding.AwayFromZero);

        
        decimal installmentDifference;
        if (flatMonthlyInstallment >= reducingMonthlyInstallment)
        {
            installmentDifference =
                flatMonthlyInstallment - reducingMonthlyInstallment;
        }
        else
        {
            installmentDifference =
                reducingMonthlyInstallment - flatMonthlyInstallment;
        }

        decimal interestDifference;
        if (flatTotalInterest >= reducingTotalInterest)
        {
            interestDifference = flatTotalInterest - reducingTotalInterest;
        }
        else
        {
            interestDifference = reducingTotalInterest - flatTotalInterest;
        }

        decimal repaymentDifference;
        if (flatTotalRepayment >= reducingTotalRepayment)
        {
            repaymentDifference = flatTotalRepayment - reducingTotalRepayment;
        }
        else
        {
            repaymentDifference = reducingTotalRepayment - flatTotalRepayment;
        }

        string lowerCostPlan;

        if (flatTotalRepayment < reducingTotalRepayment)
        {
            lowerCostPlan = "Flat Interest";
        }
        else if (reducingTotalRepayment < flatTotalRepayment)
        {
            lowerCostPlan = "Reducing Balance";
        }
        else
        {
            lowerCostPlan = "Both plans have the same total repayment";
        }

        
        decimal disposableIncomeBeforeFinancing =
            monthlyNetIncome
            - monthlyLivingExpenses
            - existingMonthlyDebtPayments;

        decimal currentDebtToIncomeRatio =
            existingMonthlyDebtPayments / monthlyNetIncome * 100m;

        decimal totalMonthlyDebtAfterFinancing =
            existingMonthlyDebtPayments + reducingMonthlyInstallment;

        decimal updatedDebtToIncomeRatio =
            totalMonthlyDebtAfterFinancing / monthlyNetIncome * 100m;

        decimal remainingMonthlyIncome =
            monthlyNetIncome
            - monthlyLivingExpenses
            - totalMonthlyDebtAfterFinancing;

        
        string riskLevel;

        if (updatedDebtToIncomeRatio <= 20m)
        {
            riskLevel = "Low Risk";
        }
        else if (updatedDebtToIncomeRatio <= 30m)
        {
            riskLevel = "Medium Risk";
        }
        else if (updatedDebtToIncomeRatio <= 40m)
        {
            riskLevel = "High Risk";
        }
        else
        {
            riskLevel = "Unacceptable Risk";
        }

        
        string rejectionReasons = "";

        if (customerAgeYears < 21 || customerAgeYears > 60)
        {
            rejectionReasons +=
                "- Customer age must be between 21 and 60 years."
                + Environment.NewLine;
        }

        if (monthlyNetIncome < 5000m)
        {
            rejectionReasons +=
                "- Monthly net income must be at least 5,000.00 EGP."
                + Environment.NewLine;
        }

        if (employmentDurationMonths < 6)
        {
            rejectionReasons +=
                "- Employment duration must be at least 6 completed months."
                + Environment.NewLine;
        }

        if (financingDurationMonths < 6 || financingDurationMonths > 60)
        {
            rejectionReasons +=
                "- Financing duration must be between 6 and 60 months."
                + Environment.NewLine;
        }

        if (requestedFinancingAmount > 500000m)
        {
            rejectionReasons +=
                "- Requested financing amount must not exceed 500,000.00 EGP."
                + Environment.NewLine;
        }

        if (updatedDebtToIncomeRatio > 40m)
        {
            rejectionReasons +=
                "- Updated debt-to-income ratio must not exceed 40.00%."
                + Environment.NewLine;
        }

        if (remainingMonthlyIncome < 2000m)
        {
            rejectionReasons +=
                "- Remaining monthly income must be at least 2,000.00 EGP."
                + Environment.NewLine;
        }

        bool applicationApproved = rejectionReasons == "";

        
        Console.WriteLine();
        Console.WriteLine("==============================================================");
        Console.WriteLine("       SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
        Console.WriteLine("==============================================================");

        Console.WriteLine("Customer Reference       : " + customerReference);
        Console.WriteLine("Application Date         : " + applicationDate.ToString("dd/MM/yyyy"));
        Console.WriteLine("----------------------------------------------------------------------------------------------");

        Console.WriteLine();
        Console.WriteLine("CUSTOMER PROFILE");
        Console.WriteLine("Full Name                : " + fullNameInput);
        Console.WriteLine("National ID              : " + maskedNationalId);
        Console.WriteLine("Email                    : " + emailInput);
        Console.WriteLine("Email Provider           : " + emailProvider);
        Console.WriteLine("Date of Birth            : " + dateOfBirth.ToString("dd/MM/yyyy"));
        Console.WriteLine("Age                      : " + customerAgeYears + " years");
        Console.WriteLine("Employment Start Date    : " + employmentStartDate.ToString("dd/MM/yyyy"));
        Console.WriteLine("Employment Duration      : " + employmentDurationMonths + " months");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("REQUESTED FINANCING");
        Console.WriteLine("Financing Amount         : " + requestedFinancingAmount.ToString("F2") + " EGP");
        Console.WriteLine("Financing Duration       : " + financingDurationMonths + " months");
        Console.WriteLine("Annual Interest Rate     : " + annualInterestRate.ToString("F2") + "%");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("FINANCIAL POSITION");
        Console.WriteLine("Monthly Net Income       : " + monthlyNetIncome.ToString("F2") + " EGP");
        Console.WriteLine("Monthly Living Expenses  : " + monthlyLivingExpenses.ToString("F2") + " EGP");
        Console.WriteLine("Existing Monthly Debts   : " + existingMonthlyDebtPayments.ToString("F2") + " EGP");
        Console.WriteLine("Disposable Income Before : " + disposableIncomeBeforeFinancing.ToString("F2") + " EGP");
        Console.WriteLine("Current Debt Ratio       : " + currentDebtToIncomeRatio.ToString("F2") + "%");
        Console.WriteLine("Total Monthly Debt After : " + totalMonthlyDebtAfterFinancing.ToString("F2") + " EGP");
        Console.WriteLine("Updated Debt Ratio       : " + updatedDebtToIncomeRatio.ToString("F2") + "%");
        Console.WriteLine("Remaining Monthly Income : " + remainingMonthlyIncome.ToString("F2") + " EGP");
        Console.WriteLine("----------------------------------------------------------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("FINANCING PLANS COMPARISON");
        Console.WriteLine("                         Flat Interest   Reducing Balance   Difference");
        Console.WriteLine(
            "Monthly Installment     : "
            + flatMonthlyInstallment.ToString("F2") + "          "
            + reducingMonthlyInstallment.ToString("F2") + "          "
            + installmentDifference.ToString("F2"));

        Console.WriteLine(
            "Total Interest          : "
            + flatTotalInterest.ToString("F2") + "         "
            + reducingTotalInterest.ToString("F2") + "         "
            + interestDifference.ToString("F2"));

        Console.WriteLine(
            "Total Repayment         : "
            + flatTotalRepayment.ToString("F2") + "        "
            + reducingTotalRepayment.ToString("F2") + "        "
            + repaymentDifference.ToString("F2"));

        Console.WriteLine("Lower Total Cost Plan   : " + lowerCostPlan);

        Console.WriteLine();
        Console.WriteLine("RISK AND ELIGIBILITY");
        Console.WriteLine("Risk Classification     : " + riskLevel);

        if (applicationApproved)
        {
            DateOnly firstPaymentDate = applicationDate.AddMonths(1);
            DateOnly finalPaymentDate =
                applicationDate.AddMonths(financingDurationMonths);

            Console.WriteLine("Application Decision    : APPROVED");
            Console.WriteLine("First Payment Date      : " + firstPaymentDate.ToString("dd/MM/yyyy"));
            Console.WriteLine("Final Payment Date      : " + finalPaymentDate.ToString("dd/MM/yyyy"));

            Console.WriteLine();
            Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE)");
            Console.WriteLine(
                "No.  Due Date    Opening Balance   Payment   Interest   Principal   Closing Balance");

            decimal openingBalance = requestedFinancingAmount;

            for (int monthNumber = 1;
                 monthNumber <= financingDurationMonths;
                 monthNumber++)
            {
                DateOnly dueDate = applicationDate.AddMonths(monthNumber);

                decimal monthlyInterest =
                    Math.Round(
                        openingBalance * monthlyInterestRate,
                        2,
                        MidpointRounding.AwayFromZero);

                decimal payment = reducingMonthlyInstallment;

                if (monthNumber == financingDurationMonths)
                {
                    payment = openingBalance + monthlyInterest;
                }

                decimal principalPaid =
                    Math.Round(
                        payment - monthlyInterest,
                        2,
                        MidpointRounding.AwayFromZero);

                decimal closingBalance =
                    Math.Round(
                        openingBalance - principalPaid,
                        2,
                        MidpointRounding.AwayFromZero);

                if (monthNumber == financingDurationMonths)
                {
                    closingBalance = 0m;
                }

                Console.WriteLine(
                    monthNumber.ToString()
                    + "    "
                    + dueDate.ToString("dd/MM/yyyy")
                    + "   "
                    + openingBalance.ToString("F2")
                    + "   "
                    + payment.ToString("F2")
                    + "   "
                    + monthlyInterest.ToString("F2")
                    + "   "
                    + principalPaid.ToString("F2")
                    + "   "
                    + closingBalance.ToString("F2"));

                openingBalance = closingBalance;
            }
            Console.WriteLine("==============================================================================================");
        }
        else
        {
            Console.WriteLine("Application Decision    : REJECTED");
            Console.WriteLine("Rejection Reasons:");

            Console.WriteLine(rejectionReasons);
        }
    }
}