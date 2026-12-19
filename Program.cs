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
        Stopwatch stopWatch = new Stopwatch();

        string data = File.ReadAllText(path);


        stopWatch.Start();
      
        Console.WriteLine(data);
        var seconds = stopWatch.ElapsedMilliseconds / 1000; 
        Console.WriteLine($"Brute force ran in {seconds} seconds");

        stopWatch.Stop(); 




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