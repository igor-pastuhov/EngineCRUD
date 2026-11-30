namespace EngineCRUD.Models;

public class Engine
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Power { get; set; }      
    public decimal Cost { get; set; }   
}