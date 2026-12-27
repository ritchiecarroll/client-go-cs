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
using lifecyclev1alpha1 = go.k8s.io.api.lifecycle.v1alpha1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/eviction.go", "eviction.cs", "ACiiAYKCgoKCggACFKKCgoKUgpSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionpodreference.go", "evictionpodreference.cs", "ABtUgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionrequest.go", "evictionrequest.cs", "ACiAAYKCgoKCggACFKKCgoKUgpSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionrequestpodreference.go", "evictionrequestpodreference.cs", "ABtUgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionrequestspec.go", "evictionrequestspec.cs", "AB1qgqyigqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionrequeststatus.go", "evictionrequeststatus.cs", "ABxogqyygoKUlKyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionrequesttarget.go", "evictionrequesttarget.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionspec.go", "evictionspec.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictionstatus.go", "evictionstatus.cs", "ACKqAYKssoKClJSssoKssoKClJSssoKClJSssoKClJQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/evictiontarget.go", "evictiontarget.cs", "ABhCgqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/requester.go", "requester.cs", "ABxkgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/responderstatus.go", "responderstatus.cs", "AB+IAYKssoKssoKssoKssoKssoKssoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/lifecycle/v1alpha1/targetresponder.go", "targetresponder.cs", "AB2YAYKssoKssoKssoI=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.lifecycle;

