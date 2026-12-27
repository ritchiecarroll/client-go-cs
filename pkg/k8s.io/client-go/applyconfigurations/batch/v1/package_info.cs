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
using apismetav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using batchv1 = go.k8s.io.api.batch.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using v1alpha3 = go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.batch.v1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/cronjob.go", "cronjob.cs", "ACdigoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/cronjobspec.go", "cronjobspec.cs", "ACKGAYKssoKssoKssoKssoKssoKsooKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/cronjobstatus.go", "cronjobstatus.cs", "AB5SgqyygoKUlKyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/job.go", "job.cs", "ACdigoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/jobcondition.go", "jobcondition.cs", "ACFggqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/jobschedulingconfiguration.go", "jobschedulingconfiguration.cs", "AB52gqyigqyigqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/jobspec.go", "jobspec.cs", "ACzgAoKssoKssoKssoKsooKsooKssoKssoKssoKsooKssoKsooKssoKssoKssoKssoKssoKsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/jobstatus.go", "jobstatus.cs", "ACbkAYKssoKClJSssoKssoKssoKssoKssoKssoKssoKssoKsooKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/jobtemplatespec.go", "jobtemplatespec.cs", "AB9UgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/podfailurepolicy.go", "podfailurepolicy.cs", "ABpIgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/podfailurepolicyonexitcodesrequirement.go", "podfailurepolicyonexitcodesrequirement.cs", "AB5+gqyygqyygqyygpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/podfailurepolicyonpodconditionspattern.go", "podfailurepolicyonpodconditionspattern.cs", "ABxUgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/podfailurepolicyrule.go", "podfailurepolicyrule.cs", "AB5ugqyygqyigqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/successpolicy.go", "successpolicy.cs", "ABpKgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/successpolicyrule.go", "successpolicyrule.cs", "ABlsgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/batch/v1/uncountedterminatedpods.go", "uncountedterminatedpods.cs", "ABxOgqyygpSssoKU")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.batch;

using static global::go.k8s.io.client_go.applyconfigurations.batch.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using batchv1 = global::go.k8s.io.api.batch.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1alpha3 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using ꓸꓸꓸint32 = variadic<int32>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸtypesꓸUID = variadic<global::go.k8s.io.apimachinery.pkg.types_package.UID>;
using ꓸꓸꓸжJobConditionApplyConfiguration = variadic<ж<v1_package.JobConditionApplyConfiguration>>;
using ꓸꓸꓸжPodFailurePolicyOnPodConditionsPatternApplyConfiguration = variadic<ж<v1_package.PodFailurePolicyOnPodConditionsPatternApplyConfiguration>>;
using ꓸꓸꓸжPodFailurePolicyRuleApplyConfiguration = variadic<ж<v1_package.PodFailurePolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжSuccessPolicyRuleApplyConfiguration = variadic<ж<v1_package.SuccessPolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжv1alpha3ꓸWorkloadPodGroupResourceClaimApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadPodGroupResourceClaimApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸObjectReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.ObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/batch/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CronJobApplyConfiguration {}
    public partial struct CronJobSpecApplyConfiguration {}
    public partial struct CronJobStatusApplyConfiguration {}
    public partial struct JobApplyConfiguration {}
    public partial struct JobConditionApplyConfiguration {}
    public partial struct JobSchedulingConfigurationApplyConfiguration {}
    public partial struct JobSpecApplyConfiguration {}
    public partial struct JobStatusApplyConfiguration {}
    public partial struct JobTemplateSpecApplyConfiguration {}
    public partial struct PodFailurePolicyApplyConfiguration {}
    public partial struct PodFailurePolicyOnExitCodesRequirementApplyConfiguration {}
    public partial struct PodFailurePolicyOnPodConditionsPatternApplyConfiguration {}
    public partial struct PodFailurePolicyRuleApplyConfiguration {}
    public partial struct SuccessPolicyApplyConfiguration {}
    public partial struct SuccessPolicyRuleApplyConfiguration {}
    public partial struct UncountedTerminatedPodsApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸbatchꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.batch.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸinternal() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸschedulingꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1_package.CronJobApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCronJobApplyConfiguration;
