
using Microsoft.AspNetCore.Authentication;

namespace API.Entities;

public class AppUser
{
    public string Id {get; set;} = Guid.NewGuid().ToString(); // krijoj id si string guid, dhe e inicializoj me nje vlere fillesstare
    public required string DisplayName {get; set;}
    public string? Email {get; set;}  // ? e ben nullable

    public required byte[] PasswordHash {get; set;}
    public required byte[] PasswordSalt {get; set;}
}
