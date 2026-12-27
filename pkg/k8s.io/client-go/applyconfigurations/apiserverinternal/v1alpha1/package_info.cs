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
using apiserverinternalv1alpha1 = go.k8s.io.api.apiserverinternal.v1alpha1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apiserverinternal/v1alpha1/serverstorageversion.go", "serverstorageversion.cs", "AB1WgqyygqyygqyygpSssoKU")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apiserverinternal/v1alpha1/storageversion.go", "storageversion.cs", "AChggoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6ygqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apiserverinternal/v1alpha1/storageversioncondition.go", "storageversioncondition.cs", "ACFegqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/apiserverinternal/v1alpha1/storageversionstatus.go", "storageversionstatus.cs", "AB1SgqyygoKUlKyygqyygoKUlA==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.apiserverinternal;

using static global::go.k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжServerStorageVersionApplyConfiguration = variadic<ж<v1alpha1_package.ServerStorageVersionApplyConfiguration>>;
using ꓸꓸꓸжStorageVersionConditionApplyConfiguration = variadic<ж<v1alpha1_package.StorageVersionConditionApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/applyconfigurations/apiserverinternal/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct ServerStorageVersionApplyConfiguration {}
    public partial struct StorageVersionApplyConfiguration {}
    public partial struct StorageVersionConditionApplyConfiguration {}
    public partial struct StorageVersionStatusApplyConfiguration {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸapiserverinternalꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.apiserverinternal.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.ServerStorageVersionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛServerStorageVersionApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.StorageVersionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛStorageVersionApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.StorageVersionConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛStorageVersionConditionApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.StorageVersionStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛStorageVersionStatusApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛServerStorageVersionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServerStorageVersionApplyConfiguration> WithAPIServerID(this ж<ServerStorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIServerID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServerStorageVersionApplyConfiguration> WithEncodingVersion(this ж<ServerStorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithEncodingVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServerStorageVersionApplyConfiguration> WithDecodableVersions(this ж<ServerStorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithDecodableVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<ServerStorageVersionApplyConfiguration> WithServedVersions(this ж<ServerStorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithServedVersions⁔(Ꮡb, valuesʗp);
}
partial class v1alpha1ᴛStorageVersionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this StorageVersionApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithKind(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithAPIVersion(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithName(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithGenerateName(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithNamespace(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithUID(this ж<StorageVersionApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithResourceVersion(this ж<StorageVersionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithGeneration(this ж<StorageVersionApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithCreationTimestamp(this ж<StorageVersionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithDeletionTimestamp(this ж<StorageVersionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<StorageVersionApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithLabels(this ж<StorageVersionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithAnnotations(this ж<StorageVersionApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithOwnerReferences(this ж<StorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithFinalizers(this ж<StorageVersionApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref StorageVersionApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithSpec(this ж<StorageVersionApplyConfiguration> Ꮡb, apiserverinternalv1alpha1.StorageVersionSpec valueʗp) => v1alpha1_package.WithSpec⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionApplyConfiguration> WithStatus(this ж<StorageVersionApplyConfiguration> Ꮡb, ж<StorageVersionStatusApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref StorageVersionApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref StorageVersionApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref StorageVersionApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref StorageVersionApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛStorageVersionConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithType(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, apiserverinternalv1alpha1.StorageVersionConditionType valueʗp) => v1alpha1_package.WithType⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithStatus(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, apiserverinternalv1alpha1.ConditionStatus valueʗp) => v1alpha1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithObservedGeneration(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithObservedGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithLastTransitionTime(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithReason(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionConditionApplyConfiguration> WithMessage(this ж<StorageVersionConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithMessage⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛStorageVersionStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionStatusApplyConfiguration> WithStorageVersions(this ж<StorageVersionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжServerStorageVersionApplyConfiguration valuesʗp) => v1alpha1_package.WithStorageVersions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionStatusApplyConfiguration> WithCommonEncodingVersion(this ж<StorageVersionStatusApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithCommonEncodingVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageVersionStatusApplyConfiguration> WithConditions(this ж<StorageVersionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжStorageVersionConditionApplyConfiguration valuesʗp) => v1alpha1_package.WithConditions⁔(Ꮡb, valuesʗp);
}
// </MethodForwarders>
