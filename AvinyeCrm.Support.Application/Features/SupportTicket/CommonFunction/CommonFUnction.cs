namespace AvinyeCrm.Support.Application.Features.SupportTicket.CommonFunction;

public class CommonFUnction
{
    public string GetNormalizedMobileNo(string mobileNo)
    {
        return mobileNo.Length switch
        {
            12 => mobileNo.Substring(2, 10),
            13 => mobileNo.Substring(3, 10),
            _ => mobileNo,
        };
    }
}
