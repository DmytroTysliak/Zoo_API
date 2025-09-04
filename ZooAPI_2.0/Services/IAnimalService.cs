using ZooAPI.Models;

namespace ZooAPI.Services
{
    public interface IAnimalService
    {
        List<Animal> GetAll();
        Animal GetById(Guid id);
        Animal Add(AddAnimalRequest request);
        bool Delete(Guid id);
        Animal Feed(Guid id, int foodAmount, out string error);
    }
}

