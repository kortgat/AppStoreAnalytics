using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.DTOs;

public record CountryBreakdownDto(
    string CountryCode,
    string CountryName,
    long Installs,
    StoreType StoreType);
