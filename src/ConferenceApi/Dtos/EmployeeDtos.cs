namespace ConferenceApi.Dtos;

public record EmployeeListItemDto(
    long Id,
    string DisplayName,
    string NameEn,
    string NameAr,
    string? DepartmentName,
    string? JobTitle,
    DateTime? HireDate,
    string? Email);

public record EmployeeDetailDto(
    long Id,
    string NameEn,
    string NameAr,
    string? JobTitle,
    string? IdentityId,
    string? Email,
    string? PhoneNumber,
    long? DepartmentId,
    string? DepartmentNameEn,
    string? DepartmentNameAr,
    DateTime? HireDate);
