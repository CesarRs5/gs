namespace Gamestore.Exceptions;

public class BadRequestException(string message) : Exception(message)
{
}
