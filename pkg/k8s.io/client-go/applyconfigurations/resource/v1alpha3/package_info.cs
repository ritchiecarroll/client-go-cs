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
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using resourcev1alpha3 = go.k8s.io.api.resource.v1alpha3_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.resource.v1alpha3_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/devicetaint.go", "devicetaint.cs", "AB98gqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/devicetaintrule.go", "devicetaintrule.cs", "AChkgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/devicetaintrulespec.go", "devicetaintrulespec.cs", "ABlKgqyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/devicetaintrulestatus.go", "devicetaintrulestatus.cs", "ABtugqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/devicetaintselector.go", "devicetaintselector.cs", "ABpkgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/partitiontypestatus.go", "partitiontypestatus.cs", "ABtWgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/poolstatus.go", "poolstatus.cs", "ACWmAYKssoKssoKssoKssoKssoKssoKssoKssoKssoKssoKssoKClJSsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/resourcepoolstatusrequest.go", "resourcepoolstatusrequest.cs", "AChmgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/resourcepoolstatusrequestspec.go", "resourcepoolstatusrequestspec.cs", "ABt4gqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/resourcepoolstatusrequeststatus.go", "resourcepoolstatusrequeststatus.cs", "AB5mgqyygqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/shareablecapacitystatus.go", "shareablecapacitystatus.cs", "AB1Wgqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/resource/v1alpha3/shareablesummarystatus.go", "shareablesummarystatus.cs", "ABxQgqyygqyygqyygoKUlA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.resource;

