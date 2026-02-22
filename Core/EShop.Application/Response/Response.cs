using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EShop.Application.Response;


public class Response<T>
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; }
    public T? Data { get; init; }

    private Response(bool isSuccess, string message, T? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static Response<T> Success(T data, string message = "Success")
        => new(true, message, data);

    public static Response<T> Fail(string message)
        => new(false, message, default);
    public static Response<T> Fail()
    => new(false, "Fail", default);
}