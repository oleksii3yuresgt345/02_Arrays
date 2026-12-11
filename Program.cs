using System.Text;
using System.Threading.Channels;

namespace _02_Arrays
{
    internal class Program
    {
        //static void FormatString()
        //{
        //    Console.OutputEncoding = Encoding.Unicode;
        //    Console.WriteLine("Hello world\nHello world\nHello worldHello world");
        //    Console.WriteLine(@"Hellow world +
        //                           Hellow world 
        //                               Hellow world 
        //                                   Hellow world 
        //                                       Hellow world");
        //    Console.WriteLine(@"D:\\Study\Project1\start.exe");
        //    string name = "John";
        //    int day = 15;
        //    bool isValid = true;
        //    //Console.WriteLine(name + " " + day + 10 + " " + isValid);
        //    Console.WriteLine($"Hello, {name}. \nBirthday {day} dy of month. {isValid}");
        //    Console.WriteLine(@$"Hello, {name}. \nBirthday {day} dy of month. {isValid}");
        //}


        static void Task1()
        {
            int[] arr = new int[15];
            Random random = new Random();
            int pair = 0;
            int noPair = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (arr[j] == arr[i])
                    {
                        arr[i] = random.Next(20);
                        j = 0;
                        i = 0;
                    }
                }
            }
            Array.Sort(arr);
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    pair++;
                }
                else
                {
                    noPair++;
                }
            }
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine($"Pair numbers : {pair}");
            Console.WriteLine($"Not pair numbers : {noPair}");
            Console.WriteLine();
        }

        static void Task2()
        {
            Console.Write("Enter parameter : ");
            int param = int.Parse(Console.ReadLine());

            int[] arr = new int[15];
            Random random = new Random();

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = random.Next(20);
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < param)
                {
                    Console.Write(arr[i] + " ");
                }
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {

            //FormatString();
            #region One Demention Array
            /*
            // int[] == Array

            int[] arr = new int[5];
            arr[0] = 0;
            arr[1] = 1;
            arr[2] = 2;
            arr[3] = 3;
            arr[4] = 4;
            Console.WriteLine(arr[0]);
            Console.WriteLine(arr[1]);
            Console.WriteLine(arr[2]);
            Console.WriteLine(arr[3]);
            Console.WriteLine(arr[4]);

            //-------------------------------    2    -------------------------------
            int[] arr2 = new int[5];
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + " ");
            }
            
            Console.WriteLine();
            for (int i = 0; i < arr2.Length; i++)
            {
                arr2[i] = i * 2;
                Console.Write(arr2[i] + " ");
            }
            Console.WriteLine();

            //-------------------------------    3    -------------------------------
            //int[] arr3 = new int[5] {1,2,3,4,5};
            int[] arr3 = [1,2,3,4,5];
            
            for (int i = 0; i < arr3.Length; i++)
            {
                Console.Write(arr3[i] + " ");
            }
            Console.WriteLine();

            //-------------------------------    4    -------------------------------
            //int[] arr4 = new int[] {11,22,33,44,55,66};
            int[] arr4 = [11,22,33,44,55,66];
            
            for (int i = 0; i < arr4.Length; i++)
            {
                Console.Write(arr4[i] + " ");
            }
            Console.WriteLine();

            //-------------------------------    5    -------------------------------
            int[] arr5 = new int[5];
            for (int i = 0; i < arr5.Length; i++)
            {
                Console.Write(arr5[i] + " ");
            }
            Console.WriteLine();

            arr5.SetValue(55, 2);
            arr5.SetValue(77, 4);

            foreach (int elem in arr5)
            {
                Console.Write(elem + " ");
            }
            Console.WriteLine();
            */
            #endregion

            #region Two Demention Array
            /*
            int[,] tableau = new int[3, 3];
            Console.WriteLine($"Length tableau : {tableau.Length}");
            for (int i = 0; i < tableau.GetLength(0); i++)// GetLength(0) - rows  3
            {
                for (int j = 0; j < tableau.GetLength(1); j++)// GetLength(1) - columns  3
                {
                    //tableau[i][j] = 55; 
                    tableau[i, j] = i * j + 1;
                }
            }
            for (int i = 0; i <= tableau.GetUpperBound(0); i++)//2
            {
                for (int j = 0; j <= tableau.GetUpperBound(1); j++)//2
                {
                    Console.Write(tableau[i,j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            int[,,] arr7 = new int[3, 3, 3];
            int[,,,] arr8 = new int[3, 3, 3, 3];
            #endregion

            #region Methods Array
            int
            */
            #endregion

            #region Methods Array
            /*
            int[]arr = [1,2,3,4,5,6,7,8,9,10];
            PrintArr("Original array:", arr);

            int[] tempArr = (int[]) arr.Clone();
            PrintArr("Clone array:", tempArr);

            //Array.Reverse(arr);
            Array.Reverse(arr, 5, 3);
            PrintArr("Reverse array:", arr);

            arr = tempArr;
            PrintArr("Original array:", arr);

            int[] copy = new int[20];
            arr.CopyTo(copy, 9);
            PrintArr("Copy array:", copy);

            //Array.Clear(arr);
            Array.Clear(arr,5,3);
            PrintArr("Clear array:", arr);

            Array.Resize(ref arr, 30); //ref - &
            PrintArr("Resize array:", arr);

            Array.Sort(arr);
            PrintArr("Sort array:", arr);


            Console.WriteLine($"Find 5 --> {Array.IndexOf(arr,5)}");
            Console.WriteLine($"Find 5 --> {Array.IndexOf(arr,55)}");
            Console.WriteLine($"Max element --> {arr.Max()}");
            Console.WriteLine($"Min element --> {arr.Min()}");
            Console.WriteLine($"Average element --> {arr.Average()}");
            Console.WriteLine($"Sum element --> {arr.Sum()}");
            Console.WriteLine($"Rank --> {arr.Rank}");

            int[,] mass = new int[3, 3];
            Console.WriteLine($"Rank --> {mass.Rank}");

            PrintArr("Original array:", arr);
            ModifyArr(arr, 5);
            PrintArr("Original array:", arr); // alt + arrow down

            int[] new_arr = new int[] {4,5,6,7,8,9};
            ShowArray("Arr : ", new_arr);
            ShowArray("Arr : ", new int[] {100,200,300,400});
            ShowArray("Arr : ", 100,200,300,400,50,600,40,50,60,77);
            ShowArray("Arr : ", 100,200,300,400);
            ShowArray("Arr : ", 100,200);

            double[] array = new double[15];

            Random random = new Random();
            
            for (int i = 0; i < array.Length; i++)
            {
                //array[i] = int.Parse(Console.Readline()!);
                array[i] = Math.Round((random.Next(50, 100) + random.NextDouble()), 2);
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
            */
            #endregion Methods Arrays

            void ShowArray(string text, params int[]arr) // params - initilizer list
            {
                Console.Write(text + " ");
                foreach (int elem in arr)
                {
                    Console.Write(elem + " ");
                }
                Console.WriteLine();
            }
            void ModifyArr(int[]arr, int modifier)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] *= modifier;
                }
            }
            void PrintArr(string text, int[] arr)
            {
                Console.Write(text + " ");
                foreach (int elem in arr)
                {
                    Console.Write(elem + " ");
                }
                Console.WriteLine();
            }


            Task1();
            Task2();
        }
    }
}
