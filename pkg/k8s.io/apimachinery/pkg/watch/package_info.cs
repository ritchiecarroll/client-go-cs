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
using schema = go.k8s.io.apimachinery.pkg.runtime.schema_package;
using Δruntime = go.k8s.io.apimachinery.pkg.runtime_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.apimachinery.pkg.watch_package;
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
[assembly: GoImplement<FakeWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<MockWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<MockWatcher, Interface>]
[assembly: GoImplement<ProxyWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<RaceFreeFakeWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<Recorder, Interface>(Pointer = true)]
[assembly: GoImplement<Recorder, Interface>(Promoted = true)]
[assembly: GoImplement<Recorder, Interface>]
[assembly: GoImplement<StreamWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<broadcasterWatcher, Interface>(Pointer = true)]
[assembly: GoImplement<emptyWatch, Interface>]
[assembly: GoImplement<filteredWatch, Interface>(Pointer = true)]
[assembly: GoImplement<functionFakeRuntimeObject, go.k8s.io.apimachinery.pkg.runtime_package.Object>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Broadcaster))]
[assembly: GoFieldAccess(typeof(Recorder))]
[assembly: GoFieldAccess(typeof(broadcasterWatcher))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/watch/filter.go", "filter.cs", "ABhGgsqSAAgUgqiCqKKCgoKCpgAHFJaCgoKoooKCgqiigoKCgg==", "", "", "", "53:17")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/watch/mux.go", "mux.cs", "AC2IAYLugpKsgu6CkgAGEIKUgoKWrqKCgqTGgoKmgoKUgpyCgoKCgtyUgpQAAhCCgpKCgoKClNyCgqaClKiCgoKElIK6goKYqKKCgqTYgqyigpak2KSkAAMUgoKClKimgoKClJSCqIKCggANDoIAFCSCqoKCgg==", "129-132:1;143-153:1;167-184:1;193-201:1;257-260:1;316-319:1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/watch/streamwatcher.go", "streamwatcher.cs", "ADSCAYKoggAGHJKogqikgoTWgqTGooKCgoKCgsi0gpQAERKU5A==", "", "", "", "97:17,98:17")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/watch/watch.go", "watch.cs", "ADa0AYKCgqioggAJFpaCqIKmggAKGKKCgoKCgpSUooKCqKKCgoKClIKogqiCqIKogqiCAAkWloKmgt6igoKCgoKUlKKCgqiigoKCgpSigoKoooKCgqSktpaigoKCpKS2lqKCgoKkpLaWooKCgqSktpaigoKCpKS2AAgWloIABhCigoKCgpSWooKCqIKoggAHEpaCqII=", "", "", "86=Background/1/1/1,Deref/1/1/1")]
[assembly: GoPositionMap("k8s.io/apimachinery@v0.37.0/pkg/watch/zz_generated.deepcopy.go", "zz_generated.deepcopy.cs", "ABcyooKClKiigpSCgg==")]
// </GoSourcePositionMaps>

namespace go.k8s.io.apimachinery.pkg;

using static global::go.k8s.io.apimachinery.pkg.watch_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;

