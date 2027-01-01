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
using http = go.net.http_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.third_party.forked.httpcache_package;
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
[assembly: GoImplement<MemoryCache, Cache>(Pointer = true)]
[assembly: GoImplement<Transport, go.net.http_package.RoundTripper>(Pointer = true)]
[assembly: GoImplement<bytes_package.Buffer, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<bytes_package.Reader, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<cachingReadCloser, io_package.ReadCloser>(Pointer = true)]
[assembly: GoImplement<realClock, timer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(MemoryCache))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Response))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/third_party/forked/httpcache/httpcache.go", "httpcache.cs", "ABtagoKUzLKCgqaCAAcUwoKCgqiigoKoooKCqIKCAAgigqiCqoKigoKmAAIW0oKCgoKWpoKCpoKCpoSCgqaChIKCgpSCgoKUlILKgoSCgpSCiJSClIK4goKUgoLKgqKCgoKCpqamgoKCguqCgtiUqJaygoKCptqC7gABFoKCgoKUgpSCpoKClJSCmICCgoKmgoKCgpTagISCgraEgoK4AAASgpSCgriCpqqCgpSClICCgoKCpraAgoKCgqbIgoKClIKCuKaEAAoWhIKmgoKCpqaCgpSClKaCgoKCgpSshIKEgoKUyoKCgqKCgpSCgpSmAAISgoKCgoKUlAAIJrKCgoKUpoKogoKC", "238-245:1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.third_party.forked;

using static go.k8s.io.client_go.third_party.forked.httpcache_package;
using http = go.net.http_package;
using time = go.time_package;

[GoPackage("httpcache", ImportPath = "k8s.io/client-go/third_party/forked/httpcache")]
public static partial class httpcache_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface timer {}
    internal partial struct cacheControl {}
    internal partial struct cachingReadCloser {}
    internal partial struct realClock {}
    public partial interface Cache {}
    [GoBoxViews] public partial struct MemoryCache {}
    public partial struct Transport {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttpꓸhttputil() => builtin.initPackage(typeof(net.http.httputil_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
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
[GoMethodHost(typeof(httpcache_package.MemoryCache)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class httpcacheᴛMemoryCache;
[GoMethodHost(typeof(httpcache_package.Transport)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class httpcacheᴛTransport;
[GoMethodHost(typeof(httpcache_package.cachingReadCloser)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class httpcacheᴛcachingReadCloser;
[GoMethodHost(typeof(httpcache_package.realClock)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class httpcacheᴛrealClock;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class httpcacheᴛMemoryCache {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> resp, bool ok) Get(this ж<MemoryCache> Ꮡc, @string key) => httpcache_package.Get⁔(Ꮡc, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Set(this ж<MemoryCache> Ꮡc, @string key, slice<byte> resp) => httpcache_package.Set⁔(Ꮡc, key, resp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<MemoryCache> Ꮡc, @string key) => httpcache_package.Delete⁔(Ꮡc, key);
}
partial class httpcacheᴛTransport {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<http.Client> Client(this ж<Transport> Ꮡt) => httpcache_package.Client⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<http.Response> resp, error err) RoundTrip(this ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) => httpcache_package.RoundTrip⁔(Ꮡt, Ꮡreq);
}
partial class httpcacheᴛcachingReadCloser {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint n, error err) Read(this ref cachingReadCloser r, slice<byte> p) => httpcache_package.Read⁔(ref r, p);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error Close(this ref cachingReadCloser r) => httpcache_package.Close⁔(ref r);
}
partial class httpcacheᴛrealClock {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Duration since(this ref realClock c, time.Time d) => httpcache_package.since⁔(ref c, d);
}
// </MethodForwarders>
