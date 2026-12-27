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
using context = go.context_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = go.k8s.io.apimachinery.pkg.types_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.metadata_package;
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
[assembly: GoImplement<Client, Interface>(Pointer = true)]
[assembly: GoImplement<client, Getter>(Pointer = true)]
[assembly: GoImplement<client, ResourceInterface>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Client))]
[assembly: GoFieldAccess(typeof(go.k8s.io.client_go.rest_package.Config))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/metadata/metadata.go", "metadata.cs", "AC5MgoKClJSCggAGGpiCgoKCgoKUqoKCgpQAAhKClIKClKqChIKUgoKmAAgWgqqCgoKosoIAARCCgqaMqLSCgqaO2LKClIiClIKCgoKClIKClIKUgpSClIKClKiiiIKUgoKCgoKUgoKUgpSClIKClKiigoKUggACErKClI6ClIKCgoKUgoKUgpSClIKUgoKUpoKCgpSUlIKUlIKmpqI=", "", "", "135=Delete/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,SetHeader/1/1/3,Body/1/1/4,Do/1/1/5;148=Delete/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,SetHeader/1/1/3,Body/1/1/4,SpecificallyVersionedParams/1/1/5,Do/1/1/6;162=SetHeader/1/1/1,SpecificallyVersionedParams/1/1/2,Do/1/1/3;196=SetHeader/1/1/1,SpecificallyVersionedParams/1/1/2,Do/1/1/3;232=makeURLSegments/1/1/1,AbsPath/1/1/1,SetHeader/1/1/2,SpecificallyVersionedParams/1/1/3,Timeout/1/1/4,Watch/1/1/5;242=Patch/1/1/1,makeURLSegments/1/1/2,AbsPath/1/1/2,Body/1/1/3,SetHeader/1/1/4,SpecificallyVersionedParams/1/1/5,Do/1/1/6")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.metadata_package;
using context = global::go.context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸstring = variadic<@string>;

[GoPackage("metadata", ImportPath = "k8s.io/client-go/metadata")]
public static partial class metadata_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct client {}
    public partial interface Getter {}
    public partial interface Interface {}
    public partial interface ResourceInterface {}
    public partial struct Client {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸinternalversionꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸserializer() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.serializer_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(metadata_package.Client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metadataᴛClient;
[GoMethodHost(typeof(metadata_package.client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class metadataᴛclient;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class metadataᴛClient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Getter Resource(this ж<Client> Ꮡc, schema.GroupVersionResource resource) => metadata_package.Resource⁔(Ꮡc, resource);
}
partial class metadataᴛclient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ResourceInterface Namespace(this ref client c, @string ns) => metadata_package.Namespace⁔(ref c, ns);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Delete(this ref client c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => metadata_package.Delete⁔(ref c, ctx, name, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error DeleteCollection(this ref client c, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptionsʗp) => metadata_package.DeleteCollection⁔(ref c, ctx, optsʗp, listOptionsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) Get(this ref client c, context.Context ctx, @string name, metav1.GetOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => metadata_package.Get⁔(ref c, ctx, name, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadataList>, error) List(this ref client c, context.Context ctx, metav1.ListOptions optsʗp) => metadata_package.List⁔(ref c, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (watch.Interface, error) Watch(this ref client c, context.Context ctx, metav1.ListOptions optsʗp) => metadata_package.Watch⁔(ref c, ctx, optsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<metav1.PartialObjectMetadata>, error) Patch(this ref client c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) => metadata_package.Patch⁔(ref c, ctx, name, pt, data, optsʗp, subresourcesʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> makeURLSegments(this ref client c, @string name) => metadata_package.makeURLSegments⁔(ref c, name);
}
// </MethodForwarders>
