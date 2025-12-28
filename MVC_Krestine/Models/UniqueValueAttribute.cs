using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MVC_Krestine.Models;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class UniqueValueAttribute : ValidationAttribute
{
    public Type? EntityType { get; set; }
    public string? PropertyName { get; set; }

    public UniqueValueAttribute() { }

    public UniqueValueAttribute(Type entityType, string propertyName = null)
    {
        EntityType = entityType;
        PropertyName = propertyName;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success; // Let RequiredAttribute handle null values

        var dbContext = validationContext.GetService(typeof(ItiContext)) as ItiContext;
        if (dbContext == null)
            return new ValidationResult("Database context is not available.");

        // Determine entity type
        var targetEntityType = EntityType ?? validationContext.ObjectInstance.GetType();
        var targetPropertyName = PropertyName ?? validationContext.MemberName;

        // Get the entity's ID property value (assuming it's named "Id")
        var idProperty = validationContext.ObjectInstance.GetType().GetProperty("Id");
        object? currentId = null;

        if (idProperty != null)
        {
            currentId = idProperty.GetValue(validationContext.ObjectInstance);
        }

        try
        {
            // Use reflection to query the database
            var method = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes);
            var genericMethod = method.MakeGenericMethod(targetEntityType);
            var dbSet = genericMethod.Invoke(dbContext, null);

            var entityType = dbContext.Model.FindEntityType(targetEntityType);
            var property = entityType?.FindProperty(targetPropertyName);

            if (property == null)
                return new ValidationResult($"Property '{targetPropertyName}' not found on entity.");

            // Build query using reflection
            var parameter = Expression.Parameter(targetEntityType, "e");
            var propertyExpression = Expression.Property(parameter, targetPropertyName);
            var valueExpression = Expression.Constant(value);
            var equalsExpression = Expression.Equal(propertyExpression, valueExpression);

            // Exclude current entity if we have an ID
            if (currentId != null && !currentId.Equals(GetDefaultValue(currentId.GetType())))
            {
                var idPropertyExpression = Expression.Property(parameter, "Id");
                var idValueExpression = Expression.Constant(currentId);
                var notEqualsExpression = Expression.NotEqual(idPropertyExpression, idValueExpression);
                var andExpression = Expression.AndAlso(equalsExpression, notEqualsExpression);

                var lambda = Expression.Lambda(andExpression, parameter);
                var anyMethod = typeof(Queryable).GetMethods()
                    .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                    .MakeGenericMethod(targetEntityType);

                var exists = (bool)anyMethod.Invoke(null, new object[] { dbSet, lambda })!;

                if (exists)
                {
                    return new ValidationResult(ErrorMessage ?? $"{targetPropertyName} must be unique.");
                }
            }
            else
            {
                var lambda = Expression.Lambda(equalsExpression, parameter);
                var anyMethod = typeof(Queryable).GetMethods()
                    .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                    .MakeGenericMethod(targetEntityType);

                var exists = (bool)anyMethod.Invoke(null, new object[] { dbSet, lambda })!;

                if (exists)
                {
                    return new ValidationResult(ErrorMessage ?? $"{targetPropertyName} must be unique.");
                }
            }

            return ValidationResult.Success;
        }
        catch (Exception ex)
        {
            // Log exception if needed
            return new ValidationResult($"Validation error: {ex.Message}");
        }
    }

    private static object GetDefaultValue(Type type)
    {
        return type.IsValueType ? Activator.CreateInstance(type)! : null!;
    }
}