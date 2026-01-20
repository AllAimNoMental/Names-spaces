using System;
using System.Collections.Generic;
using System.Text;


namespace App.Actions
{
    public class Actions
    {
        public static void UserActions()
        {
            int inputUser = int.Parse(Console.ReadLine());

            if (inputUser == 1)
            {
                Console.WriteLine("Showing main menu");
            }
            else if (inputUser == 2)
            {
                Console.WriteLine("Viewing Account");
            }
            else if (inputUser == 3)
            {
                Console.WriteLine("Updating Account");
            }
            else
            {
                Console.WriteLine("BYE");    
            }
        }
    }
}
