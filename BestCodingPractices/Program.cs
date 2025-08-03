using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestCodingPractices
{
    internal class Program
    {
        static char[] lettersThatMakeUpWords =
        {
            'a','b',
            'c',
            'd',
            'e',
            'f',
            'g',
            'h','i','j',
            'k','l','m','n','o','p',
            'q','r','s',
            't',
            'u',
            'v',
            'w',
        };
        static void Main(string[] args)
        {
            string stringThatIsTheSameLengthAsHelloWorldButIsAllAs = "aaaaaaaaaaa";
            int initalLengthOfTheString = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length;
            for (int i = 0; i <= lettersThatMakeUpWords.Length-1; i++)
            {
                if (i == 7) // H
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(1);
                    if (IsTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length != initalLengthOfTheString))
                        throw new Exception("not same length (H)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 3) // D
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(0, initalLengthOfTheString - 1) +
                        lettersThatMakeUpWords[i];
                    if (IsNotTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length == initalLengthOfTheString))
                        throw new Exception("not same length (D)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 4) // E
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(1,1) +
                        lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(2);
                    if (IsTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length != initalLengthOfTheString))
                        throw new Exception("not same length (E)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 11) // L
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(0, 2) +
                        lettersThatMakeUpWords[i] + lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(4, 5) + lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(10);
                    if (IsNotTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length == initalLengthOfTheString)) 
                        throw new Exception("not same length (L)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 14) // O
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(0, 4) +
                        lettersThatMakeUpWords[i] + ' ' +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(7,1) + lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(8);
                    if (IsTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length != initalLengthOfTheString))
                        throw new Exception("not same length (O)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 17) // R
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(0, 8) +
                        lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(9);
                    if (IsTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length != initalLengthOfTheString))
                        throw new Exception("not same length (R)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
                if (i == 22) // W
                {
                    stringThatIsTheSameLengthAsHelloWorldButIsAllAs = stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(0, 6) +
                        lettersThatMakeUpWords[i] +
                        stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Substring(7);
                    if (IsTrue(stringThatIsTheSameLengthAsHelloWorldButIsAllAs.Length != initalLengthOfTheString))
                        throw new Exception("not same length (W)");
                    //Console.WriteLine(stringThatIsTheSameLengthAsHelloWorldButIsAllAs);
                }
            }

            foreach (char characterAtThisIndexInTheLoop in stringThatIsTheSameLengthAsHelloWorldButIsAllAs)
            {
                Console.Write(characterAtThisIndexInTheLoop);
            }
            Console.ReadKey();
        }

        public static bool IsTrue(bool thingWeAreCheckingIfItIsTrueOrNot)
        {
            if (thingWeAreCheckingIfItIsTrueOrNot == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsNotTrue(bool thingWeAreCheckingForIfItIsNotTrue)
        {
            if (IsTrue(thingWeAreCheckingForIfItIsNotTrue))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
