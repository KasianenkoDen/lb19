namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Input = "aa aa ad";
            string[] words = Input.Split(' ');
            int total = 0;
            foreach (string word in words) 
            {
                Console.WriteLine(word);
            }
            Console.WriteLine();
            
            bool[] used = new bool[words.Length];
            for (int i = 0; i < words.Length; i++) //a
            {
                if (used[i]) continue;

                int count = 0;

                for (int j = 0; j < words.Length; j++)
                {
                    if (string.Compare(words[i], words[j]) == 0)
                    {
                        count++;
                        used[j] = true;
                    }
                }
                Console.WriteLine($"{words[i]} -> {count}");
            }

            Console.WriteLine();    
            string wordToRemove = "ad"; 
            List<string> result = new List<string>(); //б

            foreach (string word in words)
            {
                if (word != wordToRemove)
                    result.Add(word);
            }

            string output = string.Join(" ", result);

            Console.WriteLine(output);
        }
    }
}
