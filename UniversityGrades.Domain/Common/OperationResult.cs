namespace UniversityGrades.Domain.Common;

public class OperationResult
{
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
    public dynamic? Data { get; set; }

    public static OperationResult Ok(string message, dynamic? data = null)
        => new() { Success = true, Message = message, Data = data };

    public static OperationResult Fail(string message)
        => new() { Success = false, Message = message };
}
