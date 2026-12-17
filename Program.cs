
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

            Console.WriteLine("Parking Assignment Starter");

            // TODO 1: สร้างเมนูและวนซ้ำ
            while (true)
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                string? choiceText = Console.ReadLine();

                if (!int.TryParse(choiceText, out int choice)
                    || (choice != 1 && choice != 0))
                {
                    Console.WriteLine("Invalid input.");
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
                    string? countText = Console.ReadLine();

                    if (int.TryParse(countText, out vehicleCount)
                        && vehicleCount >= 1
                        && vehicleCount <= 20)
                    {
                        break;
                    }

                    Console.WriteLine("Invalid input.");
                }

                // TODO 3: วนรับประเภทรถและชั่วโมง
                int motorcycles = 0;
                int cars = 0;

                decimal totalRevenue = 0m;

                for (int i = 1; i <= vehicleCount; i++)
                {
                    int vehicleType;

                    while (true)
                    {
                        Console.Write(
                            $"Vehicle {i} type (1/2): ");

                        string? typeText = Console.ReadLine();

                        if (int.TryParse(typeText, out vehicleType)
                            && (vehicleType == 1 || vehicleType == 2))
                        {
                            break;
                        }

                        Console.WriteLine("Invalid input.");
                    }

                    int hours;

                    while (true)
                    {
                        Console.Write("Hours: ");

                        string? hoursText = Console.ReadLine();

                        if (int.TryParse(hoursText, out hours)
                            && hours >= 1
                            && hours <= 24)
                        {
                            break;
                        }

                        Console.WriteLine("Invalid input.");
                    }

                    // TODO 4: เลือกอัตราและส่วนลด
                    decimal rate;

                    if (vehicleType == 1)
                    {
                        rate = MotorcycleRate;
                        motorcycles++;
                    }
                    else
                    {
                        rate = CarRate;
                        cars++;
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

                    Console.WriteLine(
                        $"Fee: {netFee:N2} Baht");
                }

                // TODO 6: แสดงรายงานและกลับสู่เมนู
                Console.WriteLine("=== Batch Summary ===");
                Console.WriteLine($"Vehicles: {vehicleCount}");
                Console.WriteLine($"Motorcycles: {motorcycles}");
                Console.WriteLine($"Cars: {cars}");
                Console.WriteLine(
                    $"Total revenue: {totalRevenue:N2} Baht");
            }
        }
    }
}
