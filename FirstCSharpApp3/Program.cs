
using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            // TODO 1: สร้างเมนูและวนซ้ำ
            while (true)
            {
                Console.WriteLine("\n=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choiceInput = Console.ReadLine() ?? "";

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                if (!int.TryParse(choiceInput, out int choice) ||
                    (choice != 0 && choice != 1))
                {
                    Console.WriteLine("Invalid input. Please select again.");
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Goodbye.");
                    break;
                }

                int vehicleCount;

                while (true)
                {
                    Console.Write("Vehicle count: ");
                    string countInput = Console.ReadLine() ?? "";

                    if (int.TryParse(countInput, out vehicleCount) &&
                        vehicleCount >= 1 && vehicleCount <= 20)
                    {
                        break;
                    }

                    Console.WriteLine("Invalid input. Please enter again.");
                }

                // ตัวแปรสะสมผลรวม
                int motorcycleCount = 0;
                int carCount = 0;
                decimal totalRevenue = 0m;

                // TODO 3: วนรับประเภทรถและชั่วโมง
                for (int i = 1; i <= vehicleCount; i++)
                {
                    int vehicleType;

                    while (true)
                    {
                        Console.Write($"Vehicle {i} type (1/2): ");
                        string typeInput = Console.ReadLine() ?? "";

                        if (int.TryParse(typeInput, out vehicleType) &&
                            (vehicleType == 1 || vehicleType == 2))
                        {
                            break;
                        }

                        Console.WriteLine("Invalid input. Please enter again.");
                    }

                    int hours;

                    while (true)
                    {
                        Console.Write("Hours: ");
                        string hoursInput = Console.ReadLine() ?? "";

                        if (int.TryParse(hoursInput, out hours) &&
                            hours >= 1 && hours <= 24)
                        {
                            break;
                        }

                        Console.WriteLine("Invalid input. Please enter again.");
                    }

                    // TODO 4: เลือกอัตราและส่วนลด
                    decimal rate;

                    if (vehicleType == 1)
                    {
                        rate = MotorcycleRate;
                        motorcycleCount++;
                    }
                    else
                    {
                        rate = CarRate;
                        carCount++;
                    }

                    decimal discountRate;

                    if (hours <= 4)
                    {
                        discountRate = 0m;
                    }
                    else if (hours <= 9)
                    {
                        discountRate = MediumDiscount;
                    }
                    else
                    {
                        discountRate = HighDiscount;
                    }

                    // TODO 5: คำนวณและสะสมผลรายคัน
                    decimal parkingFee = hours * rate;
                    decimal discount = parkingFee * discountRate;
                    decimal netFee = parkingFee - discount;

                    totalRevenue += netFee;

                    // แสดงค่าจอดรถรายคัน
                    Console.WriteLine($"Fee: {netFee:N2} Baht");
                }

                // TODO 6: แสดงรายงานและกลับสู่เมนู
                Console.WriteLine("\n=== Batch Summary ===");
                Console.WriteLine($"Vehicles: {vehicleCount}");
                Console.WriteLine($"Motorcycles: {motorcycleCount}");
                Console.WriteLine($"Cars: {carCount}");
                Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
            }
        }
    }
}
