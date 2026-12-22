using System;
using System.Diagnostics;
using System.Threading;
using System.IO; 


// Main execution for the program: 


class Program
{


    public static void Main(string[] args)

    {
        // data is stored in the path:
        string path = "data/dna.100MB";
        // pattern you want to look for:
        string pattern = "ATG";
        Stopwatch stopWatch = new Stopwatch();
      


        int patternMatches = BruteForceMatch(path, pattern);
        Console.WriteLine($"The pattern we are looking for is {pattern}");

        stopWatch.Start();
      
  
        var seconds = stopWatch.ElapsedMilliseconds / 1000; 
        Console.WriteLine($"Brute force ran in {seconds} seconds");
        Console.WriteLine($"Found {patternMatches} in the dataset");

        stopWatch.Stop(); 




    }




    // ---- Brute Force ----

    /* Brute force string matching algorithm:
     * Input: Array T[0..n-1] of n characters representing text (or dataset),
     *        Array P[0..m-1] of m characters representing a pattern
     * 
     * Output: The index of the first character in the text that starts a matching 
     *         substring or -1 if search is unsuccessful
     * 
     */
    public static int BruteForceMatch(string T, string P)
    {
        // text length
        int n = T.Length;

        //pattern length
        int m = P.Length;

        // loop goes up to the texts length minus the patterns length which always results in the
        // indicie pointing at the last character of the pattern. 
        for (int i = 0; i < n - m; i++)
        {
            int j = 0;
            // while we don't go past the patterns length
            // and 
            while (j < m && P[j].Equals(T[i + j]))

            {
                j++;
            }
            if (j.Equals(m))
            {
                return i;
            }

        }
        return -1;
    }



    // ---- Horspool ----


    /* Shift table used for horspool:
     *  This is a preocomputed table that processes the string to determine shifting.
     *  And it builds a table for shifts for each valid character.
     */

    public static void shiftTable()
    {
        return; 
    }



    // horspool algorithm:
    // Where P is pattern of P[0..m-1], and T is text of T[0..n-1]
    // Output: The index of the left end of the first matching substring or -1 if no matches. 
    public static void horspoolMatching(string P, string T)
    {

        return;

    }
 



} 