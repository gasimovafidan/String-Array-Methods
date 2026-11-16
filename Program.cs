namespace String_Array_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.
            //Console.WriteLine("Email unvanini daxil edin:");
            //string email= Console.ReadLine();
            //if (email.Contains('@') && email.EndsWith(".com"))
            //{
            //    Console.WriteLine("Email duzgundur");
            //}
            //else
            //{
            //    Console.WriteLine("Email sehvdir!");
            //}

            //2.
            //Console.WriteLine("Cumle daxil edin:");
            //string sentence= Console.ReadLine();
            //Console.WriteLine("Deyisdirilecek sozu daxil edin:");
            //string oldWord= Console.ReadLine();
            //Console.WriteLine("Yeni sozu daxil edin:");
            //string newWord= Console.ReadLine();
            //string result= sentence.Replace(oldWord, newWord);
            //Console.WriteLine(result);

            //3
            //Console.WriteLine("Adi daxil edin:");
            //string name = Console.ReadLine();
            //Console.WriteLine("Soyadi daxil edin:");
            //string surname = Console.ReadLine();
            //string username = name.Substring(0, 3) + surname.Substring(0, 3);
            //Console.WriteLine(username);

            //4
            //int[] arr = { 3, 7, 3, 9, 7, 5, 3 };


            //for (int i=0;i<arr.Length;i++)
            //{
            //int count = 0;
            //    foreach(int item in arr)
            //    {
            //        if (arr[i] ==item)
            //        {
            //            count++;
            //        }
            //    }
            //    if(count>1 && Array.IndexOf(arr, arr[i]) == i)
            //    {
            //        Console.WriteLine(arr[i]);
            //    }
            //}


            //5
            //int[] arr = { 5, -3, 8, -1, 12, -7 };
            //for(int i=0;i<arr.Length; i++)
            //{
            //    if (arr[i] < 0)
            //    {
            //        arr[i] = 0;
            //    }
            //    Console.WriteLine(arr[i]);

            //}


            //6
            //Console.WriteLine("Soz daxil edin:");
            //string word= Console.ReadLine();
            //string reverse = "";

            //word = word.ToLower();
            //for (int i=word.Length-1; i >= 0; i--)
            //{
            //    reverse = reverse + word[i];
            //}
            //if (word == reverse)
            //{
            //    Console.WriteLine("Polindromdur");
            //}
            //else
            //{
            //    Console.WriteLine("Polindrom deyil");
            //}


            //7
            //int[] arr1 = { 2, 4, 6, 8 };
            //int[] arr2 = { 2,4, 6, 8 };
            //bool same=true;
            //if(arr1.Length != arr2.Length)
            //{
            //    same=false;
            //}
            //else
            //{
            //    for (int i = 0; i < arr1.Length; i++)
            //    {
            //        for (int j = 0; j < arr2.Length; j++)
            //        {
            //            if (arr1[i] == arr2[j])
            //            {
            //                same = true;
            //                break;
            //            }
            //            else { same = false; }
            //        }
            //    }
            //}
            //if (same) Console.WriteLine("Eynidir");
            //else Console.WriteLine("Eyni deyil");


            //8
            //int[] arr = { -4, 8, -2, 15, 0, -7, 3 };
            //int[] positive = new int[arr.Length];
            //int[] negative = new int[arr.Length];

            //int p = 0;
            //int n = 0;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] > 0)
            //    {
            //        positive[p] = arr[i];
            //        p++;
            //    }
            //    else if (arr[i] < 0)
            //    {
            //        negative[n] = arr[i];
            //        n++;
            //    }
            //}
            //for (int i = 0; i < p; i++)
            //{
            //    Console.WriteLine($"Musbet:{positive[i]}");
            //}
            //for (int i = 0; i < n; i++)
            //{
            //    Console.WriteLine($"Menfi:{negative[i]}");
            //}


            //9
            //int[] arr = { 3, 7,12, 5, 9 };
            //bool positive = true;
            //bool even=false;
            //for(int i=0; i<arr.Length; i++)
            //{
            //    if (arr[i] < 0)
            //    {
            //        //Console.WriteLine("Musbetdir");
            //        positive = false;
            //    }

            //    if (arr[i] % 2 == 0)
            //    {
            //        even=true;
            //    }
            //}
            //Console.WriteLine($"Butun elementler musbetdir:{positive}");
            //Console.WriteLine($"Cut eded var:{even}");
        }
    }
}
