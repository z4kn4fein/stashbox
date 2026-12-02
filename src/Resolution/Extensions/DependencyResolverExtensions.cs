using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Stashbox.Resolution;
using Stashbox.Utils;

namespace Stashbox;

/// <summary>
/// Represents the extensions of the <see cref="IDependencyResolver"/>.
/// </summary>
public static class DependencyResolverExtensions
{
    /// <param name="resolver">The dependency resolver.</param>
    extension(IDependencyResolver resolver)
    {
        /// <summary>
        /// Resolves an instance from the container.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <returns>The resolved object.</returns>
        public TKey Resolve<TKey>() =>
            (TKey)resolver.Resolve(TypeCache<TKey>.Type);

        /// <summary>
        /// Resolves an instance from the container.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey Resolve<TKey>(ResolutionBehavior resolutionBehavior) =>
            (TKey)resolver.Resolve(TypeCache<TKey>.Type, null, null, resolutionBehavior);

        /// <summary>
        /// Resolves an instance from the container with dependency overrides.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey Resolve<TKey>(object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey)resolver.Resolve(TypeCache<TKey>.Type, null, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves a named instance from the container.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="name">The name of the requested registration.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey Resolve<TKey>(object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey)resolver.Resolve(TypeCache<TKey>.Type, name, null, resolutionBehavior);

        /// <summary>
        /// Resolves a named instance from the container with dependency overrides.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="name">The name of the requested registration.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey Resolve<TKey>(object? name, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey)resolver.Resolve(TypeCache<TKey>.Type, name, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves an instance from the container.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object Resolve(Type typeFrom, ResolutionBehavior resolutionBehavior) =>
            resolver.Resolve(typeFrom, null, null, resolutionBehavior);

        /// <summary>
        /// Resolves an instance from the container with dependency overrides.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object Resolve(Type typeFrom, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            resolver.Resolve(typeFrom, null, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves a named instance from the container.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="name">The name of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object Resolve(Type typeFrom, object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            resolver.Resolve(typeFrom, name, null, resolutionBehavior);

        /// <summary>
        /// Resolves a named instance from the container or returns default if the type is not resolvable.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="name">The name of the requested registration.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey? ResolveOrDefault<TKey>(object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey?)(resolver.ResolveOrDefault(TypeCache<TKey>.Type, name, null, resolutionBehavior) ?? default(TKey));

        /// <summary>
        /// Resolves a named instance from the container with dependency overrides or returns default if the type is not resolvable.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="name">The name of the requested registration.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey? ResolveOrDefault<TKey>(object? name, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey?)(resolver.ResolveOrDefault(TypeCache<TKey>.Type, name, dependencyOverrides, resolutionBehavior) ?? default(TKey));

        /// <summary>
        /// Resolves an instance from the container or returns default if the type is not resolvable.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <returns>The resolved object.</returns>
        public TKey? ResolveOrDefault<TKey>() =>
            (TKey?)(resolver.ResolveOrDefault(TypeCache<TKey>.Type) ?? default(TKey));

        /// <summary>
        /// Resolves an instance from the container or returns default if the type is not resolvable.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey? ResolveOrDefault<TKey>(ResolutionBehavior resolutionBehavior) =>
            (TKey?)(resolver.ResolveOrDefault(TypeCache<TKey>.Type, null, null, resolutionBehavior) ?? default(TKey));

        /// <summary>
        /// Resolves an instance from the container with dependency overrides or returns default if the type is not resolvable.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested instance.</typeparam>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public TKey? ResolveOrDefault<TKey>(object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (TKey?)(resolver.ResolveOrDefault(TypeCache<TKey>.Type, null, dependencyOverrides, resolutionBehavior) ?? default(TKey));

        /// <summary>
        /// Resolves an instance from the container or returns default if the type is not resolvable.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object? ResolveOrDefault(Type typeFrom, ResolutionBehavior resolutionBehavior) =>
            resolver.ResolveOrDefault(typeFrom, null, null, resolutionBehavior);

        /// <summary>
        /// Resolves an instance from the container with dependency overrides or returns default if the type is not resolvable.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object? ResolveOrDefault(Type typeFrom, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            resolver.ResolveOrDefault(typeFrom, null, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves a named instance from the container or returns default if the type is not resolvable.
        /// </summary>
        /// <param name="typeFrom">The type of the requested service.</param>
        /// <param name="name">The name of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public object? ResolveOrDefault(Type typeFrom, object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            resolver.ResolveOrDefault(typeFrom, name, null, resolutionBehavior);

        /// <summary>
        /// Resolves all registered implementations of a service.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested service.</typeparam>
        /// <returns>The resolved object.</returns>
        public IEnumerable<TKey> ResolveAll<TKey>() =>
            (IEnumerable<TKey>)resolver.Resolve(TypeCache<IEnumerable<TKey>>.Type);

        /// <summary>
        /// Resolves all registered implementations of a service.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested service.</typeparam>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<TKey> ResolveAll<TKey>(ResolutionBehavior resolutionBehavior) =>
            (IEnumerable<TKey>)resolver.Resolve(TypeCache<IEnumerable<TKey>>.Type, null, null, resolutionBehavior);

        /// <summary>
        /// Resolves all registered implementations of a service identified by a name.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested service.</typeparam>
        /// <param name="name">The name of the requested service.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<TKey> ResolveAll<TKey>(object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (IEnumerable<TKey>)resolver.Resolve(TypeCache<IEnumerable<TKey>>.Type, name, null, resolutionBehavior);

