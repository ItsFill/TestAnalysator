using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace TextStatistics
{
    class TextStatistics
    {
        public int words = 0; 
        public int lines = 0; 
        public int punctuations = 0;
        
        public void AddResult(int word, int line, int punctuation)
        {
            Interlocked.Add(ref words, word);
            Interlocked.Add(ref lines, line);
            Interlocked.Add(ref punctuations, punctuation);
        }
    }
    class TextAnalysator
    {
        
        string location { get; set; }

        public TextAnalysator(string location)
        {
            this.location = location;
        }
        public void Analyse(TextStatistics stats)
        {
            int lines = 0;
            int punctuations = 0;
            int words = 0;
            if (location == null) return;
            
            StreamReader sr = new StreamReader(location);
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                lines++;
                string[] arrSplited = line.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < arrSplited.Length; i++)
                {
                    
                    bool hasLetterOrDigit = false;
                    
                    for (int j = 0; j < arrSplited[i].Length; j++)
                    {
                        char c = arrSplited[i][j];
                        if (char.IsPunctuation(c))
                        {
                            punctuations++;
                        }
                        if (char.IsLetterOrDigit(c))
                        {
                            hasLetterOrDigit = true;
                        }
                    }
                    
                    if (hasLetterOrDigit)
                    {
                        words++; 
                    }
                }
            }
            sr.Close();
            stats.AddResult(words, lines, punctuations);
        }
        
        
    }
    class Program
    {
        public static void Main()
        {
            string[] files = Directory.GetFiles(@"C:\Users\weak\RiderProjects\TextStatistics\", "*.txt");
            Thread[] threads = new Thread[files.Length];
            TextStatistics stats = new TextStatistics();
            for (int i = 0; i < files.Length; i++)
            {
                TextAnalysator ta = new TextAnalysator(files[i]);
                
                threads[i] = new Thread(() => ta.Analyse(stats));
                threads[i].Start();
            }

            foreach (Thread t in threads)
            {
                t.Join();
            }
            
            Console.WriteLine($"words: {stats.words}, lines: {stats.lines}, punctuations: {stats.punctuations}");
        }
    }
}