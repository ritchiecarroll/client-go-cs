// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schedulingv1alpha3 = go.k8s.io.api.scheduling.v1alpha3_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using v1 = go.k8s.io.client_go.applyconfigurations.meta.v1_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositedisruptionmode.go", "compositedisruptionmode.cs", "ABxOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositegangschedulingpolicy.go", "compositegangschedulingpolicy.cs", "ABhGgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgroup.go", "compositepodgroup.cs", "AChkgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgroupschedulingconstraints.go", "compositepodgroupschedulingconstraints.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgroupschedulingpolicy.go", "compositepodgroupschedulingpolicy.cs", "ABxSgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgroupspec.go", "compositepodgroupspec.cs", "ACKcAYKssoKsooKsooKsooKsooKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgroupstatus.go", "compositepodgroupstatus.cs", "ABtygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/compositepodgrouptemplate.go", "compositepodgrouptemplate.cs", "ACWSAYKssoKsooKsooKsooKssoKssoKssoKssoKClJSssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/disruptionmode.go", "disruptionmode.cs", "ABxOgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/gangschedulingpolicy.go", "gangschedulingpolicy.cs", "ABhUgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroup.go", "podgroup.cs", "AChkgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupresourceclaim.go", "podgroupresourceclaim.cs", "ABp+gqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupresourceclaimstatus.go", "podgroupresourceclaimstatus.cs", "ABlSgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupschedulingconstraints.go", "podgroupschedulingconstraints.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupschedulingpolicy.go", "podgroupschedulingpolicy.cs", "ABxcgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupspec.go", "podgroupspec.cs", "ACSyAYKssoKsooKsooKsooKssoKClJSsooKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgroupstatus.go", "podgroupstatus.cs", "AB1ugqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/podgrouptemplate.go", "podgrouptemplate.cs", "ACOQAYKssoKsooKsooKssoKClJSsooKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/topologyconstraint.go", "topologyconstraint.cs", "ABhGgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/typedlocalobjectreference.go", "typedlocalobjectreference.cs", "ABpSgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workload.go", "workload.cs", "ACdggoKCgoKCAAIUooKCgpSClIKCAAIagqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadpodgroupdisruptionmode.go", "workloadpodgroupdisruptionmode.cs", "ABx4gqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadpodgroupgangschedulingpolicy.go", "workloadpodgroupgangschedulingpolicy.cs", "ABhMgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadpodgroupresourceclaim.go", "workloadpodgroupresourceclaim.cs", "ABqQAYKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadpodgroupschedulingconstraints.go", "workloadpodgroupschedulingconstraints.cs", "ABpugqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadpodgroupschedulingpolicy.go", "workloadpodgroupschedulingpolicy.cs", "AByEAYKssoKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadreference.go", "workloadreference.cs", "ABlQgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/scheduling/v1alpha3/workloadspec.go", "workloadspec.cs", "AB1cgqyigqyygoKUlKyygoKUlA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using static global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.CompositePodGroupTemplateApplyConfiguration>>;
using ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupResourceClaimApplyConfiguration>>;
using ꓸꓸꓸжPodGroupResourceClaimStatusApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжPodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupTemplateApplyConfiguration>>;
using ꓸꓸꓸжTopologyConstraintApplyConfiguration = variadic<ж<v1alpha3_package.TopologyConstraintApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha3", ImportPath = "k8s.io/client-go/applyconfigurations/scheduling/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CompositeDisruptionModeApplyConfiguration {}
    public partial struct CompositeGangSchedulingPolicyApplyConfiguration {}
    public partial struct CompositePodGroupApplyConfiguration {}
    public partial struct CompositePodGroupSchedulingConstraintsApplyConfiguration {}
    public partial struct CompositePodGroupSchedulingPolicyApplyConfiguration {}
    public partial struct CompositePodGroupSpecApplyConfiguration {}
    public partial struct CompositePodGroupStatusApplyConfiguration {}
    public partial struct CompositePodGroupTemplateApplyConfiguration {}
    public partial struct DisruptionModeApplyConfiguration {}
    public partial struct GangSchedulingPolicyApplyConfiguration {}
    public partial struct PodGroupApplyConfiguration {}
    public partial struct PodGroupResourceClaimApplyConfiguration {}
    public partial struct PodGroupResourceClaimStatusApplyConfiguration {}
    public partial struct PodGroupSchedulingConstraintsApplyConfiguration {}
    public partial struct PodGroupSchedulingPolicyApplyConfiguration {}
    public partial struct PodGroupSpecApplyConfiguration {}
    public partial struct PodGroupStatusApplyConfiguration {}
    public partial struct PodGroupTemplateApplyConfiguration {}
    public partial struct TopologyConstraintApplyConfiguration {}
    public partial struct TypedLocalObjectReferenceApplyConfiguration {}
    public partial struct WorkloadApplyConfiguration {}
    public partial struct WorkloadPodGroupDisruptionModeApplyConfiguration {}
    public partial struct WorkloadPodGroupGangSchedulingPolicyApplyConfiguration {}
    public partial struct WorkloadPodGroupResourceClaimApplyConfiguration {}
    public partial struct WorkloadPodGroupSchedulingConstraintsApplyConfiguration {}
    public partial struct WorkloadPodGroupSchedulingPolicyApplyConfiguration {}
    public partial struct WorkloadReferenceApplyConfiguration {}
    public partial struct WorkloadSpecApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.scheduling.v1alpha3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.meta.v1_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1alpha3_package.CompositeDisruptionModeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositeDisruptionModeApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositeGangSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositeGangSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSchedulingConstraintsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSchedulingConstraintsApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.CompositePodGroupTemplateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛCompositePodGroupTemplateApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.DisruptionModeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDisruptionModeApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.GangSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛGangSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupResourceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupResourceClaimApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupResourceClaimStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupResourceClaimStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSchedulingConstraintsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSchedulingConstraintsApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PodGroupTemplateApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPodGroupTemplateApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.TopologyConstraintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛTopologyConstraintApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.TypedLocalObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛTypedLocalObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupDisruptionModeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupDisruptionModeApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupGangSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupGangSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupResourceClaimApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupResourceClaimApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupSchedulingConstraintsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupSchedulingConstraintsApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadPodGroupSchedulingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadPodGroupSchedulingPolicyApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadReferenceApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.WorkloadSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛWorkloadSpecApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛCompositeDisruptionModeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeDisruptionModeApplyConfiguration> WithSingle(this ж<CompositeDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.SingleCompositeDisruptionMode valueʗp) => v1alpha3_package.WithSingle⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeDisruptionModeApplyConfiguration> WithAll(this ж<CompositeDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.AllCompositeDisruptionMode valueʗp) => v1alpha3_package.WithAll⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛCompositeGangSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositeGangSchedulingPolicyApplyConfiguration> WithMinGroupCount(this ж<CompositeGangSchedulingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithMinGroupCount⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛCompositePodGroupApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CompositePodGroupApplyConfiguration b) => v1alpha3_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithKind(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithAPIVersion(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithName(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithGenerateName(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithNamespace(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithUID(this ж<CompositePodGroupApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha3_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithResourceVersion(this ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithGeneration(this ж<CompositePodGroupApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithCreationTimestamp(this ж<CompositePodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithDeletionTimestamp(this ж<CompositePodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CompositePodGroupApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithLabels(this ж<CompositePodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithAnnotations(this ж<CompositePodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithOwnerReferences(this ж<CompositePodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha3_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithFinalizers(this ж<CompositePodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha3_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CompositePodGroupApplyConfiguration b) => v1alpha3_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithSpec(this ж<CompositePodGroupApplyConfiguration> Ꮡb, ж<CompositePodGroupSpecApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupApplyConfiguration> WithStatus(this ж<CompositePodGroupApplyConfiguration> Ꮡb, ж<CompositePodGroupStatusApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CompositePodGroupApplyConfiguration b) => v1alpha3_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CompositePodGroupApplyConfiguration b) => v1alpha3_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CompositePodGroupApplyConfiguration b) => v1alpha3_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CompositePodGroupApplyConfiguration b) => v1alpha3_package.GetNamespace⁔(ref b);
}
partial class v1alpha3ᴛCompositePodGroupSchedulingConstraintsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> WithTopology(this ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologyConstraintApplyConfiguration valuesʗp) => v1alpha3_package.WithTopology⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛCompositePodGroupSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSchedulingPolicyApplyConfiguration> WithBasic(this ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡb, schedulingv1alpha3.CompositeBasicSchedulingPolicy valueʗp) => v1alpha3_package.WithBasic⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSchedulingPolicyApplyConfiguration> WithGang(this ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡb, ж<CompositeGangSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithGang⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha3ᴛCompositePodGroupSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithParentCompositePodGroupName(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithParentCompositePodGroupName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithWorkloadRef(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<WorkloadReferenceApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithWorkloadRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithSchedulingPolicy(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithSchedulingConstraints(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithDisruptionMode(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositeDisruptionModeApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithDisruptionMode⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithPriorityClassName(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPriorityClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithPriority(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupSpecApplyConfiguration> WithPreemptionPolicy(this ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) => v1alpha3_package.WithPreemptionPolicy⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛCompositePodGroupStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupStatusApplyConfiguration> WithConditions(this ж<CompositePodGroupStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha3_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛCompositePodGroupTemplateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithName(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithSchedulingPolicy(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithSchedulingConstraints(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithDisruptionMode(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositeDisruptionModeApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithDisruptionMode⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithPriorityClassName(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPriorityClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithPriority(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithPreemptionPolicy(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) => v1alpha3_package.WithPreemptionPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithPodGroupTemplates(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupTemplateApplyConfiguration valuesʗp) => v1alpha3_package.WithPodGroupTemplates⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CompositePodGroupTemplateApplyConfiguration> WithCompositePodGroupTemplates(this ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration valuesʗp) => v1alpha3_package.WithCompositePodGroupTemplates⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛDisruptionModeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DisruptionModeApplyConfiguration> WithSingle(this ж<DisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.SingleDisruptionMode valueʗp) => v1alpha3_package.WithSingle⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DisruptionModeApplyConfiguration> WithAll(this ж<DisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.AllDisruptionMode valueʗp) => v1alpha3_package.WithAll⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛGangSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<GangSchedulingPolicyApplyConfiguration> WithMinCount(this ж<GangSchedulingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithMinCount⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPodGroupApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this PodGroupApplyConfiguration b) => v1alpha3_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithKind(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithAPIVersion(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithName(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithGenerateName(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithNamespace(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithUID(this ж<PodGroupApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha3_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithResourceVersion(this ж<PodGroupApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithGeneration(this ж<PodGroupApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithCreationTimestamp(this ж<PodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithDeletionTimestamp(this ж<PodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<PodGroupApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithLabels(this ж<PodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithAnnotations(this ж<PodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithOwnerReferences(this ж<PodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha3_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithFinalizers(this ж<PodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha3_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref PodGroupApplyConfiguration b) => v1alpha3_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithSpec(this ж<PodGroupApplyConfiguration> Ꮡb, ж<PodGroupSpecApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupApplyConfiguration> WithStatus(this ж<PodGroupApplyConfiguration> Ꮡb, ж<PodGroupStatusApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref PodGroupApplyConfiguration b) => v1alpha3_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref PodGroupApplyConfiguration b) => v1alpha3_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref PodGroupApplyConfiguration b) => v1alpha3_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref PodGroupApplyConfiguration b) => v1alpha3_package.GetNamespace⁔(ref b);
}
partial class v1alpha3ᴛPodGroupResourceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimApplyConfiguration> WithName(this ж<PodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimApplyConfiguration> WithResourceClaimName(this ж<PodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimApplyConfiguration> WithResourceClaimTemplateName(this ж<PodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceClaimTemplateName⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPodGroupResourceClaimStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimStatusApplyConfiguration> WithName(this ж<PodGroupResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupResourceClaimStatusApplyConfiguration> WithResourceClaimName(this ж<PodGroupResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPodGroupSchedulingConstraintsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSchedulingConstraintsApplyConfiguration> WithTopology(this ж<PodGroupSchedulingConstraintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologyConstraintApplyConfiguration valuesʗp) => v1alpha3_package.WithTopology⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛPodGroupSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSchedulingPolicyApplyConfiguration> WithBasic(this ж<PodGroupSchedulingPolicyApplyConfiguration> Ꮡb, schedulingv1alpha3.BasicSchedulingPolicy valueʗp) => v1alpha3_package.WithBasic⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSchedulingPolicyApplyConfiguration> WithGang(this ж<PodGroupSchedulingPolicyApplyConfiguration> Ꮡb, ж<GangSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithGang⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha3ᴛPodGroupSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithParentCompositePodGroupName(this ж<PodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithParentCompositePodGroupName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithWorkloadRef(this ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<WorkloadReferenceApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithWorkloadRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithSchedulingPolicy(this ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<PodGroupSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithSchedulingConstraints(this ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<PodGroupSchedulingConstraintsApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithResourceClaims(this ж<PodGroupSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration valuesʗp) => v1alpha3_package.WithResourceClaims⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithDisruptionMode(this ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<DisruptionModeApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithDisruptionMode⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithPriorityClassName(this ж<PodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPriorityClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithPriority(this ж<PodGroupSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupSpecApplyConfiguration> WithPreemptionPolicy(this ж<PodGroupSpecApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) => v1alpha3_package.WithPreemptionPolicy⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPodGroupStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupStatusApplyConfiguration> WithConditions(this ж<PodGroupStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha3_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupStatusApplyConfiguration> WithResourceClaimStatuses(this ж<PodGroupStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimStatusApplyConfiguration valuesʗp) => v1alpha3_package.WithResourceClaimStatuses⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛPodGroupTemplateApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithName(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithSchedulingPolicy(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<PodGroupSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithSchedulingConstraints(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<PodGroupSchedulingConstraintsApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSchedulingConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithResourceClaims(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration valuesʗp) => v1alpha3_package.WithResourceClaims⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithDisruptionMode(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<DisruptionModeApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithDisruptionMode⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithPriorityClassName(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPriorityClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithPriority(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodGroupTemplateApplyConfiguration> WithPreemptionPolicy(this ж<PodGroupTemplateApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) => v1alpha3_package.WithPreemptionPolicy⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛTopologyConstraintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TopologyConstraintApplyConfiguration> WithKey(this ж<TopologyConstraintApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKey⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛTypedLocalObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithAPIGroup(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIGroup⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithKind(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TypedLocalObjectReferenceApplyConfiguration> WithName(this ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛWorkloadApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this WorkloadApplyConfiguration b) => v1alpha3_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithKind(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithAPIVersion(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithName(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithGenerateName(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithNamespace(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithUID(this ж<WorkloadApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha3_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithResourceVersion(this ж<WorkloadApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithGeneration(this ж<WorkloadApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithCreationTimestamp(this ж<WorkloadApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithDeletionTimestamp(this ж<WorkloadApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<WorkloadApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithLabels(this ж<WorkloadApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithAnnotations(this ж<WorkloadApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithOwnerReferences(this ж<WorkloadApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha3_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithFinalizers(this ж<WorkloadApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha3_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref WorkloadApplyConfiguration b) => v1alpha3_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadApplyConfiguration> WithSpec(this ж<WorkloadApplyConfiguration> Ꮡb, ж<WorkloadSpecApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref WorkloadApplyConfiguration b) => v1alpha3_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref WorkloadApplyConfiguration b) => v1alpha3_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref WorkloadApplyConfiguration b) => v1alpha3_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref WorkloadApplyConfiguration b) => v1alpha3_package.GetNamespace⁔(ref b);
}
partial class v1alpha3ᴛWorkloadPodGroupDisruptionModeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupDisruptionModeApplyConfiguration> WithSingle(this ж<WorkloadPodGroupDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.WorkloadPodGroupSingleDisruptionMode valueʗp) => v1alpha3_package.WithSingle⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupDisruptionModeApplyConfiguration> WithAll(this ж<WorkloadPodGroupDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.WorkloadPodGroupAllDisruptionMode valueʗp) => v1alpha3_package.WithAll⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛWorkloadPodGroupGangSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupGangSchedulingPolicyApplyConfiguration> WithMinCount(this ж<WorkloadPodGroupGangSchedulingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithMinCount⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛWorkloadPodGroupResourceClaimApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithName(this ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithResourceClaimName(this ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceClaimName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithResourceClaimTemplateName(this ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceClaimTemplateName⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛWorkloadPodGroupSchedulingConstraintsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSchedulingConstraintsApplyConfiguration> WithTopology(this ж<WorkloadPodGroupSchedulingConstraintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologyConstraintApplyConfiguration valuesʗp) => v1alpha3_package.WithTopology⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛWorkloadPodGroupSchedulingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSchedulingPolicyApplyConfiguration> WithBasic(this ж<WorkloadPodGroupSchedulingPolicyApplyConfiguration> Ꮡb, schedulingv1alpha3.WorkloadPodGroupBasicSchedulingPolicy valueʗp) => v1alpha3_package.WithBasic⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadPodGroupSchedulingPolicyApplyConfiguration> WithGang(this ж<WorkloadPodGroupSchedulingPolicyApplyConfiguration> Ꮡb, ж<WorkloadPodGroupGangSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithGang⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha3ᴛWorkloadReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadReferenceApplyConfiguration> WithWorkloadName(this ж<WorkloadReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithWorkloadName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadReferenceApplyConfiguration> WithTemplateName(this ж<WorkloadReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithTemplateName⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛWorkloadSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadSpecApplyConfiguration> WithControllerRef(this ж<WorkloadSpecApplyConfiguration> Ꮡb, ж<TypedLocalObjectReferenceApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithControllerRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadSpecApplyConfiguration> WithPodGroupTemplates(this ж<WorkloadSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupTemplateApplyConfiguration valuesʗp) => v1alpha3_package.WithPodGroupTemplates⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<WorkloadSpecApplyConfiguration> WithCompositePodGroupTemplates(this ж<WorkloadSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration valuesʗp) => v1alpha3_package.WithCompositePodGroupTemplates⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
