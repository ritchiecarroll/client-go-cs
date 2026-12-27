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
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/csistoragecapacity.go", "csistoragecapacity.cs", "ACvWAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKssoKssoKssoKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeattachment.go", "volumeattachment.cs", "AChqgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeattachmentsource.go", "volumeattachmentsource.cs", "ABtcgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeattachmentspec.go", "volumeattachmentspec.cs", "ABpKgqyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeattachmentstatus.go", "volumeattachmentstatus.cs", "ABtggqyygq6igpSClKyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeattributesclass.go", "volumeattributesclass.cs", "ACh8goKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKuooKUgpSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1alpha1/volumeerror.go", "volumeerror.cs", "ABxYgqyygqyygqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.storage;

using static global::go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/applyconfigurations/storage/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CSIStorageCapacityApplyConfiguration {}
    public partial struct VolumeAttachmentApplyConfiguration {}
    public partial struct VolumeAttachmentSourceApplyConfiguration {}
    public partial struct VolumeAttachmentSpecApplyConfiguration {}
    public partial struct VolumeAttachmentStatusApplyConfiguration {}
    public partial struct VolumeAttributesClassApplyConfiguration {}
    public partial struct VolumeErrorApplyConfiguration {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1alpha1_package));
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
[GoMethodHost(typeof(v1alpha1_package.CSIStorageCapacityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛCSIStorageCapacityApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentSourceApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentSpecApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttachmentStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttachmentStatusApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeAttributesClassApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeAttributesClassApplyConfiguration;
[GoMethodHost(typeof(v1alpha1_package.VolumeErrorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛVolumeErrorApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛCSIStorageCapacityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithKind(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithAPIVersion(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithGenerateName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithNamespace(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithUID(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithResourceVersion(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithGeneration(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithCreationTimestamp(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithDeletionTimestamp(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithLabels(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithAnnotations(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithOwnerReferences(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithFinalizers(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithNodeTopology(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithNodeTopology⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithStorageClassName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithStorageClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithCapacity(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1alpha1_package.WithCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithMaximumVolumeSize(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1alpha1_package.WithMaximumVolumeSize⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CSIStorageCapacityApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛVolumeAttachmentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this VolumeAttachmentApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithKind(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithAPIVersion(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithName(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithGenerateName(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithNamespace(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithUID(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithResourceVersion(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithGeneration(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithCreationTimestamp(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithDeletionTimestamp(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithLabels(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithAnnotations(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithOwnerReferences(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithFinalizers(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref VolumeAttachmentApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithSpec(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentSpecApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithStatus(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentStatusApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref VolumeAttachmentApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref VolumeAttachmentApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref VolumeAttachmentApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref VolumeAttachmentApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛVolumeAttachmentSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSourceApplyConfiguration> WithPersistentVolumeName(this ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithPersistentVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSourceApplyConfiguration> WithInlineVolumeSpec(this ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeSpecApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithInlineVolumeSpec⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha1ᴛVolumeAttachmentSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithAttacher(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAttacher⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithSource(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, ж<VolumeAttachmentSourceApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithSource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithNodeName(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNodeName⁔(Ꮡb, valueʗp);
}
partial class v1alpha1ᴛVolumeAttachmentStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttached(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, bool valueʗp) => v1alpha1_package.WithAttached⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachmentMetadata(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAttachmentMetadata⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachError(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithAttachError⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithDetachError(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> Ꮡvalue) => v1alpha1_package.WithDetachError⁔(Ꮡb, Ꮡvalue);
}
partial class v1alpha1ᴛVolumeAttributesClassApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithKind(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithAPIVersion(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithGenerateName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithNamespace(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithUID(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, types.UID valueʗp) => v1alpha1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithResourceVersion(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithGeneration(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithCreationTimestamp(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDeletionTimestamp(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1alpha1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1alpha1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithLabels(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithAnnotations(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithOwnerReferences(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1alpha1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithFinalizers(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1alpha1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDriverName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithDriverName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithParameters(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1alpha1_package.WithParameters⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref VolumeAttributesClassApplyConfiguration b) => v1alpha1_package.GetNamespace⁔(ref b);
}
partial class v1alpha1ᴛVolumeErrorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithTime(this ж<VolumeErrorApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1alpha1_package.WithTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithMessage(this ж<VolumeErrorApplyConfiguration> Ꮡb, @string valueʗp) => v1alpha1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithErrorCode(this ж<VolumeErrorApplyConfiguration> Ꮡb, int32 valueʗp) => v1alpha1_package.WithErrorCode⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
