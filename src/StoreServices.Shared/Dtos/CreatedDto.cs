namespace StoreServices.Shared.Dtos;

/// <summary>Identificador del elemento que se acaba de crear.</summary>
public record CreatedDto<TId>(TId Id);
