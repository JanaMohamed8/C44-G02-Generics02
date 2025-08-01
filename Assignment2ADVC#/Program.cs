using System;
using System.Collections;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.ComponentModel;

namespace Assignment2ADVC_
{
    internal class Program
    {
        #region Q3 - Reversing The Queue Using Stack
        public static Stack<int> ReverseQueue(Queue<int> Queue)
        {
            Stack<int> result = new Stack<int>();
            foreach (int QueueElement in Queue)
            {
                result.Push(QueueElement);
            }
            return result;
        }
        #endregion
        #region Q5 - remove duplicate elements from an array.
        public static List<int> RemoveDuplicatedNumber(List<int> list)
        {
            list.Sort();
            List<int> UniqueList = new List<int>();
            UniqueList.Add(list[0]);
            for (int i = 1; i < list.Count; i++)
            {
                if (list[i] != list[i-1])
                    UniqueList.Add(list[i]);
            }
            return UniqueList;
        }
        #endregion
        #region Q6 - remove all odd numbers
        public static void RemoveOdd(ArrayList arrayList)
        {
          for (int i = 0; i < arrayList.Count; i++)
            {
                if ((int)arrayList[i] % 2 != 0)
                {
                    arrayList.RemoveAt(i);
                }
            }
        }
        #endregion
        #region Q8 - search for target input
        public static int searchForTargetInput(List<int> Series , int target)
        {
            Stack<int> stack = new Stack<int>();
            int count = 0;
            foreach (int number in Series)
            {
                stack.Push(number);
            }
            foreach (int number in stack)
            {
                if(number == target) count++;
            }
            return count;
        }
        #endregion
        static void Main(string[] args)
        {
            #region Q1 - search how many grater
            //1.Given an array  consists of  numbers with size N and number
            //of queries, in each query you will be given an integer X,
            //and you should print how many numbers in array that is greater than X.
            int SizeOfArray;
            bool IsParsed;
            Console.WriteLine("Please Enter Number Of Elements To store");
            do
            {
                IsParsed = int.TryParse(Console.ReadLine(), out SizeOfArray);
                if (SizeOfArray < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsed = false;
                }
            } while (!IsParsed);
            int NumberOfQuery;
            Console.WriteLine("Please Enter Number Of Query (Numbers to calculate how many numbers grater than)");
            do
            {
                IsParsed = int.TryParse(Console.ReadLine(), out NumberOfQuery);
                if (NumberOfQuery < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsed = false;
                }
            } while (!IsParsed);
            List<int> ListOfNumbers = new List<int>();
            for (int i = 0; i < SizeOfArray; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1}");
                do
                {
                    IsParsed = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsed);
                ListOfNumbers.Add(ListElement);
            }

            for (int i = 0; i < NumberOfQuery; i++)
            {
                int QueryNumber;

                Console.WriteLine($"Please Enter Query Number {i + 1}");
                do
                {
                    IsParsed = int.TryParse(Console.ReadLine(), out QueryNumber);
                } while (!IsParsed);
                int Isgrater = 0;
                foreach (int Number in ListOfNumbers)
                {
                    if (Number > QueryNumber)
                    {
                        Isgrater++;
                    }
                }
                Console.WriteLine($"Number Of Elements Grater Than {QueryNumber} is {Isgrater}");
            }

            #endregion
            #region Q2 - palindrome
            //2.Given a number N and an array of N numbers. Determine if
            //it's palindrome or not.
            int SizeOfMainList;
            bool IsParsedQ2;
            Console.WriteLine("Please Enter Number Of Elements To store");
            do
            {
                IsParsedQ2 = int.TryParse(Console.ReadLine(), out SizeOfMainList);
                if (SizeOfMainList < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ2 = false;
                }
            } while (!IsParsedQ2);
            List<int> ListOfMainNumbers = new List<int>();
            List<int> ListOfReversedNumbers = new List<int>();
            for (int i = 0; i < SizeOfMainList; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1}");
                do
                {
                    IsParsedQ2 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ2);
                ListOfMainNumbers.Add(ListElement);
                ListOfReversedNumbers.Add(ListElement);
            }
            ListOfReversedNumbers.Reverse();
            //list1.SequenceEqual(list2) compare two lists
            bool areEqual = ListOfMainNumbers.SequenceEqual(ListOfReversedNumbers);
            if (areEqual) Console.WriteLine("palindrome");
            else Console.WriteLine("Is not palindrome");
            #endregion
            #region Q3 - Reversing The Queue Using Stack
            //3.Given a Queue, implement a function to reverse the elements
            //of a queue using a stack.
            Queue<int> Queue = new Queue<int>();
            Queue.Enqueue(1);
            Queue.Enqueue(2);
            Queue.Enqueue(3);
            Stack<int> Result = ReverseQueue(Queue);
            Console.WriteLine("Queue Before Reverse");
            foreach (int QueueElement in Queue)
            {
                Console.WriteLine(QueueElement);
            }
            Console.WriteLine("Queue After Reverse By Storing It Into The Stack");
            foreach (int StackElement in Result)
            {
                Console.WriteLine(StackElement);
            }
            #endregion
            #region Q4 - parentheses is balanced using a stack
            //4. Given a Stack, implement a function to check if a string
            //of parentheses is balanced using a stack.'
            string Input;
            do
            {
                Console.WriteLine("Enter String To check Balanced Or Not");
                Input = Console.ReadLine();
            } while (System.String.IsNullOrEmpty(Input));
            Stack<char> InputStack = new Stack<char>();
            bool IsEmptyStack = false;
            for (int i = Input.Length - 1; i >= 0; i--)
            {
                if (i == Input.Length - 1)
                    InputStack.Push(Input[i]);
                else
                {
                    if (Input[i] == '{')
                    {
                        if (InputStack.Count == 0)
                        {
                            IsEmptyStack = true;
                            break;
                        }
                        else if (InputStack.Peek() == '}')
                            InputStack.Pop();
                    }
                    else if (Input[i] == '(')
                    {
                        if (InputStack.Count == 0)
                        {
                            IsEmptyStack = true;
                            break;
                        }
                        else if (InputStack.Peek() == ')')
                            InputStack.Pop();
                    }
                    else if (Input[i] == '[')
                    {
                        if (InputStack.Count == 0)
                        {
                            IsEmptyStack = true;
                            break;
                        }
                        else if (InputStack.Peek() == ']')
                            InputStack.Pop();
                    }
                    else
                    {
                        InputStack.Push(Input[i]);
                    }

                }
            }

