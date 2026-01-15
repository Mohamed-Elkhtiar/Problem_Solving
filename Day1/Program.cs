using System.Runtime.CompilerServices;

namespace Day1
{
    internal class Program
    {
        #region O_Pyramid
        static void O_Pyramid(string[] args)
        {
            int num = int.Parse(Console.ReadLine());
            for (int i = 0; i < num; i++)
            {
                for (int j = num - 1 - i; j < num; j++)
                {
                    Console.Write("*");

                }
                Console.WriteLine("");
            }
        }
        #endregion

        #region  V_PUM
        static void V_PUM(string[] args) {

            int num = int.Parse(Console.ReadLine());
            //1 2 3 PUM 1=>1
            //5 6 7 PUM 2=>5
            //9 6 7 PUM 3=>9

            for (int i = 1; i <= num; i++)
            {
                Console.WriteLine(printline(i));
            }
        }
        static string printline(int rownum)
        {
            int start = ((rownum - 1) * 4) + 1;
            return($"{start} {start+1} {start+2} PUM");
        }
        #endregion

        #region R_Sequence_of_Numbers_and_Sum
        static void R_Sequence_of_Numbers_and_Sum(string[] args) {

            //InputCopy
            //5 2
            //5 7
            //5 - 1
            //OutputCopy
            //2 3 4 5 sum =14
            //5 6 7 sum =18    # notice no space after =   
            int num1, num2;
            string output = "";
            bool isvalid = false;
            bool isFirstline = true;
            do
            {
                
                string input = Console.ReadLine();
                string[] arrInput = input.Split(" ");
                num1 = int.Parse(arrInput[0]);
                num2 = int.Parse(arrInput[1]);
                isvalid = !IsZeroOrNegative(num1, num2);
                if (isFirstline && isvalid)
                {
                    output += OutputLine(num1, num2);
                    isFirstline = false;
                    continue;
                }
                if (isvalid)
                    output += "\n"+ OutputLine(num1, num2);

            } while (isvalid);
            Console.Write(output);
        }
        static void ArrangeSwap(ref int n1, ref int n2) {
            int temp = n1;
            n1 = n2;
            n2 = temp;
        }
        static bool IsZeroOrNegative(int n1, int n2) => ( n1<=0 || n2<=0);
        static string OutputLine(int n1,int n2)
        {
            
            if(n2<n1) 
                ArrangeSwap(ref n1, ref n2);
            string output = "";
            int sum = 0;

            for (int i = n1; i <= n2; i++)
            {
               output += $"{i} ";
                sum += i;
            }
            output += $"sum ={sum}";
            return output;

        }
        #endregion

    }

}
