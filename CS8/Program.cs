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
            Console.WriteLine($"Devolucion:{FuncionS}")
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
        }
    }
}