using Cwiczenia5.Data;
using Cwiczenia5.DTOs;
using Cwiczenia5.Entities;
using Cwiczenia5.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Cwiczenia5.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcListItemDto>> GetAllPcsAsync()
    {
        return await _context.Pcs
            .Select(pc => new PcListItemDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcWithComponentsDto> GetPcWithComponentsAsync(int id)
    {
        var pc = await _context.Pcs
            .Where(p => p.Id == id)
            .Select(p => new PcWithComponentsDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PcComponents.Select(pcc => new PcComponentItemDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDetailDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.ComponentManufacturer.Id,
                            Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                            FullName = pcc.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcc.Component.ComponentType.Id,
                            Abbreviation = pcc.Component.ComponentType.Abbreviation,
                            Name = pcc.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found.");

        return pc;
    }

    public async Task<PcListItemDto> CreatePcAsync(CreatePcDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcListItemDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PcListItemDto> UpdatePcAsync(int id, UpdatePcDto dto)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found.");

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return new PcListItemDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task DeletePcAsync(int id)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} not found.");

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();
    }
}