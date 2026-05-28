namespace DatabaseFirst.DTOs;

public class GetPatientInfoDto
{
    public string Pesel { get; set; } = string.Empty;
    public string FirstName { get; set; } =  string.Empty;
    public string LastName { get; set; } =   string.Empty;
    public int Age { get; set; }
    public string Sex { get; set; } = string.Empty;
    public IEnumerable<GetAdmissionsInfoDto> Admissions { get; set; } =  [];
    public IEnumerable<GetBedAssignmentsInfoDto> BedAssignments { get; set; } =   [];
}

public class GetAdmissionsInfoDto
{
    public int Id { get; set; }
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public GetWardInfoDto Ward { get; set; } =   new GetWardInfoDto();
}

public class GetWardInfoDto
{
    public int Id { get; set; }
    public string Name { get; set; } =   string.Empty;
    public string Description { get; set; } =   string.Empty;

}

public class GetBedAssignmentsInfoDto
{
    public int Id { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public  GetBedInfoDto Bed { get; set; } =   new GetBedInfoDto();
    
}

public class GetBedInfoDto
{
    public int Id { get; set; }
    public GetBedTypeInfoDto BedType  { get; set; } =   new GetBedTypeInfoDto();
    public GetRoomInfoDto Room { get; set; } =   new GetRoomInfoDto();
}

public class GetBedTypeInfoDto
{
    public int Id { get; set; }
    public string Name { get; set; } =   string.Empty;
    public string Description { get; set; } =   string.Empty;
}

public class GetRoomInfoDto
{
    public string Id { get; set; } = string.Empty ;
    public bool HasTv { get; set; }
    public GetWardInfoDto Ward { get; set; } = new GetWardInfoDto();
    
}