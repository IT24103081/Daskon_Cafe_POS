namespace daskoncafe_pos.Services;

using daskoncafe_pos.Models;
using System.Collections.Generic;
using System.Linq;

public class MenuService
{
    private readonly List<MenuItem> _menuItems = new();
    private int _nextId = 1;

    public MenuService()
    {
        InitializeSampleMenu();
    }

    public List<MenuItem> GetAllItems() => _menuItems;

    public MenuItem? GetItemById(int id) => _menuItems.FirstOrDefault(m => m.Id == id);

    public List<MenuItem> GetItemsByCategory(string category) =>
        _menuItems.Where(m => m.Category == category).ToList();

    public List<string> GetCategories() => _menuItems.Select(m => m.Category).Distinct().ToList();

    public MenuItem AddMenuItem(MenuItem item)
    {
        item.Id = _nextId++;
        _menuItems.Add(item);
        return item;
    }

    public bool UpdateMenuItem(int id, MenuItem updatedItem)
    {
        var item = GetItemById(id);
        if (item == null) return false;

        item.Name = updatedItem.Name;
        item.Description = updatedItem.Description;
        item.Price = updatedItem.Price;
        item.Category = updatedItem.Category;
        item.IsAvailable = updatedItem.IsAvailable;
        item.PrepTime = updatedItem.PrepTime;
        return true;
    }

    public bool DeleteMenuItem(int id)
    {
        var item = GetItemById(id);
        if (item == null) return false;
        _menuItems.Remove(item);
        return true;
    }

    private void InitializeSampleMenu()
    {
        AddMenuItem(new MenuItem
        {
            Name = "Espresso",
            Description = "Strong black coffee",
            Price = 2.50m,
            Category = "Coffee",
            PrepTime = 2
        });

        AddMenuItem(new MenuItem
        {
            Name = "Latte",
            Description = "Coffee with steamed milk",
            Price = 3.50m,
            Category = "Coffee",
            PrepTime = 3
        });

        AddMenuItem(new MenuItem
        {
            Name = "Croissant",
            Description = "Fresh buttery croissant",
            Price = 3.00m,
            Category = "Pastries",
            PrepTime = 1
        });

        AddMenuItem(new MenuItem
        {
            Name = "Caesar Salad",
            Description = "Fresh salad with caesar dressing",
            Price = 8.50m,
            Category = "Salads",
            PrepTime = 5
        });

        AddMenuItem(new MenuItem
        {
            Name = "Chicken Sandwich",
            Description = "Grilled chicken on whole wheat bread",
            Price = 9.99m,
            Category = "Sandwiches",
            PrepTime = 7
        });
    }
}
