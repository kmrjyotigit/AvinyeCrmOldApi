using AvinyeCrm.Support.Domain.Dto.SupportActivity;

namespace AvinyeCrm.Support.Application.Wrappers
{
    public class ApiResponse<T>
    {
        public ApiResponse()
        {

        }

        //success response
        public ApiResponse(T data,string heading="" ,string message = "",string status="",List<T> datalist=null)
        {
            if (message.ToLower() == "error".ToLower())
            {
                Succeed = false;
            }
            else
            {
                Succeed = true;
            }
           
            Message = message;
            Data = data;
            listData = datalist;
            Status = status;
            Heading = heading;
        }

        //faild response
        // public ApiResponse(string message)
        // {
        //     if (message.ToLower() == "error".ToLower())
        //     {
        //         Succecced = false;
        //         Message = message;
        //     }
        //     else
        //     {
        //         Succecced = false;
        //         Message = message;
        //     }
        //
        // }

        public bool Succeed { get; set; }
        public string Message { get; set; }
        public List<T> listData { get; set; }
        public List<string> Errors { get; set; }
        public T Data { get; set; }
        public string Status { get; set; }
        public string Heading { get; set; }
    }
}