[GoPackage("watch", ImportPath = "k8s.io/apimachinery/pkg/watch")]
public static partial class watch_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    [GoBoxViews] internal partial struct broadcasterWatcher {}
    internal partial struct emptyWatch {}
    internal partial struct filteredWatch {}
    public partial interface Decoder {}
    public partial interface Interface {}
    public partial interface Reporter {}
    [GoBoxViews] public partial struct Broadcaster {}
    public partial struct Event {}
    public partial struct EventType {}
    public partial struct FakeOptions {}
    [GoBoxViews] public partial struct FakeWatcher {}
    public partial struct FullChannelBehavior {}
    [GoMemberRecord("ResultChanFunc", GoMemberFact.Descriptor, typeof(Func<global::go.golib.RecvChanᴅ<Event>>))] public partial struct MockWatcher {}
    public partial struct ProxyWatcher {}
    [GoBoxViews] public partial struct RaceFreeFakeWatcher {}
    public partial struct Recorder {}
    [GoBoxViews] public partial struct StreamWatcher {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸnet() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.net_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸptr() => builtin.initPackage(typeof(global::go.k8s.io.utils.ptr_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(watch_package.Broadcaster)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛBroadcaster;
[GoMethodHost(typeof(watch_package.Event)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛEvent;
[GoMethodHost(typeof(watch_package.FakeWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛFakeWatcher;
[GoMethodHost(typeof(watch_package.MockWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛMockWatcher;
[GoMethodHost(typeof(watch_package.ProxyWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛProxyWatcher;
[GoMethodHost(typeof(watch_package.RaceFreeFakeWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛRaceFreeFakeWatcher;
[GoMethodHost(typeof(watch_package.Recorder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛRecorder;
[GoMethodHost(typeof(watch_package.StreamWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛStreamWatcher;
[GoMethodHost(typeof(watch_package.broadcasterWatcher)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛbroadcasterWatcher;
[GoMethodHost(typeof(watch_package.emptyWatch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛemptyWatch;
[GoMethodHost(typeof(watch_package.filteredWatch)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛfilteredWatch;
[GoMethodHost(typeof(watch_package.functionFakeRuntimeObject)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class watchᴛfunctionFakeRuntimeObject;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class watchᴛBroadcaster {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void blockQueue(this ж<Broadcaster> Ꮡm, Action f) => watch_package.blockQueue⁔(Ꮡm, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Interface, error) Watch(this ж<Broadcaster> Ꮡm) => watch_package.Watch⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Interface, error) WatchWithPrefix(this ж<Broadcaster> Ꮡm, slice<Event> queuedEvents) => watch_package.WatchWithPrefix⁔(Ꮡm, queuedEvents);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void stopWatching(this ж<Broadcaster> Ꮡm, int64 id) => watch_package.stopWatching⁔(Ꮡm, id);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void closeAll(this ref Broadcaster m) => watch_package.closeAll⁔(ref m);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Action(this ж<Broadcaster> Ꮡm, EventType action, Δruntime.Object obj) => watch_package.Action⁔(Ꮡm, action, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, error) ActionOrDrop(this ж<Broadcaster> Ꮡm, EventType action, Δruntime.Object obj) => watch_package.ActionOrDrop⁔(Ꮡm, action, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Shutdown(this ж<Broadcaster> Ꮡm) => watch_package.Shutdown⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void loop(this ж<Broadcaster> Ꮡm) => watch_package.loop⁔(Ꮡm);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void distribute(this ref Broadcaster m, Event @event) => watch_package.distribute⁔(ref m, @event);
}
partial class watchᴛEvent {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void DeepCopyInto(this ref Event @in, ж<Event> Ꮡout) => watch_package.DeepCopyInto⁔(ref @in, Ꮡout);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<Event> DeepCopy(this ж<Event> Ꮡin) => watch_package.DeepCopy⁔(Ꮡin);
}
partial class watchᴛFakeWatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Stop(this ж<FakeWatcher> Ꮡf) => watch_package.Stop⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsStopped(this ж<FakeWatcher> Ꮡf) => watch_package.IsStopped⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<FakeWatcher> Ꮡf) => watch_package.Reset⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<Event> ResultChan(this ref FakeWatcher f) => watch_package.ResultChan⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ref FakeWatcher f, Δruntime.Object obj) => watch_package.Add⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Modify(this ref FakeWatcher f, Δruntime.Object obj) => watch_package.Modify⁔(ref f, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ref FakeWatcher f, Δruntime.Object lastValue) => watch_package.Delete⁔(ref f, lastValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Error(this ref FakeWatcher f, Δruntime.Object errValue) => watch_package.Error⁔(ref f, errValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Action(this ref FakeWatcher f, EventType action, Δruntime.Object obj) => watch_package.Action⁔(ref f, action, obj);
}
partial class watchᴛMockWatcher {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Stop(this MockWatcher mw) => watch_package.Stop⁔(mw);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static /*<-*/channel<Event> ResultChan(this MockWatcher mw) => watch_package.ResultChan⁔(mw);
}
partial class watchᴛProxyWatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Stop(this ж<ProxyWatcher> Ꮡpw) => watch_package.Stop⁔(Ꮡpw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool Stopping(this ж<ProxyWatcher> Ꮡpw) => watch_package.Stopping⁔(Ꮡpw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<Event> ResultChan(this ref ProxyWatcher pw) => watch_package.ResultChan⁔(ref pw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<EmptyStruct> StopChan(this ref ProxyWatcher pw) => watch_package.StopChan⁔(ref pw);
}
partial class watchᴛRaceFreeFakeWatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Stop(this ж<RaceFreeFakeWatcher> Ꮡf) => watch_package.Stop⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static bool IsStopped(this ж<RaceFreeFakeWatcher> Ꮡf) => watch_package.IsStopped⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Reset(this ж<RaceFreeFakeWatcher> Ꮡf) => watch_package.Reset⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<Event> ResultChan(this ж<RaceFreeFakeWatcher> Ꮡf) => watch_package.ResultChan⁔(Ꮡf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Add(this ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object obj) => watch_package.Add⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Modify(this ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object obj) => watch_package.Modify⁔(Ꮡf, obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Delete(this ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object lastValue) => watch_package.Delete⁔(Ꮡf, lastValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Error(this ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object errValue) => watch_package.Error⁔(Ꮡf, errValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Action(this ж<RaceFreeFakeWatcher> Ꮡf, EventType action, Δruntime.Object obj) => watch_package.Action⁔(Ꮡf, action, obj);
}
partial class watchᴛRecorder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Event, bool) record(this ж<Recorder> Ꮡr, Event @in) => watch_package.record⁔(Ꮡr, @in);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static slice<Event> Events(this ж<Recorder> Ꮡr) => watch_package.Events⁔(Ꮡr);
}
partial class watchᴛStreamWatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static /*<-*/channel<Event> ResultChan(this ref StreamWatcher sw) => watch_package.ResultChan⁔(ref sw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Stop(this ж<StreamWatcher> Ꮡsw) => watch_package.Stop⁔(Ꮡsw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void receive(this ж<StreamWatcher> Ꮡsw) => watch_package.receive⁔(Ꮡsw);
}
partial class watchᴛbroadcasterWatcher {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<Event> ResultChan(this ref broadcasterWatcher mw) => watch_package.ResultChan⁔(ref mw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this ж<broadcasterWatcher> Ꮡmw) => watch_package.Stop⁔(Ꮡmw);
}
partial class watchᴛemptyWatch {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Stop(this emptyWatch w) => watch_package.Stop⁔(w);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<Event> ResultChan(this emptyWatch w) => watch_package.ResultChan⁔(w);
}
partial class watchᴛfilteredWatch {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static /*<-*/channel<Event> ResultChan(this ref filteredWatch fw) => watch_package.ResultChan⁔(ref fw);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Stop(this ref filteredWatch fw) => watch_package.Stop⁔(ref fw);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void loop(this ж<filteredWatch> Ꮡfw) => watch_package.loop⁔(Ꮡfw);
}
partial class watchᴛfunctionFakeRuntimeObject {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static schema.ObjectKind GetObjectKind(this functionFakeRuntimeObject obj) => watch_package.GetObjectKind⁔(obj);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Δruntime.Object DeepCopyObject(this functionFakeRuntimeObject obj) => watch_package.DeepCopyObject⁔(obj);
}
// </MethodForwarders>
