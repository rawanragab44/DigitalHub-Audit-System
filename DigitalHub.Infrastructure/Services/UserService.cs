using DigitalHub.Application.Dtos;
using DigitalHub.Application.Interfaces.IRepository;
using DigitalHub.Application.Interfaces.IServices;
using DigitalHub.Domain.Entities;

namespace DigitalHub.Application.Services;

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _repo;
    public UserService(IGenericRepository<User> repo) => _repo = repo;

    public async Task<IEnumerable<UserDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(u => new UserDto(u.Id, u.FullName, u.Email));

    public async Task<int> CreateAsync(CreateUserDto dto)
    {
        var user = new User { FullName = dto.FullName, Email = dto.Email };
        await _repo.AddAsync(user);
        await _repo.SaveChangesAsync();
        return user.Id;
    }
}

