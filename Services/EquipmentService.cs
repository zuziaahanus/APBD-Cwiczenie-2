
public class EquipmentService
{
    private readonly List<Equipment> equipmentList = new List<Equipment>();

    public void AddEquipment(Equipment equipment)
    {
        equipmentList.Add(equipment);
    }

    public List<Equipment> GetAllEquipment()
    {
        return equipmentList;
    }

    public List<Equipment> GetAvailableEquipment()
    {
        return equipmentList.Where(e => e.IsAvailable).ToList();
    }

    public Equipment? FindEquipment(Guid id)
    {
        return equipmentList.FirstOrDefault(e => e.Id == id);
    }

    public void MarkUnavailable(Guid id)
    {
        Equipment? equipment = FindEquipment(id);

        if (equipment == null)
            throw new InvalidOperationException("Nie znaleziono sprzętu.");

        equipment.MarkUnavailable();
    }

    public List<Equipment> GetUnavailableEquipment()
    {
        return equipmentList.Where(e => !e.IsAvailable).ToList();
    }

    public List<Equipment> FindEquipmentByName(string name)
    {
        return equipmentList
            .Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
