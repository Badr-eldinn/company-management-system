namespace CompanyManagement.Business.Services;

public interface ITokenService { (string Token, DateTime Expires) Create(string userId, string email, string name, IEnumerable<string> roles); }
