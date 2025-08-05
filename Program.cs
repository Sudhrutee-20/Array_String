using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_String
{
    internal class Program
    {
            static void Main()
            {

                string[] inputArray = Console.ReadLine().Split(' ');
                int[] array = Array.ConvertAll(inputArray, int.Parse);
                int rotationPositions = int.Parse(Console.ReadLine());


                int[] rotatedArray = RotateArray(array, rotationPositions);

                // Concatenate the rotated array into a single string
                string concatenatedString = string.Join(",", rotatedArray);

                // Reverse the concatenated string
                string reversedString = new string(concatenatedString.Reverse().ToArray());

                // Count occurrences of each digit in the reversed string
                Dictionary<char, int> digitCounts = CountDigits(reversedString);

                // Output results
                Console.WriteLine("Rotated Array: [" + string.Join(", ", rotatedArray) + "]");
                Console.WriteLine("Concatenated String: \"" + concatenatedString + "\"");
                Console.WriteLine("Reversed String: \"" + reversedString + "\"");
                Console.Write("Digit Counts: "
                + string.Join(", ", digitCounts.Select(kv => $"{kv.Key}:{kv.Value}")));
            }

            static int[] RotateArray(int[] array, int positions)
            {
                int n = array.Length;
                int[] rotated = new int[n];
                for (int i = 0; i < n; i++)
                {
                    rotated[(i + positions) % n] = array[i];
                }
                return rotated;
            }

            static Dictionary<char, int> CountDigits(string input)
            {
                Dictionary<char, int> digitCounts = new Dictionary<char, int>();
                foreach (char c in input)
                {
                    if (char.IsDigit(c))
                    {
                        if (!digitCounts.ContainsKey(c))
                            digitCounts[c] = 0;
                        digitCounts[c]++;
                    }
                }
                return digitCounts;
            }
        }
    }
 
