// Karen Villasenor
// 2/13/2026
using System;
namespace Week3Hw3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input Items to Generate Loan Repayment Schedule: \n");

            //Handling loan amount first
            Console.Write("Loan Amount: ");
            double loanAmount = Convert.ToDouble(Console.ReadLine());

            if (loanAmount < 5000 || loanAmount > 500000)
            {
                Console.WriteLine("Loan amount has to be between $5,000 and $500,000");
                return;
            }

            //Handling yearly interest rate

            Console.Write("Yearly Interest Rate (Ex: 3.0 for 3%): ");

            //converting to decimal form too
            double yearlyRate = Convert.ToDouble(Console.ReadLine()) / 100;

            //Handling years to pay loan back
            Console.Write("Years to Pay Back Loan: ");
            int years = Convert.ToInt32(Console.ReadLine());

            //Handling payments per year
            Console.Write("Payments Per Year: ");
            int paymentYear = Convert.ToInt32(Console.ReadLine());


            //Calculations
            int totalPayments = years * paymentYear;
            double periodicRate = yearlyRate / paymentYear;


            //Payment function (PMT)
            static double CalculatePayment(double pv, double r, int n)
            {
                return (pv * r) / (1 - Math.Pow(1 + r, -n));
            }

            double payment = CalculatePayment(loanAmount, periodicRate, totalPayments);

            double balance = loanAmount;

            double totalPaid = 0;
            double totalInterest = 0;

            //Date handling
            DateTime paymentDate = DateTime.Today;

            //Outputting information
            Console.WriteLine("\nTotal Payments: " + totalPayments);
            Console.WriteLine("Monthly Payments: " + payment.ToString("C"));

            Console.WriteLine("\nLoan Repayment Schedule\n");

            //Formatting
            Console.WriteLine("Payment#\tDate\t\tPayment\t\tInterest\tPrincipal\tBalance");

            Console.WriteLine($"0\t\t{paymentDate.ToShortDateString()}\t$0.00\t\t$0.00\t\t$0.00\t\t{balance.ToString("C")}");

            //More calculations 
            for (int i = 1; i <= totalPayments; i++)
            {
                double interest = balance * periodicRate;
                double principal = payment - interest;
                balance -= principal;

                if (balance < 0) balance = 0;

                totalPaid += payment;
                totalInterest += interest;

                paymentDate = paymentDate.AddMonths(12 / paymentYear);

                Console.WriteLine($"{i}\t\t{paymentDate.ToShortDateString()}\t{payment.ToString("C")}\t{interest.ToString("C")}\t{principal.ToString("C")}\t{balance.ToString("C")}");
            }

            //Outputting information
            Console.WriteLine("\nTotal Payment: " + totalPaid.ToString("C"));
            Console.WriteLine("Total Interest: " + totalInterest.ToString("C"));

    }
    }
}
