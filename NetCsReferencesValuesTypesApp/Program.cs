// Value types
// int, byte, short, long, sbyte, uint, ushort, ulong
// float, double, decimal
// bool, char
// struct

// Refernces types
// string, class

SValue sValueOne = new SValue();

sValueOne.value = 100;
Console.WriteLine(sValueOne.value);

SValue sValueTwo = sValueOne;
sValueTwo.value = 200;
Console.WriteLine(sValueOne.value);

Console.WriteLine();

CValue cValueOne = new CValue();

cValueOne.value = 100;
Console.WriteLine(cValueOne.value);

CValue cValueTwo = new CValue();
cValueTwo.value = cValueOne.value;
cValueTwo.value = 200;
Console.WriteLine(cValueOne.value);


struct SValue
{
    public int value;
}

class CValue
{
    public int value;
}


