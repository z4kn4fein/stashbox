using Stashbox.Utils;
using System;
using System.Collections.Generic;

namespace Stashbox.Resolution;

/// <summary>
/// Represents type information about a dependency.
/// </summary>
public class TypeInformation
{
    /// <summary>
    /// Represents a method or ctor parameter's default value.
    /// </summary>
    /// <param name="value"></param>
    public class DefaultValueHolder(object? value)
    {
        /// <summary>
        /// The default value.
        /// </summary>
        public object? Value { get; } = value;
    }
    
    /// <summary>
    /// The reflected type of the dependency.
    /// </summary>
    public readonly Type Type;

    /// <summary>
    /// The name of the dependency.
    /// </summary>
    public readonly object? DependencyName;
    
    /// <summary>
    /// Indicates whether the dependency name is inherited from a parent type.
    /// </summary>
    public readonly bool IsDependencyNameInherited;

    /// <summary>
    /// The type of the metadata.
    /// </summary>
    public readonly Type? MetadataType;

    /// <summary>
    /// The reflected type of the parent of the dependency.
    /// </summary>
    public readonly Type? ParentType;

    /// <summary>
    /// Custom attributes of the dependency.
    /// </summary>
    public readonly IEnumerable<Attribute>? CustomAttributes;

    /// <summary>
    /// If the dependency is a method or a constructor parameter, this property holds the parameter name, if it's a class member then the member name.
    /// </summary>
    public readonly string? ParameterOrMemberName;

    /// <summary>
    /// The default value of the dependency.
    /// </summary>
    public readonly DefaultValueHolder? DefaultValue;

    /// <summary>
    /// Indicates whether the dependency has a <see cref="DependencyName"/> or similar attribute.
    /// </summary>
    public bool HasDependencyNameAttribute { get; set; }
    
    /// <summary>
    /// The parent type's metadata.
    /// </summary>
    public readonly TypeInformation? Parent;

    internal readonly bool IsDependency;

    internal TypeInformation(Type type, object? dependencyName)
    {
        this.Type = type;
        this.DependencyName = dependencyName;
        this.ParentType = null;
        this.MetadataType = null;
        this.CustomAttributes = null;
        this.ParameterOrMemberName = null;
        this.DefaultValue = null;
        this.Parent = null;
        this.IsDependency = false;
        this.HasDependencyNameAttribute = false;
    }

    internal TypeInformation(Type type, Type? parentType, TypeInformation? parent, object? dependencyName,
        IEnumerable<Attribute>? customAttributes, string? parameterOrMemberName,
        DefaultValueHolder? defaultValue, bool hasDependencyNameAttribute, Type? metaDataType, bool isDependencyNameInherited)
    {
        this.Type = type;
        this.ParentType = parentType;
        this.DependencyName = dependencyName;
        this.CustomAttributes = customAttributes;
        this.IsDependencyNameInherited = isDependencyNameInherited;
        this.ParameterOrMemberName = parameterOrMemberName;
        this.DefaultValue = defaultValue;
        this.MetadataType = metaDataType;
        this.Parent = parent;
        this.IsDependency = parentType != null; 
        this.HasDependencyNameAttribute = hasDependencyNameAttribute;
    }

    /// <summary>
    /// Clones the type information with different type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="metadataType">The metadata type.</param>
    /// <returns>The cloned type information.</returns>
    public TypeInformation Clone(Type type, Type? metadataType = null) =>
        new(type,
            this.ParentType,
            this.Parent,
            this.DependencyName,
            this.CustomAttributes,
            this.ParameterOrMemberName,
            this.DefaultValue,
            this.HasDependencyNameAttribute,
            metadataType ?? this.MetadataType,
            this.IsDependencyNameInherited);

    internal static readonly TypeInformation Empty = new(TypeCache<object>.Type, null);
}