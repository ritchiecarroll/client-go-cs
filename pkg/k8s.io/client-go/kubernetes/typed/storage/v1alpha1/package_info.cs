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
using rest = go.k8s.io.client_go.rest_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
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
[assembly: GoTypeAlias("CSIStorageCapacityExpansion", "object")]
[assembly: GoTypeAlias("VolumeAttachmentExpansion", "object")]
[assembly: GoTypeAlias("VolumeAttributesClassExpansion", "object")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<StorageV1alpha1Client, CSIStorageCapacitiesGetter>(Pointer = true)]
[assembly: GoImplement<StorageV1alpha1Client, StorageV1alpha1Interface>(Pointer = true)]
[assembly: GoImplement<StorageV1alpha1Client, VolumeAttachmentsGetter>(Pointer = true)]
[assembly: GoImplement<StorageV1alpha1Client, VolumeAttributesClassesGetter>(Pointer = true)]
[assembly: GoImplement<cSIStorageCapacities, CSIStorageCapacityInterface>(Pointer = true)]
[assembly: GoImplement<volumeAttachments, VolumeAttachmentInterface>(Pointer = true)]
[assembly: GoImplement<volumeAttributesClasses, VolumeAttributesClassInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/storage/v1alpha1/csistoragecapacity.go", "csistoragecapacity.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/storage/v1alpha1/storage_client.go", "storage_client.cs", "AClSgqaCpoKsooKCgoKUqqKCgoKClKqCgoKUqIKmgoKCgpSCvKKClA==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/storage/v1alpha1/volumeattachment.go", "volumeattachment.cs", "ADZ+gg==", "70-70:1;71-71:2", "", "56=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/kubernetes/typed/storage/v1alpha1/volumeattributesclass.go", "volumeattributesclass.cs", "ADR2gg==", "66-66:1;67-67:2", "", "54=RESTClient/1/1/3,PrefersProtobuf/1/1/8,NewClientWithListAndApply/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.kubernetes.typed.storage;

using static global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using rest = global::go.k8s.io.client_go.rest_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/kubernetes/typed/storage/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cSIStorageCapacities {}
    internal partial struct volumeAttachments {}
    internal partial struct volumeAttributesClasses {}
    public partial interface CSIStorageCapacitiesGetter {}
    [GoLocalName("CSIStorageCapacityExpansion", Stored = typeof(object))] public partial interface CSIStorageCapacityExpansionᴅ {}
    public partial interface CSIStorageCapacityInterface {}
    public partial interface StorageV1alpha1Interface {}
    [GoLocalName("VolumeAttachmentExpansion", Stored = typeof(object))] public partial interface VolumeAttachmentExpansionᴅ {}
    public partial interface VolumeAttachmentInterface {}
    public partial interface VolumeAttachmentsGetter {}
    [GoLocalName("VolumeAttributesClassExpansion", Stored = typeof(object))] public partial interface VolumeAttributesClassExpansionᴅ {}
    public partial interface VolumeAttributesClassInterface {}
    public partial interface VolumeAttributesClassesGetter {}
    public partial struct StorageV1alpha1Client {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸapplyconfigurationsꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸgentype() => builtin.initPackage(typeof(global::go.k8s.io.client_go.gentype_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1alpha1_package.StorageV1alpha1Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛStorageV1alpha1Client;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛStorageV1alpha1Client {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static CSIStorageCapacityInterface CSIStorageCapacities(this ж<StorageV1alpha1Client> Ꮡc, @string @namespace) => v1alpha1_package.CSIStorageCapacities⁔(Ꮡc, @namespace);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static VolumeAttachmentInterface VolumeAttachments(this ж<StorageV1alpha1Client> Ꮡc) => v1alpha1_package.VolumeAttachments⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static VolumeAttributesClassInterface VolumeAttributesClasses(this ж<StorageV1alpha1Client> Ꮡc) => v1alpha1_package.VolumeAttributesClasses⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static rest.Interface RESTClient(this ж<StorageV1alpha1Client> Ꮡc) => v1alpha1_package.RESTClient⁔(Ꮡc);
}
// </MethodForwarders>
