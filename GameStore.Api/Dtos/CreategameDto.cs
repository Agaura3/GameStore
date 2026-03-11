namespace GameStore.APi.Dtos;

public record class CreategameDto (
    string Name,
    String Genre,
    decimal Price,
    DateOnly ReleaseDate
);
