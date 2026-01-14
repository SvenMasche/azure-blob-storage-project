//ST10030798
//Sven Masche
//CLDV6212 Part 2 A
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10030798_CLDV6212_POE_Part2_A
{
    class Validate // this class contains methods for validating input
    {
        public string checkForm(string input) //this is the main method of this class for validating the user input
                                              //rather than returning a boolean to indicate validity we return a string, this way we can easily get an error message
                                              //if the string we return is null that would indicate that the input was valid. effectivly there are two outcomes a empty string
                                              //or a string with an error, this grants the same effect as a boolean but with the added bonus of recieving an error message as well
        {
            //variables
            bool val = false; //simple boolean flag, we dont even need this guy
            bool isFormat2 = false; //another one

            string[] parts = input.Split(':'); //splitting input by delimeter

            if (parts.Length != 4) //if we have any other value here it means the input was formatted incorectly
            {
                val = false; //so its false
                return "Invalid format, please ensure there are exactly 3 colons in the message"; //and we return a error message
            }
            else val = true; //other wise its valid

            if (val == true) //if valid we can continue checking for validity
            {
                //this is a little confusing
                //we're checking if the first string is a valid form of every type 
                if (checkBarcode(parts[0])) //if its a valid barcode
                {
                    isFormat2 = true; //we knoe its format 2
                }
                else if (!InvalidateID(parts[0]) || !InvalidatePass(parts[0]))//otherwise we check if its an ID or passport
                {
                    isFormat2 = false; //then we know its definitly not format 2
                }
                else //if it fails all validity checks then we just return a general error message covering the requirements of each option
                    return "Sorry ID or Barcode is null or in incorrect format: " +
                        "\nPlease ensure that if you are entering a Barcode to use 12 digits" +
                        "\nif you are entering an ID ensure that if you are entering a passport that the first character is either A, M or E and a total length of 9" +
                        "\nif you are entering a South African ID please ensure you are entering at least 13 digits with no letters";

            }

            if (isFormat2 == true) //if format 2 is true we can perform all the checks
            {
                //setting each string in the array to a variable
                string vaccinationDate = parts[1];
                string vaccinationCenter = parts[2];
                string ID = parts[3];

                if (!checkDate(vaccinationDate)) //if not valid date
                {
                    return ("Invalid or null vaccination date, please ensure correct format"); //return this error
                }
                if (!checkCentre(vaccinationCenter)) //if not valid vaccination centre 
                {
                    return ("Invalid or null vaccination centre, please ensure there are no numbers in the name"); //return this error
                }

                if (getType(ID)) // here we run a method to try guess if the user tried to enter a passport number or south african id number, if the outcome is true it was an id
                {
                    if (InvalidateID(ID)) //if invalid southafrican id
                    {
                        return "Invalid or null ID, please make sure if you are entering a south african ID that its 13 in length and only consist of numbers"; //return an error
                    }
                }
                else //if getTypeID was false then we assume the user wanted to enter a passport number 
                {
                    if (InvalidatePass(ID))// we then ckeck for the validity
                    {
                        return "Invalid or null ID, please make sure that if you are entering a passport number that its 9 in length and has either A, M or E as the first character";
                        //we return a string if invalid
                    }
                }
            }
            else //if not isFormat2 then we check for format 1
            {
                //setting all the parts to variables
                string vaccinationCenter = parts[1];
                string vaccinationDate = parts[2];
                string serialNum = parts[3];

                if (!checkCentre(vaccinationCenter))//if invalid vaccination centre
                {
                    return ("Invalid or null vaccination centre, please ensure there are no numbers in the name"); //return error message
                }
                if (!checkDate(vaccinationDate)) //if invalid vaccine date
                {
                    return ("Invalid or null vaccination date, please ensure correct format of 'DD/MM/YYYY'"); //return error message
                }
                if (!checkSerialNumber(serialNum)) //if invalid serial number
                {
                    return ("Invalid or null serial number, please ensure there are 10 digits and no letters");//return error message
                }

            }
            return null; //if we got this far then there's no error, we return a null.
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool checkDate(string str) //method to validate and check date input
        {
            if (str == null) //if input is null
            {
                return false; //its invalid
            }
            if (DateTime.TryParseExact(str, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime result)) //if input is in correct format
            {
                return true; //its valid
            }
            else //otherwise
            {

                return false; //its not valid
            }
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool getType(string input) //method to guess if user inputed a ID or a Passport
        {
            bool bID = false; //we're cheking for an ID type using bflag

            if (long.TryParse(input.ToString(), out long s)) //if the input can be parsed as a long
            {
                bID = true; //then it most likely is an ID as It only contains numbers
            }
            else //other wise its not an id and is a passport
            {
                bID = false; //set to false
            }

            return bID; //return the assumption
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool InvalidateID(string input) //checking if proposed id is in a valid format
        {
            bool bflag = false; //setting the bflag to false
            if (input.Length != 13) //just checking the length to be 13, there isnt't much else to be checked really
            {
                bflag = true; //true means it was not valid
            }
            return bflag; //return the bflag
        }
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool InvalidatePass(string input) //checking validity of proposed passport
        {
            // Check if the input has a total length of 9 characters.
            if (input.Length == 9)
            {
                // Check if the first character is 'A', 'M', or 'E'.
                char firstChar = input[0];
                if (firstChar == 'A' || firstChar == 'M' || firstChar == 'E')
                {
                    // Check if the remainder of the string consists of digits.
                    string digitsPart = input.Substring(1);
                    if (digitsPart.All(char.IsDigit)) //using system.linq
                    {
                        return false; // The input is valid.
                    }
                }
            }

            return true; // The input is invalid.
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool checkBarcode(string str) //method to check validity of barcode
        {

            if (str.Length != 12) //if string is not 12 in length
            {
                return false; //its invalid
            }

            foreach (char c in str) //otherwise we loop thorugh every character
            {
                if (!char.IsDigit(c)) //if a character is not a digit
                {
                    return false; //its invalid
                }
            }
            return true; //otherwise its all valid

        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool checkCentre(string str) //method to check if centre is valid
        {
            if (string.IsNullOrEmpty(str)) //if string is null
            {
                return false; // Return false for null or empty input.
            }

            foreach (char c in str) //therwise loop through the inut 
            {
                if (char.IsDigit(c)) //if character is a digit
                {
                    return false; // its invalid
                }
            }

            return true; //otherwise its valid
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

        public bool checkSerialNumber(string str) //method to check if serial number is valid
        {
            if (str.Length != 10) //if inut is not 10 in length
            {
                return false; //its invalid
            }

            foreach (char c in str) //otherwise we loop through the input
            {
                if (!char.IsDigit(c)) //if a character is not a digit
                {
                    return false;//its invalid
                }
            }
            return true;//otherwise its valid

        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    }
}
//==================================================================================| (• ◡•)| (❍ᴥ❍ʋ)====================================================================================