using static global::go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжRequesterApplyConfiguration = variadic<ж<v1alpha1_package.RequesterApplyConfiguration>>;
using ꓸꓸꓸжResponderStatusApplyConfiguration = variadic<ж<v1alpha1_package.ResponderStatusApplyConfiguration>>;
using ꓸꓸꓸжTargetResponderApplyConfiguration = variadic<ж<v1alpha1_package.TargetResponderApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/applyconfigurations/lifecycle/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct EvictionApplyConfiguration {}
    public partial struct EvictionPodReferenceApplyConfiguration {}
    public partial struct EvictionRequestApplyConfiguration {}
    public partial struct EvictionRequestPodReferenceApplyConfiguration {}
    public partial struct EvictionRequestSpecApplyConfiguration {}
    public partial struct EvictionRequestStatusApplyConfiguration {}
    public partial struct EvictionRequestTargetApplyConfiguration {}
    public partial struct EvictionSpecApplyConfiguration {}
    public partial struct EvictionStatusApplyConfiguration {}
    public partial struct EvictionTargetApplyConfiguration {}
    public partial struct RequesterApplyConfiguration {}
    public partial struct ResponderStatusApplyConfiguration {}
    public partial struct TargetResponderApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸlifecycleꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.lifecycle.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.EvictionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionPodReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionPodReferenceApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionRequestApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionRequestPodReferenceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionRequestPodReferenceApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionRequestSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionRequestSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionRequestStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionRequestStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionRequestTargetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionRequestTargetApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.EvictionTargetApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛEvictionTargetApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.RequesterApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛRequesterApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.ResponderStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛResponderStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.TargetResponderApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛTargetResponderApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛEvictionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this EvictionApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithKind(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithAPIVersion(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithName(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithGenerateName(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithNamespace(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithUID(this ж<EvictionApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithResourceVersion(this ж<EvictionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithGeneration(this ж<EvictionApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithCreationTimestamp(this ж<EvictionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithDeletionTimestamp(this ж<EvictionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<EvictionApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithLabels(this ж<EvictionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithAnnotations(this ж<EvictionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithOwnerReferences(this ж<EvictionApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithFinalizers(this ж<EvictionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref EvictionApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithSpec(this ж<EvictionApplyConfiguration> Ꮡb, ж<EvictionSpecApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionApplyConfiguration> WithStatus(this ж<EvictionApplyConfiguration> Ꮡb, ж<EvictionStatusApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref EvictionApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref EvictionApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref EvictionApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref EvictionApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛEvictionPodReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionPodReferenceApplyConfiguration> WithName(this ж<EvictionPodReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionPodReferenceApplyConfiguration> WithUID(this ж<EvictionPodReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛEvictionRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this EvictionRequestApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithKind(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithAPIVersion(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithName(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithGenerateName(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithNamespace(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithUID(this ж<EvictionRequestApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithResourceVersion(this ж<EvictionRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithGeneration(this ж<EvictionRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithCreationTimestamp(this ж<EvictionRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithDeletionTimestamp(this ж<EvictionRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<EvictionRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithLabels(this ж<EvictionRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithAnnotations(this ж<EvictionRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithOwnerReferences(this ж<EvictionRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithFinalizers(this ж<EvictionRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref EvictionRequestApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithSpec(this ж<EvictionRequestApplyConfiguration> Ꮡb, ж<EvictionRequestSpecApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestApplyConfiguration> WithStatus(this ж<EvictionRequestApplyConfiguration> Ꮡb, ж<EvictionRequestStatusApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref EvictionRequestApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref EvictionRequestApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref EvictionRequestApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref EvictionRequestApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛEvictionRequestPodReferenceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestPodReferenceApplyConfiguration> WithName(this ж<EvictionRequestPodReferenceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestPodReferenceApplyConfiguration> WithUID(this ж<EvictionRequestPodReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛEvictionRequestSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestSpecApplyConfiguration> WithTarget(this ж<EvictionRequestSpecApplyConfiguration> Ꮡb, ж<EvictionRequestTargetApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithTarget⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestSpecApplyConfiguration> WithRequester(this ж<EvictionRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithRequester⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestSpecApplyConfiguration> WithIntent(this ж<EvictionRequestSpecApplyConfiguration> Ꮡb, lifecyclev1alpha1.EvictionRequestIntent valueʗp) => v1alpha1_package.WithIntent⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛEvictionRequestStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestStatusApplyConfiguration> WithConditions(this ж<EvictionRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestStatusApplyConfiguration> WithObservedGeneration(this ж<EvictionRequestStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛEvictionRequestTargetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionRequestTargetApplyConfiguration> WithPod(this ж<EvictionRequestTargetApplyConfiguration> Ꮡb, ж<EvictionRequestPodReferenceApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithPod⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha1ᴛEvictionSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionSpecApplyConfiguration> WithTarget(this ж<EvictionSpecApplyConfiguration> Ꮡb, ж<EvictionTargetApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithTarget⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha1ᴛEvictionStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionStatusApplyConfiguration> WithConditions(this ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) => v1alpha1_package.WithConditions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionStatusApplyConfiguration> WithObservedGeneration(this ж<EvictionStatusApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionStatusApplyConfiguration> WithRequesters(this ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжRequesterApplyConfiguration valuesʗp) => v1alpha1_package.WithRequesters⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionStatusApplyConfiguration> WithTargetResponders(this ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжTargetResponderApplyConfiguration valuesʗp) => v1alpha1_package.WithTargetResponders⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionStatusApplyConfiguration> WithResponders(this ж<EvictionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResponderStatusApplyConfiguration valuesʗp) => v1alpha1_package.WithResponders⁔(Ꮡb, valuesʗp);
}
partial class v1alpha1ᴛEvictionTargetApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<EvictionTargetApplyConfiguration> WithPod(this ж<EvictionTargetApplyConfiguration> Ꮡb, ж<EvictionPodReferenceApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithPod⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha1ᴛRequesterApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RequesterApplyConfiguration> WithName(this ж<RequesterApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<RequesterApplyConfiguration> WithIntent(this ж<RequesterApplyConfiguration> Ꮡb, lifecyclev1alpha1.RequesterIntent valueʗp) => v1alpha1_package.WithIntent⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛResponderStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithName(this ж<ResponderStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithStartTime(this ж<ResponderStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithStartTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithHeartbeatTime(this ж<ResponderStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithHeartbeatTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithExpectedCompletionTime(this ж<ResponderStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithExpectedCompletionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithCompletionTime(this ж<ResponderStatusApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithCompletionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ResponderStatusApplyConfiguration> WithMessage(this ж<ResponderStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛTargetResponderApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TargetResponderApplyConfiguration> WithName(this ж<TargetResponderApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TargetResponderApplyConfiguration> WithPriority(this ж<TargetResponderApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha1_package.WithPriority⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TargetResponderApplyConfiguration> WithState(this ж<TargetResponderApplyConfiguration> Ꮡb, lifecyclev1alpha1.ResponderStateType valueʗp) => v1alpha1_package.WithState⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
