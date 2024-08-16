using System.Text.RegularExpressions;

namespace AvinyeCrm.Support.Application.Shared.Utilities;

public partial class StringUtilities
{
    public string ReplaceAllWhiteSpace(string str)
    {
        var output = MyRegex().Replace(str, "");
        return output;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex MyRegex();
}
