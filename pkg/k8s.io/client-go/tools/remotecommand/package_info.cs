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
global using klogꓸLogger = go.github.com.go_logr.logr_package.Logger;
using context = go.context_package;
using http = go.net.http_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using logr = go.github.com.go_logr.logr_package;
using sync = go.sync_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.remotecommand_package;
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
[assembly: GoImplement<FallbackExecutor, Executor>(Pointer = true)]
[assembly: GoImplement<errorDecoderV2, errorStreamDecoder>(Pointer = true)]
[assembly: GoImplement<errorDecoderV3, errorStreamDecoder>(Pointer = true)]
[assembly: GoImplement<errorDecoderV4, errorStreamDecoder>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.util.exec_package.CodeExitError, error>]
[assembly: GoImplement<go.k8s.io.streaming.pkg.httpstream_package.Connection, streamCreator>]
[assembly: GoImplement<readerWrapper, io_package.Reader>]
[assembly: GoImplement<spdyStreamExecutor, Executor>(Pointer = true)]
[assembly: GoImplement<stream, go.k8s.io.streaming.pkg.httpstream_package.Stream>(Pointer = true)]
[assembly: GoImplement<streamProtocolV1, streamProtocolHandler>(Pointer = true)]
[assembly: GoImplement<streamProtocolV2, streamProtocolHandler>(Pointer = true)]
[assembly: GoImplement<streamProtocolV3, streamProtocolHandler>(Pointer = true)]
[assembly: GoImplement<streamProtocolV4, streamProtocolHandler>(Pointer = true)]
[assembly: GoImplement<streamProtocolV5, streamProtocolHandler>(Pointer = true)]
[assembly: GoImplement<wsStreamCreator, streamCreator>(Pointer = true)]
[assembly: GoImplement<wsStreamExecutor, Executor>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(go.github.com.gorilla.websocket_package.CloseError))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.StatusCause))]
[assembly: GoFieldAccess(typeof(go.k8s.io.apimachinery.pkg.apis.meta.v1_package.StatusDetails))]
[assembly: GoFieldAccess(typeof(heartbeat))]
[assembly: GoFieldAccess(typeof(spdyStreamExecutor))]
[assembly: GoFieldAccess(typeof(stream))]
[assembly: GoFieldAccess(typeof(time_package.Ticker))]
[assembly: GoFieldAccess(typeof(wsStreamCreator))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/errorstream.go", "errorstream.cs", "ACFIgpSilIKUtLS0gpQ=", "39-52:1", "", "", "40:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/fallback.go", "fallback.cs", "ABoyAAcYggAGEILcgoKCgpQ=")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/reader.go", "reader.cs", "ABpOgg==")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/spdy.go", "spdy.cs", "ADFagoKClK6CgoKUgoKqggAIGqIACBaC2IKSgqaCgpjMgqaUgpSkpKSkgqSmqqKCgpSUgoLCkoK+gpTEtKQ=", "108-110:1;155-166:1;156-160:1.1", "", "", "", "161:81,162:13")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/v1.go", "v1.cs", "AChUlIL6ooKUooKSgpSClJaCgoKCgpQAARKCgoKClKaCgoKClKaCgoKClKiCrJKCgoKUgoK4iraClIKCtoKCtoKCtIKCxtg=", "54-63:1;117-127:2", "", "", "63:35")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/v2.go", "v2.cs", "ACpWlILKgoKWgoKCqIKCgoK6goKCgrqCgoKCpqaigpaSmoCkgpQAASCSgoCogpS4ooKmgpKCiJSClKaigqaCkoKClIKUpqKCqIKqlJSCgpaW3II=", "96-107:1;102-102:1.1;123-132:2;125-125:2.1;142-153:1;162-170:1", "", "", "95:25,108:25,130:21,150:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/v3.go", "v3.cs", "AChMlILKhICCuIKCgoKCgrimooKUkpSCgoKClILcooKogqqUlJSCgpaW", "70-83:1", "", "44=newStreamProtocolV2/1/1/1", "77:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/v4.go", "v4.cs", "AClOlILKgqaCpqKCqIKqlJSUgoKWlt6CgoKClKSkgoKUgoKCpoKClNzGpg==", "", "", "45=newStreamProtocolV3/1/1/1;113=Errorf/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/v5.go", "v5.cs", "ABw2lILKgg==", "", "", "32=newStreamProtocolV4/1/1/1")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/remotecommand/websocket.go", "websocket.cs", "ADFYgoKEABVIiqiigoKUAAoagq6igoKUgoKUgpSSgoKUgqSkpKSkgqSmgoLSkoK4goKi7IKmzIKUxLSkAA0igu6igoKmooKCgpSCqqKCkoKUgpSCAAgSgoKClAAFEKSEgoCigqSYggAAFIKCgoKUlIKWgoKYgoKClIKCgoKUgoKEgoamgoKUggAFEKKCgoSWgpSUAAsggqiigoKCgoKUooKCmJKClIKCpoKClIKClIKCmKKCgoKCgpaCgqaigoKCpoKmggAOMqIABRKkgqKCgpSClJaCooKUqoKqpIKSgrSCqqKUgoSCjJQ=", "155-182:1;156-160:1.1;164-180:1.2;395-399:1;475-487:1;490-493:2", "", "175=DataBufferSize/1/1/1;250=LoggerWithValues/1/1/1", "116:17,365:23,404:23,419:23", "153:79,154:13,383:51,384:9")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.remotecommand_package;
using context = global::go.context_package;
using http = global::go.net.http_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using logr = global::go.github.com.go_logr.logr_package;
using sync = global::go.sync_package;
using time = global::go.time_package;

