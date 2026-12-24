
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ass04
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("====================================");
            Console.WriteLine("       SALES SUMMARY PROGRAM");
            Console.WriteLine("====================================");

            // 1. รับข้อมูลยอดขาย
            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? "";

            // 2. แยกข้อความด้วย Split()
            string[] salesData = input.Split(',');

            // 3. สร้าง List สำหรับเก็บยอดขาย
            List<decimal> salesList = new List<decimal>();

            int invalidCount = 0;

            // 4. ตรวจสอบข้อมูลแต่ละรายการ
            foreach (string item in salesData)
            {
                string value = item.Trim();

                if (decimal.TryParse(value, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal amount)
                    && amount > 0)
                {
                    salesList.Add(amount);
                }
                else
                {
                    Console.WriteLine("Invalid data: " + value);
                    invalidCount++;
                }
            }

            // 5. ตรวจสอบว่ามีข้อมูลถูกต้องหรือไม่
            if (salesList.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("====================================");
                return;
            }

            // 6. คำนวณผลรวม ค่าเฉลี่ย ค่าสูงสุด และค่าต่ำสุด
            decimal total = 0;
            decimal max = salesList[0];
            decimal min = salesList[0];

            foreach (decimal sale in salesList)
            {
                total += sale;

                if (sale > max)
                {
                    max = sale;
                }

                if (sale < min)
                {
                    min = sale;
                }
            }

            decimal average = total / salesList.Count;

            // 7. แสดงสรุปยอดขาย
            Console.WriteLine("------------ SALES SUMMARY ---------");

            Console.WriteLine("Valid records   : " + salesList.Count);
            Console.WriteLine("Invalid records : " + invalidCount);
            Console.WriteLine("Total sales     : " + total.ToString("F2"));
            Console.WriteLine("Average sales   : " + average.ToString("F2"));
            Console.WriteLine("Maximum sales   : " + max.ToString("F2"));
            Console.WriteLine("Minimum sales   : " + min.ToString("F2"));

            // 8. แสดงข้อมูลต้นฉบับ
            Console.WriteLine("Original sales:");

            for (int i = 0; i < salesList.Count; i++)
            {
                Console.Write(salesList[i].ToString("F2"));

                if (i < salesList.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();

            // 9. แปลง List เป็น Array
            decimal[] sortedSales = salesList.ToArray();

            // 10. เรียงจากน้อยไปมาก แล้วกลับลำดับ
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine("Sorted sales (Descending):");

            for (int i = 0; i < sortedSales.Length; i++)
            {
                Console.Write(sortedSales[i].ToString("F2"));

                if (i < sortedSales.Length - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();

            // 11. ค้นหายอดขาย
            Console.Write("Enter amount to search: ");
            string searchInput = Console.ReadLine() ?? "";

            if (decimal.TryParse(searchInput.Trim(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal searchAmount))
            {
                int foundCount = 0;

                for (int i = 0; i < salesList.Count; i++)
                {
                    if (salesList[i] == searchAmount)
                    {
                        foundCount++;
                    }
                }

                Console.WriteLine("Found: " + foundCount + " record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
                Console.WriteLine("Found: 0 record(s)");
            }

            Console.WriteLine("====================================");
        }
    }
}
