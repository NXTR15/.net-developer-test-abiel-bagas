using System;

class Vehicle
{
    private string regisNumber;
    private string color;
    private Type type;
    public enum Type
    {
        Mobil,
        Motor
    }

    public Vehicle(string regisNumber, string color, Type type)
    {
        this.regisNumber = regisNumber;
        this.color = color;
        this.type = type;
    }

    public string getRegisNumber()
    {
        return regisNumber;
    }

    public string getColor()
    {
        return color;
    }

    public Type getType()
    {
        return type;
    }

    public int getOnlyPlateNumber()
    {
        return Convert.ToInt32(regisNumber.Split('-')[1]);
    }
}