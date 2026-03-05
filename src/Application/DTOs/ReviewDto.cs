using AppStoreAnalytics.Domain.Enums;

namespace AppStoreAnalytics.Application.DTOs;

public record ReviewDto(
    long Id,
    StoreType StoreType,
    string AuthorName,
    int StarRating,
    string? Title,
    string Body,
    string? CountryCode,
    DateTime ReviewDate);
