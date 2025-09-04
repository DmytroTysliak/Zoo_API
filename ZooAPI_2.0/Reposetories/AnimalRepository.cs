using ZooAPI.Models;
using static ZooAPI_2._0.Reposetories.AnimalRepository;

namespace ZooAPI_2._0.Reposetories
{
    public class AnimalRepository
    {
        public interface IAnimalRepository
        {
            Task<List<Animal>> GetAllAsync();
            Task AddAsync(Animal animal);
        }
    }
   
}
