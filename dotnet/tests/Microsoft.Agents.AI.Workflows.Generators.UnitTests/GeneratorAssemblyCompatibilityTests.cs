// Copyright (c) Microsoft. All rights reserved.

using System;
using System.Reflection;

namespace Microsoft.Agents.AI.Workflows.Generators.UnitTests;

/// <summary>
/// Verifies that the compiled source generator assembly only references assembly versions
/// available in the oldest supported Roslyn host compiler (.NET 7+ SDK / VS 2022 17.4+).
/// </summary>
public sealed class GeneratorAssemblyCompatibilityTests
{
    private static readonly Version s_maxRoslynVersion = new(4, 4, 0, 0);
    private static readonly Version s_maxImmutableCollectionsVersion = new(6, 0, 0, 0);

    /// <summary>
    /// Ensures central package transitive pinning does not bump host-provided assemblies
    /// (such as <c>System.Collections.Immutable</c>) past the versions shipped with older .NET SDKs.
    /// </summary>
    [Fact]
    public void GeneratorAssembly_ReferencesCompatibleHostCompilerVersions()
    {
        // Arrange
        Assembly generatorAssembly = typeof(ExecutorRouteGenerator).Assembly;

        // Act
        AssemblyName[] references = generatorAssembly.GetReferencedAssemblies();

        // Assert
        AssemblyName roslynRef = Assert.Single(references, r => string.Equals(r.Name, "Microsoft.CodeAnalysis", StringComparison.Ordinal));
        Assert.NotNull(roslynRef.Version);
        Assert.True(
            roslynRef.Version <= s_maxRoslynVersion,
            $"Microsoft.CodeAnalysis reference {roslynRef.Version} exceeds maximum supported {s_maxRoslynVersion}.");

        AssemblyName roslynCSharpRef = Assert.Single(references, r => string.Equals(r.Name, "Microsoft.CodeAnalysis.CSharp", StringComparison.Ordinal));
        Assert.NotNull(roslynCSharpRef.Version);
        Assert.True(
            roslynCSharpRef.Version <= s_maxRoslynVersion,
            $"Microsoft.CodeAnalysis.CSharp reference {roslynCSharpRef.Version} exceeds maximum supported {s_maxRoslynVersion}.");

        AssemblyName immutableRef = Assert.Single(references, r => string.Equals(r.Name, "System.Collections.Immutable", StringComparison.Ordinal));
        Assert.NotNull(immutableRef.Version);
        Assert.True(
            immutableRef.Version <= s_maxImmutableCollectionsVersion,
            $"System.Collections.Immutable reference {immutableRef.Version} exceeds maximum supported {s_maxImmutableCollectionsVersion}. " +
            "Ensure CentralPackageTransitivePinningEnabled remains disabled for the source generator project.");
    }
}
