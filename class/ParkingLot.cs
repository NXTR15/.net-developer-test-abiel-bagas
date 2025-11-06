using System.Collections.Generic;

class ParkingLot
{
    private Dictionary<int, Vehicle> slot = new Dictionary<int, Vehicle>();

    public ParkingLot()
    {

    }

    public Dictionary<int, Vehicle> getSlot()
    {
        return slot;
    }

    public void setSlot(int slotAmount)
    {
        for (int i = 1; i < slotAmount + 1; i++)
        {
            slot.Add(i, null);
        }
    }
}