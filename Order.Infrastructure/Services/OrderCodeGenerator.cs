using System.Security.Cryptography;
using Order.Application.Contracts;

namespace Order.Infrastructure.Services;

// a code of 10 digits (it may start with 0). RandomNumberGenerator is used, not Random: the next code can't be guessed
// from the previous ones, and every digit has the same chance (no bias)
public class OrderCodeGenerator : IOrderCodeGenerator
{
    private const int CodeLength = 10;

    public string Generate()
    {
        var code = new char[CodeLength];

        for (var i = 0; i < CodeLength; i++)
        {
            code[i] = (char)('0' + RandomNumberGenerator.GetInt32(10));
        }

        return new string(code);
    }
}
