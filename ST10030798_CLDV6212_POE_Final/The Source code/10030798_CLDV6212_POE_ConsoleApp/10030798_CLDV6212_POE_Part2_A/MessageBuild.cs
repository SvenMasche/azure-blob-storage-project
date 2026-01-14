//ST10030798
//Sven Masche
//CLDV6212 Part 2 A
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10030798_CLDV6212_POE_Part2_A
{
    class MessageBuild
    {
        //this method gets input and also calls other methods to validate and build queue, its basically the main method
        public async Task getInput()
        {
            //variables
            string input; //input string
            string error; //error string 

            bool quit = false; //boolean flag for quitting the program

            //while loop to keep the program in a loop, makes it easy if the user wants to repeat it
            while (!quit)
            { 
                Console.Clear(); //clearing console for better presentation
                Console.WriteLine("Please enter vaccination data in either of the following formats:"); //asking for input
                Console.WriteLine("'Id:VaccinationCenter:VaccinationDate:VaccineSerialNumber' or 'VaccineBarcode:VaccinationDate:VaccinationCenter:Id'"); //same here

                input = Console.ReadLine(); //getting the input

                Validate val = new Validate(); //initialising validation class

                error = val.checkForm(input); //method returns a string, this string may contain an error message or is null

                if (error != null) //if string is not null we know there was an error and that means we cant continue
                {
                    //give some out put including the error
                    Console.WriteLine(error + "\nPlease try again. Press any key to continue.");
                    Console.ReadKey(); //pause so that the user can read
                    Console.Clear(); //clear the output for restart
                }
                else //error is null which means there was no error message and all was valid, so we can continue with the program
                {
                    QueueBuild qb = new QueueBuild(); //initialiseing queuebuild class

                    await qb.Build(input); //runninh method to build queue

                    Console.WriteLine("Success. Press 1 to repeat, press any other key to exit)"); //assuming there was no crash, we have a success message and the oppurtunity to repeat
                    ConsoleKeyInfo keyInfo = Console.ReadKey();  //getting user input
                    Console.WriteLine(input);

                    switch (keyInfo.KeyChar) //checking that input
                    {
                        case '1': //if 1 we just loop 
                            quit = false;
                            break;
                        default: //any other key and we kill the program.
                            quit = true;
                            break;

                    }
                }

            }
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    }
}
//==================================================================================| (• ◡•)| (❍ᴥ❍ʋ)====================================================================================
