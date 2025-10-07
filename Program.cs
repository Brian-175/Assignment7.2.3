class Program
{
    static void Main(string[] args)
    {
        string s = "anagram";
        string t = "nagaram";
        Anagram(s, t);

        s = "rat";
        t = "car";
        Anagram(s, t);



    }

    static void Anagram(string s, string t)
    {
        string lowerS = s.ToLower();
        string lowerT = t.ToLower();

        char[] array1 = lowerS.ToCharArray();
        char[] array2 = lowerT.ToCharArray();

        Array.Sort(array1);
        Array.Sort(array2);

        

        string sorted1 = string.Join(", ", array1);
        string sorted2 = string.Join(", ", array2);

        if (sorted1 == sorted2)
        {
            Console.WriteLine($"{s} and {t} are anagrams.");
        }
        else
        {
            Console.WriteLine($"{s} and {t} are not anagrams.");
        }

        
    }


}
