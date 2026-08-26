using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml.Linq;

namespace Abdelrhman3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem1
            //int [] x=new int[3];
            //int[] w = new int[4] { 1, 2, 3, 4 };
            //int[] y= {1,2,3,4,5};

            //x[0] = 1;
            //x[1] = 2;
            //x[2] = 3;
            //Console.WriteLine(x[0]);
            //Console.WriteLine(x[1]);
            //Console.WriteLine(x[2]);

            //Console.WriteLine(x[3]);//**************IndexOutOfRangeException ************
            ////================= question =======================
            //// the defualt value is null

            #endregion

            #region problem2
            //int[] arr01 = { 1, 2, 3 };
            //int[] arr02 = { 4, 5, 6 }; 
            //arr02 = arr01;
            //arr02[2] = 10;
            //Console.WriteLine(arr01[1]);
            //Console.WriteLine(arr02[1]);

            //arr02 = (int[])arr01.Clone();
            //arr02[2] = 30;
            //Console.WriteLine(arr01[1]);
            //Console.WriteLine(arr02[1]);
            ////================== question =======================
            ////Array.Clone(): Creates a shallow copy of the entire array and returns a new array.
            ////Array.Copy(): Copies a specific number of elements from one array to another array.

            #endregion

            #region problem3
            //int[,] x = new int[3, 3];
            //for(int i= 0; i < x.GetLength(0); i++)
            //{
            //    Console.WriteLine($"For student {i + 1}");
            //    for (int j= 0; j < x.GetLength(1); j++)
            //    {
            //        Console.WriteLine($"For Subject {j + 1}");
            //        x[i,j]=int.Parse(Console.ReadLine());
            //    }
            //}
            //for(int i= 0;i < x.GetLength(0); i++)
            //{
            //    for(int j= 0;j < x.GetLength(1); j++)
            //    {
            //        Console.Write(x[i,j]);
            //    }
            //    Console.WriteLine();
            //}


            ////==================== question ================
            ////Length >>returns the total number of elements in all dimensions.
            ////GetLength()>> returns the number of elements in a specific dimension.

            #endregion

            #region problem4
            //int[] Num = { 9, 3, 10, 2, 8, 10, 6, 5, 1 };
            //int[] Arr01 = { 1, 2, 3 };
            //int[] Arr02 = new int[5];
            ////1
            //Array.Sort(Num);//1 2 3 5 6 8 9 10 10
            ////2
            //Array.Reverse(Arr01); //3 2 1
            ////3
            //Array.Copy(Arr01, Arr02, 2); // 3 2 0 0 0
            ////4
            //Array.Clear(Num, 2, 4);//1 2 0000 9 10 10
            ////5
            //int Index = Array.IndexOf(Num, 10);
            //Console.WriteLine(Index);//7

            //=================== question ================
            //Copy() → may partially copy elements if an error occurs.
            //ConstrainedCopy() → copies all elements or none. 
            #endregion

            #region problem5
            //int[] id= { 1, 2, 3 };
            //for (int i = 0; i < id.Length; i++)
            //{
            //    Console.WriteLine(id[i]);
            //}
            //foreach (int w in id)
            //{
            //    Console.WriteLine(w);
            //}
            //id.Reverse();
            //int j = 0;
            //while (j < id.Length)
            //{
            //    Console.WriteLine(id[j]);
            //    j++;
            //}


            ////======================== question ==========
            ////foreach is preferred because it is simple and readable and safe for reading elements


            #endregion

            #region problem6
            //bool flag;
            //int x;
            //do
            //{
            //    Console.WriteLine("enter positive odd number");
            //    flag = int.TryParse(Console.ReadLine(), out x);

            //} while (!flag  || x<0 || x%2==0);

            ////=============== question =================
            ////Input validation is important because it prevents invalid or unexpected data, avoids runtime errors

            #endregion

            #region problem7
            //int[,] x = { {1, 2, 3 }, {4,5,6 } };
            //for (int i = 0; i < x.GetLength(0); i++)
            //{
            //    for (int j = 0; j < x.GetLength(1); j++)
            //    {
            //        Console.Write(x[i,j]);
            //    }
            //    Console.WriteLine();
            //}
            ////=============== question ============
            ////by using Console.Write(x[i,j])

            #endregion

            #region problem8
            //int MonthNumber=int.Parse(Console.ReadLine());
            //if (MonthNumber == 1)
            //    Console.WriteLine("jan");
            //else if (MonthNumber == 2)
            //    Console.WriteLine("feb");
            //else if (MonthNumber == 3)
            //    Console.WriteLine("mar");

            //switch (MonthNumber)
            //{
            //    case 1:
            //        Console.WriteLine("jan");
            //        break;
            //    case 2:
            //        Console.WriteLine("feb");
            //        break;
            //    case 3:
            //        Console.WriteLine("mar");
            //        break;
            //}

            //// ============================ question ====================
            ////prefer switch when case > 5 

            #endregion

            #region problem9
            //int[] Num = { 9, 3, 10, 2, 8, 10, 6, 5, 1 };
            //Array.Sort(Num);//1 2 3 5 6 8 9 10 10
            //int Index = Array.IndexOf(Num, 10);
            //Console.WriteLine(Index);//7

            //int Index = Array.LastIndexOf(Num, 10);
            //Console.WriteLine(Index); 0

            //============================ question ===================
            //Array.Sort() has a time complexity of O(n log n)

            #endregion

            #region problem10
            //int[] x = { 1, 2, 3, 4, 5 };
            //int sum = 0;
            //int sum2 = 0;
            //for (int i = 0; i < x.Length; i++)
            //{
            //    sum += x[i];
            //}
            //Console.WriteLine(sum);

            //foreach (int w in x)
            //{
            //    sum2 += w;
            //}
            //Console.WriteLine(sum2);

            //// ====================== question ============
            ////for is generally slightly more efficient because it provides direct access to array

            #endregion




        }
    }
}
