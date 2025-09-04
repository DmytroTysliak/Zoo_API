using AutoMapper;
using ZooAPI.Models;
using ZooAPI_2._0.Models;

namespace ZooAPI_2._0.Profiles
{
    public class AnimalProfile : Profile
    {
        public AnimalProfile()
        {
            CreateMap<Animal, AnimalDto>().ReverseMap();
        }
    }
}
