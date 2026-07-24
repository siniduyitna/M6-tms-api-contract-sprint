namespace TmsApi.Api;

public class TmsDataException : Exception
{
    public TmsDataException(string message) : base(message) { }
}