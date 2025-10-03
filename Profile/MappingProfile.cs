using AutoMapper;
using ApiFut.Models;
using ApiFut.DTOS;

namespace ApiFut.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Time, TimeReadDto>();
            CreateMap<TimeCreateDto, Time>();

            CreateMap<Liga, LigaReadDto>();
            CreateMap<LigaCreateDto, Liga>();
        }
    }
}
