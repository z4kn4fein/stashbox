using Stashbox.Attributes;
using Stashbox.Configuration;
using Stashbox.Registration;
using Stashbox.Resolution;
using Stashbox.Utils;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Stashbox;
using DependencyAttribute = Stashbox.Attributes.DependencyAttribute;

namespace System;

internal static class TypeExtensions
{
    extension(Type type)
    {
        public Type? GetEnumerableType()
        {
            if (type.IsArray)
                return type.GetElementType();

            if (type.ImplementsGenericType(TypeCache.EnumerableType) && type != TypeCache<string>.Type && type.GenericTypeArguments.Length == 1)
                return type.GenericTypeArguments[0];

            return null;
        }

        public bool IsClosedGenericType() =>
            type is { IsGenericType: true, IsGenericTypeDefinition: false };

        public bool IsOpenGenericType() =>
            type is { IsGenericType: true, ContainsGenericParameters: true };

        public ConstructorInfo? GetConstructor(params Type[] args) =>
            Array.Find(type.GetConstructors(), c => c.GetParameters().Select(p => p.ParameterType).SequenceEqual(args));
        
        public bool IsDisposable() =>
            type.Implements(TypeCache<IDisposable>.Type)
#if HAS_ASYNC_DISPOSABLE
            || type.Implements(TypeCache<IAsyncDisposable>.Type)
#endif
        ;
        
        public bool IsCompositionRoot() =>
            type.Implements(TypeCache<ICompositionRoot>.Type);

        public bool IsResolvableType() =>
            type is { IsAbstract: false, IsInterface: false, IsClass: true } &&
            type != TypeCache<string>.Type &&
            type.GetCustomAttribute<CompilerGeneratedAttribute>() == null;
        
        public IEnumerable<Type> GetRegisterableInterfaceTypes() =>
            type.GetInterfaces().Where(t =>
                    t != TypeCache<IDisposable>.Type
#if HAS_ASYNC_DISPOSABLE
                    && t != TypeCache<IAsyncDisposable>.Type
#endif
            );
    
        public IEnumerable<Type> GetRegisterableBaseTypes()
        {
            var baseType = type.BaseType;
            while (baseType != null && !baseType.IsObjectType())
            {
                yield return baseType;
                baseType = baseType.BaseType;
            }
        }

        public IEnumerable<Type> GetPossibleDependencyTypes()
        {
            var constructorParameterTypes = type.GetConstructors()
                .SelectMany(c => c.GetParameters().Select(p => p.ParameterType));

            var memberTypes = type.GetProperties().Select(p => p.PropertyType)
                .Concat(type.GetFields().Select(f => f.FieldType));

            return constructorParameterTypes.Concat(memberTypes).Distinct();
        }

        public bool Implements(Type interfaceType) =>
            type == interfaceType || (interfaceType.IsOpenGenericType()
                ? type.ImplementsGenericType(interfaceType.GetGenericTypeDefinition())
                : interfaceType.IsAssignableFrom(type));

        public bool ImplementsWithoutGenericCheck(Type interfaceType) =>
            interfaceType.IsAssignableFrom(type);

        private bool ImplementsGenericType(Type genericType) =>
            type.MapsToGenericTypeDefinition(genericType) ||
            type.HasInterfaceThatMapsToGenericTypeDefinition(genericType) ||
            type.BaseType != null && type.BaseType.ImplementsGenericType(genericType);

        private bool HasInterfaceThatMapsToGenericTypeDefinition(Type genericType) =>
            type.GetInterfaces()
                .Where(it => it.IsGenericType)
                .Any(it => it.GetGenericTypeDefinition() == genericType);

        public bool MapsToGenericTypeDefinition(Type genericType) =>
            genericType.IsGenericTypeDefinition
            && type.IsGenericType
            && type.GetGenericTypeDefinition() == genericType;

        public ConstructorInfo? GetFirstConstructor() =>
            type.GetConstructors().FirstOrDefault();
        
