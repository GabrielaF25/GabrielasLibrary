using GabrielasLibrary.Entities;

namespace GabrielasLibrary.CommonClasses;

public class ResultResponse<T>
{
    public string Reason { get; set; } = string.Empty;
    public bool Status { get; set; }
    public T? Data { get; set; }

    public static ResultResponse<T> Success(T? value) => new()
    { 
        Status = true, 
        Data = value
    };

    public static ResultResponse<T> Failed(string reason) => new() 
    { 
        Status = false, 
        Reason = reason 
    };
}

