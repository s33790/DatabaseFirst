using DatabaseFirst.DTOs;

namespace DatabaseFirst.Services;

public interface IDbService
{
    Task<IEnumerable<GetPatientInfoDto>> GetPatientInfo(string? search);
    Task AssignBedToPatient(string pesel, AssignBedDto dto);
}