namespace ConferenceApi.Dtos;

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize)
{
    public PagedResult() : this(Array.Empty<T>(), 0, 1, 20) { }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);
}

public record LookupDto(int Id, string LabelEn, string LabelAr, int Order, bool IsActive)
{
    public string Display(string lang) =>
        string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(LabelAr)
            ? LabelAr : LabelEn;
}

public record LanguageDto(string Code, string Name);
