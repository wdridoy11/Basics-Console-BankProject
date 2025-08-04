class Program
{
    static void Main()
    {
        System.Console.WriteLine("******************** DDBL Bank *************************");
        System.Console.WriteLine("::Login Page::");
        string userName = null;
        string password = null;

        System.Console.Write("Enter UserName: ");
        userName = System.Console.ReadLine();

        if(userName != "")
        {
            System.Console.Write("Enter Password: ");
            password = System.Console.ReadLine();
        }

        //check username and password
        if (userName == "admin" && password == "admin")
        {
            int mainMenuChoice = -1;
            do
            {
                // show main menu
                System.Console.WriteLine("\n:::Main menu:::");
                System.Console.WriteLine("1. Customers");
                System.Console.WriteLine("2. Accounts");
                System.Console.WriteLine("3. Funds Transfer");
                System.Console.WriteLine("4. Funds Transfer Statement");
                System.Console.WriteLine("5. Account Statement");
                System.Console.WriteLine("0. Exit");

                //accept menu choice form keyboard
                System.Console.Write("Enter choose: ");
                mainMenuChoice = int.Parse(System.Console.ReadLine());

                switch (mainMenuChoice)
                {
                    case 1: CustomersMenu(); break;
                    case 2: AccountMenu();  break;
                    case 3:// Call Funds Transfer module
                        break;
                    case 4:// Call Funds Transfer Statement module
                        break;
                    case 5:// Call Account Statement module
                        break;
                }
            } while (mainMenuChoice != 0);
        }
        else
        {
            System.Console.WriteLine("Login Failed! Please check your credentials.");
        }

        System.Console.WriteLine("Thank you! Visit again");
        System.Console.ReadKey();

    }

    static void CustomersMenu()
    {
        int customersMenuChoice = -1;

        do
        {
            System.Console.WriteLine("\n:::Customers menu:::");
            System.Console.WriteLine("1. Add Customers");
            System.Console.WriteLine("2. Delete Customers");
            System.Console.WriteLine("3. Update Customers");
            System.Console.WriteLine("4. View Customers");
            System.Console.WriteLine("0. Back To Main Menu");


            System.Console.WriteLine("Enter choice: ");
            customersMenuChoice = System.Convert.ToInt32(System.Console.ReadLine());

        } while(customersMenuChoice != 0);


    }

    static void AccountMenu()
    {
        int accountMenuChoice = -1;

        do
        {
            System.Console.WriteLine("\n:::Accounts:::");
            System.Console.WriteLine("1. Add Account");
            System.Console.WriteLine("2. Delete Account");
            System.Console.WriteLine("3. Update Account");
            System.Console.WriteLine("4. View Account");
            System.Console.WriteLine("0. Back To Main Menu");

            System.Console.WriteLine("Enter choice: ");
            accountMenuChoice = System.Convert.ToInt32(System.Console.ReadLine());

        } while (accountMenuChoice != 0);
    }

}