using AutoMapper;
using Blog.Application.DTOs.Auth;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly PasswordHasher<User> _hasher = new();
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

            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, loginRequestDto.Password) == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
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
                throw new InvalidOperationException(
                    user.UserName == registerRequestDto.UserName
                    ? "Username already exists"
                    : "Email already exists");
            }
            User newUser = _mapper.Map<RegisterRequestDto, User>(registerRequestDto);
            newUser.PasswordHash = _hasher.HashPassword(newUser, registerRequestDto.Password);
            string token = "userToken";

            await _unitOfWork.Users.AddAsync(newUser);

            AuthResponseDto authResponseDto = _mapper.Map<User, AuthResponseDto>(newUser);
            authResponseDto.Token = token;

            await _unitOfWork.SaveChangesAsync();

            return authResponseDto;
        }
    }
}
