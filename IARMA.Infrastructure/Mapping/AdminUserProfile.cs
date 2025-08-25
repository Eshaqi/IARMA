using AutoMapper;
using IARMA.Application.DTOs;
using IARMA.Application.Features.AdminUser.Command.AssignUserRoles;
using IARMA.Application.Features.AdminUser.Command.UpdateUserRoles;
using IARMA.Application.Features.AdminUser.Queries;
using IARMA.Domain.Identity;

namespace IARMA.Infrastructure.Mapping;

public class AdminUserProfile : Profile
{
    public AdminUserProfile()
    {
        CreateMap<ApplicationUser, AdminUserDto>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
           .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
           .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
           .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
           .ForMember(dest => dest.Roles, opt => opt.Ignore())
           .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
           .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
           .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country));


        CreateMap<AssignUserRolesCommand, UserRoleOperationResultDto>()
            .ForMember(dest => dest.Success, opt => opt.Ignore());

        CreateMap<UpdateUserRolesCommand, UserRoleOperationResultDto>()
            .ForMember(dest => dest.Success, opt => opt.Ignore());

        CreateMap<GetUserRoleQuery, UserRolesDto>()
            .ForMember(dest => dest.Roles, opt => opt.Ignore());

        CreateMap<IsInRoleQuery, UserInRoleDto>()
            .ForMember(dest => dest.IsInRole, opt => opt.Ignore());
    }
}
