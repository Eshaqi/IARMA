using AutoMapper;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;

namespace IARMA.Infrastructure.Mapping;

public class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<ApplicationRole, RoleResponseDto>()
            .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Name));
    }
}
