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
using net = go.net_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.util.net_package;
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
[assembly: GoDynamicTypeLift("696e746572666163657b436c6f736549646c65436f6e6e656374696f6e7328297d", "CloseIdleConnectionsFor_closeIdler")]
[assembly: GoDynamicTypeLift("6b38732e696f2f6170696d616368696e6572792f706b672f7574696c2f6e65742e636c6f736549646c6572", "CloseIdleConnectionsFor_closeIdler")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<networkInterface, networkInterfacer>]
[assembly: GoImplement<noRoutesError, error>]
[assembly: GoImplement<os_package.File, io_package.Reader>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.crypto.tls_package.Config))]
[assembly: GoFieldAccess(typeof(go.golang.org.x.net.http2_package.Transport))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Request))]
[assembly: GoFieldAccess(typeof(go.net.http_package.Transport))]
[assembly: GoFieldAccess(typeof(go.net.url_package.Error))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/net/http.go", "http.cs", "ADFcpJaChIKUuKiCgoKUAAISgoKUgoKUgpSkpKSkpKSmmKKGmIKUgpSClKqihISCgoSmpoKGgoKEhJSUpoKCgoKEhJSUpoKCggABFIKCpoKElIKEqAAKFIKCppaCloKapLQABxKCgpSIlLTGAAgQgoKmlKSktLiC7qKClAACEKKUhIKGgoKSgsyCgoSCuoSCgpaCqIKmqIKCgqasgoKClKqkiIKUuJaCgqqEgoKUlIKCgoK4gqaSkoKmgoK43oIABhailpaUqIKCgoKClAAIJIKYooKCgoKUgqaogpwABDCUgoKUtoKUloKUgqiCqIKCloKUgpSUgoSCgoKCgqaCpqaChJS4poKCpoKmgoKCgoKCgoKUgoKUgoLGgoKUxoL4gpSmgoKUgoKClIKUpqKCgoK4poKEgoKWgrbIgg==", "231-233:1;423-436:1", "", "272=Itoa/1/1/2,JoinHostPort/1/1/2")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/net/interface.go", "interface.cs", "ACtWggAWPIKogoKUlKTKgpaCgoKUkqiCgoKCgoKWgpSKgoKUgoKUgpTupoKCgoKCgpSKgoKUgoKUgpSClO6qgoKUgoKUgoKUloKU1qKClIKClKaC6oKCgoKSgpSCgoKUprrqgoKClIKCgpSCgoKUgoKmqoKCgpSygpSCgoKUgoKClIKCuKiCgpS+goKClIKUgoKygoKUgoKUgoKUgoKUgpKClIKCloKClIK4AAIUggACEIKmgoKClIKClAALIIKmgqaCroKCgpSCgoK4roKCgoKClIKCgpSCgpqCgpSCgriCAAIUggACEIKCgqaCgoKUlAACEoKugoKCgoKUgqY=", "", "", "400=Sprintf/1/1/1", "95:17")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/net/port_range.go", "port_range.cs", "AB1CgqqCgpSsgryCgpSCgoKmgoKUgpSClIKmlIKCgpSCtIKClIKCxoKCgpSCgpS0poKmgqaCgqqCqoKCgoKUpoKCgpQ=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/net/port_split.go", "port_split.cs", "ABkyAAEWwoKUtIK0goK0poKUAAMYgoSUhJY=")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/util/net/util.go", "util.cs", "ABtAsoKUgpSogoKClKiCqIKCgpQ=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg.util;

using static go.k8s.io.apimachinery.pkg.util.net_package;
using http = go.net.http_package;
using net = go.net_package;

[GoPackage("net", ImportPath = "k8s.io/apimachinery/pkg/util/net")]
public static partial class net_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoLocalName("closeIdler")] internal partial interface CloseIdleConnectionsFor_closeIdler {}
    internal partial interface networkInterfacer {}
    internal partial struct networkInterface {}
    internal partial struct noRoutesError {}
    public partial interface Dialer {}
    public partial interface RoundTripperWrapper {}
    public partial interface TLSClientConfigHolder {}
    public partial struct AddressFamily {}
    public partial struct AddressFamilyPreference {}
    public partial struct PortRange {}
    public partial struct Route {}
    public partial struct RouteFile {}
    public partial struct WarningHeader {}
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
    [GoInit] internal static void initᴛᴛimportꓸbufio() => builtin.initPackage(typeof(bufio_package));
    [GoInit] internal static void initᴛᴛimportꓸbytes() => builtin.initPackage(typeof(bytes_package));
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸcryptoꓸtls() => builtin.initPackage(typeof(crypto.tls_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸhex() => builtin.initPackage(typeof(encoding.hex_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸnetꓸhttp2() => builtin.initPackage(typeof(golang.org.x.net.http2_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸnet() => builtin.initPackage(typeof(go.k8s.io.utils.net_package));
    [GoInit] internal static void initᴛᴛimportꓸmime() => builtin.initPackage(typeof(mime_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(go.net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    [GoInit] internal static void initᴛᴛimportꓸpath() => builtin.initPackage(typeof(path_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸregexp() => builtin.initPackage(typeof(regexp_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsyscall() => builtin.initPackage(typeof(syscall_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    [GoInit] internal static void initᴛᴛimportꓸunicode() => builtin.initPackage(typeof(unicode_package));
    [GoInit] internal static void initᴛᴛimportꓸunicodeꓸutf8() => builtin.initPackage(typeof(go.unicode.utf8_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(net_package.DialerFunc)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛDialerFunc;
[GoMethodHost(typeof(net_package.PortRange)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛPortRange;
[GoMethodHost(typeof(net_package.RouteFile)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛRouteFile;
[GoMethodHost(typeof(net_package.networkInterface)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛnetworkInterface;
[GoMethodHost(typeof(net_package.noRoutesError)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class netᴛnoRoutesError;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class netᴛDialerFunc {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (net.Conn, error) Dial(this DialerFunc fn, ж<http.Request> Ꮡreq) => net_package.Dial⁔(fn, Ꮡreq);
}
partial class netᴛPortRange {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Contains(this ref PortRange pr, nint p) => net_package.Contains⁔(ref pr, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this PortRange pr) => net_package.String⁔(pr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Set(this ref PortRange pr, @string value) => net_package.Set⁔(ref pr, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Type(this ref PortRange _) => net_package.Type⁔(ref _);
}
partial class netᴛRouteFile {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<Route>, error) extract(this RouteFile rf) => net_package.extract⁔(rf);
}
partial class netᴛnetworkInterface {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<net.Interface>, error) InterfaceByName(this networkInterface _, @string intfName) => net_package.InterfaceByName⁔(_, intfName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<net.Addr>, error) Addrs(this networkInterface _, ж<net.Interface> Ꮡintf) => net_package.Addrs⁔(_, Ꮡintf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<net.Interface>, error) Interfaces(this networkInterface _) => net_package.Interfaces⁔(_);
}
partial class netᴛnoRoutesError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string Error(this noRoutesError e) => net_package.Error⁔(e);
}
// </MethodForwarders>
