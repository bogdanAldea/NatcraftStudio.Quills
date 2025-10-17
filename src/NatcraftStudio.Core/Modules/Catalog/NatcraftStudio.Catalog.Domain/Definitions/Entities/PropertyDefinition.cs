using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Entities;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    public PropertyDefinitionId Id { get; init; }

    public AssetDefinitionId AssetDefinitionId { get; set; }
    
    public string DefinedById { get; private set; } = null!;

    public EditorCode EditorCode { get; private set; }

    public PropertyAction PropertyAction { get; private set; }
    
    public string Name { get; private set; } = null!;

    public static IReadOnlyCollection<PropertyDefinition> CreateDefaultPropertyDefinitionsForAssetDefinition(
        AssetDefinitionId assetDefinition)
    {
        var propertyDefinitions = new List<PropertyDefinition>();
        
        propertyDefinitions
            .Add(CreateTextPropertyDefinition(assetDefinition, Guid.Empty.ToString(), "Name"));
        
        propertyDefinitions
            .Add(CreateSingleSelectPropertyDefinition(assetDefinition, Guid.Empty.ToString(), "Publication"));
        
        propertyDefinitions
            .Add(CreateFileUploadPropertyDefinition(assetDefinition, Guid.Empty.ToString(), "Picture"));
        
        return propertyDefinitions;
    }

    public static PropertyDefinition CreateTextPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.Text, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateTextAreaPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.TextArea, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateSingleSelectPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.SingleSelect, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateMultiSelectPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.MultiSelect, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateRichTextPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.RichText, PropertyAction.Input, name);
    
    public static PropertyDefinition CreateFileUploadPropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        string name)
        => CreatePropertyDefinition(assetDefinitionId, definedById, EditorCode.File, PropertyAction.Upload, name);

    public static PropertyDefinition CreatePropertyDefinition(
        AssetDefinitionId assetDefinitionId,
        string definedById,
        EditorCode editorCode,
        PropertyAction propertyAction,
        string name)
    {
        return new PropertyDefinition
        {
            Id = new PropertyDefinitionId(Guid.NewGuid()),
            AssetDefinitionId = assetDefinitionId,
            DefinedById = definedById,
            EditorCode = editorCode,
            PropertyAction = propertyAction,
            Name = name
        };
    }
}