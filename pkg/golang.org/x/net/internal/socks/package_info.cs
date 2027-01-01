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
using io = go.io_package;
using net = go.net_package;
// </ImportedTypeAliases>

using go;
using static go.golang.org.x.net.@internal.socks_package;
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
[assembly: GoImplement<Addr, net_package.Addr>(Pointer = true)]
[assembly: GoImplement<Conn, net_package.Conn>(Pointer = true)]
[assembly: GoImplement<Conn, net_package.Conn>(Promoted = true)]
[assembly: GoImplement<net_package.Conn, io_package.ReadWriter>]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// This is a Go internal or vendored package: Go lets only code at or below the root named
// below import it. It stays public to .NET, so go2cs-gen and go.lib's analyzer warn
// (GO2CS0022) on hand-written C# that names its types from outside that root.
[assembly: GoInternalRoot("golang.org/x/net")]

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Addr))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/internal/socks/client.go", "client.cs", "AA8igpaigoKUgIKCpIKCgqKCgqaitIK02oKCgpSCgpSCgqaCpoKUgpSCgpSCgriCgoKCgoKCgpSmgpSCgpSCgqaClIKUgpSClIKClIK0grSClLSkgpSUgpSClJSCpoKCgpSCgpSClA==", "33-38:1;39-47:2", "", "", "", "37:57,38:13")]
[assembly: GoPositionMap("golang.org/x/net@v0.57.0/internal/socks/socks.go", "socks.cs", "ABAugpSkpAAIFIKUpKSkpKSkpKSkABU8lKKClIKClAAHGKKClAALRKKCgpSCgpSCgoKUgpSCgpSCgoKClAACEqKCgpSCgpSCgoKUAAISooKClIKCgpSUgoKUgoKUpoLGpMakpsKCkoKUgoKClIKUpqqCAAoigpSkgpSCgoKChoCCpICCpIKUgpSk")]
// </GoSourcePositionMaps>

namespace go.golang.org.x.net.@internal;

using static go.golang.org.x.net.@internal.socks_package;
using context = go.context_package;
using io = go.io_package;
using net = go.net_package;

[global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
[GoPackage("socks", ImportPath = "golang.org/x/net/internal/socks")]
public static partial class socks_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    public partial struct Addr {}
    public partial struct AuthMethod {}
    public partial struct Command {}
    public partial struct Conn {}
    public partial struct Dialer {}
    public partial struct Reply {}
    public partial struct UsernamePassword {}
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
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(socks_package.Addr)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛAddr;
[GoMethodHost(typeof(socks_package.Command)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛCommand;
[GoMethodHost(typeof(socks_package.Conn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛConn;
[GoMethodHost(typeof(socks_package.Dialer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛDialer;
[GoMethodHost(typeof(socks_package.Reply)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛReply;
[GoMethodHost(typeof(socks_package.UsernamePassword)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class socksᴛUsernamePassword;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class socksᴛAddr {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Network(this ref Addr a) => socks_package.Network⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ж<Addr> Ꮡa) => socks_package.String⁔(Ꮡa);
}
partial class socksᴛCommand {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Command cmd) => socks_package.String⁔(cmd);
}
partial class socksᴛConn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static net.Addr BoundAddr(this ж<Conn> Ꮡc) => socks_package.BoundAddr⁔(Ꮡc);
}
partial class socksᴛDialer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (net.Addr, error ctxErr) connect(this ж<Dialer> Ꮡd, context.Context ctx, net.Conn c, @string address) => socks_package.connect⁔(Ꮡd, ctx, c, address);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, error) DialContext(this ж<Dialer> Ꮡd, context.Context ctx, @string network, @string address) => socks_package.DialContext⁔(Ꮡd, ctx, network, address);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (net.Addr, error) DialWithConn(this ж<Dialer> Ꮡd, context.Context ctx, net.Conn c, @string network, @string address) => socks_package.DialWithConn⁔(Ꮡd, ctx, c, network, address);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (net.Conn, error) Dial(this ж<Dialer> Ꮡd, @string network, @string address) => socks_package.Dial⁔(Ꮡd, network, address);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error validateTarget(this ref Dialer d, @string network, @string address) => socks_package.validateTarget⁔(ref d, network, address);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Addr proxy, net.Addr dst, error err) pathAddrs(this ref Dialer d, @string address) => socks_package.pathAddrs⁔(ref d, address);
}
partial class socksᴛReply {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Reply code) => socks_package.String⁔(code);
}
partial class socksᴛUsernamePassword {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Authenticate(this ref UsernamePassword up, context.Context ctx, io.ReadWriter rw, AuthMethod auth) => socks_package.Authenticate⁔(ref up, ctx, rw, auth);
}
// </MethodForwarders>
