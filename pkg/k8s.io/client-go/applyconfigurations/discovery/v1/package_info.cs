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
using discoveryv1 = go.k8s.io.api.discovery.v1_package;
using metav1 = go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.discovery.v1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/endpoint.go", "endpoint.cs", "ACOGAYKssoKUrKKCrLKCrKKCrqKClIKUrLKCrLKCrKKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/endpointconditions.go", "endpointconditions.cs", "ABpcgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/endpointhints.go", "endpointhints.cs", "ABxIgqyygoKUlKyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/endpointport.go", "endpointport.cs", "AB6GAYKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/endpointslice.go", "endpointslice.cs", "ACqIAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKssoKClJSssoKClJSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/fornode.go", "fornode.cs", "ABhAgqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/discovery/v1/forzone.go", "forzone.cs", "ABhAgqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.discovery;

using static global::go.k8s.io.client_go.applyconfigurations.discovery.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using discoveryv1 = global::go.k8s.io.api.discovery.v1_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжEndpointApplyConfiguration = variadic<ж<v1_package.EndpointApplyConfiguration>>;
using ꓸꓸꓸжEndpointPortApplyConfiguration = variadic<ж<v1_package.EndpointPortApplyConfiguration>>;
using ꓸꓸꓸжForNodeApplyConfiguration = variadic<ж<v1_package.ForNodeApplyConfiguration>>;
using ꓸꓸꓸжForZoneApplyConfiguration = variadic<ж<v1_package.ForZoneApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1", ImportPath = "k8s.io/client-go/applyconfigurations/discovery/v1")]
public static partial class v1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct EndpointApplyConfiguration {}
    public partial struct EndpointConditionsApplyConfiguration {}
    public partial struct EndpointHintsApplyConfiguration {}
    public partial struct EndpointPortApplyConfiguration {}
    public partial struct EndpointSliceApplyConfiguration {}
    public partial struct ForNodeApplyConfiguration {}
    public partial struct ForZoneApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸdiscoveryꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.discovery.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.core.v1_package));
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
[GoMethodHost(typeof(v1_package.EndpointApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointConditionsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointConditionsApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointHintsApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointHintsApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointPortApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointPortApplyConfiguration;
[GoMethodHost(typeof(v1_package.EndpointSliceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛEndpointSliceApplyConfiguration;
[GoMethodHost(typeof(v1_package.ForNodeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛForNodeApplyConfiguration;
[GoMethodHost(typeof(v1_package.ForZoneApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1ᴛForZoneApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1ᴛEndpointApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithAddresses(this ж<EndpointApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithAddresses⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithConditions(this ж<EndpointApplyConfiguration> Ꮡb, ж<EndpointConditionsApplyConfiguration> Ꮡvalue) => v1_package.WithConditions⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithHostname(this ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithHostname⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithTargetRef(this ж<EndpointApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.ObjectReferenceApplyConfiguration> Ꮡvalue) => v1_package.WithTargetRef⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithDeprecatedTopology(this ж<EndpointApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithDeprecatedTopology⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithNodeName(this ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNodeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithZone(this ж<EndpointApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithZone⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointApplyConfiguration> WithHints(this ж<EndpointApplyConfiguration> Ꮡb, ж<EndpointHintsApplyConfiguration> Ꮡvalue) => v1_package.WithHints⁔(Ꮡb, Ꮡvalue);
}
partial class v1ᴛEndpointConditionsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointConditionsApplyConfiguration> WithReady(this ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithReady⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointConditionsApplyConfiguration> WithServing(this ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithServing⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointConditionsApplyConfiguration> WithTerminating(this ж<EndpointConditionsApplyConfiguration> Ꮡb, bool valueʗp) => v1_package.WithTerminating⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEndpointHintsApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointHintsApplyConfiguration> WithForZones(this ж<EndpointHintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжForZoneApplyConfiguration valuesʗp) => v1_package.WithForZones⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointHintsApplyConfiguration> WithForNodes(this ж<EndpointHintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжForNodeApplyConfiguration valuesʗp) => v1_package.WithForNodes⁔(Ꮡb, valuesʗp);
}
partial class v1ᴛEndpointPortApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithName(this ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithProtocol(this ж<EndpointPortApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.Protocol valueʗp) => v1_package.WithProtocol⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithPort(this ж<EndpointPortApplyConfiguration> Ꮡb, int32 valueʗp) => v1_package.WithPort⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointPortApplyConfiguration> WithAppProtocol(this ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAppProtocol⁔(Ꮡb, valueʗp);
}
partial class v1ᴛEndpointSliceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this EndpointSliceApplyConfiguration b) => v1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithKind(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithAPIVersion(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithName(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithGenerateName(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithNamespace(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithUID(this ж<EndpointSliceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithResourceVersion(this ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithGeneration(this ж<EndpointSliceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithCreationTimestamp(this ж<EndpointSliceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithDeletionTimestamp(this ж<EndpointSliceApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) => v1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<EndpointSliceApplyConfiguration> Ꮡb, int64 valueʗp) => v1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithLabels(this ж<EndpointSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithAnnotations(this ж<EndpointSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithOwnerReferences(this ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithFinalizers(this ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref EndpointSliceApplyConfiguration b) => v1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithAddressType(this ж<EndpointSliceApplyConfiguration> Ꮡb, discoveryv1.AddressType valueʗp) => v1_package.WithAddressType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithEndpoints(this ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointApplyConfiguration valuesʗp) => v1_package.WithEndpoints⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EndpointSliceApplyConfiguration> WithPorts(this ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointPortApplyConfiguration valuesʗp) => v1_package.WithPorts⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref EndpointSliceApplyConfiguration b) => v1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref EndpointSliceApplyConfiguration b) => v1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref EndpointSliceApplyConfiguration b) => v1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref EndpointSliceApplyConfiguration b) => v1_package.GetNamespace⁔(ref b);
}
partial class v1ᴛForNodeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ForNodeApplyConfiguration> WithName(this ж<ForNodeApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
partial class v1ᴛForZoneApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ForZoneApplyConfiguration> WithName(this ж<ForZoneApplyConfiguration> Ꮡb, @string valueʗp) => v1_package.WithName⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
