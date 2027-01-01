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
using spdy = go.github.com.moby.spdystream.spdy_package;
using time = go.time_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.moby.spdystream_package;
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
[assembly: GoImplement<Stream, io_package.Reader>(Pointer = true)]
[assembly: GoImplement<Stream, io_package.Writer>(Pointer = true)]
[assembly: GoImplement<frameQueue, go.container.heap_package.Interface>(Pointer = true)]
[assembly: GoImplement<net_package.Conn, io_package.Reader>]
[assembly: GoImplement<net_package.Conn, io_package.Writer>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Connection))]
[assembly: GoFieldAccess(typeof(Stream))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.DataFrame))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.Error))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.HeadersFrame))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.RstStreamFrame))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.SynReplyFrame))]
[assembly: GoFieldAccess(typeof(go.github.com.moby.spdystream.spdy_package.SynStreamFrame))]
[assembly: GoFieldAccess(typeof(idleAwareFramer))]
[assembly: GoFieldAccess(typeof(prioritizedFrame))]
[assembly: GoFieldAccess(typeof(sync_package.Cond))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]

// The go statements whose goroutine the converter proved cannot recurse, by the file, line and column of
// their goǃ call: go2cs-gen starts each on golib's bounded stack reservation rather than the Go-scale default.
[assembly: GoBoundedGoroutine("connection.cs", 121, 13, 1)]
[assembly: GoBoundedGoroutine("connection.cs", 127, 13, 2)]
[assembly: GoBoundedGoroutine("connection.cs", 702, 9, 7)]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/connection.go", "connection.cs", "ACBAgoKCABIsgs6moryCgtSCgoKmgoKU2ILGgoKCgoKSgpTGggACFpK4kriCgoKUgoKClOq4ooKCgpSCgqaUpoKCgq6UpqKClIKmggAZSIKqooKClIKCgoKCgoKUgoKmgpQAEiaSgqSqooKCgpSUgoKCkoKCpoKCgoKUtKSClKSsppiCgpaCgqaChJSCppiCgoKCgpSUgpSUgoKUgoKCgpSCxoK0grSCtIK0goK2gsSCgqS0mJSCqIaClIKCpqKCgoKmgpS0tLS0tLTEtoLKgoKClKaygoKmAA4agqassoKCgpSCgoKCgqaUpqKCgqaUprKCgoKElISUloKmlKaygoSUgpSCgoKmgoKUprKChJSEqLTYgqamsoKCgoSUgoSmgoKCtLSklIKUprKCgoKUgpSClKaygoKCgpSClIKCkrqUpqKUgoSUAAISpoKUgoKmAAoWlJSmpIKCgpSClIKCgpKUlJKCgoKUgqaCtraEtoSEgpSClIKS6LaClqKCgoKUgpSCgqbKgoKCpqyigoKUgoKUAAIUooKCgpKmtILGlAACEIKCroKqgqaigoKm3KaigoKm3KaCyqaipqKCgoKmgoKm7qqCgoKUgqiCgqaCgpSCprKCgoKCprKCgoKCprKCgoKsooKCgoKCgoKUgqaC", "102-107:1;121-124:2;126-129:3;293-297:1;332-335:1;338-343:2;504-509:1;655-657:1;730-738:1", "", "497=NewCond/1/1/7", "768:21,808:21,874:21", "289:54,290:9")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/handlers.go", "handlers.cs", "ABgygoKCpoKClIKCgoKUgoLegg==", "31-34:1;35-46:2")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/priority.go", "priority.cs", "ACJEgqaCgpSmgqaCpoKCgoIAChaCgpTuooKCgpTKgoKClKKCgoKClJSCgqaigoKCgg==", "", "", "73=NewCond/1/1/3")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/stream.go", "stream.cs", "AB9AABQyooKUgoKCgoKUgqbcgqiygoKUrLKCtKSClLaCgpSUrKKCgpS0pIKUyIKCgoKUuoKqgoKCprSClLSUqqKmtKSoooKmqJSCgoKUgpS4qKKugqiiqqKClIKCgqaCgqaCgq6igpSCrKKsgrS0gpSUqIKogqqCqIKqooKCqoKmgqqCpoKmgqaigoLWpA==")]
[assembly: GoPositionMap("github.com/moby/spdystream@v0.5.1/utils.go", "utils.cs", "ABgypqKC")]
// </GoSourcePositionMaps>

