using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        public class SimpleDataBase<T>
        {
            List<T> storedData;
            List<DateTime> inputDates = new List<DateTime>();

            public SimpleDataBase()
            {
               storedData = new List<T>();

            }

            public void AddNewData(T data)
            {
                storedData.Add(data);
                inputDates.Add(DateTime.Now);
            }

            public void PrintAllData()
            {

                for (int i = 0; i < storedData.Count; i++)
                {
                    Console.WriteLine($"Data {i + 1}: {storedData[i]} | Disimpan pada waktu: {inputDates[i]}");
                }
            }


        }
        static void Main(string[] args)
        {
            //Program run = new Program();
            //run.JumlahTigaAngka<double>(10.30,82.4,0.0);

            SimpleDataBase<float> runSimpleDataBase = new SimpleDataBase<float>();
            runSimpleDataBase.AddNewData(10);
            runSimpleDataBase.AddNewData(30);
            runSimpleDataBase.AddNewData(82);
            runSimpleDataBase.PrintAllData();

        }
    }
}
