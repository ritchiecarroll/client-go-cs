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
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.openapi_package;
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
[assembly: GoImplement<client, Client>(Pointer = true)]
[assembly: GoImplement<client, ClientWithContext>(Pointer = true)]
[assembly: GoImplement<clientWrapper, ClientWithContext>(Pointer = true)]
[assembly: GoImplement<groupVersionWrapper, GroupVersion>(Promoted = true)]
[assembly: GoImplement<groupVersionWrapper, GroupVersion>]
[assembly: GoImplement<groupVersionWrapper, GroupVersionWithContext>(Pointer = true)]
[assembly: GoImplement<groupversion, GroupVersion>(Pointer = true)]
[assembly: GoImplement<groupversion, GroupVersionWithContext>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(client))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.handler3_package.OpenAPIV3Discovery))]
[assembly: GoFieldAccess(typeof(go.k8s.io.kube_openapi.pkg.spec3_package.Components))]
[assembly: GoFieldAccess(typeof(go.net.url_package.URL))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/openapi/client.go", "client.cs", "ACZOgoKUgpQACBKCgoKClAAGFoKmgqaCAAQQgoKChJSmopqCpoKCgqiEgqSIgpQ=", "", "", "94=AbsPath/1/1/1,Do/1/1/2,Raw/1/1/3")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/openapi/groupversion.go", "groupversion.cs", "AChmgoKUgpQACBKCAAgUgpaCpoKmgoKugoKmnoKCuKqC", "", "", "80=RequestURI/1/1/1,SetHeader/1/1/2,Do/1/1/3,Raw/1/1/4;88=AbsPath/1/1/1,SetHeader/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/openapi/typeconverter.go", "typeconverter.cs", "AB84goKCgpSCgoKUgoKUgqY=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go;

using static global::go.k8s.io.client_go.openapi_package;
using context = global::go.context_package;

[GoPackage("openapi", ImportPath = "k8s.io/client-go/openapi")]
public static partial class openapi_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct client {}
    internal partial struct clientWrapper {}
    internal partial struct groupVersionWrapper {}
    internal partial struct groupversion {}
    public partial interface Client {}
    public partial interface ClientWithContext {}
    public partial interface GroupVersion {}
    public partial interface GroupVersionWithContext {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸmanagedfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.managedfields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸhandler3() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.handler3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸspec3() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.spec3_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸkube_openapiꓸpkgꓸvalidationꓸspec() => builtin.initPackage(typeof(global::go.k8s.io.kube_openapi.pkg.validation.spec_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(openapi_package.client)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class openapiᴛclient;
[GoMethodHost(typeof(openapi_package.clientWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class openapiᴛclientWrapper;
[GoMethodHost(typeof(openapi_package.groupVersionWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class openapiᴛgroupVersionWrapper;
[GoMethodHost(typeof(openapi_package.groupversion)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class openapiᴛgroupversion;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class openapiᴛclient {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (map<@string, GroupVersion>, error) Paths(this ж<client> Ꮡc) => openapi_package.Paths⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (map<@string, GroupVersionWithContext>, error) PathsWithContext(this ж<client> Ꮡc, context.Context ctx) => openapi_package.PathsWithContext⁔(Ꮡc, ctx);
}
partial class openapiᴛclientWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (map<@string, GroupVersionWithContext>, error) PathsWithContext(this ref clientWrapper c, context.Context ctx) => openapi_package.PathsWithContext⁔(ref c, ctx);
}
partial class openapiᴛgroupVersionWrapper {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) SchemaWithContext(this ref groupVersionWrapper gv, context.Context ctx, @string contentType) => openapi_package.SchemaWithContext⁔(ref gv, ctx, contentType);
}
partial class openapiᴛgroupversion {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) Schema(this ref groupversion g, @string contentType) => openapi_package.Schema⁔(ref g, contentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte>, error) SchemaWithContext(this ref groupversion g, context.Context ctx, @string contentType) => openapi_package.SchemaWithContext⁔(ref g, ctx, contentType);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string ServerRelativeURL(this ref groupversion g) => openapi_package.ServerRelativeURL⁔(ref g);
}
// </MethodForwarders>
