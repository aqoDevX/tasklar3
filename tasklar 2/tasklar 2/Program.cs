namespace tasklar_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;
class Program
        {
            static void Main()
            {
                
                dynamic nese = "balca ededi tapiriq...";
                Console.WriteLine(nese);

                int[] edder = { 55, 12, 3, 99, 1 };

              
                int netce1 = Tap(edder);
                Console.WriteLine("birinci arayda en balca: " + netce1);

                
                double[] edder2 = { 10.5, 2.2, 45.1 };
                double netce2 = Tap(edder2); 

                Console.WriteLine("obiri arayda en kiciy: " + netce2);

                Console.ReadLine(); 
            }


            static int Tap(int[] arayim)
            {
                int enbalca = arayim[0]; 

                for (int i = 0; i < arayim.Length; i++)
                { 
                    if (arayim[i] < enbalca)
                   {
                        enbalca = arayim[i]; 
                    }
                }
                return enbalca;
            }

        
            static double Tap(double[] arayim2)
            {
                double enbalca = arayim2[0];

                for (int i = 0; i < arayim2.Length; i++)
                {
                    if (arayim2[i] < enbalca)
                    {
                        enbalca = arayim2[i];
                    }
                }
                return enbalca; 
            }
        }
    }
    }
}
