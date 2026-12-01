namespace Repairs.Api;

public record RepairDto(
    int Id,
    string DeviceName,
    string DeviceType,
    string ServiceType,
    DateOnly ReceivedOn,
    DateOnly? CompletedOn,
    decimal Price,
    string Status);
