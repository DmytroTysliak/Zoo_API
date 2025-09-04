
using AutoMapper;
using ZooAPI.Models;
using ZooAPI_2._0.Models;
using static ZooAPI_2._0.Reposetories.AnimalRepository;

public class AnimalService
{
    private readonly IAnimalRepository _repo;
    private readonly IMapper _mapper;

    public AnimalService(IAnimalRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<AnimalDto>> GetAllAsync()
    {
        var animals = await _repo.GetAllAsync();
        return _mapper.Map<List<AnimalDto>>(animals);
    }

    public async Task AddAsync(AnimalDto dto)
    {
        var entity = _mapper.Map<Animal>(dto);
        await _repo.AddAsync(entity);
    }
}
