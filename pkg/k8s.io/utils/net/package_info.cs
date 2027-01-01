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
global using netꓸIP = go.net_package.IP;
global using netꓸIPNet = go.net_package.IPNet;
using net = go.net_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.utils.net_package;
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
[assembly: GoImplement<multiListener, net_package.Listener>(Pointer = true)]
[assembly: GoImplement<net_package.Listener, Closeable>]
[assembly: GoImplement<net_package.UDPConn, Closeable>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(multiListener))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/ipfamily.go", "ipfamily.cs", "AB5MgoKCgqS0tMisgoKCgoKUlKyCgoKCpLS0yKyCgoKUqIKUpKTMgqiigpSogoKogqyCqoKsgqiCrIKqgqyC")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/ipnet.go", "ipnet.cs", "AB46ooKigoKClIKUqKKCuqKCuoKCqKKCgqYAAhKCgoKCgpSUqoKCgpSogoKCgqasgqiCzqKCgoKCpqaoooK6ooK6goKoooKCpgACEoKCgoKClJSqgoKClKiCgoKCpqyCqII=")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/multi_listen.go", "multi_listen.cs", "ACpcAAEYooIABhaMgpSCpriCgoSClKaCgpKShoiU7oKUqILKqoSCjpSqpIKomIKogpaCgqasgqiCgoKU", "64-66:1;100-129:1")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/net.go", "net.cs", "AB08goKCgoKUlKqCgoKUgpSohqqCgoKqooKCloKUqKKCgpQ=")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/parse.go", "parse.cs", "ABY2rA==")]
[assembly: GoPositionMap("k8s.io/utils@v0.0.0-20260626114624-be93311217bd/net/port.go", "port.cs", "ACdygoKUgpSCgoKUgoK4poKSABEmgqaCgpKkgoKClLSCgoKUgoKUtKQ=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.utils;

using static go.k8s.io.utils.net_package;
using net = go.net_package;
using ꓸꓸꓸnetꓸIP = variadic<netꓸIP>;
using ꓸꓸꓸжnetꓸIPNet = variadic<ж<netꓸIPNet>>;

[GoPackage("net", ImportPath = "k8s.io/utils/net")]
public static partial class net_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct connErrPair {}
    [GoBoxViews] internal partial struct multiListener {}
    public partial interface Closeable {}
    public partial interface PortOpener {}
    public partial struct IPFamily {}
    public partial struct IPNetSet {}
    public partial struct IPSet {}
    public partial struct LocalPort {}
    public partial struct Protocol {}
    public partial struct listenPortOpener {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸinternalꓸthird_partyꓸforkedꓸgolangꓸnet() => builtin.initPackage(typeof(go.k8s.io.utils.@internal.third_party.forked.golang.net_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(go.math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(go.net_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(net_package.IPNetSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛIPNetSet;
[GoMethodHost(typeof(net_package.IPSet)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛIPSet;
[GoMethodHost(typeof(net_package.LocalPort)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛLocalPort;
[GoMethodHost(typeof(net_package.listenPortOpener)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛlistenPortOpener;
[GoMethodHost(typeof(net_package.multiListener)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛmultiListener;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class netᴛIPNetSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) => net_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) => net_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this IPNetSet s, ж<netꓸIPNet> Ꮡitem) => net_package.Has⁔(s, Ꮡitem);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this IPNetSet s, params ꓸꓸꓸжnetꓸIPNet itemsʗp) => net_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IPNetSet Difference(this IPNetSet s, IPNetSet s2) => net_package.Difference⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> StringSlice(this IPNetSet s) => net_package.StringSlice⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this IPNetSet s, IPNetSet s2) => net_package.IsSuperset⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this IPNetSet s, IPNetSet s2) => net_package.Equal⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this IPNetSet s) => net_package.Len⁔(s);
}
partial class netᴛIPSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Insert(this IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) => net_package.Insert⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) => net_package.Delete⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Has(this IPSet s, netꓸIP item) => net_package.Has⁔(s, item);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool HasAll(this IPSet s, params ꓸꓸꓸnetꓸIP itemsʗp) => net_package.HasAll⁔(s, itemsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static IPSet Difference(this IPSet s, IPSet s2) => net_package.Difference⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<@string> StringSlice(this IPSet s) => net_package.StringSlice⁔(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsSuperset(this IPSet s, IPSet s2) => net_package.IsSuperset⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Equal(this IPSet s, IPSet s2) => net_package.Equal⁔(s, s2);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Len(this IPSet s) => net_package.Len⁔(s);
}
partial class netᴛLocalPort {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref LocalPort lp) => net_package.String⁔(ref lp);
}
partial class netᴛlistenPortOpener {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Closeable, error) OpenLocalPort(this ref listenPortOpener l, ж<LocalPort> Ꮡlp) => net_package.OpenLocalPort⁔(ref l, Ꮡlp);
}
partial class netᴛmultiListener {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (net.Conn, error) Accept(this ref multiListener ml) => net_package.Accept⁔(ref ml);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<multiListener> Ꮡml) => net_package.Close⁔(Ꮡml);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static net.Addr Addr(this ref multiListener ml) => net_package.Addr⁔(ref ml);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<net.Addr> Addrs(this ref multiListener ml) => net_package.Addrs⁔(ref ml);
}
// </MethodForwarders>
