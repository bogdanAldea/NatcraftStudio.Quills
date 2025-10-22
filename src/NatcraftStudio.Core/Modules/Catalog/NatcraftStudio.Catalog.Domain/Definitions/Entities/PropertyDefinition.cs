using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Entities;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    public PropertyDefinitionId Id { get; init; }
    
    public string DefinedById { get; private set; } = null!;

    public EditorCode EditorCode { get; private set; }

    public PropertyAction PropertyAction { get; private set; }
    
    public string Name { get; private set; } = null!;

    public static IReadOnlyCollection<PropertyDefinition> CreateDefaultPropertyDefinitionsForAssetDefinition()
    {
        var propertyDefinitions = new List<PropertyDefinition>();
        
        propertyDefinitions
            .Add(CreateTextPropertyDefinition(Guid.Empty.ToString(), "Name"));
        
        propertyDefinitions
            .Add(CreateSingleSelectPropertyDefinition(Guid.Empty.ToString(), "Publication"));
        
        propertyDefinitions
            .Add(CreateFileUploadPropertyDefinition(Guid.Empty.ToString(), "Picture"));
        
        return propertyDefinitions;
    }

    public static PropertyDefinition CreateTextPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.Text, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateTextAreaPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.TextArea, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateSingleSelectPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.SingleSelect, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateMultiSelectPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.MultiSelect, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateRichTextPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.RichText, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateFileUploadPropertyDefinition(
        string definedById,
        string name)
        => CreatePropertyDefinition(definedById, EditorCode.File, PropertyAction.Upload, name);

    public static PropertyDefinition CreatePropertyDefinition(
        string definedById,
        EditorCode editorCode,
        PropertyAction propertyAction,
        string name)
    {
        return new PropertyDefinition
        {
            Id = new PropertyDefinitionId(Guid.NewGuid()),
            DefinedById = definedById,
            EditorCode = editorCode,
            PropertyAction = propertyAction,
            Name = name
        };
    }
}