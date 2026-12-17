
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
            string customerName = Console.ReadLine() ?? "";

            Console.Write("Previous meter: ");
            string previousInput = Console.ReadLine() ?? "";

            Console.Write("Current meter: ");
            string currentInput = Console.ReadLine() ?? "";

            // TODO 2: ตรวจสอบข้อมูล
            if (string.IsNullOrWhiteSpace(customerName) ||
                !decimal.TryParse(previousInput, out decimal previousMeter) ||
                !decimal.TryParse(currentInput, out decimal currentMeter) ||
                previousMeter < 0 ||
                currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณจำนวนหน่วย
            decimal units = currentMeter - previousMeter;

            // TODO 4: เลือกอัตราค่าไฟฟ้า
            decimal rate;

            if (units <= 150)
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
            Console.WriteLine($"Customer : {customerName}");
            Console.WriteLine($"Units used : {units:0.##}");
            Console.WriteLine($"Rate per unit : {rate:N2}");
            Console.WriteLine($"Electricity : {electricityCost:N2}");
            Console.WriteLine($"Service fee : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal : {subtotal:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Total payment : {total:N2} Baht");
        }
    }
}
