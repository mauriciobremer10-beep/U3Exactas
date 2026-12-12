using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
          int a = 8, b = 9;
          int FuncionS(int a, int b)
            {
                if(a==0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a-1,b);
                    }
                    else
                    {
                        return b + FuncionS(a, b-1);
                    }
                }
            }
            Console.WriteLine($"Devolucion:{FuncionS}");
            /*
            Evaluaciones  Invocaciones      Devoluciones
            1+3=4         FuncionS(8, 8)    1+FuncionS(8, 7)
            0+3=3         FuncionS(8, 7)    0+FuncionS(8, 6)
            0+3=3         FuncionS(8, 6)    0+FuncionS(8, 5)
            0+3=3         FuncionS(8, 5)    0+FuncionS(8, 4)
            1+2=3         FuncionS(8, 4)    1+FuncionS(8, 3)
            0+2=2         FuncionS(8, 3)    0+FuncionS(8, 2)
            1+1=2         FuncionS(8, 2)    1+FuncionS(8, 1)
            1             FuncionS(8, 1)    1
            */

            int numperf(int o, int k)
            {
                if (o - 1 == 1)
                {
                    return o-1;
                }
                else
                {
                    if(k% (o - 1) == 0)
                    {
                        return (o-1)+numperf(o-1, k);
                    }
                    else
                    {
                        return (o-o)+numperf(o-1,k);
                    }
                }
            }
            /* Mauricio Bremer 331-03
Evaluaciones   Invocaciones      Devoluciones
0+28=28        numperf(28, 28)    0+numperf(27, 28)
0+28=28        numperf(27, 28)    0+numperf(26, 28)
0+28=28        numperf(26, 28)    0+numperf(25, 28)
0+28=28        numperf(25, 28)    0+numperf(24, 28)
0+28=28        numperf(24, 28)    0+numperf(23, 28)
0+28=28        numperf(23, 28)    0+numperf(22, 28)
0+28=28        numperf(22, 28)    0+numperf(21, 28)
0+28=28        numperf(21, 28)    0+numperf(20, 28)
0+28=28        numperf(20, 28)    0+numperf(19, 28)
0+28=28        numperf(19, 28)    0+numperf(18, 28)
0+28=28        numperf(18, 28)    0+numperf(17, 28)
0+28=28        numperf(17, 28)    0+numperf(16, 28)
0+28=28        numperf(16, 28)    0+numperf(15, 28)
14+14=28       numperf(15, 28)    14+numperf(14, 28)
0+14=14        numperf(14, 28)    0+numperf(13, 28)
0+14=14        numperf(13, 28)    0+numperf(12, 28)
0+14=14        numperf(12, 28)    0+numperf(11, 28)
0+14=14        numperf(11, 28)    0+numperf(10, 28)
0+14=14        numperf(10, 28)    0+numperf(9, 28)
0+14=14        numperf(9, 28)     0+numperf(8, 28)
7+7=14         numperf(8, 28)     7+numperf(7, 28)
0+7=7          numperf(7, 28)     0+numperf(6, 28)
0+7=7          numperf(6, 28)     0+numperf(5, 28)
4+3=7          numperf(5, 28)     4+numperf(4, 28)
0+3=3          numperf(4, 28)     0+numperf(3, 28)
2+1=3          numperf(3, 28)     2+numperf(2, 28)
1              numperf(2, 28)     1
*/


        }
    }
}