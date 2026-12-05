namespace NhaMinh.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Một danh mục có nhiều món nước
    public List<Drink> Drinks { get; set; } = new();
}