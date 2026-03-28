namespace Task1;

public class Person
{
    private string _name;
    private string _address;

    public Person(string Name, string Address)
    {
        _name = Name;
        _address = Address;
    }

    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address;
    }

    public void SetAddress(string address)
    {
        _address = address;
    }

    public override string ToString()
    {
        return $"{_name} {_address} ";
    }
}
