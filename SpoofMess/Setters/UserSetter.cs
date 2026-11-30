using CommonObjects.DTO;
using SpoofMess.Models;

namespace SpoofMess.Setters;

public static class UserSetter
{
    extension(UserDTO userDTO)
    {
        public User Set() =>
        new()
        {
            Avatar = new()
            {
                Token = userDTO.AvatarToken,
            },
            Login = userDTO.Login,
            Name = userDTO.Name,
        };
    }
}