using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace MagicCarpetWebApi;

public class AuthOptions
{
    public const string ISSUER = "MagicCarpet_AuthServer"; // издатель токена
    public const string AUDIENCE = "MagicCarpetl_AuthClient"; // потребитель токена
    const string KEY = "catsecret_secretsecretsecretkey!123";   // ключ для шифрации
    public static SymmetricSecurityKey GetSymmetricSecurityKey() => new(Encoding.UTF8.GetBytes(KEY));
}
