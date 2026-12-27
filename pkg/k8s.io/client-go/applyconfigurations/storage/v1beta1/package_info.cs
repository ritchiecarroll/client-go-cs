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
using applyconfigurationscorev1 = go.k8s.io.client_go.applyconfigurations.core.v1_package;
using corev1 = go.k8s.io.api.core.v1_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = go.k8s.io.apimachinery.pkg.api.resource_package;
using storagev1beta1 = go.k8s.io.api.storage.v1beta1_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csidriver.go", "csidriver.cs", "ACd0goKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csidriverspec.go", "csidriverspec.cs", "ACeWA4KssoKssoKssoKUrLKCrLKCrLKCgpSUrLKCrLKCrLKCrLKCrLKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csinode.go", "csinode.cs", "AChygoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csinodedriver.go", "csinodedriver.cs", "AB1ygqyygqyygqyygpSsooI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csinodespec.go", "csinodespec.cs", "ABpCgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csinodestatus.go", "csinodestatus.cs", "ABpAgqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/csistoragecapacity.go", "csistoragecapacity.cs", "ACvWAYKCgoKCggACFKKCgoKUgpSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+ooKssoKssoKssoKogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/storageclass.go", "storageclass.cs", "ADCQAYKCgoKCAAIUooKCgpSUgoIAAhqCppqygqyygqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgq6igoKUgpSuooKClIKUrLKCgoKUlKyygoKUpoKCvrKCrqKClIKUrLKCrLKClKyygqyygqyygoKUlKiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/storagehealth.go", "storagehealth.cs", "ABtGgqyygqyygoKUlA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/storagehealthcondition.go", "storagehealthcondition.cs", "ACJogqyygqyygqyygqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/tokenrequest.go", "tokenrequest.cs", "ABlIgqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeattachment.go", "volumeattachment.cs", "AChqgoKCgoIAAhSigoKClJSCggACGoKqgqaasoKssoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKuooKClIKUrqKCgpSClKyygoKClJSssoKClKaCgr6igqyigqiCqIKogoKogoI=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeattachmentsource.go", "volumeattachmentsource.cs", "ABtcgqyygqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeattachmentspec.go", "volumeattachmentspec.cs", "ABpKgqyygqyigqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeattachmentstatus.go", "volumeattachmentstatus.cs", "ABtggqyygq6igpSClKyigqyigg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeattributesclass.go", "volumeattributesclass.cs", "ACh8goKCgoIAAhSigoKClJSCggACGoKmmrKCrLKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrLKCgqyygoKssoKCrqKCgpSClK6igoKUgpSssoKCgpSUrLKCgpSmgoK+soKuooKUgpSogqiCqIKCqIKC")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumeerror.go", "volumeerror.cs", "ABxYgqyygqyygqyygg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/applyconfigurations/storage/v1beta1/volumenoderesources.go", "volumenoderesources.cs", "ABhGgqyygg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.applyconfigurations.storage;

using static global::go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1beta1ꓸVolumeLifecycleMode = variadic<global::go.k8s.io.api.storage.v1beta1_package.VolumeLifecycleMode>;
using ꓸꓸꓸжCSINodeDriverApplyConfiguration = variadic<ж<v1beta1_package.CSINodeDriverApplyConfiguration>>;
using ꓸꓸꓸжStorageHealthApplyConfiguration = variadic<ж<v1beta1_package.StorageHealthApplyConfiguration>>;
using ꓸꓸꓸжStorageHealthConditionApplyConfiguration = variadic<ж<v1beta1_package.StorageHealthConditionApplyConfiguration>>;
using ꓸꓸꓸжTokenRequestApplyConfiguration = variadic<ж<v1beta1_package.TokenRequestApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸTopologySelectorTermApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.TopologySelectorTermApplyConfiguration>>;

