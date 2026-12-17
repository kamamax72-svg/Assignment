
using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            // TODO 1: รับข้อมูลจากผู้ใช้
            Console.Write("Customer name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Previous meter: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal previousMeter))
            {
                Console.WriteLine("Invalid previous meter!");
                return;
            }

            Console.Write("Current meter: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal currentMeter))
            {
                Console.WriteLine("Invalid current meter!");
                return;
            }

            // TODO 2: ตรวจสอบข้อมูล
            if (previousMeter < 0 || currentMeter < 0)
            {
                Console.WriteLine("Meter cannot be negative!");
                return;
            }

            if (currentMeter < previousMeter)
            {
                Console.WriteLine("Current meter must be greater than previous meter!");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            decimal units = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟฟ้า
            decimal rate;

            if (units <= 100)
            {
                rate = LowRate;
            }
            else if (units <= 300)
            {
                rate = MediumRate;
            }
            else
            {
                rate = HighRate;
            }

            // TODO 5: คำนวณค่าใช้จ่ายและภาษี
            decimal electricityCost = units * rate;
            decimal subtotal = electricityCost + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal total = subtotal + vat;

            // TODO 6: แสดงผลลัพธ์
            Console.WriteLine("\n=== Electricity Bill ===");
            Console.WriteLine($"Customer : {name}");
            Console.WriteLine($"Units used : {units:0.##}");
            Console.WriteLine($"Rate per unit : {rate:F2}");
            Console.WriteLine($"Electricity : {electricityCost:N2}");
            Console.WriteLine($"Service fee : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal : {subtotal:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Total payment : {total:N2} Baht");
        }
    }
}