        /// <summary>
        /// Resolves all registered implementations of a service with dependency overrides.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested service.</typeparam>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<TKey> ResolveAll<TKey>(object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (IEnumerable<TKey>)resolver.Resolve(TypeCache<IEnumerable<TKey>>.Type, null, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves all registered implementations of a service identified by a name and with dependency overrides.
        /// </summary>
        /// <typeparam name="TKey">The type of the requested services.</typeparam>
        /// <param name="name">The name of the requested services.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<TKey> ResolveAll<TKey>(object? name, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            (IEnumerable<TKey>)resolver.Resolve(TypeCache<IEnumerable<TKey>>.Type, name, dependencyOverrides, resolutionBehavior);

        /// <summary>
        /// Resolves all registered implementations of a service.
        /// </summary>
        /// <param name="typeFrom">The type of the requested services.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<object> ResolveAll(Type typeFrom)
        {
            var type = TypeCache.EnumerableType.MakeGenericType(typeFrom);
            return (IEnumerable<object>)resolver.Resolve(type);
        }

        /// <summary>
        /// Resolves all registered implementations of a service.
        /// </summary>
        /// <param name="typeFrom">The type of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<object> ResolveAll(Type typeFrom,
            ResolutionBehavior resolutionBehavior)
        {
            var type = TypeCache.EnumerableType.MakeGenericType(typeFrom);
            return (IEnumerable<object>)resolver.Resolve(type, null, null, resolutionBehavior);
        }

        /// <summary>
        /// Resolves all registered implementations of a service.
        /// </summary>
        /// <param name="typeFrom">The type of the requested services.</param>
        /// <param name="name">The name of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<object> ResolveAll(Type typeFrom, object? name, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default)
        {
            var type = TypeCache.EnumerableType.MakeGenericType(typeFrom);
            return (IEnumerable<object>)resolver.Resolve(type, name, null, resolutionBehavior);
        }

        /// <summary>
        /// Resolves all registered implementations of a service with dependency overrides.
        /// </summary>
        /// <param name="typeFrom">The type of the requested services.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<object> ResolveAll(Type typeFrom, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default)
        {
            var type = TypeCache.EnumerableType.MakeGenericType(typeFrom);
            return (IEnumerable<object>)resolver.Resolve(type, null, dependencyOverrides, resolutionBehavior);
        }

        /// <summary>
        /// Resolves all registered implementations of a service with dependency overrides.
        /// </summary>
        /// <param name="typeFrom">The type of the requested services.</param>
        /// <param name="name">The name of the requested services.</param>
        /// <param name="dependencyOverrides">A collection of objects which are used to override certain dependencies of the requested services.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The resolved object.</returns>
        public IEnumerable<object> ResolveAll(Type typeFrom, object? name, object[]? dependencyOverrides, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default)
        {
            var type = TypeCache.EnumerableType.MakeGenericType(typeFrom);
            return (IEnumerable<object>)resolver.Resolve(type, name, dependencyOverrides, resolutionBehavior);
        }

        /// <summary>
        /// On the fly activates an object without registering it into the container. If you want to resolve a
        /// registered service use the <see cref="IDependencyResolver.Resolve(Type)" /> instead.
        /// </summary>
        /// <typeparam name="TTo">The service type.</typeparam>
        /// <param name="arguments">Optional dependency overrides.</param>
        /// <returns>The built object.</returns>
        public TTo Activate<TTo>(params object[] arguments) =>
            (TTo)resolver.Activate(TypeCache<TTo>.Type, arguments);

        /// <summary>
        /// Activates an object without registering it into the container. If you want to resolve a
        /// registered service use the <see cref="IDependencyResolver.Resolve(Type)" /> method instead.
        /// </summary>
        /// <param name="type">The type to activate.</param>
        /// <param name="arguments">Optional dependency overrides.</param>
        /// <returns>The built object.</returns>
        public object Activate(Type type, params object[] arguments) =>
            resolver.Activate(type, Constants.DefaultResolutionBehavior, arguments);

        /// <summary>
        /// On the fly activates an object without registering it into the container. If you want to resolve a
        /// registered service use the <see cref="IDependencyResolver.Resolve(Type)" /> instead.
        /// </summary>
        /// <typeparam name="TTo">The service type.</typeparam>
        /// <param name="arguments">Optional dependency overrides.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>The built object.</returns>
        public TTo Activate<TTo>(ResolutionBehavior resolutionBehavior, params object[] arguments) =>
            (TTo)resolver.Activate(TypeCache<TTo>.Type, resolutionBehavior, arguments);

        /// <summary>
        /// Puts an instance into the scope which will be dropped when the scope is being disposed.
        /// </summary>
        /// <typeparam name="TFrom">The service type.</typeparam>
        /// <param name="instance">The instance.</param>
        /// <param name="withoutDisposalTracking">If it's set to true the container will exclude the instance from the disposal tracking.</param>
        /// <param name="name">The identifier.</param>
        /// <returns>The scope.</returns>
        public void PutInstanceInScope<TFrom>(TFrom instance, bool withoutDisposalTracking = false, object? name = null)
            where TFrom : class =>
            resolver.PutInstanceInScope(TypeCache<TFrom>.Type, instance, withoutDisposalTracking, name);

        /// <summary>
        /// Checks whether a type can be resolved by the container, or not.
        /// </summary>
        /// <typeparam name="TFrom">The service type.</typeparam>
        /// <param name="name">The registration name.</param>
        /// <param name="resolutionBehavior">The resolution behavior.</param>
        /// <returns>True if the service can be resolved, otherwise false.</returns>
        public bool CanResolve<TFrom>(object? name = null, ResolutionBehavior resolutionBehavior = ResolutionBehavior.Default) =>
            resolver.CanResolve(TypeCache<TFrom>.Type, name, resolutionBehavior);
    }
}