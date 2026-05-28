using DatabaseFirst.Data;
using DatabaseFirst.DTOs;
using DatabaseFirst.Exceptions;
using DatabaseFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DatabaseFirst.Services;

public class DbService : IDbService
{
    private readonly HospitalContext _context;
    public DbService(HospitalContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetPatientInfoDto>> GetPatientInfo(string? search)
    {
        var res = await _context.Patients
            .Where(p =>
                string.IsNullOrEmpty(search) ||
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%")) 
            .Select(p => new GetPatientInfoDto()
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = p.Admissions.Select(a => new GetAdmissionsInfoDto()
                {
                    Id =  a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate =  a.DischargeDate,
                    Ward = new GetWardInfoDto()
                    {
                        Id = a.Ward.Id,
                        Name = a.Ward.Name,
                        Description = a.Ward.Description,
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(b => new GetBedAssignmentsInfoDto()
                {
                    Id = b.Id,
                    From =  b.From,
                    To =  b.To,
                    Bed =  new GetBedInfoDto()
                    {
                        Id = b.Bed.Id,
                        BedType = new GetBedTypeInfoDto()
                        {
                            Id =  b.Bed.BedType.Id,
                            Name = b.Bed.BedType.Name,
                            Description = b.Bed.BedType.Description,
                        },
                        Room = new GetRoomInfoDto()
                        {
                            Id = b.Bed.Room.Id,
                            HasTv =  b.Bed.Room.HasTv,
                            Ward = new GetWardInfoDto()
                            {
                                Id =  b.Bed.Room.Ward.Id,
                                Name = b.Bed.Room.Ward.Name,
                                Description = b.Bed.Room.Ward.Description,
                            }
                        }
                    }
                }).ToList() 
            }).ToListAsync();

        if (res.IsNullOrEmpty())
        {
            throw new NotFoundException("No patients found");
        }
        
        return res;
    }

    public async Task AssignBedToPatient(string pesel, AssignBedDto dto)
    {
        var anyPatient = await _context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!anyPatient)
        {
            throw new NotFoundException($"Patient not found with {pesel} ");
        }
        
        var beds = await _context.Beds
            .Include(b => b.BedAssignments)
            .Where(b => b.BedType.Name == dto.BedType && b.Room.Ward.Name == dto.Ward)
            .ToListAsync();

        if (!beds.Any())
        {
            throw new NotFoundException($"Bed not found in {dto.Ward} with type {dto.BedType}");
        }
        
        if (dto.To.HasValue && dto.To <= dto.From)
        {
            throw new BadRequestException("To must be before From");
        }
        
        Bed? availableBed = null;

        foreach (var bed in beds)
        {
            bool overlaps = bed.BedAssignments.Any(b => 
                dto.From < (b.To ?? DateTime.MaxValue) && (dto.To ?? DateTime.MaxValue) > b.From
            );

            if (!overlaps)
            {
                availableBed = bed;
                break;
            }
        }

        if (availableBed == null)
        {
            throw new NotFoundException($"All beds in {dto.Ward} with type {dto.BedType} are occupied");
        }
        
        var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var assign = new BedAssignment()
            {
                PatientPesel = pesel,
                BedId = availableBed.Id,
                From = dto.From,
                To = dto.To,
            };
            
            await _context.BedAssignments.AddAsync(assign);
            await _context.SaveChangesAsync();
            
            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}