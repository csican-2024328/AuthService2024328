namespace AuthService2024328.Application.Interface;

public class BusinessException : Exception
{
    public string ErrorCode { get; }
 
    public BusinessException(string errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
 
    public BusinessException(string errorCode)
}