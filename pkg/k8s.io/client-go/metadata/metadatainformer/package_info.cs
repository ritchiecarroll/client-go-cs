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
using context = go.context_package;
using informers = go.k8s.io.client_go.informers_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.metadata.metadatainformer_package;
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
[assembly: GoImplement<metadataInformer, go.k8s.io.client_go.informers_package.GenericInformer>(Pointer = true)]
[assembly: GoImplement<metadataSharedInformerFactory, SharedInformerFactory>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(metadataSharedInformerFactory))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/metadata/metadatainformer/informer.go", "informer.cs", "ACtQgoKCuoKqggAJFqIABxKCpgAPLJSigpSCgoKmgoKUrIKoooKUgqaCgoiCkoKCgqaWgoKClIKCgqamgoKUpqSUgoKCloIADAqClMaClLaClMaClAANHpSCpoI=", "41-44:1;144-147:1;155-166:1;190-195:1;196-201:2;202-207:3;208-213:4", "", "147=Invoke/1/1/11;178=ToListWatcherWithWatchListSemantics/1/1/3,NewSharedIndexInformer/1/1/2")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.metadata;

using static global::go.k8s.io.client_go.metadata.metadatainformer_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using context = global::go.context_package;
using informers = global::go.k8s.io.client_go.informers_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

[GoPackage("metadatainformer", ImportPath = "k8s.io/client-go/metadata/metadatainformer")]
public static partial class metadatainformer_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct metadataInformer {}
    public partial interface SharedInformerFactory {}
    [GoBoxViews] public partial struct metadataSharedInformerFactory {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸinformers() => builtin.initPackage(typeof(global::go.k8s.io.client_go.informers_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadata() => builtin.initPackage(typeof(global::go.k8s.io.client_go.metadata_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸmetadataꓸmetadatalister() => builtin.initPackage(typeof(global::go.k8s.io.client_go.metadata.metadatalister_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸcache() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.cache_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(metadatainformer_package.metadataInformer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metadatainformerᴛmetadataInformer;
[GoMethodHost(typeof(metadatainformer_package.metadataSharedInformerFactory)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metadatainformerᴛmetadataSharedInformerFactory;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class metadatainformerᴛmetadataInformer {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static cache.SharedIndexInformer Informer(this ref metadataInformer d) => metadatainformer_package.Informer⁔(ref d);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static cache.GenericLister Lister(this ref metadataInformer d) => metadatainformer_package.Lister⁔(ref d);
}
partial class metadatainformerᴛmetadataSharedInformerFactory {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static informers.GenericInformer ForResource(this ж<metadataSharedInformerFactory> Ꮡf, schema.GroupVersionResource gvr) => metadatainformer_package.ForResource⁔(Ꮡf, gvr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Start(this ж<metadataSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) => metadatainformer_package.Start⁔(Ꮡf, stopCh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void StartWithContext(this ж<metadataSharedInformerFactory> Ꮡf, context.Context ctx) => metadatainformer_package.StartWithContext⁔(Ꮡf, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static map<schema.GroupVersionResource, bool> WaitForCacheSync(this ж<metadataSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) => metadatainformer_package.WaitForCacheSync⁔(Ꮡf, stopCh);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Shutdown(this ж<metadataSharedInformerFactory> Ꮡf) => metadatainformer_package.Shutdown⁔(Ꮡf);
}
// </MethodForwarders>