            if (InputStack.Count == 0 && IsEmptyStack == false)
            {
                Console.WriteLine("Balanced");
            }
            else
            {
                Console.WriteLine("Not Balanced");
            }


            #endregion
            #region Q5 - remove duplicate elements from an array.
            //5. Given an array, implement a function to remove duplicate
            //elements from an array.

            int SizeOfElements;
            bool IsParsedQ5;
            Console.WriteLine("Please Enter Number Of Elements To remove duplicate elements from an array");
            do
            {
                IsParsedQ5 = int.TryParse(Console.ReadLine(), out SizeOfElements);
                if (SizeOfElements < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ5 = false;
                }
            } while (!IsParsedQ5);
            List<int> ListOfDuplicated = new List<int>();

            for (int i = 0; i < SizeOfElements; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1}");
                do
                {
                    IsParsedQ5 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ5);
                ListOfDuplicated.Add(ListElement);
            }
            List<int> UniqueList = RemoveDuplicatedNumber(ListOfDuplicated);
            Console.WriteLine("After Removing duplicate elements from an array");
            foreach (int item in UniqueList)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q6 - remove all odd numbers
            //6. Given an array list , implement a function to remove all odd numbers from it.

            int SizeOfElementsQ6;
            bool IsParsedQ6;
            Console.WriteLine("Please Enter Number Of Elements To remove all odd numbers from it");
            do
            {
                IsParsedQ6 = int.TryParse(Console.ReadLine(), out SizeOfElementsQ6);
                if (SizeOfElementsQ6 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ6 = false;
                }
            } while (!IsParsedQ6);
            ArrayList ListOfOddAndEven = new ArrayList();

            for (int i = 0; i < SizeOfElementsQ6; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1}");
                do
                {
                    IsParsedQ6 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ6);
                ListOfOddAndEven.Add(ListElement);
            }
            RemoveOdd(ListOfOddAndEven);
            Console.WriteLine("After Removing Odd elements from an array");
            foreach (int item in ListOfOddAndEven)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q7 - can hold different data types.
            //Implement a queue that can hold different data types. 
            //And insert the following data:
            //queue.Enqueue(1)
            //queue.Enqueue(“Apple”)
            //queue.Enqueue(5.28)
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            #endregion
            #region Q8 - search for target input
            //8.Create a function that pushes a series of integers onto a stack.
            //Then, search for a target integer in the stack.If the target is found,
            //print a message indicating that the target was found how many elements
            //were checked before finding the target(“Target was found successfully
            //and the count = 5”).If the target is not found, print a message
            //indicating that the target was not found(“Target was not found”).
            //Note : take the target as input from the user


            int SizeOfElementsQ8;
            bool IsParsedQ8;
            Console.WriteLine("Please Enter Number Of Elements");
            do
            {
                IsParsedQ8 = int.TryParse(Console.ReadLine(), out SizeOfElementsQ8);
                if (SizeOfElementsQ8 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ8 = false;
                }
            } while (!IsParsedQ8);
            List<int> ListOfElementsQ8 = new List<int>();

            for (int i = 0; i < SizeOfElementsQ8; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1}");
                do
                {
                    IsParsedQ8 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ8);
                ListOfElementsQ8.Add(ListElement);
            }

            int targetNumber;
            Console.WriteLine($"Please Enter Target Number");
            do
            {
                IsParsedQ8 = int.TryParse(Console.ReadLine(), out targetNumber);
            } while (!IsParsedQ8);
            int targetResult = searchForTargetInput(ListOfElementsQ8, targetNumber);
            if (targetResult == 0)
            {
                Console.WriteLine("Target was not found");
            }
            else
            {
                Console.WriteLine($"Target was found successfully and the count = {targetResult}");
            }

            #endregion
            #region Q9 - intersection of two array
            //9. Given two arrays, find their intersection. Each element
            //in the result should appear as many times as it shows in both arrays.
            int SizeOfElementsArr1, SizeOfElementsArr2;
            bool IsParsedQ9;
            Console.WriteLine("Please Enter Number Of Elements for array 1");
            do
            {
                IsParsedQ9 = int.TryParse(Console.ReadLine(), out SizeOfElementsArr1);
                if (SizeOfElementsArr1 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ9 = false;
                }
            } while (!IsParsedQ9);
            Console.WriteLine("Please Enter Number Of Elements for array 2");
            do
            {
                IsParsedQ9 = int.TryParse(Console.ReadLine(), out SizeOfElementsArr2);
                if (SizeOfElementsArr2 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ9 = false;
                }
            } while (!IsParsedQ9);


            int[] array1 = new int[SizeOfElementsArr1];
            int[] array2 = new int[SizeOfElementsArr2];

            for (int i = 0; i < SizeOfElementsArr1; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1} at array 1");
                do
                {
                    IsParsedQ9 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ9);
                array1[i] = ListElement;
            }
            for (int i = 0; i < SizeOfElementsArr2; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1} at array 2");
                do
                {
                    IsParsedQ9 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ9);
                array2[i] = ListElement;
            }
            List<int> RepeatedNums = new List<int>();
            for (int i = 0; i < SizeOfElementsArr1; i++)
            {
                for (int j = 0; j < SizeOfElementsArr2; j++)
                {
                    if (array1[i] == array2[j])
                    {
                        RepeatedNums.Add(array1[i]);
                        break;
                    }
                }
            }
            Console.WriteLine("Reapeted Nums");
            foreach (int number in RepeatedNums)
            {
                Console.Write(number);
                Console.Write(", ");
            }
            Console.WriteLine();
            #endregion
            #region Q10 - Target Sum
            //10. Given an ArrayList of integers and a target sum,
            //find if there is a contiguous sub list that sums up to the target.


            bool IsParsedQ10;

            int[] array = new int[5];
            Console.WriteLine($"Please Enter 5 Numbers at array");
            for (int i = 0; i < 5; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1} at array");
                do
                {
                    IsParsedQ10 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ10);
                array[i] = ListElement;
            }

            int targetSum;
            Console.WriteLine("Please Enter target sum");
            do
            {
                IsParsedQ10 = int.TryParse(Console.ReadLine(), out targetSum);
            } while (!IsParsedQ10);

            int startingIndex = -1, EndingIndex = -1;

            for (int i = 0; i < 5; i++)
            {
                int sum = 0;

                for (int j = i; j < 5; j++)
                {
                    sum += array[j];

                    if (sum == targetSum)
                    {
                        startingIndex = i;
                        EndingIndex = j;
                        break;
                    }
                }
                if (startingIndex != -1) break;

            }
            if (startingIndex == -1)
            {
                Console.WriteLine("Can not Find Target Sum");
            }
            else
            {
                Console.WriteLine("Numbers have target sum");
                for (int i = startingIndex; i <= EndingIndex; i++)
                {
                    Console.WriteLine(array[i]);
                }
            }
            #endregion
            #region Q11 - reverse first K elements of a queue
            //11. Given a queue reverse first K elements of a queue,
            //keeping the remaining elements in the same order 

            int SizeOfElementsArrQ11;
            bool IsParsedQ11;
            Console.WriteLine("Please Enter Number Of Elements");
            do
            {
                IsParsedQ11 = int.TryParse(Console.ReadLine(), out SizeOfElementsArrQ11);
                if (SizeOfElementsArrQ11 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ11 = false;
                }
            } while (!IsParsedQ11);
         
             List<int> ListQ11 = new List<int>();
            
            for (int i = 0; i < SizeOfElementsArrQ11; i++)
            {
                int ListElement;
                Console.WriteLine($"Please Enter Number {i + 1} at array");
                do
                {
                    IsParsedQ11 = int.TryParse(Console.ReadLine(), out ListElement);
                } while (!IsParsedQ11);
                ListQ11.Add(ListElement);
            }

            int k;
            Console.WriteLine("Please Enter range K to Reverse");
            do
            {
                IsParsedQ11 = int.TryParse(Console.ReadLine(), out k);
                if (SizeOfElementsArrQ11 < 1)
                {
                    Console.WriteLine("Please Enter Valid Number");
                    IsParsedQ11 = false;
                }
            } while (!IsParsedQ11);


            List<int> resultQ11 = new List<int>();

            // Add reversed first K elements
            resultQ11.AddRange(ListQ11.Take(k).Reverse());

            // Add the remaining elements as is
            resultQ11.AddRange(ListQ11.Skip(k));
   
            Console.WriteLine($"After reversing {k} elements in sequence");
            foreach (int item in resultQ11)
            {
                Console.WriteLine(item);
            }




            #endregion
        }
    }
}
