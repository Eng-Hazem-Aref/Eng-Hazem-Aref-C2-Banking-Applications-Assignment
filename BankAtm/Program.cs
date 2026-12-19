int truePin = 1234;
bool isTrue = false;
decimal balance= 15000.00m;
decimal withdraw = 0.00m;
decimal deposit = 0.00m;
decimal dailyLimit = 10000.00m;
decimal dailyWithdrawn = 0.00m;
decimal atmBalance = 7000.00m;
decimal openingBalance = balance;
for (int i = 3; i > 0; i--)
{
    Console.Write("Enter PIN: ");
    string input = Console.ReadLine();
    int.TryParse(input, out int pin);
    if (pin == truePin)
    {
        isTrue = true;
        break;
    }
    else
    {
        Console.WriteLine($"Wrong PIN. Attempts left: {i-1}");
    }
}
int atmNote200 = 20;
int atmNote100 = 30;
while (isTrue)
{
    Console.WriteLine("1. Check Balance 2. Withdraw Cash 3. Deposit Cash 4. Exit");
    string input2 = Console.ReadLine();
    int.TryParse(input2, out int option);
    if (option == 1)
    {
        Console.WriteLine($"Your Balance Is : {balance}");
    }
    else if (option==2) {
            Console.Write("Amount to Withdraw : ");
        string input3 = Console.ReadLine();
        if(decimal.TryParse(input3, out decimal amount) && amount<=balance && amount <=5000.00m && amount >=100.00m && amount<=atmBalance && amount %100 ==0)
        {
            if (dailyWithdrawn > dailyLimit)
            {
                Console.WriteLine("Exceeded daily withdrawal limit. please try again Tomorrow.");
            }
            else
            {
                balance -= amount;
                int amount200 = (int)amount / 200;
                int amount100 = ((int)amount % 200) / 100;
                if (amount200 >=atmNote200)
                {
                    amount200 = atmNote200;
                    amount100= ((int)amount - amount200*200)/100;   
                }
                atmNote200 -= amount200;
                atmNote100 -= amount100;
                Console.WriteLine($"Take {amount200} x 200 , {amount100} X 100");
                Console.WriteLine($"Your balance is : {balance}");
                dailyWithdrawn += amount;
                atmBalance -= amount;
         
            }
        }
        else
        {
            if (amount > balance)
            {
                Console.WriteLine("Withdrawal rejected. Insufficient account balance.");
            }
            else if (amount > 5000.00m)
            {
                Console.WriteLine("Withdrawal rejected. The maximum withdrawal is 5,000 EGP.");
            }
            else if (amount < 100.00m)
            {
                Console.WriteLine("Invalid amount. Enter an amount of at least 100 EGP in multiples of 100.");
            }
            else if (amount > atmBalance)
            {
                Console.WriteLine("Withdrawal rejected. The ATM cannot dispense this amount with the available banknotes.");
            }
            else if (amount % 100 != 0)
            {
                Console.WriteLine("Invalid amount. Enter an amount in multiples of 100 EGP.");
            }
            else {
                Console.WriteLine("Wrong Input. Please Try Again.");
            }
        }


    }
    else if (option==3)
    {
        Console.Write("Enter number of notes to deposit : ");
        string input4 = Console.ReadLine();
        int.TryParse(input4, out int noteNumber);
        for (int i=1;i<=noteNumber;i++)
        {
            Console.Write($"enter note {i} value : ");
            string input5 = Console.ReadLine();
            decimal.TryParse(input5, out decimal noteValue);
            if (noteValue == 100 && noteValue+deposit<=20000.00m)
            {
                atmNote100++;
                deposit += noteValue;
                balance += noteValue;
                atmBalance += noteValue;
            }
            else if (noteValue == 200 && noteValue + deposit <= 20000.00m)
            {
                atmNote200++;
                deposit += noteValue;
                balance += noteValue;
                atmBalance += noteValue;
            }
            else {
                Console.WriteLine("Invalid note value or deposit limit exceeded.");
            }
        }

    }
    else if (option == 4)
    {
        break;
    }
    else
    {
        Console.WriteLine("Wrong Choice . Please Try Again.");
    }
}
Console.WriteLine("==== SESSION SUMMARY ====");
Console.WriteLine($"Opening balance : {openingBalance}");
Console.WriteLine($"Total withdrawn : {dailyWithdrawn}");
Console.WriteLine($"Total deposited : {deposit}");
Console.WriteLine($"Final balance   : {balance}");
if(balance < openingBalance)
{
    Console.WriteLine($"Balance status  : Decreased");

}
else if(balance > openingBalance)
{
    Console.WriteLine($"Balance status  : Increased");
}
else
{
    Console.WriteLine($"Balance status  : Unchanged");
}
