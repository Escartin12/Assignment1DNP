using Entities;

namespace RepositoryContracts;

public interface IPostRepository
{
    Task<Entities.Post> AddAsync(Entities.Post post);
    Task UpdateAsync(Entities.Post post);
    Task DeleteAsync(int id);
    Task<Entities.Post> GetSingleAsync(int id);
    IQueryable<Entities.Post> GetMany();
    
}