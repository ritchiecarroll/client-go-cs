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
using net = go.net_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.net.proxy_package;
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
[assembly: GoImplement<PerHost, ContextDialer>(Pointer = true)]
[assembly: GoImplement<PerHost, Dialer>(Pointer = true)]
[assembly: GoImplement<direct, ContextDialer>]
[assembly: GoImplement<direct, Dialer>]
[assembly: GoImplement<go.golang.org.x.net.@internal.socks_package.Dialer, Dialer>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Auth))]
[assembly: GoFieldAccess(typeof(envOnce))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.net.@internal.socks_package.Dialer))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/proxy/dial.go", "dial.cs", "AA8ygoKClKqCqpKCgoKmtNY=", "41-47:1")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/proxy/direct.go", "direct.cs", "AA4epoKYgqiCgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/proxy/per_host.go", "per_host.cs", "ABY4ggAFEKKCgqaqooKClIKClKaCgoKCgqaCgqamgoKUhqaCgqYAAhCCgqKCgpSEgpSUgIKCpIKClL6CrIKqgoKClKiCgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/proxy/proxy.go", "proxy.cs", "ABdAgq6CgoKmgoKUgoKmgoKmgoIABBSCgpSqooKCgoKCuKSCgoKUqoKCuKimAAkeooKmgoKCgsyCgg==")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/proxy/socks5.go", "socks5.cs", "AA8iooKCgIKouoK4uJQ=", "21-23:1;25-27:2")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.net;

using static go.golang.org.x.net.proxy_package;
using context = go.context_package;
using net = go.net_package;

[GoPackage("proxy", ImportPath = "golang.org/x/net/proxy")]
public static partial class proxy_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct envOnce {}
    public partial interface ContextDialer {}
    public partial interface Dialer {}
    public partial struct Auth {}
    public partial struct PerHost {}
    public partial struct direct {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸinternalꓸsocks() => builtin.initPackage(typeof(go.golang.org.x.net.@internal.socks_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸnetip() => builtin.initPackage(typeof(go.net.netip_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(proxy_package.PerHost)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛPerHost;
[GoMethodHost(typeof(proxy_package.direct)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛdirect;
[GoMethodHost(typeof(proxy_package.envOnce)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class proxyᴛenvOnce;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class proxyᴛPerHost {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn c, error err) Dial(this ref PerHost p, @string network, @string addr) => proxy_package.Dial⁔(ref p, network, addr);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn c, error err) DialContext(this ref PerHost p, context.Context ctx, @string network, @string addr) => proxy_package.DialContext⁔(ref p, ctx, network, addr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Dialer dialerForRequest(this ref PerHost p, @string host) => proxy_package.dialerForRequest⁔(ref p, host);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddFromString(this ref PerHost p, @string s) => proxy_package.AddFromString⁔(ref p, s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddIP(this ref PerHost p, net.IP ip) => proxy_package.AddIP⁔(ref p, ip);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddNetwork(this ref PerHost p, ж<net.IPNet> Ꮡnet) => proxy_package.AddNetwork⁔(ref p, Ꮡnet);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddZone(this ref PerHost p, @string zone) => proxy_package.AddZone⁔(ref p, zone);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AddHost(this ref PerHost p, @string host) => proxy_package.AddHost⁔(ref p, host);
}
partial class proxyᴛdirect {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (net.Conn, error) Dial(this direct _, @string network, @string addr) => proxy_package.Dial⁔(_, network, addr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (net.Conn, error) DialContext(this direct _, context.Context ctx, @string network, @string addr) => proxy_package.DialContext⁔(_, ctx, network, addr);
}
partial class proxyᴛenvOnce {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Get(this ж<envOnce> Ꮡe) => proxy_package.Get⁔(Ꮡe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void init(this ref envOnce e) => proxy_package.init⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reset(this ref envOnce e) => proxy_package.reset⁔(ref e);
}
// </MethodForwarders>
