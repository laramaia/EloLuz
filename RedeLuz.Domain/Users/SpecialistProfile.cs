using RedeLuz.Domain.Common;

namespace RedeLuz.Domain.Users;
public class SpecialistProfile : Entity
{
    public string LicenseNumber { get; private set; }
    public string CouncilAcronym { get; private set; }
    public string CouncilState { get; private set; }

    public SpecialistProfile(string licenseNumber, string councilAcronym, string councilState)
    {
        LicenseNumber = licenseNumber;
        CouncilAcronym = councilAcronym;
        CouncilState = councilState;
    }
}