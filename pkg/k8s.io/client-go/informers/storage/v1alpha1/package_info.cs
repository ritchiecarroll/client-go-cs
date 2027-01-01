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
using cache = go.k8s.io.client_go.tools.cache_package;
using kubernetes = go.k8s.io.client_go.kubernetes_package;
using storagev1alpha1 = go.k8s.io.client_go.listers.storage.v1alpha1_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.informers.storage.v1alpha1_package;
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
[assembly: GoTypeAlias("CSIStorageCapacityDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>")]
[assembly: GoTypeAlias("CSIStorageCapacityFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>")]
[assembly: GoTypeAlias("CSIStorageCapacityHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>")]
[assembly: GoTypeAlias("CSIStorageCapacityIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>")]
[assembly: GoTypeAlias("CSIStorageCapacityIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>")]
[assembly: GoTypeAlias("DeletedCSIStorageCapacity", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>")]
[assembly: GoTypeAlias("DeletedVolumeAttachment", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>")]
[assembly: GoTypeAlias("DeletedVolumeAttributesClass", "go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>")]
[assembly: GoTypeAlias("VolumeAttachmentDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>")]
[assembly: GoTypeAlias("VolumeAttachmentFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>")]
[assembly: GoTypeAlias("VolumeAttachmentHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>")]
[assembly: GoTypeAlias("VolumeAttachmentIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>")]
[assembly: GoTypeAlias("VolumeAttachmentIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>")]
[assembly: GoTypeAlias("VolumeAttributesClassDetailedHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>")]
[assembly: GoTypeAlias("VolumeAttributesClassFilteringHandler", "go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>")]
[assembly: GoTypeAlias("VolumeAttributesClassHandlerFuncs", "go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>")]
[assembly: GoTypeAlias("VolumeAttributesClassIndexInformer", "go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>")]
[assembly: GoTypeAlias("VolumeAttributesClassIndexers", "go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<cSIStorageCapacityInformer, TypedCSIStorageCapacityInformer>(Pointer = true)]
[assembly: GoImplement<cSIStorageCapacityTypedInformerAdapter, CSIStorageCapacityInformer>(Promoted = true)]
[assembly: GoImplement<cSIStorageCapacityTypedInformerAdapter, CSIStorageCapacityInformer>]
[assembly: GoImplement<cSIStorageCapacityTypedInformerAdapter, TypedCSIStorageCapacityInformer>(Pointer = true)]
[assembly: GoImplement<version, Interface>(Pointer = true)]
[assembly: GoImplement<volumeAttachmentInformer, TypedVolumeAttachmentInformer>(Pointer = true)]
[assembly: GoImplement<volumeAttachmentTypedInformerAdapter, TypedVolumeAttachmentInformer>(Pointer = true)]
[assembly: GoImplement<volumeAttachmentTypedInformerAdapter, VolumeAttachmentInformer>(Promoted = true)]
[assembly: GoImplement<volumeAttachmentTypedInformerAdapter, VolumeAttachmentInformer>]
[assembly: GoImplement<volumeAttributesClassInformer, TypedVolumeAttributesClassInformer>(Pointer = true)]
[assembly: GoImplement<volumeAttributesClassTypedInformerAdapter, TypedVolumeAttributesClassInformer>(Pointer = true)]
[assembly: GoImplement<volumeAttributesClassTypedInformerAdapter, VolumeAttributesClassInformer>(Promoted = true)]
[assembly: GoImplement<volumeAttributesClassTypedInformerAdapter, VolumeAttributesClassInformer>]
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
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/storage/v1alpha1/csistoragecapacity.go", "csistoragecapacity.cs", "AD2iAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCtoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "124-129:1;130-135:2;136-141:3;142-147:4", "", "86=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/storage/v1alpha1/interface.go", "interface.cs", "ACJUgqiCqIKogg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/storage/v1alpha1/volumeattachment.go", "volumeattachment.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/informers/storage/v1alpha1/volumeattributesclass.go", "volumeattributesclass.cs", "ADygAYKsgq6CrIKugqyCgoKCAAoGgpTGgpS2gpTGgpQAChiCpoKmoqaCAAIUgoKU7oIAAhSCgpQ=", "123-128:1;129-134:2;135-140:3;141-146:4", "", "85=ToListWatcherWithWatchListSemantics/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.informers.storage;

using static global::go.k8s.io.client_go.informers.storage.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using storagev1alpha1 = global::go.k8s.io.client_go.listers.storage.v1alpha1_package;
using time = global::go.time_package;

[GoPackage("v1alpha1", ImportPath = "k8s.io/client-go/informers/storage/v1alpha1")]
public static partial class v1alpha1_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct cSIStorageCapacityInformer {}
    internal partial struct cSIStorageCapacityTypedInformerAdapter {}
    internal partial struct version {}
    internal partial struct volumeAttachmentInformer {}
    internal partial struct volumeAttachmentTypedInformerAdapter {}
    internal partial struct volumeAttributesClassInformer {}
    internal partial struct volumeAttributesClassTypedInformerAdapter {}
    [GoLocalName("CSIStorageCapacityIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>))] public partial interface CSIStorageCapacityIndexInformerᴅ {}
    public partial interface CSIStorageCapacityInformer {}
    public partial interface Interface {}
    public partial interface TypedCSIStorageCapacityInformer {}
    public partial interface TypedVolumeAttachmentInformer {}
    public partial interface TypedVolumeAttributesClassInformer {}
    [GoLocalName("VolumeAttachmentIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>))] public partial interface VolumeAttachmentIndexInformerᴅ {}
    public partial interface VolumeAttachmentInformer {}
    [GoLocalName("VolumeAttributesClassIndexInformer", Stored = typeof(global::go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, global::go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<global::go.ж<global::go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>))] public partial interface VolumeAttributesClassIndexInformerᴅ {}
    public partial interface VolumeAttributesClassInformer {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.api.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformersꓸinternalinterfaces() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers.internalinterfaces_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸlistersꓸstorageꓸv1alpha1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.listers.storage.v1alpha1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(v1alpha1_package.cSIStorageCapacityInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛcSIStorageCapacityInformer;
[GoMethodHost(typeof(v1alpha1_package.cSIStorageCapacityTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛcSIStorageCapacityTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.version)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛversion;
[GoMethodHost(typeof(v1alpha1_package.volumeAttachmentInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvolumeAttachmentInformer;
[GoMethodHost(typeof(v1alpha1_package.volumeAttachmentTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvolumeAttachmentTypedInformerAdapter;
[GoMethodHost(typeof(v1alpha1_package.volumeAttributesClassInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvolumeAttributesClassInformer;
[GoMethodHost(typeof(v1alpha1_package.volumeAttributesClassTypedInformerAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class v1alpha1ᴛvolumeAttributesClassTypedInformerAdapter;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class v1alpha1ᴛcSIStorageCapacityInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref cSIStorageCapacityInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<cSIStorageCapacityInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static CSIStorageCapacityIndexInformer TypedInformer(this ж<cSIStorageCapacityInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static storagev1alpha1.CSIStorageCapacityLister Lister(this ж<cSIStorageCapacityInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛcSIStorageCapacityTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static CSIStorageCapacityIndexInformer TypedInformer(this ref cSIStorageCapacityTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedCSIStorageCapacityInformer CSIStorageCapacities(this ref version v) => v1alpha1_package.CSIStorageCapacities⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedVolumeAttachmentInformer VolumeAttachments(this ref version v) => v1alpha1_package.VolumeAttachments⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static TypedVolumeAttributesClassInformer VolumeAttributesClasses(this ref version v) => v1alpha1_package.VolumeAttributesClasses⁔(ref v);
}
partial class v1alpha1ᴛvolumeAttachmentInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref volumeAttachmentInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<volumeAttachmentInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static VolumeAttachmentIndexInformer TypedInformer(this ж<volumeAttachmentInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static storagev1alpha1.VolumeAttachmentLister Lister(this ж<volumeAttachmentInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛvolumeAttachmentTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static VolumeAttachmentIndexInformer TypedInformer(this ref volumeAttachmentTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
partial class v1alpha1ᴛvolumeAttributesClassInformer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer defaultInformer(this ref volumeAttributesClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) => v1alpha1_package.defaultInformer⁔(ref f, client, resyncPeriod);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.SharedIndexInformer Informer(this ж<volumeAttributesClassInformer> Ꮡf) => v1alpha1_package.Informer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static VolumeAttributesClassIndexInformer TypedInformer(this ж<volumeAttributesClassInformer> Ꮡf) => v1alpha1_package.TypedInformer⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static storagev1alpha1.VolumeAttributesClassLister Lister(this ж<volumeAttributesClassInformer> Ꮡf) => v1alpha1_package.Lister⁔(Ꮡf);
}
partial class v1alpha1ᴛvolumeAttributesClassTypedInformerAdapter {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static VolumeAttributesClassIndexInformer TypedInformer(this ref volumeAttributesClassTypedInformerAdapter a) => v1alpha1_package.TypedInformer⁔(ref a);
}
// </MethodForwarders>
