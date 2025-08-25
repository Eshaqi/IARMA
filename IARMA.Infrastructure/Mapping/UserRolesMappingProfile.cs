
using AutoMapper;
using IARMA.Application.DTOs;
using IARMA.Application.Features.AdminUser.Command.AssignUserRoles;
using IARMA.Application.Features.AdminUser.Command.UpdateUserRoles;
using IARMA.Application.Features.AdminUser.Queries;

namespace IARMA.Infrastructure.Mapping;

public class UserRolesMappingProfile : Profile
{
    public UserRolesMappingProfile()
    {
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
