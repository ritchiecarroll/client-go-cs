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
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/crossversionobjectreference.go", "crossversionobjectreference.cs", "ABpIgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/horizontalpodautoscaler.go", "horizontalpodautoscaler.cs", "ACdcgoKCgoKCAAIUooKCgpSClIKCAAIagqqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvqKCrKKCqIKogqiCgqiCgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/horizontalpodautoscalerspec.go", "horizontalpodautoscalerspec.cs", "ABtYgqyigqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/horizontalpodautoscalerstatus.go", "horizontalpodautoscalerstatus.cs", "AB9cgqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/scale.go", "scale.cs", "ACFWgoKCgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/scalespec.go", "scalespec.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/autoscaling/v1/scalestatus.go", "scalestatus.cs", "ABlKgqyygqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using static global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/autoscaling/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CrossVersionObjectReferenceApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerSpecApplyConfiguration {}
    public partial struct HorizontalPodAutoscalerStatusApplyConfiguration {}
    public partial struct ScaleApplyConfiguration {}
    public partial struct ScaleSpecApplyConfiguration {}
    public partial struct ScaleStatusApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸautoscalingꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.autoscaling.v1_package));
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
[GoMethodHost(typeof(v1_package.CrossVersionObjectReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛCrossVersionObjectReferenceApplyConfiguration;
[GoMethodHost(typeof(v1_package.HorizontalPodAutoscalerApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHorizontalPodAutoscalerApplyConfiguration;
[GoMethodHost(typeof(v1_package.HorizontalPodAutoscalerSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHorizontalPodAutoscalerSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.HorizontalPodAutoscalerStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛHorizontalPodAutoscalerStatusApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScaleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScaleApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScaleSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScaleSpecApplyConfiguration;
[GoMethodHost(typeof(v1_package.ScaleStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛScaleStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛCrossVersionObjectReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithKind(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithName(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CrossVersionObjectReferenceApplyConfiguration> WithAPIVersion(this ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHorizontalPodAutoscalerApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this HorizontalPodAutoscalerApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithKind(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithAPIVersion(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithName(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithGenerateName(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithNamespace(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithUID(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithResourceVersion(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithGeneration(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithCreationTimestamp(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionTimestamp(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithLabels(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithAnnotations(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithOwnerReferences(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithFinalizers(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref HorizontalPodAutoscalerApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithSpec(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerApplyConfiguration> WithStatus(this ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref HorizontalPodAutoscalerApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref HorizontalPodAutoscalerApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref HorizontalPodAutoscalerApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref HorizontalPodAutoscalerApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛHorizontalPodAutoscalerSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithScaleTargetRef(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithScaleTargetRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMinReplicas(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMinReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMaxReplicas(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithMaxReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithTargetCPUUtilizationPercentage(this ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithTargetCPUUtilizationPercentage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛHorizontalPodAutoscalerStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithObservedGeneration(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithLastScaleTime(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1_package.WithLastScaleTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentReplicas(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCurrentReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithDesiredReplicas(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithDesiredReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentCPUUtilizationPercentage(this ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithCurrentCPUUtilizationPercentage⁔(Ꮡb, valueʗp);
}
partial class v1ᴛScaleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ScaleApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithKind(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithAPIVersion(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithName(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithGenerateName(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithNamespace(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithUID(this ж<ScaleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithResourceVersion(this ж<ScaleApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithGeneration(this ж<ScaleApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithCreationTimestamp(this ж<ScaleApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithDeletionTimestamp(this ж<ScaleApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ScaleApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithLabels(this ж<ScaleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithAnnotations(this ж<ScaleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithOwnerReferences(this ж<ScaleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithFinalizers(this ж<ScaleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ScaleApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithSpec(this ж<ScaleApplyConfiguration> Ꮡb, ж<ScaleSpecApplyConfiguration> Ꮡvalue) => v1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleApplyConfiguration> WithStatus(this ж<ScaleApplyConfiguration> Ꮡb, ж<ScaleStatusApplyConfiguration> Ꮡvalue) => v1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ScaleApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ScaleApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ScaleApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ScaleApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛScaleSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleSpecApplyConfiguration> WithReplicas(this ж<ScaleSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
}
partial class v1ᴛScaleStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleStatusApplyConfiguration> WithReplicas(this ж<ScaleStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithReplicas⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ScaleStatusApplyConfiguration> WithSelector(this ж<ScaleStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithSelector⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
