using AutoMapper;
using EventTicketAPI.DTOs;
using EventTicketAPI.Entities;

namespace EventTicketAPI.MappingProfiles
{
    public class BookingProfile : Profile
    {
        public BookingProfile()
        {
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.EventName, opt => opt.MapFrom(src => src.Event.Name))
                .ForMember(dest => dest.EventDate, opt => opt.MapFrom(src => src.Event.Date))
                .ForMember(dest => dest.EventLocation, opt => opt.MapFrom(src => src.Event.Location));
        }
    }
}