[GoMethodHost(typeof(v1_package.CronJobSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCronJobSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.CronJobStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCronJobStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobConditionApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobSchedulingConfigurationApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobSchedulingConfigurationApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.JobTemplateSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛJobTemplateSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodFailurePolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodFailurePolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodFailurePolicyOnExitCodesRequirementApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodFailurePolicyOnExitCodesRequirementApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodFailurePolicyOnPodConditionsPatternApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodFailurePolicyOnPodConditionsPatternApplyConfiguration;
[GoMethodHost(typeof(v1_package.PodFailurePolicyRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛPodFailurePolicyRuleApplyConfiguration;
[GoMethodHost(typeof(v1_package.SuccessPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSuccessPolicyApplyConfiguration;
[GoMethodHost(typeof(v1_package.SuccessPolicyRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛSuccessPolicyRuleApplyConfiguration;
[GoMethodHost(typeof(v1_package.UncountedTerminatedPodsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛUncountedTerminatedPodsApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛCronJobApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CronJobApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithKind(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithAPIVersion(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithName(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithGenerateName(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithNamespace(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithUID(this ж<CronJobApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithResourceVersion(this ж<CronJobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithGeneration(this ж<CronJobApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithCreationTimestamp(this ж<CronJobApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithDeletionTimestamp(this ж<CronJobApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CronJobApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithLabels(this ж<CronJobApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithAnnotations(this ж<CronJobApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithOwnerReferences(this ж<CronJobApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithFinalizers(this ж<CronJobApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CronJobApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithSpec(this ж<CronJobApplyConfiguration> Ꮡb, ж<CronJobSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobApplyConfiguration> WithStatus(this ж<CronJobApplyConfiguration> Ꮡb, ж<CronJobStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CronJobApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CronJobApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CronJobApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CronJobApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛCronJobSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithSchedule(this ж<CronJobSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSchedule⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithTimeZone(this ж<CronJobSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithTimeZone⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithStartingDeadlineSeconds(this ж<CronJobSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithStartingDeadlineSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithConcurrencyPolicy(this ж<CronJobSpecApplyConfiguration> Ꮡb, batchv1.ConcurrencyPolicy valueʗp) => v1_package.WithConcurrencyPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithSuspend(this ж<CronJobSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSuspend⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithJobTemplate(this ж<CronJobSpecApplyConfiguration> Ꮡb, ж<JobTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithJobTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithSuccessfulJobsHistoryLimit(this ж<CronJobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithSuccessfulJobsHistoryLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobSpecApplyConfiguration> WithFailedJobsHistoryLimit(this ж<CronJobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithFailedJobsHistoryLimit⁔(Ꮡb, valueʗp);
}
partial class v1ᴛCronJobStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobStatusApplyConfiguration> WithActive(this ж<CronJobStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸObjectReferenceApplyConfiguration valuesʗp) => v1_package.WithActive⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobStatusApplyConfiguration> WithLastScheduleTime(this ж<CronJobStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastScheduleTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CronJobStatusApplyConfiguration> WithLastSuccessfulTime(this ж<CronJobStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastSuccessfulTime⁔(Ꮡb, valueʗp);
}
partial class v1ᴛJobApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this JobApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithKind(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithAPIVersion(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithName(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithGenerateName(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithNamespace(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithUID(this ж<JobApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithResourceVersion(this ж<JobApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithGeneration(this ж<JobApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithCreationTimestamp(this ж<JobApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithDeletionTimestamp(this ж<JobApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<JobApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithLabels(this ж<JobApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithAnnotations(this ж<JobApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithOwnerReferences(this ж<JobApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithFinalizers(this ж<JobApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref JobApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithSpec(this ж<JobApplyConfiguration> Ꮡb, ж<JobSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobApplyConfiguration> WithStatus(this ж<JobApplyConfiguration> Ꮡb, ж<JobStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref JobApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref JobApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref JobApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref JobApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛJobConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithType(this ж<JobConditionApplyConfiguration> Ꮡb, batchv1.JobConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithStatus(this ж<JobConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithLastProbeTime(this ж<JobConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastProbeTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithLastTransitionTime(this ж<JobConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithReason(this ж<JobConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobConditionApplyConfiguration> WithMessage(this ж<JobConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛJobSchedulingConfigurationApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSchedulingConfigurationApplyConfiguration> WithSchedulingPolicy(this ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupSchedulingPolicyApplyConfiguration> Ꮡvalue) => v1_package.WithSchedulingPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSchedulingConfigurationApplyConfiguration> WithSchedulingConstraints(this ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupSchedulingConstraintsApplyConfiguration> Ꮡvalue) => v1_package.WithSchedulingConstraints⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSchedulingConfigurationApplyConfiguration> WithDisruptionMode(this ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupDisruptionModeApplyConfiguration> Ꮡvalue) => v1_package.WithDisruptionMode⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSchedulingConfigurationApplyConfiguration> WithResourceClaims(this ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1alpha3ꓸWorkloadPodGroupResourceClaimApplyConfiguration valuesʗp) => v1_package.WithResourceClaims⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛJobSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithParallelism(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithParallelism⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithCompletions(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCompletions⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithActiveDeadlineSeconds(this ж<JobSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithActiveDeadlineSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithPodFailurePolicy(this ж<JobSpecApplyConfiguration> Ꮡb, ж<PodFailurePolicyApplyConfiguration> Ꮡvalue) => v1_package.WithPodFailurePolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithSuccessPolicy(this ж<JobSpecApplyConfiguration> Ꮡb, ж<SuccessPolicyApplyConfiguration> Ꮡvalue) => v1_package.WithSuccessPolicy⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithBackoffLimit(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithBackoffLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithBackoffLimitPerIndex(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithBackoffLimitPerIndex⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithMaxFailedIndexes(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMaxFailedIndexes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithSelector(this ж<JobSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1_package.WithSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithManualSelector(this ж<JobSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithManualSelector⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithTemplate(this ж<JobSpecApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PodTemplateSpecApplyConfiguration> Ꮡvalue) => v1_package.WithTemplate⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithTTLSecondsAfterFinished(this ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTTLSecondsAfterFinished⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithCompletionMode(this ж<JobSpecApplyConfiguration> Ꮡb, batchv1.CompletionMode valueʗp) => v1_package.WithCompletionMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithSuspend(this ж<JobSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithSuspend⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithPodReplacementPolicy(this ж<JobSpecApplyConfiguration> Ꮡb, batchv1.PodReplacementPolicy valueʗp) => v1_package.WithPodReplacementPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithManagedBy(this ж<JobSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithManagedBy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobSpecApplyConfiguration> WithScheduling(this ж<JobSpecApplyConfiguration> Ꮡb, ж<JobSchedulingConfigurationApplyConfiguration> Ꮡvalue) => v1_package.WithScheduling⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛJobStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithConditions(this ж<JobStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжJobConditionApplyConfiguration valuesʗp) => v1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithStartTime(this ж<JobStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithStartTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithCompletionTime(this ж<JobStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithCompletionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithActive(this ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithActive⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithSucceeded(this ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithSucceeded⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithFailed(this ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithFailed⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithTerminating(this ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTerminating⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithCompletedIndexes(this ж<JobStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithCompletedIndexes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithFailedIndexes(this ж<JobStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithFailedIndexes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithUncountedTerminatedPods(this ж<JobStatusApplyConfiguration> Ꮡb, ж<UncountedTerminatedPodsApplyConfiguration> Ꮡvalue) => v1_package.WithUncountedTerminatedPods⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobStatusApplyConfiguration> WithReady(this ж<JobStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReady⁔(Ꮡb, valueʗp);
}
partial class v1ᴛJobTemplateSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithName(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithGenerateName(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithNamespace(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithUID(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithResourceVersion(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithGeneration(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithCreationTimestamp(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithDeletionTimestamp(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithLabels(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithAnnotations(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithOwnerReferences(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithFinalizers(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref JobTemplateSpecApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<JobTemplateSpecApplyConfiguration> WithSpec(this ж<JobTemplateSpecApplyConfiguration> Ꮡb, ж<JobSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref JobTemplateSpecApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref JobTemplateSpecApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛPodFailurePolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyApplyConfiguration> WithRules(this ж<PodFailurePolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodFailurePolicyRuleApplyConfiguration valuesʗp) => v1_package.WithRules⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodFailurePolicyOnExitCodesRequirementApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithContainerName(this ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithContainerName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithOperator(this ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, batchv1.PodFailurePolicyOnExitCodesOperator valueʗp) => v1_package.WithOperator⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> WithValues(this ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸint32 valuesʗp) => v1_package.WithValues⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛPodFailurePolicyOnPodConditionsPatternApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> WithType(this ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.PodConditionType valueʗp) => v1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> WithStatus(this ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v1_package.WithStatus⁔(Ꮡb, valueʗp);
}
partial class v1ᴛPodFailurePolicyRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyRuleApplyConfiguration> WithAction(this ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, batchv1.PodFailurePolicyAction valueʗp) => v1_package.WithAction⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyRuleApplyConfiguration> WithOnExitCodes(this ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> Ꮡvalue) => v1_package.WithOnExitCodes⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodFailurePolicyRuleApplyConfiguration> WithOnPodConditions(this ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodFailurePolicyOnPodConditionsPatternApplyConfiguration valuesʗp) => v1_package.WithOnPodConditions⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛSuccessPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SuccessPolicyApplyConfiguration> WithRules(this ж<SuccessPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжSuccessPolicyRuleApplyConfiguration valuesʗp) => v1_package.WithRules⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛSuccessPolicyRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SuccessPolicyRuleApplyConfiguration> WithSucceededIndexes(this ж<SuccessPolicyRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSucceededIndexes⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<SuccessPolicyRuleApplyConfiguration> WithSucceededCount(this ж<SuccessPolicyRuleApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithSucceededCount⁔(Ꮡb, valueʗp);
}
partial class v1ᴛUncountedTerminatedPodsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UncountedTerminatedPodsApplyConfiguration> WithSucceeded(this ж<UncountedTerminatedPodsApplyConfiguration> Ꮡb, params ꓸꓸꓸtypesꓸUID valuesʗp) => v1_package.WithSucceeded⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<UncountedTerminatedPodsApplyConfiguration> WithFailed(this ж<UncountedTerminatedPodsApplyConfiguration> Ꮡb, params ꓸꓸꓸtypesꓸUID valuesʗp) => v1_package.WithFailed⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
