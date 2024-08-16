namespace AvinyeCrm.Support.Application.Shared.Models;

public class TableSearchColoum
{
    public string? matchColoum { get; set; }

    public string? matchValue { get; set; }
}
public class TableSearch
{
    public List<TableSearchColoum>? tableSearchColoums { get; set; }


}
