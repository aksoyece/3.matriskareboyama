using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _3.matriskareboyama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //baklava deseni Math.Abs mutlak değer hesaplama

            //bu matris 11 satıra sahip

            int n = 11;
            int mid = n / 2;    
            
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {

                    //Math.Abs(i - mid) % 2 == Math.Abs(j - mid) % 2: Hem satır hem sütun orta noktaya göre aynı "parite"deyse 
                    //(ikisi de çift veya ikisi de tek mesafedeyse) bu kareye sarı renk verilecek.

                    //Math.Abs(i - mid) + Math.Abs(j - mid) <= mid: Bu kare, baklava deseninin dışına çıkmasın diye sınır koyar

                    if (Math.Abs(i - mid) % 2 == Math.Abs(j - mid) % 2 && Math.Abs(i - mid) + Math.Abs(j - mid) <= mid)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("\u25A0 ");
                    }
                    else
                    {
                        Console.Write("  ");
                    }
                    //bu alttakiyle beyaz karelerde belli oluyor.
                    /*else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("\u25A0 ");
                    }*/
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
