namespace CompanyManagement.Business.Models;

public class ServiceResult
{
    public bool Ok { get; init; }
    public string? Error { get; init; }
    public static ServiceResult Success() => new() { Ok = true };
    public static ServiceResult Fail(string e) => new() { Ok = false, Error = e };
}
