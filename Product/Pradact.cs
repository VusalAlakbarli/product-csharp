using System;   

public class Pradact
{
    private string name;
    private string color;
    private int count;
    private string size;
    private DateTime? expirydate;

    public Pradact(string name, string color, int count, string size, DateTime? expirydate = null)
    {
        this.name = name;
        this.color = color;
        this.count = count;
        this.size = size;
        this.expirydate = expirydate;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public int Count
    {
        get { return count; }
        set {  count = value; }
    }

    public string GetData() {
        string dateInfo = expirydate.HasValue ? expirydate.Value.ToString("dd.MM.yyyy") : "Yoxdur";
        return $"Mehsul: {name} | Reng: {color} | Say: {count} | Olcu: {size} | Son Tarix: {dateInfo}";
    }
}
