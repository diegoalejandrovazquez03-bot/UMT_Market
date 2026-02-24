using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provides static extension methods for converting between Product domain entities
/// and ProductoEntity data models, ensuring AOT compatibility and explicit mapping.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Converts a ProductoEntity data model to a Product domain entity.
    /// This conversion handles property name discrepancies and type fidelity.
    /// </summary>
    /// <param name="entity">The ProductoEntity instance to convert.</param>
    /// <returns>A new Product domain entity.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the input entity is null.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // C# 14 primary constructor for Product
        var domain = new Product(
            ProductID: entity.ProductoID,
            Name: entity.Nombre, // Map Nombre to Name
            SKU: entity.SKU,
            Brand: entity.Marca ?? string.Empty // Handle nullable Marca
        )
        {
            Price = entity.Precio,
            Stock = entity.Stock
        };

        return domain;
    }

    /// <summary>
    /// Converts a Product domain entity to a ProductoEntity data model.
    /// This conversion handles property name discrepancies and type fidelity.
    /// </summary>
    /// <param name="domain">The Product domain entity to convert.</param>
    /// <returns>A new ProductoEntity data model.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the input domain entity is null.</exception>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // C# 14 primary constructor for ProductoEntity
        var entity = new ProductoEntity(
            ProductoID: domain.ProductID,
            Nombre: domain.Name, // Map Name to Nombre
            SKU: domain.SKU,
            Marca: domain.Brand // Marca is nullable in entity, Brand is string in domain
        )
        {
            Precio = domain.Price,
            Stock = domain.Stock
        };

        return entity;
    }
}
