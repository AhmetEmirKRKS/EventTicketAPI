using AutoMapper;
using EventTicketAPI.DTOs;
using EventTicketAPI.Entities;

namespace EventTicketAPI.MappingProfiles
{
    public class EventProfile : Profile
    {
        public EventProfile()
        {
            // Kaynaktan -> Hedefe
            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString())); //Enum'ı JSON formatına getirmek için kullanıyoruz(enum'lar integer'dır)

            CreateMap<CreateEventDto, Event>();
        }
    }
}
