using Emp.DTOs;

public class BaseResponse<T>
{
    public string Message { get; set; }
    public bool Successful { get; set; }
    public T Data { get; set; }

}