namespace go.github.com.moby;

using static go.github.com.moby.spdystream_package;
using http = go.net.http_package;
using net = go.net_package;
using spdy = go.github.com.moby.spdystream.spdy_package;
using time = go.time_package;

[GoPackage("spdystream", ImportPath = "github.com/moby/spdystream")]
public static partial class spdystream_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct frameQueue {}
    internal partial struct idleAwareFramer {}
    internal partial struct prioritizedFrame {}
    public partial struct Connection {}
    public partial struct PriorityFrameQueue {}
    [GoBoxViews] public partial struct Stream {}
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
    [GoInit] internal static void initᴛᴛimportꓸcontainerꓸheap() => builtin.initPackage(typeof(container.heap_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸmobyꓸspdystreamꓸspdy() => builtin.initPackage(typeof(go.github.com.moby.spdystream.spdy_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸlog() => builtin.initPackage(typeof(log_package));
    [GoInit] internal static void initᴛᴛimportꓸnet() => builtin.initPackage(typeof(net_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸhttp() => builtin.initPackage(typeof(go.net.http_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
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
[GoMethodHost(typeof(spdystream_package.Connection)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdystreamᴛConnection;
[GoMethodHost(typeof(spdystream_package.PriorityFrameQueue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdystreamᴛPriorityFrameQueue;
[GoMethodHost(typeof(spdystream_package.Stream)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdystreamᴛStream;
[GoMethodHost(typeof(spdystream_package.frameQueue)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdystreamᴛframeQueue;
[GoMethodHost(typeof(spdystream_package.idleAwareFramer)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class spdystreamᴛidleAwareFramer;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class spdystreamᴛConnection {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (time.Duration, error) Ping(this ж<Connection> Ꮡs) => spdystream_package.Ping⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Serve(this ж<Connection> Ꮡs, StreamHandler newHandler) => spdystream_package.Serve⁔(Ꮡs, newHandler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void frameHandler(this ж<Connection> Ꮡs, ж<PriorityFrameQueue> ᏑframeQueue, StreamHandler newHandler) => spdystream_package.frameHandler⁔(Ꮡs, ᏑframeQueue, newHandler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uint8 getStreamPriority(this ref Connection s, spdy.StreamId streamId) => spdystream_package.getStreamPriority⁔(ref s, streamId);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addStreamFrame(this ж<Connection> Ꮡs, ж<spdy.SynStreamFrame> Ꮡframe) => spdystream_package.addStreamFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static bool checkStreamFrame(this ж<Connection> Ꮡs, ж<spdy.SynStreamFrame> Ꮡframe) => spdystream_package.checkStreamFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error handleStreamFrame(this ref Connection s, ж<spdy.SynStreamFrame> Ꮡframe, StreamHandler newHandler) => spdystream_package.handleStreamFrame⁔(ref s, Ꮡframe, newHandler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleReplyFrame(this ж<Connection> Ꮡs, ж<spdy.SynReplyFrame> Ꮡframe) => spdystream_package.handleReplyFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleResetFrame(this ж<Connection> Ꮡs, ж<spdy.RstStreamFrame> Ꮡframe) => spdystream_package.handleResetFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleHeaderFrame(this ж<Connection> Ꮡs, ж<spdy.HeadersFrame> Ꮡframe) => spdystream_package.handleHeaderFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handleDataFrame(this ж<Connection> Ꮡs, ж<spdy.DataFrame> Ꮡframe) => spdystream_package.handleDataFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error handlePingFrame(this ж<Connection> Ꮡs, ж<spdy.PingFrame> Ꮡframe) => spdystream_package.handlePingFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error handleGoAwayFrame(this ж<Connection> Ꮡs, ж<spdy.GoAwayFrame> Ꮡframe) => spdystream_package.handleGoAwayFrame⁔(Ꮡs, Ꮡframe);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void remoteStreamFinish(this ж<Connection> Ꮡs, ж<Stream> Ꮡstream) => spdystream_package.remoteStreamFinish⁔(Ꮡs, Ꮡstream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Stream>, error) CreateStream(this ж<Connection> Ꮡs, http.Header headers, ж<Stream> Ꮡparent, bool fin) => spdystream_package.CreateStream⁔(Ꮡs, headers, Ꮡparent, fin);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void shutdown(this ж<Connection> Ꮡs, time.Duration closeTimeout) => spdystream_package.shutdown⁔(Ꮡs, closeTimeout);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error Close(this ж<Connection> Ꮡs) => spdystream_package.Close⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error CloseWait(this ж<Connection> Ꮡs) => spdystream_package.CloseWait⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Wait(this ж<Connection> Ꮡs, time.Duration waitTimeout) => spdystream_package.Wait⁔(Ꮡs, waitTimeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void NotifyClose(this ref Connection s, channel/*<-*/<ж<Stream>> c, time.Duration timeout) => spdystream_package.NotifyClose⁔(ref s, c, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetCloseTimeout(this ref Connection s, time.Duration timeout) => spdystream_package.SetCloseTimeout⁔(ref s, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetIdleTimeout(this ref Connection s, time.Duration timeout) => spdystream_package.SetIdleTimeout⁔(ref s, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendHeaders(this ref Connection s, http.Header headers, ж<Stream> Ꮡstream, bool fin) => spdystream_package.sendHeaders⁔(ref s, headers, Ꮡstream, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendReply(this ref Connection s, http.Header headers, ж<Stream> Ꮡstream, bool fin) => spdystream_package.sendReply⁔(ref s, headers, Ꮡstream, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendResetFrame(this ref Connection s, spdy.RstStreamStatus status, spdy.StreamId streamId) => spdystream_package.sendResetFrame⁔(ref s, status, streamId);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendReset(this ref Connection s, spdy.RstStreamStatus status, ж<Stream> Ꮡstream) => spdystream_package.sendReset⁔(ref s, status, Ꮡstream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error sendStream(this ref Connection s, ж<Stream> Ꮡstream, bool fin) => spdystream_package.sendStream⁔(ref s, Ꮡstream, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static spdy.StreamId getNextStreamId(this ref Connection s) => spdystream_package.getNextStreamId⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static spdy.StreamId PeekNextStreamId(this ref Connection s) => spdystream_package.PeekNextStreamId⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error validateStreamId(this ref Connection s, spdy.StreamId rid) => spdystream_package.validateStreamId⁔(ref s, rid);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void addStream(this ж<Connection> Ꮡs, ж<Stream> Ꮡstream) => spdystream_package.addStream⁔(Ꮡs, Ꮡstream);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void removeStream(this ж<Connection> Ꮡs, ж<Stream> Ꮡstream) => spdystream_package.removeStream⁔(Ꮡs, Ꮡstream);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Stream> stream, bool ok) getStream(this ref Connection s, spdy.StreamId streamId) => spdystream_package.getStream⁔(ref s, streamId);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Stream> FindStream(this ж<Connection> Ꮡs, uint32 streamId) => spdystream_package.FindStream⁔(Ꮡs, streamId);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<bool> CloseChan(this ref Connection s) => spdystream_package.CloseChan⁔(ref s);
}
partial class spdystreamᴛPriorityFrameQueue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Push(this ж<PriorityFrameQueue> Ꮡq, spdy.Frame frame, uint8 priority) => spdystream_package.Push⁔(Ꮡq, frame, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static spdy.Frame Pop(this ж<PriorityFrameQueue> Ꮡq) => spdystream_package.Pop⁔(Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Drain(this ж<PriorityFrameQueue> Ꮡq) => spdystream_package.Drain⁔(Ꮡq);
}
partial class spdystreamᴛStream {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WriteData(this ж<Stream> Ꮡs, slice<byte> data, bool fin) => spdystream_package.WriteData⁔(Ꮡs, data, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Write(this ж<Stream> Ꮡs, slice<byte> data) => spdystream_package.Write⁔(Ꮡs, data);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (nint n, error err) Read(this ref Stream s, slice<byte> p) => spdystream_package.Read⁔(ref s, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte>, error) ReadData(this ж<Stream> Ꮡs) => spdystream_package.ReadData⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void waitWriteReply(this ref Stream s) => spdystream_package.waitWriteReply⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Wait(this ref Stream s) => spdystream_package.Wait⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error WaitTimeout(this ref Stream s, time.Duration timeout) => spdystream_package.WaitTimeout⁔(ref s, timeout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Close(this ж<Stream> Ꮡs) => spdystream_package.Close⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Reset(this ж<Stream> Ꮡs) => spdystream_package.Reset⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error resetStream(this ж<Stream> Ꮡs) => spdystream_package.resetStream⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<Stream>, error) CreateSubStream(this ж<Stream> Ꮡs, http.Header headers, bool fin) => spdystream_package.CreateSubStream⁔(Ꮡs, headers, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void SetPriority(this ref Stream s, uint8 priority) => spdystream_package.SetPriority⁔(ref s, priority);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SendHeader(this ж<Stream> Ꮡs, http.Header headers, bool fin) => spdystream_package.SendHeader⁔(Ꮡs, headers, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error SendReply(this ж<Stream> Ꮡs, http.Header headers, bool fin) => spdystream_package.SendReply⁔(Ꮡs, headers, fin);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Refuse(this ж<Stream> Ꮡs) => spdystream_package.Refuse⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Cancel(this ж<Stream> Ꮡs) => spdystream_package.Cancel⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (http.Header, error) ReceiveHeader(this ref Stream s) => spdystream_package.ReceiveHeader⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Stream> Parent(this ref Stream s) => spdystream_package.Parent⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static http.Header Headers(this ref Stream s) => spdystream_package.Headers⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this ref Stream s) => spdystream_package.String⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static uint32 Identifier(this ref Stream s) => spdystream_package.Identifier⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsFinished(this ж<Stream> Ꮡs) => spdystream_package.IsFinished⁔(Ꮡs);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr LocalAddr(this ref Stream s) => spdystream_package.LocalAddr⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static net.Addr RemoteAddr(this ref Stream s) => spdystream_package.RemoteAddr⁔(ref s);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetDeadline(this ref Stream s, time.Time t) => spdystream_package.SetDeadline⁔(ref s, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetReadDeadline(this ref Stream s, time.Time t) => spdystream_package.SetReadDeadline⁔(ref s, t);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static error SetWriteDeadline(this ref Stream s, time.Time t) => spdystream_package.SetWriteDeadline⁔(ref s, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeRemoteChannels(this ж<Stream> Ꮡs) => spdystream_package.closeRemoteChannels⁔(Ꮡs);
}
partial class spdystreamᴛframeQueue {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint Len(this frameQueue fq) => spdystream_package.Len⁔(fq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool Less(this frameQueue fq, nint i, nint j) => spdystream_package.Less⁔(fq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Swap(this frameQueue fq, nint i, nint j) => spdystream_package.Swap⁔(fq, i, j);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Push(this ref frameQueue fq, any x) => spdystream_package.Push⁔(ref fq, x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static any Pop(this ref frameQueue fq) => spdystream_package.Pop⁔(ref fq);
}
partial class spdystreamᴛidleAwareFramer {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void monitor(this ж<idleAwareFramer> Ꮡi) => spdystream_package.monitor⁔(Ꮡi);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error WriteFrame(this ж<idleAwareFramer> Ꮡi, spdy.Frame frame) => spdystream_package.WriteFrame⁔(Ꮡi, frame);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (spdy.Frame, error) ReadFrame(this ref idleAwareFramer i) => spdystream_package.ReadFrame⁔(ref i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void setIdleTimeout(this ж<idleAwareFramer> Ꮡi, time.Duration timeout) => spdystream_package.setIdleTimeout⁔(Ꮡi, timeout);
}
// </MethodForwarders>
