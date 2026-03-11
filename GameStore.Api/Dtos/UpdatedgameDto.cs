namespace GameStore.APi.Dtos;

public record  UpdatedgameDto(
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
