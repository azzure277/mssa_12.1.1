using System.Collections.Generic;

namespace mssa_12._1._1
{
    internal class Program
    {
        public static bool CanConstruct(string ransomNote, string magazine)
        {
            var magazineDict = new Dictionary<char, int>();
            foreach (char c in magazine)
            {
                if (!magazineDict.ContainsKey(c))
                    magazineDict[c] = 0;
                magazineDict[c]++;
            }

            foreach (char c in ransomNote)
            {
                if (!magazineDict.ContainsKey(c) || magazineDict[c] == 0)
                    return false;
                magazineDict[c]--;
            }
            return true;
        }

        static void Main(string[] args)
        {
            // Example usage
            string ransomNote = "aab";
            string magazine = "baa";
            bool result = CanConstruct(ransomNote, magazine);
            System.Console.WriteLine($"Can construct: {result}");
        }
    }
}