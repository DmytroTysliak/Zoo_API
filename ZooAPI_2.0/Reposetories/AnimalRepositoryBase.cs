using Microsoft.EntityFrameworkCore;
using ZooAPI.Models;
using ZooAPI_2._0.ZooDb;
using static ZooAPI_2._0.Reposetories.AnimalRepository;

namespace ZooAPI_2._0.Reposetories
{
    public class AnimalRepositoryBase : IAnimalRepository
    {
        private readonly ZooDbContext _context;

        public AnimalRepositoryBase(ZooDbContext context)
        {
            _context = context;
        }

        public async Task<List<Animal>> GetAllAsync()
            => await _context.Animals.ToListAsync();

        public async Task AddAsync(Animal animal)
        {
            await _context.Animals.AddAsync(animal);
            await _context.SaveChangesAsync();
        }
    }

}