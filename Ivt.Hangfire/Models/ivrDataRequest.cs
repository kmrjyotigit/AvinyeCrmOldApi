namespace Ivt.Hangfire.Models;

public class Response
{
    public meta meta { get; set; }
    public List<objects> objects { get; set; }
}

public class meta
{
    public int limit { get; set; }
    public string next { get; set; }
    public int offset { get; set; }
    public string previous { get; set; }
    public int total_count { get; set; }
}
public class objects
{
    public string customer_number { get; set; }
    public string uuid { get; set; }
    public string agent_number { get; set; }
    public int call_duration { get; set; }
    public string business_call_type { get; set; }
    public int id { get; set; }
    public int order_id { get; set; }
    public string destination { get; set; }
    public int Call_Type { get; set; }
    public string call_recording { get; set; }
    public string knowlarity_number { get; set; }
    public string start_time { get; set; }
    public string credits_deducted { get; set; }
    public string extension { get; set; }
    public string caller_name { get; set; }
    public string timezone_offset { get; set; }
}
