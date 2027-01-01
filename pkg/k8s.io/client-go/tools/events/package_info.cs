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
using clock = go.k8s.io.utils.clock_package;
using context = go.context_package;
using eventsv1 = go.k8s.io.api.events.v1_package;
using klog = go.k8s.io.klog.v2.klog_package;
using logr = go.github.com.go_logr.logr_package;
using metav1 = go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = go.k8s.io.api.core.v1_package;
using Δrecord = go.k8s.io.client_go.tools.record_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.events_package;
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
[assembly: GoTypeAlias("AnnotatedEventRecorder", "go.k8s.io.client_go.tools.@internal.events.internal_package.AnnotatedEventRecorder")]
[assembly: GoTypeAlias("EventRecorder", "go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorder")]
[assembly: GoTypeAlias("EventRecorderLogger", "go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorderLogger")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<EventSinkImpl, EventSink>(Pointer = true)]
[assembly: GoImplement<FakeRecorder, go.k8s.io.client_go.tools.@internal.events.internal_package.AnnotatedEventRecorder>(Pointer = true)]
[assembly: GoImplement<FakeRecorder, go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorderLogger>(Pointer = true)]
[assembly: GoImplement<eventBroadcasterAdapterImpl, EventBroadcasterAdapter>(Pointer = true)]
[assembly: GoImplement<eventBroadcasterImpl, EventBroadcaster>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.client_go.kubernetes.typed.core.v1_package.EventSinkImpl, go.k8s.io.client_go.tools.record_package.EventSink>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.Clock>]
[assembly: GoImplement<recorderImpl, go.k8s.io.client_go.tools.@internal.events.internal_package.AnnotatedEventRecorder>(Pointer = true)]
[assembly: GoImplement<recorderImpl, go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorder>(Pointer = true)]
[assembly: GoImplement<recorderImplLogger, go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorderLogger>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(eventBroadcasterAdapterImpl))]
[assembly: GoFieldAccess(typeof(eventBroadcasterImpl))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.events.v1_package.Event))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.events.v1_package.EventSeries))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/events/event_broadcaster.go", "event_broadcaster.cs", "AF2oAaKClKiigpSoooKUqIKoggAHEIKopIKCgoKCgsqapIKCgoKCooKmsraWgoKCxoSCkpKCgoKCgoKCkpS8lIaUhAAHEIKCgoKUgoKCmrQACgyigoKCgoKCgpSWhIKUgpiWgqSMgpSUlAAIDoKmgoKCgoKUgoKUpoIABxCClAACEIKCgoKCpKyCpIKCgpS8gqaigoKUooKCkoKUpqaCgoKCgpSUgoKUkoKUqoKCgrqCgoIACRyCqoKCgoKagoKogoKUgsiCgpSmgqaCgpSC", "173-205:1;174-197:1.1;322-322:1;332-339:1;353-362:1;367-374:1;379-382:2", "", "126=NewBroadcaster/1/1/1;191=Invoke/1/1/23;204=Now/1/1/2", "363:21,405:21,406:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/events/event_recorder.go", "event_recorder.cs", "ADFWgpSipqIABxCUsqaypoLWsoKCgoKCpoKCgoKmgoKUgpKCgqaigoKClA==", "94-97:1", "", "132=UnixNano/1/1/2,GenerateEventName/1/1/2", "119:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/events/fake.go", "fake.cs", "ACNEgpaiqKKmgqqigoKClryCgoKUqoKCgoKCzKqC", "", "", "61=objectString/1/2/1,objectString/2/2/1,annotationsString/1/1/1;80=GroupVersion/1/1/2")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/events/helper.go", "helper.cs", "AB48AAUQgpSClJSCpoKmgoKmgqY=")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.events_package;
using clock = global::go.k8s.io.utils.clock_package;
using context = global::go.context_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using logr = global::go.github.com.go_logr.logr_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using Δrecord = global::go.k8s.io.client_go.tools.record_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("events", ImportPath = "k8s.io/client-go/tools/events")]
public static partial class events_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct eventBroadcasterAdapterImpl {}
    [GoBoxViews] internal partial struct eventBroadcasterImpl {}
    internal partial struct eventKey {}
    internal partial struct recorderImpl {}
    internal partial struct recorderImplLogger {}
    public partial interface EventBroadcaster {}
    public partial interface EventBroadcasterAdapter {}
    public partial interface EventSink {}
    public partial struct EventSinkImpl {}
    public partial struct FakeRecorder {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸfields() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.fields_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntimeꓸschema() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime.schema_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸjson() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.json_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸstrategicpatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸwait() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.wait_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸeventsꓸv1beta1() => builtin.initPackage(typeof(global::go.k8s.io.api.events.v1beta1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetes() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸscheme() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.scheme_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸkubernetesꓸtypedꓸeventsꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.client_go.kubernetes.typed.events.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸinternalꓸevents() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.@internal.events.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸrecord() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.record_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸrecordꓸutil() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.@record.util_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸreference() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.reference_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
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
[GoMethodHost(typeof(events_package.EventSinkImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛEventSinkImpl;
[GoMethodHost(typeof(events_package.FakeRecorder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛFakeRecorder;
[GoMethodHost(typeof(events_package.eventBroadcasterAdapterImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛeventBroadcasterAdapterImpl;
[GoMethodHost(typeof(events_package.eventBroadcasterImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛeventBroadcasterImpl;
[GoMethodHost(typeof(events_package.recorderImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛrecorderImpl;
[GoMethodHost(typeof(events_package.recorderImplLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class eventsᴛrecorderImplLogger;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class eventsᴛEventSinkImpl {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<eventsv1.Event>, error) Create(this ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent) => events_package.Create⁔(ref e, ctx, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<eventsv1.Event>, error) Update(this ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent) => events_package.Update⁔(ref e, ctx, Ꮡevent);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<eventsv1.Event>, error) Patch(this ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent, slice<byte> data) => events_package.Patch⁔(ref e, ctx, Ꮡevent, data);
}
partial class eventsᴛFakeRecorder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Eventf(this ref FakeRecorder f, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.Eventf⁔(ref f, regarding, related, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AnnotatedEventf(this ref FakeRecorder f, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.AnnotatedEventf⁔(ref f, regarding, related, annotations, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EventRecorderLogger WithLogger(this ж<FakeRecorder> Ꮡf, logr.Logger logger) => events_package.WithLogger⁔(Ꮡf, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeEvent(this ref FakeRecorder f, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.writeEvent⁔(ref f, regarding, related, annotations, eventtype, reason, action, note, argsʗp);
}
partial class eventsᴛeventBroadcasterAdapterImpl {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void StartRecordingToSink(this ref eventBroadcasterAdapterImpl e, /*<-*/channel<EmptyStruct> stopCh) => events_package.StartRecordingToSink⁔(ref e, stopCh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static EventRecorderLogger NewRecorder(this ref eventBroadcasterAdapterImpl e, @string name) => events_package.NewRecorder⁔(ref e, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static Δrecord.EventRecorderLogger DeprecatedNewLegacyRecorder(this ref eventBroadcasterAdapterImpl e, @string name) => events_package.DeprecatedNewLegacyRecorder⁔(ref e, name);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Shutdown(this ref eventBroadcasterAdapterImpl e) => events_package.Shutdown⁔(ref e);
}
partial class eventsᴛeventBroadcasterImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Shutdown(this ref eventBroadcasterImpl e) => events_package.Shutdown⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void refreshExistingEventSeries(this ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) => events_package.refreshExistingEventSeries⁔(Ꮡe, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void finishSeries(this ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) => events_package.finishSeries⁔(Ꮡe, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventRecorderLogger NewRecorder(this ref eventBroadcasterImpl e, ж<runtime.Scheme> Ꮡscheme, @string reportingController) => events_package.NewRecorder⁔(ref e, Ꮡscheme, reportingController);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void recordToSink(this ж<eventBroadcasterImpl> Ꮡe, context.Context ctx, ж<eventsv1.Event> Ꮡevent, clock.Clock clockΔ1) => events_package.recordToSink⁔(Ꮡe, ctx, Ꮡevent, clockΔ1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void attemptRecording(this ref eventBroadcasterImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent) => events_package.attemptRecording⁔(ref e, ctx, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static Action StartStructuredLogging(this ж<eventBroadcasterImpl> Ꮡe, klog.Level verbosity) => events_package.StartStructuredLogging⁔(Ꮡe, verbosity);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Action, error) StartLogging(this ж<eventBroadcasterImpl> Ꮡe, logr.Logger logger) => events_package.StartLogging⁔(Ꮡe, logger);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (Action, error) StartEventWatcher(this ж<eventBroadcasterImpl> Ꮡe, Action<runtime.Object> eventHandler) => events_package.StartEventWatcher⁔(Ꮡe, eventHandler);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (Action, error) startEventWatcher(this ж<eventBroadcasterImpl> Ꮡe, logr.Logger logger, Action<runtime.Object> eventHandler) => events_package.startEventWatcher⁔(Ꮡe, logger, eventHandler);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error startRecordingEvents(this ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) => events_package.startRecordingEvents⁔(Ꮡe, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void StartRecordingToSink(this ж<eventBroadcasterImpl> Ꮡe, /*<-*/channel<EmptyStruct> stopCh) => events_package.StartRecordingToSink⁔(Ꮡe, stopCh);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static error StartRecordingToSinkWithContext(this ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) => events_package.StartRecordingToSinkWithContext⁔(Ꮡe, ctx);
}
partial class eventsᴛrecorderImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Eventf(this ж<recorderImpl> Ꮡrecorder, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.Eventf⁔(Ꮡrecorder, regarding, related, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AnnotatedEventf(this ж<recorderImpl> Ꮡrecorder, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.AnnotatedEventf⁔(Ꮡrecorder, regarding, related, annotations, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void eventf(this ж<recorderImpl> Ꮡrecorder, logr.Logger logger, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.eventf⁔(Ꮡrecorder, logger, regarding, related, annotations, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<eventsv1.Event> makeEvent(this ref recorderImpl recorder, ж<v1.ObjectReference> ᏑrefRegarding, ж<v1.ObjectReference> ᏑrefRelated, metav1.MicroTime timestamp, map<@string, @string> annotations, @string eventtype, @string reason, @string message, @string reportingController, @string reportingInstance, @string action) => events_package.makeEvent⁔(ref recorder, ᏑrefRegarding, ᏑrefRelated, timestamp, annotations, eventtype, reason, message, reportingController, reportingInstance, action);
}
partial class eventsᴛrecorderImplLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Eventf(this ж<recorderImplLogger> Ꮡrecorder, runtime.Object regarding, runtime.Object related, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.Eventf⁔(Ꮡrecorder, regarding, related, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AnnotatedEventf(this ж<recorderImplLogger> Ꮡrecorder, runtime.Object regarding, runtime.Object related, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => events_package.AnnotatedEventf⁔(Ꮡrecorder, regarding, related, annotations, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventRecorderLogger WithLogger(this ref recorderImplLogger recorder, logr.Logger logger) => events_package.WithLogger⁔(ref recorder, logger);
}
// </MethodForwarders>
