using AutoMapper;
using EventTicketAPI.DTOs;
using EventTicketAPI.Entities;

namespace EventTicketAPI.MappingProfiles
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username));
        }
    }
}
