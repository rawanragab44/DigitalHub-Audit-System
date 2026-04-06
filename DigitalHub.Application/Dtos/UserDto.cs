using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Dtos
{
    public record CreateUserDto(string FullName, string Email);
    public record UserDto(int Id, string FullName, string Email);
}