[GoPackage("remotecommand", ImportPath = "k8s.io/client-go/tools/remotecommand")]
public static partial class remotecommand_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface errorStreamDecoder {}
    internal partial interface streamCreator {}
    internal partial interface streamProtocolHandler {}
    internal partial struct errorDecoderV2 {}
    internal partial struct errorDecoderV3 {}
    internal partial struct errorDecoderV4 {}
    internal partial struct heartbeat {}
    internal partial struct readerWrapper {}
    internal partial struct spdyStreamExecutor {}
    internal partial struct stream {}
    internal partial struct streamProtocolV1 {}
    internal partial struct streamProtocolV2 {}
    internal partial struct streamProtocolV3 {}
    internal partial struct streamProtocolV4 {}
    internal partial struct streamProtocolV5 {}
    [GoBoxViews] internal partial struct wsStreamCreator {}
    internal partial struct wsStreamExecutor {}
    public partial interface Executor {}
    public partial interface TerminalSizeQueue {}
    public partial struct FallbackExecutor {}
    public partial struct StreamOptions {}
    public partial struct TerminalSize {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸencodingꓸjson() => builtin.initPackage(typeof(encoding.json_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸgorillaꓸwebsocket() => builtin.initPackage(typeof(github.com.gorilla.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸremotecommand() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.remotecommand_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransportꓸspdy() => builtin.initPackage(typeof(global::go.k8s.io.client_go.transport.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtransportꓸwebsocket() => builtin.initPackage(typeof(global::go.k8s.io.client_go.transport.websocket_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸexec() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.exec_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸstreamingꓸpkgꓸhttpstream() => builtin.initPackage(typeof(global::go.k8s.io.streaming.pkg.httpstream_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(global::go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(global::go.net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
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
[GoMethodHost(typeof(remotecommand_package.FallbackExecutor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛFallbackExecutor;
[GoMethodHost(typeof(remotecommand_package.errorDecoderV2)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛerrorDecoderV2;
[GoMethodHost(typeof(remotecommand_package.errorDecoderV4)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛerrorDecoderV4;
[GoMethodHost(typeof(remotecommand_package.heartbeat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛheartbeat;
[GoMethodHost(typeof(remotecommand_package.readerWrapper)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛreaderWrapper;
[GoMethodHost(typeof(remotecommand_package.spdyStreamExecutor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛspdyStreamExecutor;
[GoMethodHost(typeof(remotecommand_package.stream)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstream;
[GoMethodHost(typeof(remotecommand_package.streamProtocolV1)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstreamProtocolV1;
[GoMethodHost(typeof(remotecommand_package.streamProtocolV2)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstreamProtocolV2;
[GoMethodHost(typeof(remotecommand_package.streamProtocolV3)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstreamProtocolV3;
[GoMethodHost(typeof(remotecommand_package.streamProtocolV4)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstreamProtocolV4;
[GoMethodHost(typeof(remotecommand_package.streamProtocolV5)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛstreamProtocolV5;
[GoMethodHost(typeof(remotecommand_package.wsStreamCreator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛwsStreamCreator;
[GoMethodHost(typeof(remotecommand_package.wsStreamExecutor)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class remotecommandᴛwsStreamExecutor;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class remotecommandᴛFallbackExecutor {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Stream(this ref FallbackExecutor f, StreamOptions options) => remotecommand_package.Stream⁔(ref f, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error StreamWithContext(this ref FallbackExecutor f, context.Context ctx, StreamOptions options) => remotecommand_package.StreamWithContext⁔(ref f, ctx, options);
}
partial class remotecommandᴛerrorDecoderV2 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decode(this ref errorDecoderV2 d, slice<byte> message) => remotecommand_package.decode⁔(ref d, message);
}
partial class remotecommandᴛerrorDecoderV4 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error decode(this ref errorDecoderV4 d, slice<byte> message) => remotecommand_package.decode⁔(ref d, message);
}
partial class remotecommandᴛheartbeat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setMessage(this ref heartbeat h, @string msg) => remotecommand_package.setMessage⁔(ref h, msg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void start(this ж<heartbeat> Ꮡh) => remotecommand_package.start⁔(Ꮡh);
}
partial class remotecommandᴛreaderWrapper {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (nint, error) Read(this readerWrapper r, slice<byte> p) => remotecommand_package.Read⁔(r, p);
}
partial class remotecommandᴛspdyStreamExecutor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Stream(this ж<spdyStreamExecutor> Ꮡe, StreamOptions options) => remotecommand_package.Stream⁔(Ꮡe, options);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (httpstream.Connection, streamProtocolHandler, error) newConnectionAndStream(this ref spdyStreamExecutor e, context.Context ctx, StreamOptions options) => remotecommand_package.newConnectionAndStream⁔(ref e, ctx, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error StreamWithContext(this ж<spdyStreamExecutor> Ꮡe, context.Context ctx, StreamOptions options) => remotecommand_package.StreamWithContext⁔(Ꮡe, ctx, options);
}
partial class remotecommandᴛstream {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Read(this ref stream s, slice<byte> p) => remotecommand_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint n, error err) Write(this ж<stream> Ꮡs, slice<byte> p) => remotecommand_package.Write⁔(Ꮡs, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Close(this ж<stream> Ꮡs) => remotecommand_package.Close⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Reset(this ж<stream> Ꮡs) => remotecommand_package.Reset⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static http.Header Headers(this ref stream s) => remotecommand_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint32 Identifier(this ref stream s) => remotecommand_package.Identifier⁔(ref s);
}
partial class remotecommandᴛstreamProtocolV1 {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error stream(this ж<streamProtocolV1> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) => remotecommand_package.stream⁔(Ꮡp, logger, conn, ready);
}
partial class remotecommandᴛstreamProtocolV2 {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error createStreams(this ref streamProtocolV2 p, streamCreator conn) => remotecommand_package.createStreams⁔(ref p, conn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void copyStdin(this ж<streamProtocolV2> Ꮡp, logr.Logger logger) => remotecommand_package.copyStdin⁔(Ꮡp, logger);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void copyStdout(this ж<streamProtocolV2> Ꮡp, logr.Logger logger, ж<sync.WaitGroup> Ꮡwg) => remotecommand_package.copyStdout⁔(Ꮡp, logger, Ꮡwg);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void copyStderr(this ж<streamProtocolV2> Ꮡp, logr.Logger logger, ж<sync.WaitGroup> Ꮡwg) => remotecommand_package.copyStderr⁔(Ꮡp, logger, Ꮡwg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error stream(this ж<streamProtocolV2> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) => remotecommand_package.stream⁔(Ꮡp, logger, conn, ready);
}
partial class remotecommandᴛstreamProtocolV3 {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error createStreams(this ref streamProtocolV3 p, streamCreator conn) => remotecommand_package.createStreams⁔(ref p, conn);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void handleResizes(this ж<streamProtocolV3> Ꮡp, logr.Logger logger) => remotecommand_package.handleResizes⁔(Ꮡp, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error stream(this ж<streamProtocolV3> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) => remotecommand_package.stream⁔(Ꮡp, logger, conn, ready);
}
partial class remotecommandᴛstreamProtocolV4 {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error createStreams(this ref streamProtocolV4 p, streamCreator conn) => remotecommand_package.createStreams⁔(ref p, conn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void handleResizes(this ref streamProtocolV4 p, logr.Logger logger) => remotecommand_package.handleResizes⁔(ref p, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error stream(this ж<streamProtocolV4> Ꮡp, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) => remotecommand_package.stream⁔(Ꮡp, logger, conn, ready);
}
partial class remotecommandᴛstreamProtocolV5 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error stream(this ref streamProtocolV5 p, logr.Logger logger, streamCreator conn, channel/*<-*/<EmptyStruct> ready) => remotecommand_package.stream⁔(ref p, logger, conn, ready);
}
partial class remotecommandᴛwsStreamCreator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<stream> getStream(this ж<wsStreamCreator> Ꮡc, byte id) => remotecommand_package.getStream⁔(Ꮡc, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error setStream(this ж<wsStreamCreator> Ꮡc, byte id, ж<stream> Ꮡs) => remotecommand_package.setStream⁔(Ꮡc, id, Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (httpstream.Stream, error) CreateStream(this ж<wsStreamCreator> Ꮡc, http.Header headers) => remotecommand_package.CreateStream⁔(Ꮡc, headers);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void readDemuxLoop(this ж<wsStreamCreator> Ꮡc, nint bufferSize, time.Duration period, time.Duration deadline) => remotecommand_package.readDemuxLoop⁔(Ꮡc, bufferSize, period, deadline);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeAllStreamReaders(this ж<wsStreamCreator> Ꮡc, error err) => remotecommand_package.closeAllStreamReaders⁔(Ꮡc, err);
}
partial class remotecommandᴛwsStreamExecutor {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error Stream(this ж<wsStreamExecutor> Ꮡe, StreamOptions options) => remotecommand_package.Stream⁔(Ꮡe, options);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error StreamWithContext(this ж<wsStreamExecutor> Ꮡe, context.Context ctx, StreamOptions options) => remotecommand_package.StreamWithContext⁔(Ꮡe, ctx, options);
}
// </MethodForwarders>