[GoPackage("v1beta1", ImportPath = "k8s.io/client-go/applyconfigurations/storage/v1beta1")]
public static partial class v1beta1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct CSIDriverApplyConfiguration {}
    public partial struct CSIDriverSpecApplyConfiguration {}
    public partial struct CSINodeApplyConfiguration {}
    public partial struct CSINodeDriverApplyConfiguration {}
    public partial struct CSINodeSpecApplyConfiguration {}
    public partial struct CSINodeStatusApplyConfiguration {}
    public partial struct CSIStorageCapacityApplyConfiguration {}
    public partial struct StorageClassApplyConfiguration {}
    public partial struct StorageHealthApplyConfiguration {}
    public partial struct StorageHealthConditionApplyConfiguration {}
    public partial struct TokenRequestApplyConfiguration {}
    public partial struct VolumeAttachmentApplyConfiguration {}
    public partial struct VolumeAttachmentSourceApplyConfiguration {}
    public partial struct VolumeAttachmentSpecApplyConfiguration {}
    public partial struct VolumeAttachmentStatusApplyConfiguration {}
    public partial struct VolumeAttributesClassApplyConfiguration {}
    public partial struct VolumeErrorApplyConfiguration {}
    public partial struct VolumeNodeResourcesApplyConfiguration {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1beta1_package));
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
[GoMethodHost(typeof(v1beta1_package.CSIDriverApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIDriverApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSIDriverSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIDriverSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSINodeApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSINodeDriverApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeDriverApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSINodeSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSINodeStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSINodeStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.CSIStorageCapacityApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛCSIStorageCapacityApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.StorageClassApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageClassApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.StorageHealthApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageHealthApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.StorageHealthConditionApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛStorageHealthConditionApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.TokenRequestApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛTokenRequestApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentSourceApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentSourceApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentSpecApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentSpecApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeAttachmentStatusApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttachmentStatusApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeAttributesClassApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeAttributesClassApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeErrorApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeErrorApplyConfiguration;
[GoMethodHost(typeof(v1beta1_package.VolumeNodeResourcesApplyConfiguration)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1beta1ᴛVolumeNodeResourcesApplyConfiguration;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1beta1ᴛCSIDriverApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CSIDriverApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithKind(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithAPIVersion(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithName(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithGenerateName(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithNamespace(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithUID(this ж<CSIDriverApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithResourceVersion(this ж<CSIDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithGeneration(this ж<CSIDriverApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithCreationTimestamp(this ж<CSIDriverApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithDeletionTimestamp(this ж<CSIDriverApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CSIDriverApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithLabels(this ж<CSIDriverApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithAnnotations(this ж<CSIDriverApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithOwnerReferences(this ж<CSIDriverApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithFinalizers(this ж<CSIDriverApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CSIDriverApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverApplyConfiguration> WithSpec(this ж<CSIDriverApplyConfiguration> Ꮡb, ж<CSIDriverSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CSIDriverApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CSIDriverApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CSIDriverApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CSIDriverApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛCSIDriverSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithAttachRequired(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithAttachRequired⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithPodInfoOnMount(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithPodInfoOnMount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithVolumeLifecycleModes(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸVolumeLifecycleMode valuesʗp) => v1beta1_package.WithVolumeLifecycleModes⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithStorageCapacity(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithStorageCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithFSGroupPolicy(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, storagev1beta1.FSGroupPolicy valueʗp) => v1beta1_package.WithFSGroupPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithTokenRequests(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTokenRequestApplyConfiguration valuesʗp) => v1beta1_package.WithTokenRequests⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithRequiresRepublish(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithRequiresRepublish⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithSELinuxMount(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithSELinuxMount⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithNodeAllocatableUpdatePeriodSeconds(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithNodeAllocatableUpdatePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithServiceAccountTokenInSecrets(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithServiceAccountTokenInSecrets⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIDriverSpecApplyConfiguration> WithPreventPodSchedulingIfMissing(this ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithPreventPodSchedulingIfMissing⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛCSINodeApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CSINodeApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithKind(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithAPIVersion(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithName(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithGenerateName(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithNamespace(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithUID(this ж<CSINodeApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithResourceVersion(this ж<CSINodeApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithGeneration(this ж<CSINodeApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithCreationTimestamp(this ж<CSINodeApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithDeletionTimestamp(this ж<CSINodeApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CSINodeApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithLabels(this ж<CSINodeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithAnnotations(this ж<CSINodeApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithOwnerReferences(this ж<CSINodeApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithFinalizers(this ж<CSINodeApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CSINodeApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithSpec(this ж<CSINodeApplyConfiguration> Ꮡb, ж<CSINodeSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeApplyConfiguration> WithStatus(this ж<CSINodeApplyConfiguration> Ꮡb, ж<CSINodeStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CSINodeApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CSINodeApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CSINodeApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CSINodeApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛCSINodeDriverApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeDriverApplyConfiguration> WithName(this ж<CSINodeDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeDriverApplyConfiguration> WithNodeID(this ж<CSINodeDriverApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNodeID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeDriverApplyConfiguration> WithTopologyKeys(this ж<CSINodeDriverApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithTopologyKeys⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeDriverApplyConfiguration> WithAllocatable(this ж<CSINodeDriverApplyConfiguration> Ꮡb, ж<VolumeNodeResourcesApplyConfiguration> Ꮡvalue) => v1beta1_package.WithAllocatable⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛCSINodeSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeSpecApplyConfiguration> WithDrivers(this ж<CSINodeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжCSINodeDriverApplyConfiguration valuesʗp) => v1beta1_package.WithDrivers⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛCSINodeStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSINodeStatusApplyConfiguration> WithStorageHealth(this ж<CSINodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжStorageHealthApplyConfiguration valuesʗp) => v1beta1_package.WithStorageHealth⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛCSIStorageCapacityApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this CSIStorageCapacityApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithKind(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithAPIVersion(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithGenerateName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithNamespace(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithUID(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithResourceVersion(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithGeneration(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithCreationTimestamp(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithDeletionTimestamp(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithLabels(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithAnnotations(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithOwnerReferences(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithFinalizers(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref CSIStorageCapacityApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithNodeTopology(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithNodeTopology⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithStorageClassName(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithStorageClassName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithCapacity(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta1_package.WithCapacity⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<CSIStorageCapacityApplyConfiguration> WithMaximumVolumeSize(this ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) => v1beta1_package.WithMaximumVolumeSize⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref CSIStorageCapacityApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref CSIStorageCapacityApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref CSIStorageCapacityApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref CSIStorageCapacityApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛStorageClassApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this StorageClassApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithKind(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithAPIVersion(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithName(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithGenerateName(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithNamespace(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithUID(this ж<StorageClassApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithResourceVersion(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithGeneration(this ж<StorageClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithCreationTimestamp(this ж<StorageClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithDeletionTimestamp(this ж<StorageClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<StorageClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithLabels(this ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithAnnotations(this ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithOwnerReferences(this ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithFinalizers(this ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref StorageClassApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithProvisioner(this ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithProvisioner⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithParameters(this ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithParameters⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithReclaimPolicy(this ж<StorageClassApplyConfiguration> Ꮡb, corev1.PersistentVolumeReclaimPolicy valueʗp) => v1beta1_package.WithReclaimPolicy⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithMountOptions(this ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithMountOptions⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithAllowVolumeExpansion(this ж<StorageClassApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithAllowVolumeExpansion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithVolumeBindingMode(this ж<StorageClassApplyConfiguration> Ꮡb, storagev1beta1.VolumeBindingMode valueʗp) => v1beta1_package.WithVolumeBindingMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageClassApplyConfiguration> WithAllowedTopologies(this ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸTopologySelectorTermApplyConfiguration valuesʗp) => v1beta1_package.WithAllowedTopologies⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref StorageClassApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref StorageClassApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref StorageClassApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref StorageClassApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛStorageHealthApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthApplyConfiguration> WithName(this ж<StorageHealthApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthApplyConfiguration> WithHealthConditions(this ж<StorageHealthApplyConfiguration> Ꮡb, params ꓸꓸꓸжStorageHealthConditionApplyConfiguration valuesʗp) => v1beta1_package.WithHealthConditions⁔(Ꮡb, valuesʗp);
}
partial class v1beta1ᴛStorageHealthConditionApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithStatus(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, storagev1beta1.StorageHealthStatusType valueʗp) => v1beta1_package.WithStatus⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithReason(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithReason⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithMessage(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithAccessMode(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.PersistentVolumeAccessMode valueʗp) => v1beta1_package.WithAccessMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithVolumeMode(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, global::go.k8s.io.api.core.v1_package.PersistentVolumeMode valueʗp) => v1beta1_package.WithVolumeMode⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<StorageHealthConditionApplyConfiguration> WithLastTransitionTime(this ж<StorageHealthConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithLastTransitionTime⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛTokenRequestApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TokenRequestApplyConfiguration> WithAudience(this ж<TokenRequestApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAudience⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<TokenRequestApplyConfiguration> WithExpirationSeconds(this ж<TokenRequestApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithExpirationSeconds⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛVolumeAttachmentApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this VolumeAttachmentApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithKind(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithAPIVersion(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithName(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithGenerateName(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithNamespace(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithUID(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithResourceVersion(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithGeneration(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithCreationTimestamp(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithDeletionTimestamp(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithLabels(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithAnnotations(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithOwnerReferences(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithFinalizers(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref VolumeAttachmentApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithSpec(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSpec⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentApplyConfiguration> WithStatus(this ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentStatusApplyConfiguration> Ꮡvalue) => v1beta1_package.WithStatus⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref VolumeAttachmentApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref VolumeAttachmentApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref VolumeAttachmentApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref VolumeAttachmentApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛVolumeAttachmentSourceApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSourceApplyConfiguration> WithPersistentVolumeName(this ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithPersistentVolumeName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSourceApplyConfiguration> WithInlineVolumeSpec(this ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.PersistentVolumeSpecApplyConfiguration> Ꮡvalue) => v1beta1_package.WithInlineVolumeSpec⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛVolumeAttachmentSpecApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithAttacher(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAttacher⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithSource(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, ж<VolumeAttachmentSourceApplyConfiguration> Ꮡvalue) => v1beta1_package.WithSource⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentSpecApplyConfiguration> WithNodeName(this ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNodeName⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛVolumeAttachmentStatusApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttached(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, bool valueʗp) => v1beta1_package.WithAttached⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachmentMetadata(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAttachmentMetadata⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachError(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithAttachError⁔(Ꮡb, Ꮡvalue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttachmentStatusApplyConfiguration> WithDetachError(this ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> Ꮡvalue) => v1beta1_package.WithDetachError⁔(Ꮡb, Ꮡvalue);
}
partial class v1beta1ᴛVolumeAttributesClassApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void IsApplyConfiguration(this VolumeAttributesClassApplyConfiguration b) => v1beta1_package.IsApplyConfiguration⁔(b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithKind(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithKind⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithAPIVersion(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithAPIVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithGenerateName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithGenerateName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithNamespace(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithNamespace⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithUID(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, types.UID valueʗp) => v1beta1_package.WithUID⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithResourceVersion(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithResourceVersion⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithGeneration(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithGeneration⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithCreationTimestamp(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithCreationTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDeletionTimestamp(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) => v1beta1_package.WithDeletionTimestamp⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDeletionGracePeriodSeconds(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, int64 valueʗp) => v1beta1_package.WithDeletionGracePeriodSeconds⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithLabels(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithLabels⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithAnnotations(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithAnnotations⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithOwnerReferences(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) => v1beta1_package.WithOwnerReferences⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithFinalizers(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) => v1beta1_package.WithFinalizers⁔(Ꮡb, valuesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureObjectMetaApplyConfigurationExists(this ref VolumeAttributesClassApplyConfiguration b) => v1beta1_package.ensureObjectMetaApplyConfigurationExists⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithDriverName(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithDriverName⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeAttributesClassApplyConfiguration> WithParameters(this ж<VolumeAttributesClassApplyConfiguration> Ꮡb, map<@string, @string> entries) => v1beta1_package.WithParameters⁔(Ꮡb, entries);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetKind(this ref VolumeAttributesClassApplyConfiguration b) => v1beta1_package.GetKind⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetAPIVersion(this ref VolumeAttributesClassApplyConfiguration b) => v1beta1_package.GetAPIVersion⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetName(this ref VolumeAttributesClassApplyConfiguration b) => v1beta1_package.GetName⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<@string> GetNamespace(this ref VolumeAttributesClassApplyConfiguration b) => v1beta1_package.GetNamespace⁔(ref b);
}
partial class v1beta1ᴛVolumeErrorApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithTime(this ж<VolumeErrorApplyConfiguration> Ꮡb, global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Time valueʗp) => v1beta1_package.WithTime⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithMessage(this ж<VolumeErrorApplyConfiguration> Ꮡb, @string valueʗp) => v1beta1_package.WithMessage⁔(Ꮡb, valueʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeErrorApplyConfiguration> WithErrorCode(this ж<VolumeErrorApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithErrorCode⁔(Ꮡb, valueʗp);
}
partial class v1beta1ᴛVolumeNodeResourcesApplyConfiguration {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<VolumeNodeResourcesApplyConfiguration> WithCount(this ж<VolumeNodeResourcesApplyConfiguration> Ꮡb, int32 valueʗp) => v1beta1_package.WithCount⁔(Ꮡb, valueʗp);
}
// </MethodForwarders>
