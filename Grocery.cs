namespace Student_Housing;

public class Grocery
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public bool IsPurchased { get; set; }
}

public class GroceryList
{
    public List<Grocery> Items { get; set; }
}