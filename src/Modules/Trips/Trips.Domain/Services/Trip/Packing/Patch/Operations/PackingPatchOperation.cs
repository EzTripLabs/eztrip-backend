using System.Text.Json.Serialization;

namespace Trips.Domain.Services.Trip.Packing.Patch.Operations;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CategoryCreateOperation), "category.create")]
[JsonDerivedType(typeof(CategoryDeleteOperation), "category.delete")]
[JsonDerivedType(typeof(ItemUpsertOperation), "item.upsert")]
[JsonDerivedType(typeof(ItemDeleteOperation), "item.delete")]
[JsonDerivedType(typeof(TemplateApplyOperation), "template.apply")]
public abstract record PackingPatchOperation
{
}
