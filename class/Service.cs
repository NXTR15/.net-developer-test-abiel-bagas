using System;
using System.Collections.Generic;

class Service
{
    public Service() { }
    public void SetParkingSlot(ParkingLot parkingLot, int num)
    {
        parkingLot.setSlot(num);

        Console.WriteLine("Create Parking Lot with : " + num + " slots");
    }

    public void CreateVehicle(ParkingLot parkingLot, int limit)
    {
        int counter = 0;
        foreach (var vehicle in parkingLot.getSlot())
        {
            if (vehicle.Value != null)
            {
                counter++;
            }
        }

        if (counter == limit)
        {
            Console.WriteLine("Slot Full!");
            return;
        }

        string[] data = { null, null };
        Console.WriteLine("Input Vehicle Type : 1. Mobil or 2. Motor\n");
        switch (Console.ReadLine())
        {
            case "1":
                SetVehicleData(data);
                Vehicle mobil = new Vehicle(data[0], data[1], Vehicle.Type.Mobil);
                addVehicleToSlot(mobil, parkingLot);
                Console.WriteLine("Kendaraan masuk : " + mobil.getRegisNumber() + " " + mobil.getColor() + " " + mobil.getType());
                return;
            case "2":
                SetVehicleData(data);
                Vehicle motor = new Vehicle(data[0], data[1], Vehicle.Type.Motor);
                addVehicleToSlot(motor, parkingLot);
                Console.WriteLine("Kendaraan masuk : " + motor.getRegisNumber() + " " + motor.getColor() + " " + motor.getType());
                return;
            default:
                Console.WriteLine($"Input salah!");
                break;
        }
    }

    public void GetAllVehicle(ParkingLot parkingLot)
    {
        Console.WriteLine("Slot : Nomor plat : Warna : Tipe");

        foreach (KeyValuePair<int, Vehicle> keyValuePair in parkingLot.getSlot())
        {
            if (keyValuePair.Value != null)
            {
                int key = keyValuePair.Key;
                Vehicle vehicle = keyValuePair.Value;
                Console.WriteLine($"{key} : {vehicle.getRegisNumber()} : {vehicle.getColor()} : {vehicle.getType()}");
            }
        }
    }

    public void VehicleLeave(ParkingLot parkingLot)
    {
        Console.Write("Slot yang keluar : \n");
        string numString = Console.ReadLine();
        int num = Convert.ToInt32(numString);

        foreach (var vehicle in parkingLot.getSlot())
        {
            if (vehicle.Key == num)
            {
                parkingLot.getSlot()[vehicle.Key] = null;
            }
        }

        Console.WriteLine("Slot number " + num + " is free");
    }

    public void GetVehicleByType(ParkingLot parkingLot)
    {
        Console.Write("Pilih Jenis Kendaraan : \n");
        string choice = Console.ReadLine().ToLower();
        switch (choice)
        {
            case "mobil":
                Console.WriteLine(chosenType(parkingLot, Vehicle.Type.Mobil));
                break;
            case "motor":
                Console.WriteLine(chosenType(parkingLot, Vehicle.Type.Motor));
                break;
            default:
                Console.WriteLine("Jenis kendaraan tidak ada!");
                break;
        }
    }

    public void GetVehicleByPlateNumber(ParkingLot parkingLot)
    {
        Console.Write("Masukkan plat kendaraan : \n");
        string data = Console.ReadLine();
        foreach (var vehicle in parkingLot.getSlot())
        {
            if (vehicle.Value.getRegisNumber() == data)
            {
                Console.WriteLine($"Kendaraan berada di slot {vehicle.Key}");
                return;
            }
        }

        Console.WriteLine("Not Found");
    }

    public void GetVehicleByOddOrEvenPlate(ParkingLot parkingLot)
    {
        Console.Write("Pilih ganjil atau genap : \n");
        string data = Console.ReadLine().ToLower();
        switch (data)
        {
            case "ganjil":
                foreach (var vehicle in parkingLot.getSlot())
                {
                    if (vehicle.Value.getOnlyPlateNumber() % 2 >= 1)
                    {
                        Console.WriteLine($"{vehicle.Value.getRegisNumber()}");
                    }
                }
                break;
            case "genap":
                foreach (var vehicle in parkingLot.getSlot())
                {
                    if (vehicle.Value.getOnlyPlateNumber() % 2 == 0)
                    {
                        Console.WriteLine($"{vehicle.Value.getRegisNumber()}");
                    }
                }
                break;
            default:
                Console.WriteLine("Masukkan Ganjil atau genap saja!");
                break;
        }
    }

    public void GetVehicleByColor(ParkingLot parkingLot)
    {
        Console.Write("Masukkan Warna : \n");
        string data = Console.ReadLine().ToLower();

        Console.WriteLine("Data Mobil dengan warna : " + data);

        foreach (var vehicle in parkingLot.getSlot())
        {
            if (vehicle.Value.getColor().ToLower() == data)
            {
                Console.WriteLine($"{vehicle.Value.getRegisNumber()} in slot {vehicle.Key}");
            }
            else
            {
                continue;
            }
        }
    }

    private void SetVehicleData(string[] data)
    {
        Console.WriteLine("Masukkan plat nomor\n");
        data[0] = Console.ReadLine();
        Console.WriteLine("Masukkan Warna\n");
        data[1] = Console.ReadLine();
    }

    private void addVehicleToSlot(Vehicle vehicle, ParkingLot parkingLot)
    {
        foreach (var slot in parkingLot.getSlot())
        {
            if (slot.Value == null)
            {
                Console.WriteLine("Kendaraan Masuk di : " + slot.Key);
                parkingLot.getSlot()[slot.Key] = vehicle;

                break;
            }
        }
    }

    private string chosenType(ParkingLot parkingLot, Vehicle.Type type)
    {
        int counter = 0;
        foreach (var vehicle in parkingLot.getSlot())
        {
            if (vehicle.Value.getType() == type)
            {
                counter++;
            }
        }

        return "Total vehicle with type " + type + " is " + counter.ToString();
    }
}