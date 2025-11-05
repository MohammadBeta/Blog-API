using AutoMapper;
using Blog.Application.DTOs.Auth;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AuthService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<AuthResponseDto> Login(LoginRequestDto loginRequestDto)
        {
            User? user = await _unitOfWork.Users.GetUserByEmail(loginRequestDto.Email);
            if (user == null || user.PasswordHash != loginRequestDto.Password)//Need decrypt pass
            {
                throw new Exception("Invalid credentials");
            }

            string token = "userToken";

            AuthResponseDto authResponseDto = _mapper.Map<User, AuthResponseDto>(user);
            authResponseDto.Token = token;

            return authResponseDto;
        }

        public async Task<AuthResponseDto> Register(RegisterRequestDto registerRequestDto)
        {
            User? user = await _unitOfWork.Users.GetUserByEmailOrUserName(registerRequestDto.Email, registerRequestDto.UserName);
            if (user != null)
            {
                if (user.UserName == registerRequestDto.UserName)
                {
                    throw new Exception("Username already exists");
                }
                if (user.Email == registerRequestDto.Email)
                {
                    throw new Exception("Email already exists");
                }
            }
            User newUser = _mapper.Map<RegisterRequestDto, User>(registerRequestDto);
            newUser.PasswordHash = registerRequestDto.Password; //Need encrypt pass
            string token = "userToken";

            await _unitOfWork.Users.AddAsync(newUser);

            AuthResponseDto authResponseDto = _mapper.Map<User, AuthResponseDto>(newUser);
            authResponseDto.Token = token;

            await _unitOfWork.SaveChangesAsync();

            return authResponseDto;
        }
    }
}
