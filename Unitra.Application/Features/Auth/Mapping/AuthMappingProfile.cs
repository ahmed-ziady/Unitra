using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Unitra.Application.Features.Auth.DTOs;
using Unitra.Application.Features.Auth.Login;
using Unitra.Application.Features.Auth.Register;

namespace Unitra.Application.Features.Auth.Mapping
{
    public class AuthMappingProfile : Profile
    {
      
        public AuthMappingProfile()
        {
            CreateMap<RegisterRequestDto, RegisterCommand>();
            CreateMap<LoginRequestDto, LoginCommand>();
        }

        
    }
}