        public MethodInfo[] GetUsableMethods()
        {
            var methods = type.GetMethods(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Where(method => method.GetInjectionAttribute() != null);
            var baseType = type.BaseType;
            while (baseType != null && !baseType.IsObjectType())
            {
                methods = methods.Concat(baseType.GetMethods(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Where(method => method.GetInjectionAttribute() != null));
                baseType = baseType.BaseType;
            }

            return methods.CastToArray();
        }

        public MemberInfo[] GetUsableMembers(ServiceRegistration? serviceRegistration,
            ContainerConfiguration containerConfiguration)
        {
            var autoMemberOptions = serviceRegistration?.Options.GetOrDefault<AutoMemberOptions>(RegistrationOption.AutoMemberOptions);
            var autoMemberInjectionEnabled = containerConfiguration.AutoMemberInjectionEnabled || autoMemberOptions != null;
            var autoMemberInjectionRule = autoMemberOptions?.AutoMemberInjectionRule ?? containerConfiguration.AutoMemberInjectionRule;

            var publicPropsEnabled = autoMemberInjectionEnabled && (autoMemberInjectionRule & Rules.AutoMemberInjectionRules.PropertiesWithPublicSetter) == Rules.AutoMemberInjectionRules.PropertiesWithPublicSetter;
            var limitedPropsEnabled = autoMemberInjectionEnabled && (autoMemberInjectionRule & Rules.AutoMemberInjectionRules.PropertiesWithLimitedAccess) == Rules.AutoMemberInjectionRules.PropertiesWithLimitedAccess;
            var fieldsEnabled = autoMemberInjectionEnabled && (autoMemberInjectionRule & Rules.AutoMemberInjectionRules.PrivateFields) == Rules.AutoMemberInjectionRules.PrivateFields;

            var dependencyBindings = serviceRegistration?.Options.GetOrDefault<Dictionary<object, object?>>(RegistrationOption.DependencyBindings);

            var globalRequiredInjectionEnabled = containerConfiguration.RequiredMemberInjectionEnabled;
            var regRequiredInjectionEnabled = serviceRegistration?.Options.GetOrDefault<bool?>(RegistrationOption.RequiredMemberInjectionEnabled);
            var requiredInjectionEnabled = regRequiredInjectionEnabled ?? globalRequiredInjectionEnabled;
        
            IEnumerable<MemberInfo> properties = type.GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                .Where(member => member.FilterProperty(dependencyBindings, autoMemberOptions, containerConfiguration, publicPropsEnabled, limitedPropsEnabled, requiredInjectionEnabled));
            IEnumerable<MemberInfo> fields = type.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                .Where(member => member.FilterField(dependencyBindings, autoMemberOptions,  containerConfiguration, fieldsEnabled, requiredInjectionEnabled));

            var baseType = type.BaseType;
            while (baseType != null && !baseType.IsObjectType())
            {
                properties = properties.Concat(baseType.GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                    .Where(member => member.FilterProperty(dependencyBindings, autoMemberOptions, containerConfiguration, publicPropsEnabled, limitedPropsEnabled, requiredInjectionEnabled)));
                fields = fields.Concat(baseType.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                    .Where(member => member.FilterField(dependencyBindings, autoMemberOptions, containerConfiguration, fieldsEnabled, requiredInjectionEnabled)));
                baseType = baseType.BaseType;
            }

            return properties.Concat(fields).CastToArray();
        }

        public bool SatisfiesGenericConstraintsOf(Type serviceType)
        {
            if (!type.IsGenericTypeDefinition) return true;

            var serviceParameters = serviceType.GetGenericArguments();
            var serviceParametersLength = serviceParameters.Length;
            var implementationParameters = type.GetGenericArguments();
            var implementationParametersLength = implementationParameters.Length;

            for (var i = 0; i < implementationParametersLength; i++)
            {
                var implementationParameter = implementationParameters[i];
                var parameterPosition = implementationParameter.GenericParameterPosition;
                if (parameterPosition >= serviceParametersLength)
                    return false;

                var argumentToValidate = serviceParameters[parameterPosition];
                var parameterAttributes = implementationParameter.GenericParameterAttributes;

                if (parameterAttributes.HasDefaultConstructorConstraint() &&
                    !parameterAttributes.HasNotNullableValueTypeConstraint() &&
                    !argumentToValidate.IsPrimitive &&
                    !argumentToValidate.HasPublicParameterlessConstructor())
                    return false;

                if (parameterAttributes.HasReferenceTypeConstraint() &&
                    argumentToValidate is { IsClass: false, IsInterface: false })
                    return false;
            
                if (parameterAttributes.HasNotNullableValueTypeConstraint() &&
                    argumentToValidate is { IsValueType: false, IsPrimitive: false, IsEnum: false })
                    return false;

                var constraints = implementationParameter.GetGenericParameterConstraints();
                var constraintsLength = constraints.Length;

                if (constraints.Length <= 0) continue;

                var found = false;
                for (var j = 0; !found && j < constraintsLength; j++)
                {
                    var constraintForCheck = constraints[j];
                    if (argumentToValidate.Implements(constraintForCheck))
                        found = true;
                }

                return found;
            }

            return true;
        }
        
        public string GetDiagnosticsView()
        {
            if (!type.IsGenericType) return type.Name;

            var typeName = type.Name;
            var i = typeName.IndexOf('`');
#if NET5_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            typeName = i != -1 ? typeName[..i] : typeName;
#else
            typeName = i != -1 ? typeName.Substring(0, i) : typeName;
#endif

            typeName += "<";
            if (type.IsGenericTypeDefinition)
                typeName += new string(Enumerable.Repeat(',', type.GetGenericArguments().Length - 1).ToArray());
            else
                typeName += string.Join(",", type.GetGenericArguments().Select(a => a.GetDiagnosticsView()));

            typeName += ">";

            return typeName;
        }

        private bool IsObjectType() => type == TypeCache<object>.Type;

        public bool IsNullableType() =>
            type.IsGenericType && type.GetGenericTypeDefinition() == TypeCache.NullableType;

        private bool HasPublicParameterlessConstructor() =>
            Array.Find(type.GetConstructors(), c => c.GetParameters().Length == 0) != null;
    }

    extension(MemberInfo member)
    {
        public TypeInformation AsTypeInformation(ServiceRegistration? serviceRegistration,
            ResolutionContext resolutionContext,
            TypeInformation parent)
        {
            var containerConfiguration = resolutionContext.CurrentContainerContext.ContainerConfiguration;
            var customAttributes = member.GetCustomAttributes();
            var (dependencyName, isDependencyNameInherited) = member.GetNameFromDependencyAttribute(containerConfiguration);

            if (isDependencyNameInherited)
            {
                dependencyName = resolutionContext.CurrentDependencyName;
            }
        
            if (serviceRegistration != null)
            {
                var dependencyBindings = serviceRegistration?.Options.GetOrDefault<Dictionary<object, object?>>(RegistrationOption.DependencyBindings);
                if (dependencyBindings != null || containerConfiguration.TreatingParameterAndMemberNameAsDependencyNameEnabled)
                {
                    if (dependencyBindings != null && dependencyBindings.TryGetValue(member.Name, out var foundNamedDependencyName))
                        dependencyName = foundNamedDependencyName;
                    else if (dependencyName == null && containerConfiguration.TreatingParameterAndMemberNameAsDependencyNameEnabled)
                        dependencyName = member.Name;
                }
            }

            var type = member is PropertyInfo prop ? prop.PropertyType : ((FieldInfo)member).FieldType;
            return new TypeInformation(
                type,
                member.DeclaringType,
                parent,
                dependencyName,
                customAttributes,
                member.Name,
                null,
                member.HasDependencyNameAttribute(containerConfiguration),
                null,
                isDependencyNameInherited);
        }

        private bool HasDependencyNameAttribute(ContainerConfiguration containerConfiguration) =>
            member.GetCustomAttributes(TypeCache<DependencyNameAttribute>.Type, false).FirstOrDefault() != null || 
            member.CustomAttributes.Any(ca => containerConfiguration.AdditionalDependencyNameAttributeTypes != null && 
                                              containerConfiguration.AdditionalDependencyNameAttributeTypes.Contains(ca.AttributeType));

        private bool IsBackingField() =>
            member.Name[0] == '<';

        private InjectionMethodAttribute? GetInjectionAttribute()
        {
            var attr = member.GetCustomAttributes(TypeCache<InjectionMethodAttribute>.Type, false).FirstOrDefault();
            return attr as InjectionMethodAttribute;
        }
    }

    extension(Delegate @delegate)
    {
        public MethodInfo GetMethod() =>
            @delegate.GetMethodInfo();

        public bool IsCompiledLambda() =>
            @delegate.Target != null && @delegate.Target.GetType().FullName == "System.Runtime.CompilerServices.Closure";
    }

    extension(GenericParameterAttributes attributes)
    {
        private bool HasDefaultConstructorConstraint() =>
            (attributes & GenericParameterAttributes.DefaultConstructorConstraint) == GenericParameterAttributes.DefaultConstructorConstraint;

        private bool HasReferenceTypeConstraint() =>
            (attributes & GenericParameterAttributes.ReferenceTypeConstraint) == GenericParameterAttributes.ReferenceTypeConstraint;

        private bool HasNotNullableValueTypeConstraint() =>
            (attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) == GenericParameterAttributes.NotNullableValueTypeConstraint;
    }

    private static bool FilterProperty(this PropertyInfo prop, Dictionary<object, object?>? dependencyBindings, AutoMemberOptions? autoMemberOptions,
        ContainerConfiguration containerConfiguration, bool publicPropsEnabled, bool limitedPropsEnabled, bool requiredInjectionEnabled)
    {
        var valid = prop.CanWrite && !prop.IsIndexer() &&
                    (prop.HasDependencyAttribute(containerConfiguration) || 
#if HAS_REQUIRED
                     (prop.HasRequiredAttribute() && requiredInjectionEnabled) ||
#endif
                     publicPropsEnabled && prop.GetSetMethod() != null || limitedPropsEnabled ||
                     (dependencyBindings != null && dependencyBindings.ContainsKey(prop.Name)));
        
        valid = valid && (containerConfiguration.AutoMemberInjectionFilter == null || containerConfiguration.AutoMemberInjectionFilter(prop));
        valid = valid && (autoMemberOptions?.AutoMemberInjectionFilter == null || autoMemberOptions.AutoMemberInjectionFilter(prop));

        return valid;
    }

    private static bool FilterField(this FieldInfo field, Dictionary<object, object?>? dependencyBindings, AutoMemberOptions? autoMemberOptions,
        ContainerConfiguration containerConfiguration, bool fieldsEnabled, bool requiredInjectionEnabled)
    {
        var valid = !field.IsInitOnly && !field.IsBackingField() &&
                    (field.HasDependencyAttribute(containerConfiguration) || 
#if HAS_REQUIRED
                     (field.HasRequiredAttribute() && requiredInjectionEnabled) ||
#endif
                     fieldsEnabled ||
                     (dependencyBindings != null && dependencyBindings.ContainsKey(field.Name)));

        valid = valid && (containerConfiguration.AutoMemberInjectionFilter == null || containerConfiguration.AutoMemberInjectionFilter(field));
        valid = valid && (autoMemberOptions?.AutoMemberInjectionFilter == null || autoMemberOptions.AutoMemberInjectionFilter(field));

        return valid;
    }

    private static bool IsIndexer(this PropertyInfo property) =>
        property.GetIndexParameters().Length != 0;

    extension(ParameterInfo parameter)
    {
        private TypeInformation.DefaultValueHolder? GetOptionalDefaultValue()
        {
            if (!parameter.IsOptional) return null;
            if (parameter.DefaultValue != null && parameter.DefaultValue.GetType() == TypeCache<Missing>.Type) 
                return parameter.IsNullableMember() 
                    ? new TypeInformation.DefaultValueHolder(null) 
                    : null;
            return new TypeInformation.DefaultValueHolder(parameter.DefaultValue);
        }

        private bool IsNullableMember() => 
            IsNullableMember(parameter.Member, parameter.ParameterType);

        private bool HasDependencyNameAttribute(ContainerConfiguration containerConfiguration) =>
            parameter.GetCustomAttributes(TypeCache<DependencyNameAttribute>.Type, false).FirstOrDefault() != null ||
            parameter.CustomAttributes.Any(ca => containerConfiguration.AdditionalDependencyNameAttributeTypes != null && 
                                                 containerConfiguration.AdditionalDependencyNameAttributeTypes.Contains(ca.AttributeType));

        public TypeInformation AsTypeInformation(Type? declaringType,
            TypeInformation parent,
            ServiceRegistration? serviceRegistration,
            ResolutionContext resolutionContext)
        {
            var containerConfiguration = resolutionContext.CurrentContainerContext.ContainerConfiguration;
            var customAttributes = parameter.GetCustomAttributes();
            var (dependencyName, isDependencyNameInherited) = parameter.GetNameFromDependencyAttribute(containerConfiguration);

            if (isDependencyNameInherited)
            {
                dependencyName = resolutionContext.CurrentDependencyName;
            }
        
            if (serviceRegistration != null)
            {
                var dependencyBindings = serviceRegistration?.Options.GetOrDefault<Dictionary<object, object?>>(RegistrationOption.DependencyBindings);
                if (dependencyBindings != null || containerConfiguration.TreatingParameterAndMemberNameAsDependencyNameEnabled)
                {
                    if (dependencyBindings != null && parameter.Name != null && dependencyBindings.TryGetValue(parameter.Name,
                            out var foundNamedDependencyName))
                        dependencyName = foundNamedDependencyName;
                    else if (dependencyBindings != null && dependencyBindings.TryGetValue(parameter.ParameterType,
                                 out var foundTypedDependencyName))
                        dependencyName = foundTypedDependencyName;
                    else if (dependencyName == null &&
                             containerConfiguration.TreatingParameterAndMemberNameAsDependencyNameEnabled)
                        dependencyName = parameter.Name;
                }
            }

            return new TypeInformation(
                parameter.ParameterType,
                declaringType,
                parent,
                dependencyName,
                customAttributes,
                parameter.Name,
                parameter.GetOptionalDefaultValue(),
                parameter.HasDependencyNameAttribute(containerConfiguration),
                null,
                isDependencyNameInherited);
        }
    }

    private static bool IsNullableMember(MemberInfo member, Type memberType)
    {
        if (memberType.IsValueType)
            return Nullable.GetUnderlyingType(memberType) != null;

        var nullable = member.CustomAttributes
            .FirstOrDefault(x => x.AttributeType.FullName == "System.Runtime.CompilerServices.NullableAttribute");
        if (nullable is { ConstructorArguments.Count: 1 })
        {
            var attributeArgument = nullable.ConstructorArguments[0];
            if (attributeArgument.ArgumentType == TypeCache<byte[]>.Type)
            {
                var args = (ReadOnlyCollection<CustomAttributeTypedArgument>)attributeArgument.Value!;
                if (args.Count > 0 && args[0].ArgumentType == TypeCache<byte>.Type)
                    return (byte)args[0].Value! == 2;
            }
            else if (attributeArgument.ArgumentType == TypeCache<byte>.Type)
                return (byte)attributeArgument.Value! == 2;
        }
        for (var type = member; type != null; type = type.DeclaringType)
        {
            var context = type.CustomAttributes
                .FirstOrDefault(x => x.AttributeType.FullName == "System.Runtime.CompilerServices.NullableContextAttribute");
            if (context is { ConstructorArguments.Count: 1 } &&
                context.ConstructorArguments[0].ArgumentType == TypeCache<byte>.Type)
                return (byte)context.ConstructorArguments[0].Value! == 2;
        }
        return false;
    }

    extension(ICustomAttributeProvider provider)
    {
        private (object? name, bool isDependencyNameInherited) GetNameFromDependencyAttribute(ContainerConfiguration containerConfiguration)
        {
            var customAttributes = provider.GetCustomAttributes(false);
            if (customAttributes is { Length: 0 }) return (null, false);
        
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute is DependencyAttribute dependencyNameAttribute)
                    return (dependencyNameAttribute.Name, false);

                var additionalDependencyAttributeType = containerConfiguration.AdditionalDependencyAttributeTypes?.FirstOrDefault(t => t.AttributeType == customAttribute.GetType());
                if (additionalDependencyAttributeType != null) 
                    return (additionalDependencyAttributeType.ExtractName(customAttribute), additionalDependencyAttributeType.IsInheriting(customAttribute));
            }

            return (null, false);
        }

        private bool HasDependencyAttribute(ContainerConfiguration containerConfiguration)
        {
            var customAttributes = provider.GetCustomAttributes(false);
            if (customAttributes is { Length: 0 }) return false;

            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute is DependencyAttribute) return true;

                var additionalDependencyAttributeType = containerConfiguration.AdditionalDependencyAttributeTypes?.FirstOrDefault(t => t.AttributeType == customAttribute.GetType());
                if (additionalDependencyAttributeType != null) return true;
            }
            return false;
        }
        
#if HAS_REQUIRED
        private bool HasRequiredAttribute() =>
            provider.GetCustomAttributes(TypeCache<RequiredMemberAttribute>.Type, false).FirstOrDefault() != null;
#endif
    }
}