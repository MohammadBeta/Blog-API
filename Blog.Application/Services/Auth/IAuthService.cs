using Blog.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Login(LoginRequestDto loginRequestDto);
        Task<AuthResponseDto> Register(RegisterRequestDto registerRequestDto);
    }
}
