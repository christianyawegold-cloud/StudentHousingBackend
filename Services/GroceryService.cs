using Microsoft.AspNetCore.Http.HttpResults;

namespace Student_Housing.Services;
using Student_Housing;

public class GroceryService
{
    List<Grocery> groceries = new List<Grocery>();
    int nextId = 0;

    public List<Grocery> Groceries()
    {
        return groceries;
    }

    public void AddGrocery(Grocery grocery)
    {
        grocery.Id = nextId;
        nextId++;
        groceries.Add(grocery);
    }

    public void UpdateGrocery(int id, bool isPurchased)
    {
        Console.WriteLine(id);
        Console.WriteLine(isPurchased);
        foreach (var grocery in groceries)
        {
            if (grocery.Id == id)
            {
                grocery.IsPurchased = isPurchased;
            }
        }
    }
    
    public GroceryService()
    {

    }
}

