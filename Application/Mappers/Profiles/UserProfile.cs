using Application.Features.Users;
using AutoMapper;
using Domain.Models;

namespace Application.Mappers.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.Login, opt => opt.MapFrom(src => src.Login.Value))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName.Value))
                .ForMember(dest => dest.Mail, opt => opt.MapFrom(src => src.Mail.Value))
                .ForMember(dest => dest.IdStatus, opt => opt.MapFrom(src => src.IdStatus.Value))
                .ForMember(dest => dest.IdRole, opt => opt.MapFrom(src => src.IdRole.Value));
        }
    }
}
