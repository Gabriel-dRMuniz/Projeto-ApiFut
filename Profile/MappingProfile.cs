using ApiFut.DTOS;
using ApiFut.Models;
using AutoMapper;

namespace ApiFut.Profiles
{
    public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Liga, LigaReadDto>();
        CreateMap<LigaCreateDto, Liga>();
        CreateMap<TimeCreateDto, Time>();
        CreateMap<Time, TimeReadDto>();
    }
}

}