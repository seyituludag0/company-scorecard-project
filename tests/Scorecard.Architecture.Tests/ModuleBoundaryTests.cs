using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Scorecard.Organizations;
using Scorecard.Organizations.Contracts;
using Scorecard.Shared.Kernel;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Scorecard.Architecture.Tests;

/// <summary>Spec 0001, AC-9 — docs/architecture.md, Forbidden dependencies 1 and 5.</summary>
public sealed class ModuleBoundaryTests
{
    private static readonly ArchUnitNET.Domain.Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Program).Assembly,
            typeof(TenantContext).Assembly,
            typeof(OrganizationsModule).Assembly,
            typeof(OrganizationId).Assembly)
        .Build();

    [Fact]
    public void AC9_modules_reference_only_contracts_of_other_modules()
    {
        // The kernel is below every module: it references none of them, not even their contracts.
        Types().That().ResideInNamespaceMatching(@"^Scorecard\.Shared\.Kernel(\..+)?$")
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^Scorecard\.Organizations(\..+)?$")
            .Check(Architecture);

        // A module's contracts expose nothing of its internals.
        Types().That().ResideInNamespaceMatching(@"^Scorecard\.Organizations\.Contracts(\..+)?$")
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^Scorecard\.Organizations(\.(?!Contracts)[^.]+)*$")
            .Check(Architecture);
    }

    [Fact]
    public void AC9_domain_does_not_depend_on_aspnetcore_or_efcore()
    {
        Types().That().ResideInNamespaceMatching(@"^Scorecard\..+\.Domain(\..+)?$")
            .Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^Microsoft\.(AspNetCore|EntityFrameworkCore)(\..+)?$")
            .Check(Architecture);
    }
}
