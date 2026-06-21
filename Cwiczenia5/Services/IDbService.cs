using Cwiczenia5.DTOs;

namespace Cwiczenia5.Services;

public interface IDbService
{
    Task<IEnumerable<PcListItemDto>> GetAllPcsAsync();
    Task<PcWithComponentsDto> GetPcWithComponentsAsync(int id);
    Task<PcListItemDto> CreatePcAsync(CreatePcDto dto);
    Task<PcListItemDto> UpdatePcAsync(int id, UpdatePcDto dto);
    Task DeletePcAsync(int id);
}