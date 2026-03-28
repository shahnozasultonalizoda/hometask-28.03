namespace Hometask1;
public class Person
{
    private string Name ;
    private string Address ;
    public Person(string name , string address)
    {
        Name = name;
        Address = address;
    }

    public void SetAddress(string address)
    {
        Address = address;
    }

    public string GetName()
    {
        return Name;
    }

    public string GetAdress()
    {
        return Address;
    }

    public string ToString()
    {
        return $"{Name} {Address}";
    }


}

