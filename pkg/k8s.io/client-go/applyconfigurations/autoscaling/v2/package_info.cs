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
using autoscalingv2 = go.k8s.io.api.autoscaling.v2_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.autoscaling.v2_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/containerresourcemetricsource.go", "containerresourcemetricsource.cs", "ABxcgqyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/containerresourcemetricstatus.go", "containerresourcemetricstatus.cs", "ABxYgqyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/crossversionobjectreference.go", "crossversionobjectreference.cs", "ABpIgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/externalmetricsource.go", "externalmetricsource.cs", "ABlIgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/externalmetricstatus.go", "externalmetricstatus.cs", "ABlGgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/horizontalpodautoscaler.go", "horizontalpodautoscaler.cs", "AChkgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/horizontalpodautoscalerbehavior.go", "horizontalpodautoscalerbehavior.cs", "ABlUgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/horizontalpodautoscalercondition.go", "horizontalpodautoscalercondition.cs", "ACJqgqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/horizontalpodautoscalerspec.go", "horizontalpodautoscalerspec.cs", "AB5ugqyigqyygqyygqyygoKUlKyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/horizontalpodautoscalerstatus.go", "horizontalpodautoscalerstatus.cs", "ACFkgqyygqyygqyygqyygqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/hpascalingpolicy.go", "hpascalingpolicy.cs", "AB1Ugqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/hpascalingrules.go", "hpascalingrules.cs", "ACCKAYKssoKssoKssoKClJSssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/metricidentifier.go", "metricidentifier.cs", "ABtQgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/metricspec.go", "metricspec.cs", "ACB+gqyygqyigqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/metricstatus.go", "metricstatus.cs", "ACB8gqyygqyigqyigqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/metrictarget.go", "metrictarget.cs", "AB9egqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/metricvaluestatus.go", "metricvaluestatus.cs", "ABxWgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/objectmetricsource.go", "objectmetricsource.cs", "ABpKgqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/objectmetricstatus.go", "objectmetricstatus.cs", "ABpKgqyigqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/podsmetricsource.go", "podsmetricsource.cs", "ABlKgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/podsmetricstatus.go", "podsmetricstatus.cs", "ABlGgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/resourcemetricsource.go", "resourcemetricsource.cs", "ABtYgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v2/resourcemetricstatus.go", "resourcemetricstatus.cs", "ABtUgqyygqyigg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using static global::go.k8s.io.client_go.applyconfigurations.autoscaling.v2_package;
using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжHPAScalingPolicyApplyConfiguration = variadic<ж<v2_package.HPAScalingPolicyApplyConfiguration>>;
using ꓸꓸꓸжHorizontalPodAutoscalerConditionApplyConfiguration = variadic<ж<v2_package.HorizontalPodAutoscalerConditionApplyConfiguration>>;
using ꓸꓸꓸжMetricSpecApplyConfiguration = variadic<ж<v2_package.MetricSpecApplyConfiguration>>;
using ꓸꓸꓸжMetricStatusApplyConfiguration = variadic<ж<v2_package.MetricStatusApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v2", ImportPath = "k8s.io/client-go/applyconfigurations/autoscaling/v2")]
public static partial class v2_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ContainerResourceMetricSourceApplyConfiguration {}
    public partial struct ContainerResourceMetricStatusApplyConfiguration {}
    public partial struct CrossVersionObjectReferenceApplyConfiguration {}
    public partial struct ExternalMetricSourceApplyConfiguration {}
    public partial struct ExternalMetricStatusApplyConfiguration {}
    public partial struct HPAScalingPolicyApplyConfiguration {}
    public partial struct HPAScalingRulesApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerBehaviorApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerConditionApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerSpecApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerStatusApplyConfiguration {}
    public partial struct MetricIdentifierApplyConfiguration {}
    public partial struct MetricSpecApplyConfiguration {}
    public partial struct MetricStatusApplyConfiguration {}
    public partial struct MetricTargetApplyConfiguration {}
    public partial struct MetricValueStatusApplyConfiguration {}
    public partial struct ObjectMetricSourceApplyConfiguration {}
    public partial struct ObjectMetricStatusApplyConfiguration {}
    public partial struct PodsMetricSourceApplyConfiguration {}
    public partial struct PodsMetricStatusApplyConfiguration {}
    public partial struct ResourceMetricSourceApplyConfiguration {}
    public partial struct ResourceMetricStatusApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸresource() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.resource_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v2_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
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
[GoMethodHost(typeof(v2_package.ContainerResourceMetricSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛContainerResourceMetricSourceApplyConfiguration;
[GoMethodHost(typeof(v2_package.ContainerResourceMetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛContainerResourceMetricStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.CrossVersionObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛCrossVersionObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v2_package.ExternalMetricSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛExternalMetricSourceApplyConfiguration;
[GoMethodHost(typeof(v2_package.ExternalMetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛExternalMetricStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.HPAScalingPolicyApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHPAScalingPolicyApplyConfiguration;
[GoMethodHost(typeof(v2_package.HPAScalingRulesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHPAScalingRulesApplyConfiguration;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerApplyConfiguration;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerBehaviorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerBehaviorApplyConfiguration;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerConditionApplyConfiguration;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerSpecApplyConfiguration;
[GoMethodHost(typeof(v2_package.HorizontalPodAutoscalerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛHorizontalPodAutoscalerStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.MetricIdentifierApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricIdentifierApplyConfiguration;
[GoMethodHost(typeof(v2_package.MetricSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricSpecApplyConfiguration;
[GoMethodHost(typeof(v2_package.MetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.MetricTargetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricTargetApplyConfiguration;
[GoMethodHost(typeof(v2_package.MetricValueStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛMetricValueStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.ObjectMetricSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛObjectMetricSourceApplyConfiguration;
[GoMethodHost(typeof(v2_package.ObjectMetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛObjectMetricStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.PodsMetricSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛPodsMetricSourceApplyConfiguration;
[GoMethodHost(typeof(v2_package.PodsMetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛPodsMetricStatusApplyConfiguration;
[GoMethodHost(typeof(v2_package.ResourceMetricSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛResourceMetricSourceApplyConfiguration;
[GoMethodHost(typeof(v2_package.ResourceMetricStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v2ᴛResourceMetricStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v2ᴛContainerResourceMetricSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricSourceApplyConfiguration> WithName(this ж<ContainerResourceMetricSourceApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ResourceName valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricSourceApplyConfiguration> WithTarget(this ж<ContainerResourceMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> Ꮡvalue) => v2_package.WithTarget⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricSourceApplyConfiguration> WithContainer(this ж<ContainerResourceMetricSourceApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithContainer⁔(Ꮡb, valueʗp);
}
partial class v2ᴛContainerResourceMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricStatusApplyConfiguration> WithName(this ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ResourceName valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricStatusApplyConfiguration> WithCurrent(this ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> Ꮡvalue) => v2_package.WithCurrent⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ContainerResourceMetricStatusApplyConfiguration> WithContainer(this ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithContainer⁔(Ꮡb, valueʗp);
}
partial class v2ᴛCrossVersionObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithKind(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithName(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithAPIVersion(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
}
partial class v2ᴛExternalMetricSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricSourceApplyConfiguration> WithMetric(this ж<ExternalMetricSourceApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricSourceApplyConfiguration> WithTarget(this ж<ExternalMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> Ꮡvalue) => v2_package.WithTarget⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛExternalMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricStatusApplyConfiguration> WithMetric(this ж<ExternalMetricStatusApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ExternalMetricStatusApplyConfiguration> WithCurrent(this ж<ExternalMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> Ꮡvalue) => v2_package.WithCurrent⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛHPAScalingPolicyApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingPolicyApplyConfiguration> WithType(this ж<HPAScalingPolicyApplyConfiguration> Ꮡb, autoscalingv2.HPAScalingPolicyType valueʗp) => v2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingPolicyApplyConfiguration> WithValue(this ж<HPAScalingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingPolicyApplyConfiguration> WithPeriodSeconds(this ж<HPAScalingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithPeriodSeconds⁔(Ꮡb, valueʗp);
}
partial class v2ᴛHPAScalingRulesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingRulesApplyConfiguration> WithStabilizationWindowSeconds(this ж<HPAScalingRulesApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithStabilizationWindowSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingRulesApplyConfiguration> WithSelectPolicy(this ж<HPAScalingRulesApplyConfiguration> Ꮡb, autoscalingv2.ScalingPolicySelect valueʗp) => v2_package.WithSelectPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingRulesApplyConfiguration> WithPolicies(this ж<HPAScalingRulesApplyConfiguration> Ꮡb, params ꓸꓸꓸжHPAScalingPolicyApplyConfiguration valuesʗp) => v2_package.WithPolicies⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HPAScalingRulesApplyConfiguration> WithTolerance(this ж<HPAScalingRulesApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v2_package.WithTolerance⁔(Ꮡb, valueʗp);
}
partial class v2ᴛHorizontalPodAutoscalerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this HorizontalPodAutoscalerApplyConfiguration b) => v2_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithKind(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithAPIVersion(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithName(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithGenerateName(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithNamespace(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithUID(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, types.UID valueʗp) => v2_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithResourceVersion(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithGeneration(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) => v2_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithCreationTimestamp(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v2_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionTimestamp(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v2_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) => v2_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithLabels(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v2_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithAnnotations(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v2_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithOwnerReferences(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v2_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithFinalizers(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v2_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref HorizontalPodAutoscalerApplyConfiguration b) => v2_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithSpec(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡvalue) => v2_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithStatus(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡvalue) => v2_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref HorizontalPodAutoscalerApplyConfiguration b) => v2_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref HorizontalPodAutoscalerApplyConfiguration b) => v2_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref HorizontalPodAutoscalerApplyConfiguration b) => v2_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref HorizontalPodAutoscalerApplyConfiguration b) => v2_package.GetNamespace⁔(ref b);
}
partial class v2ᴛHorizontalPodAutoscalerBehaviorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> WithScaleUp(this ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> Ꮡb, ж<HPAScalingRulesApplyConfiguration> Ꮡvalue) => v2_package.WithScaleUp⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> WithScaleDown(this ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> Ꮡb, ж<HPAScalingRulesApplyConfiguration> Ꮡvalue) => v2_package.WithScaleDown⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛHorizontalPodAutoscalerConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithType(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, autoscalingv2.HorizontalPodAutoscalerConditionType valueʗp) => v2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithStatus(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ConditionStatus valueʗp) => v2_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithLastTransitionTime(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v2_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithReason(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithMessage(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithObservedGeneration(this ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, int64 valueʗp) => v2_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
}
partial class v2ᴛHorizontalPodAutoscalerSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithScaleTargetRef(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡvalue) => v2_package.WithScaleTargetRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMinReplicas(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithMinReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMaxReplicas(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithMaxReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMetrics(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMetricSpecApplyConfiguration valuesʗp) => v2_package.WithMetrics⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithBehavior(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> Ꮡvalue) => v2_package.WithBehavior⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛHorizontalPodAutoscalerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithObservedGeneration(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v2_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithLastScaleTime(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v2_package.WithLastScaleTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentReplicas(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithCurrentReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithDesiredReplicas(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithDesiredReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentMetrics(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжMetricStatusApplyConfiguration valuesʗp) => v2_package.WithCurrentMetrics⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithConditions(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжHorizontalPodAutoscalerConditionApplyConfiguration valuesʗp) => v2_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v2ᴛMetricIdentifierApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricIdentifierApplyConfiguration> WithName(this ж<MetricIdentifierApplyConfiguration> Ꮡb, @string valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricIdentifierApplyConfiguration> WithSelector(this ж<MetricIdentifierApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v2_package.WithSelector⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛMetricSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithType(this ж<MetricSpecApplyConfiguration> Ꮡb, autoscalingv2.MetricSourceType valueʗp) => v2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithObject(this ж<MetricSpecApplyConfiguration> Ꮡb, ж<ObjectMetricSourceApplyConfiguration> Ꮡvalue) => v2_package.WithObject⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithPods(this ж<MetricSpecApplyConfiguration> Ꮡb, ж<PodsMetricSourceApplyConfiguration> Ꮡvalue) => v2_package.WithPods⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithResource(this ж<MetricSpecApplyConfiguration> Ꮡb, ж<ResourceMetricSourceApplyConfiguration> Ꮡvalue) => v2_package.WithResource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithContainerResource(this ж<MetricSpecApplyConfiguration> Ꮡb, ж<ContainerResourceMetricSourceApplyConfiguration> Ꮡvalue) => v2_package.WithContainerResource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricSpecApplyConfiguration> WithExternal(this ж<MetricSpecApplyConfiguration> Ꮡb, ж<ExternalMetricSourceApplyConfiguration> Ꮡvalue) => v2_package.WithExternal⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithType(this ж<MetricStatusApplyConfiguration> Ꮡb, autoscalingv2.MetricSourceType valueʗp) => v2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithObject(this ж<MetricStatusApplyConfiguration> Ꮡb, ж<ObjectMetricStatusApplyConfiguration> Ꮡvalue) => v2_package.WithObject⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithPods(this ж<MetricStatusApplyConfiguration> Ꮡb, ж<PodsMetricStatusApplyConfiguration> Ꮡvalue) => v2_package.WithPods⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithResource(this ж<MetricStatusApplyConfiguration> Ꮡb, ж<ResourceMetricStatusApplyConfiguration> Ꮡvalue) => v2_package.WithResource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithContainerResource(this ж<MetricStatusApplyConfiguration> Ꮡb, ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡvalue) => v2_package.WithContainerResource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricStatusApplyConfiguration> WithExternal(this ж<MetricStatusApplyConfiguration> Ꮡb, ж<ExternalMetricStatusApplyConfiguration> Ꮡvalue) => v2_package.WithExternal⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛMetricTargetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricTargetApplyConfiguration> WithType(this ж<MetricTargetApplyConfiguration> Ꮡb, autoscalingv2.MetricTargetType valueʗp) => v2_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricTargetApplyConfiguration> WithValue(this ж<MetricTargetApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricTargetApplyConfiguration> WithAverageValue(this ж<MetricTargetApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v2_package.WithAverageValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricTargetApplyConfiguration> WithAverageUtilization(this ж<MetricTargetApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithAverageUtilization⁔(Ꮡb, valueʗp);
}
partial class v2ᴛMetricValueStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricValueStatusApplyConfiguration> WithValue(this ж<MetricValueStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v2_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricValueStatusApplyConfiguration> WithAverageValue(this ж<MetricValueStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v2_package.WithAverageValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<MetricValueStatusApplyConfiguration> WithAverageUtilization(this ж<MetricValueStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v2_package.WithAverageUtilization⁔(Ꮡb, valueʗp);
}
partial class v2ᴛObjectMetricSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricSourceApplyConfiguration> WithDescribedObject(this ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡvalue) => v2_package.WithDescribedObject⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricSourceApplyConfiguration> WithTarget(this ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> Ꮡvalue) => v2_package.WithTarget⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricSourceApplyConfiguration> WithMetric(this ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛObjectMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricStatusApplyConfiguration> WithMetric(this ж<ObjectMetricStatusApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricStatusApplyConfiguration> WithCurrent(this ж<ObjectMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> Ꮡvalue) => v2_package.WithCurrent⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ObjectMetricStatusApplyConfiguration> WithDescribedObject(this ж<ObjectMetricStatusApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡvalue) => v2_package.WithDescribedObject⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛPodsMetricSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricSourceApplyConfiguration> WithMetric(this ж<PodsMetricSourceApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricSourceApplyConfiguration> WithTarget(this ж<PodsMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> Ꮡvalue) => v2_package.WithTarget⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛPodsMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricStatusApplyConfiguration> WithMetric(this ж<PodsMetricStatusApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> Ꮡvalue) => v2_package.WithMetric⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PodsMetricStatusApplyConfiguration> WithCurrent(this ж<PodsMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> Ꮡvalue) => v2_package.WithCurrent⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛResourceMetricSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricSourceApplyConfiguration> WithName(this ж<ResourceMetricSourceApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ResourceName valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricSourceApplyConfiguration> WithTarget(this ж<ResourceMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> Ꮡvalue) => v2_package.WithTarget⁔(Ꮡb, Ꮡvalue);
}
partial class v2ᴛResourceMetricStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricStatusApplyConfiguration> WithName(this ж<ResourceMetricStatusApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.ResourceName valueʗp) => v2_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourceMetricStatusApplyConfiguration> WithCurrent(this ж<ResourceMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> Ꮡvalue) => v2_package.WithCurrent⁔(Ꮡb, Ꮡvalue);
}
// </MethodForwarders>
