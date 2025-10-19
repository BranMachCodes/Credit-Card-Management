using System;

namespace Assignment7B
{
    class Program
    {
        class CreditCard
        {
            int balance =0;
            float points = 0.0f;


            public  void  charge()
            {
                Console.WriteLine("Amount to charge:");
                int amountcharged = Convert.ToInt32(Console.ReadLine());
                this.balance = this.balance + amountcharged;
                this.points = this.points + (float)(.01 * this.balance);
                this.points = (float)(Math.Floor(this.points));
            }

            public int getBalance()
            {
                return this.balance;
            }

            public float getPoints()
            {
                return this.points;
            }

            public void SeeBalance()
            {
                Console.WriteLine("Balance: " + getBalance());
                Console.WriteLine("Points: " + getPoints());
            }

            public void MakePayment()
            {
                Console.WriteLine("Amount to pay: ");
                int amountpayed = Convert.ToInt32(Console.ReadLine());
                this.balance = this.balance - amountpayed;
            }

        }
        static void Main(string[] args)
        {
           CreditCard VisaCard = new CreditCard();
            while (true)
            {
                Console.WriteLine("Would you like to:");
                Console.WriteLine("1) Charge");
                Console.WriteLine("2) Make a payment");
                Console.WriteLine("3) See current balance");
                Console.WriteLine("4) Quit");
                int userInput = Convert.ToInt32(Console.ReadLine());
                if (userInput==4)
                {
                    break;
                }
                switch (userInput)
                {
                    case 1:
                        VisaCard.charge();
                        break;

                    case 2:
                        VisaCard.MakePayment();
                        break;

                    case 3:
                        VisaCard.SeeBalance();
                        break;


                }
            }
           
                
           
        }
    }
}
