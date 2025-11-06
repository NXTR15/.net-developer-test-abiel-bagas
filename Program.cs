using System;
using System.Collections.Generic;

namespace ParkingSystemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Service service = new Service();

            ParkingLot parkingLot = new ParkingLot();

            int limit = 0;
            while (true)
            {
                Console.WriteLine("Pilih Opsi : \n 1. Set Parking Lot \n 2. Kendaraan Masuk \n 3. Cek Parking Lot \n 4. Kendaraan Keluar \n 5. List tipe kendaraan \n 6. Cari Kendaraan \n 7. Cari nomor plat ganjil atau genap \n 8. Cari kendaraan dengan warna spesifik \n 0. Exit \n");
                switch (Console.ReadLine())
                {
                    case "0":
                        return;
                    case "1":
                        Console.Write("How many Parking Lot?\n");
                        string numString = Console.ReadLine();
                        limit = Convert.ToInt32(numString);
                        service.SetParkingSlot(parkingLot, limit);
                        break;
                    case "2":
                        service.CreateVehicle(parkingLot, limit);
                        break;
                    case "3":
                        service.GetAllVehicle(parkingLot);
                        break;
                    case "4":
                        service.VehicleLeave(parkingLot);
                        break;
                    case "5":
                        service.GetVehicleByType(parkingLot);
                        break;
                    case "6":
                        service.GetVehicleByPlateNumber(parkingLot);
                        break;
                    case "7":
                        service.GetVehicleByOddOrEvenPlate(parkingLot);
                        break;
                    case "8":
                        service.GetVehicleByColor(parkingLot);
                        break;
                    default:
                        Console.WriteLine($"Unknown type: {Console.ReadLine()}");
                        return;
                }
            }
        }
    }
}
