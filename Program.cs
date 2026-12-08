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




    }  


 

    // ---- Horspool ----




}