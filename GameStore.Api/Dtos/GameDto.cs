namespace GameStore.APi.Dtos;

public record GameDto (
    int id,
    string Name,
    String Genre,
    decimal Price,
    DateOnly ReleaseDate
);



