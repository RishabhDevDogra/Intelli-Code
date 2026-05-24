using Intelli_Code.Models;
using Intelli_Code.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Intelli_Code.Services;

public class DocumentChunkService
{
    private readonly AppDbContext _dbContext;

    public DocumentChunkService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<DocumentChunkModel>> GetAllAsync()
    {
        return await _dbContext.DocumentChunks.ToListAsync();
    }

    public async Task<DocumentChunkModel?> GetByIdAsync(Guid id)
    {
        return await _dbContext.DocumentChunks.FindAsync(id);
    }

    public async Task<DocumentChunkModel> CreateAsync(DocumentChunkModel model)
    {
        model.Id = Guid.NewGuid();
        _dbContext.DocumentChunks.Add(model);
        await _dbContext.SaveChangesAsync();
        return model;
    }
}