using static global::go.k8s.io.client_go.applyconfigurations.resource.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжPartitionTypeStatusApplyConfiguration = variadic<ж<v1alpha3_package.PartitionTypeStatusApplyConfiguration>>;
using ꓸꓸꓸжPoolStatusApplyConfiguration = variadic<ж<v1alpha3_package.PoolStatusApplyConfiguration>>;
using ꓸꓸꓸжShareableCapacityStatusApplyConfiguration = variadic<ж<v1alpha3_package.ShareableCapacityStatusApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha3", ImportPath = "k8s.io/client-go/applyconfigurations/resource/v1alpha3")]
public static partial class v1alpha3_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct DeviceTaintApplyConfiguration {}
    public partial struct DeviceTaintRuleApplyConfiguration {}
    public partial struct DeviceTaintRuleSpecApplyConfiguration {}
    public partial struct DeviceTaintRuleStatusApplyConfiguration {}
    public partial struct DeviceTaintSelectorApplyConfiguration {}
    public partial struct PartitionTypeStatusApplyConfiguration {}
    public partial struct PoolStatusApplyConfiguration {}
    public partial struct ResourcePoolStatusRequestApplyConfiguration {}
    public partial struct ResourcePoolStatusRequestSpecApplyConfiguration {}
    public partial struct ResourcePoolStatusRequestStatusApplyConfiguration {}
    public partial struct ShareableCapacityStatusApplyConfiguration {}
    public partial struct ShareableSummaryStatusApplyConfiguration {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸresourceꓸv1alpha3() => builtin.initPackage(typeof(global::go.k8s.io.api.resource.v1alpha3_package));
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
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintRuleStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintRuleStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.DeviceTaintSelectorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛDeviceTaintSelectorApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PartitionTypeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPartitionTypeStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.PoolStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛPoolStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.ResourcePoolStatusRequestStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛResourcePoolStatusRequestStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.ShareableCapacityStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛShareableCapacityStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha3_package.ShareableSummaryStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha3ᴛShareableSummaryStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha3ᴛDeviceTaintApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithKey(this ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKey⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithValue(this ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithValue⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithEffect(this ж<DeviceTaintApplyConfiguration> Ꮡb, resourcev1alpha3.DeviceTaintEffect valueʗp) => v1alpha3_package.WithEffect⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintApplyConfiguration> WithTimeAdded(this ж<DeviceTaintApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha3_package.WithTimeAdded⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛDeviceTaintRuleApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithKind(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithAPIVersion(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithName(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithGenerateName(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithNamespace(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithUID(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha3_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithResourceVersion(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithGeneration(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithCreationTimestamp(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithDeletionTimestamp(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithLabels(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithAnnotations(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithOwnerReferences(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha3_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithFinalizers(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha3_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithSpec(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleApplyConfiguration> WithStatus(this ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleStatusApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref DeviceTaintRuleApplyConfiguration b) => v1alpha3_package.GetNamespace⁔(ref b);
}
partial class v1alpha3ᴛDeviceTaintRuleSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpecApplyConfiguration> WithDeviceSelector(this ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintSelectorApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithDeviceSelector⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleSpecApplyConfiguration> WithTaint(this ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithTaint⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha3ᴛDeviceTaintRuleStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintRuleStatusApplyConfiguration> WithConditions(this ж<DeviceTaintRuleStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha3_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛDeviceTaintSelectorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithDriver(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithPool(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPool⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<DeviceTaintSelectorApplyConfiguration> WithDevice(this ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithDevice⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPartitionTypeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartitionTypeStatusApplyConfiguration> WithAttribute(this ж<PartitionTypeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAttribute⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartitionTypeStatusApplyConfiguration> WithType(this ж<PartitionTypeStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartitionTypeStatusApplyConfiguration> WithTotal(this ж<PartitionTypeStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithTotal⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PartitionTypeStatusApplyConfiguration> WithAllocatable(this ж<PartitionTypeStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithAllocatable⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛPoolStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithDriver(this ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithPoolName(this ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPoolName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithGeneration(this ж<PoolStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithResourceSliceCount(this ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithResourceSliceCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithTotalDevices(this ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithTotalDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithAllocatedDevices(this ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithAllocatedDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithAvailableDevices(this ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithAvailableDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithUnavailableDevices(this ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithUnavailableDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithNodeName(this ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithValidationError(this ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithValidationError⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithPartitionSummary(this ж<PoolStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPartitionTypeStatusApplyConfiguration valuesʗp) => v1alpha3_package.WithPartitionSummary⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<PoolStatusApplyConfiguration> WithShareableSummary(this ж<PoolStatusApplyConfiguration> Ꮡb, ж<ShareableSummaryStatusApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithShareableSummary⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha3ᴛResourcePoolStatusRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithKind(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithAPIVersion(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithName(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithGenerateName(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithNamespace(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithUID(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha3_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithResourceVersion(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithGeneration(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithCreationTimestamp(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithDeletionTimestamp(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha3_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha3_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithLabels(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithAnnotations(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha3_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithOwnerReferences(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha3_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithFinalizers(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha3_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithSpec(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestApplyConfiguration> WithStatus(this ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, ж<ResourcePoolStatusRequestStatusApplyConfiguration> Ꮡvalue) => v1alpha3_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref ResourcePoolStatusRequestApplyConfiguration b) => v1alpha3_package.GetNamespace⁔(ref b);
}
partial class v1alpha3ᴛResourcePoolStatusRequestSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithDriver(this ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithDriver⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithPoolName(this ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithPoolName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithLimit(this ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithLimit⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithDefaultPartitionTypeAttribute(this ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithDefaultPartitionTypeAttribute⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛResourcePoolStatusRequestStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestStatusApplyConfiguration> WithPoolCount(this ж<ResourcePoolStatusRequestStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPoolCount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestStatusApplyConfiguration> WithPools(this ж<ResourcePoolStatusRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPoolStatusApplyConfiguration valuesʗp) => v1alpha3_package.WithPools⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResourcePoolStatusRequestStatusApplyConfiguration> WithConditions(this ж<ResourcePoolStatusRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha3_package.WithConditions⁔(Ꮡb, valuesʗp);
}
partial class v1alpha3ᴛShareableCapacityStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableCapacityStatusApplyConfiguration> WithName(this ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha3_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableCapacityStatusApplyConfiguration> WithTotal(this ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1alpha3_package.WithTotal⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableCapacityStatusApplyConfiguration> WithConsumed(this ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1alpha3_package.WithConsumed⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableCapacityStatusApplyConfiguration> WithAvailable(this ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1alpha3_package.WithAvailable⁔(Ꮡb, valueʗp);
}
partial class v1alpha3ᴛShareableSummaryStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableSummaryStatusApplyConfiguration> WithFullyAvailableDevices(this ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithFullyAvailableDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableSummaryStatusApplyConfiguration> WithPartiallyAvailableDevices(this ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha3_package.WithPartiallyAvailableDevices⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ShareableSummaryStatusApplyConfiguration> WithCapacity(this ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжShareableCapacityStatusApplyConfiguration valuesʗp) => v1alpha3_package.WithCapacity⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
