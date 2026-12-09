using Microsoft.AspNetCore.Mvc;
using Student_Housing;
using Student_Housing.Services;

[ApiController]
[Route("api/[controller]")]
public class GroceryController : ControllerBase
{
    private readonly GroceryService _groceryService;

    public GroceryController(GroceryService groceryService)
    {
        _groceryService = groceryService;
    }
    
    [HttpGet]
    public IActionResult GetGroceries()
    {
        Console.WriteLine("controller function GetGrocery updated");
        return Ok(_groceryService.Groceries());
    }

    [HttpPost]
    public IActionResult AddGrocery(GroceryList grocery)
    {
        foreach (var item in grocery.Items)
        {
            Console.WriteLine("controller function AddGrocery updated");
            _groceryService.AddGrocery(item); 
        }
        return Ok(grocery);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateGrocery(int id, Grocery grocery)
    {
        Console.WriteLine("controller function UpdateGrocery updated");
        _groceryService.UpdateGrocery(id, grocery.IsPurchased);
        return Ok(grocery);
    }
}

