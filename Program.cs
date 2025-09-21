using System.Security.Cryptography.X509Certificates;

namespace LastTaskc_
{
    public static class revString 
    {
        public static string reverse (this string s)
        {
            int start, end;
            char[] chars = s.ToCharArray ();
            start = 0; end=s.Length-1;
                while (start<end)
                {
                char temp=chars [start];
                chars [start] = chars [end];
                chars[end] = temp;

                    start++;
                    end--;
                }
                return new string (chars);
            
        }
    }

    // 4)
    public static class dates
    {
        public static int calc_Date(this DateTime d)
        {
            DateTime tod = DateTime.Today;
            int age = tod.Year - d.Year;
            return age;
        }
    }
    // 3)
    public static class Num
    {
        public static bool Is_Even(this int num)
        {
            if (num % 2 == 0)
            {
               return true;
            } 
            return false;
        }
    }
    // 2)
    public static class extenstionWords
    {
        public static int countWords(this string s)
        {
            var splits = s.Split(' ');
            return splits.Length;
        }
    }
    internal class Program
    {
        public static void swap(ref object a, ref object b)
        {
            object temp = a;
            a = b;
            b = temp;
        }
        // 1)
        public class product
        {
            public string Name {  get; set; }
            public double price {  get; set; }
            public product CreateProduct(string n ,double p)
            {
                return new product { Name=n ,price=p};
            }
            public override string ToString()
            {
                return $"NameOfProduct : {Name}, Price: {price}";
            }
        }
        static void Main(string[] args)
        {
            // 1)

            product pro=new product();
            product p = pro.CreateProduct ("centella",12000);
            Console.WriteLine(p);

            // 2)

            string words = "Hello my dear, Nice to Meet You..!";
            Console.WriteLine(words.countWords());

            // 3)

            int number = 12;
            Console.WriteLine(number.Is_Even());

            // 4)

            DateTime d = new DateTime(2004, 11, 11);
            Console.WriteLine(d.calc_Date());

            // 5) 

            string word = "Hello";
            Console.WriteLine(word.reverse());
        }
    }
}
