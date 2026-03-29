using System;
using System.Collections.Generic;
using System.Text;

namespace JurnalModul5_103082400034
{
    internal class Program
    {
        public void JumlahTigaAngka<T>(T angka1, T angka2, T angka3)
        {

            dynamic tempAngka1 = angka1;
            dynamic tempAngka2 = angka2;
            dynamic tempAngka3 = angka3;

            dynamic hasil = tempAngka1 + tempAngka2 + tempAngka3;
            Console.WriteLine("Hasilnya : " + hasil);
        }

        static void Main(string[] args)
        {
            Program run = new Program();
            run.JumlahTigaAngka<double>(10.30,82.4,0.0);
        }
    }
}
