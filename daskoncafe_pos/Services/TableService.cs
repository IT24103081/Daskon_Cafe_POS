namespace daskoncafe_pos.Services;

using daskoncafe_pos.Models;
using System.Collections.Generic;
using System.Linq;

public class TableService
{
    private readonly List<Table> _tables = new();
    private int _nextTableId = 1;

    public TableService(int numberOfTables = 10)
    {
        InitializeTables(numberOfTables);
    }

    public List<Table> GetAllTables() => _tables;

    public Table? GetTableById(int id) => _tables.FirstOrDefault(t => t.Id == id);

    public Table? GetTableByNumber(int tableNumber) => _tables.FirstOrDefault(t => t.TableNumber == tableNumber);

    public List<Table> GetAvailableTables() => _tables.Where(t => !t.IsOccupied).ToList();

    public List<Table> GetOccupiedTables() => _tables.Where(t => t.IsOccupied).ToList();

    public bool OccupyTable(int tableNumber, Order order)
    {
        var table = GetTableByNumber(tableNumber);
        if (table == null || table.IsOccupied) return false;

        table.IsOccupied = true;
        table.CurrentOrderId = order.Id;
        table.CurrentOrder = order;
        order.TableNumber = tableNumber;

        return true;
    }

    public bool ReleaseTable(int tableNumber)
    {
        var table = GetTableByNumber(tableNumber);
        if (table == null || !table.IsOccupied) return false;

        table.IsOccupied = false;
        table.CurrentOrderId = null;
        table.CurrentOrder = null;

        return true;
    }

    public int GetAvailableTableCount() => GetAvailableTables().Count;

    public int GetOccupiedTableCount() => GetOccupiedTables().Count;

    private void InitializeTables(int numberOfTables)
    {
        for (int i = 1; i <= numberOfTables; i++)
        {
            _tables.Add(new Table
            {
                Id = _nextTableId++,
                TableNumber = i,
                Capacity = i <= 4 ? 2 : (i <= 7 ? 4 : 6),
                IsOccupied = false
            });
        }
    }
}
