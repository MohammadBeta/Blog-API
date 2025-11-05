using AutoMapper;
using Blog.Application.DTOs.Auth;
using Blog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Mapping
{
    class AppMapper: Profile
    {
        public AppMapper()
        {
             CreateMap<User, AuthResponseDto>();
             CreateMap<RegisterRequestDto, User>();
        }
    }
}
