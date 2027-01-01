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
using internalevents = go.k8s.io.client_go.tools.@internal.events.internal_package;
using klog = go.k8s.io.klog.v2.klog_package;
using logr = go.github.com.go_logr.logr_package;
using runtime = go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = go.k8s.io.api.core.v1_package;
using watch = go.k8s.io.apimachinery.pkg.watch_package;
// </ImportedTypeAliases>

using go;
using static go.k8s.io.client_go.tools.record_package;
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
[assembly: GoImplement<EventRecorderAdapter, go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorder>(Pointer = true)]
[assembly: GoImplement<EventRecorderAdapter, go.k8s.io.client_go.tools.@internal.events.internal_package.EventRecorderLogger>(Pointer = true)]
[assembly: GoImplement<FakeRecorder, EventRecorder>(Pointer = true)]
[assembly: GoImplement<FakeRecorder, EventRecorderLogger>(Pointer = true)]
[assembly: GoImplement<config, context_package.Context>(Promoted = true)]
[assembly: GoImplement<eventBroadcasterImpl, EventBroadcaster>(Pointer = true)]
[assembly: GoImplement<go.k8s.io.utils.clock_package.RealClock, go.k8s.io.utils.clock_package.PassiveClock>]
[assembly: GoImplement<recorderImpl, EventRecorder>(Pointer = true)]
[assembly: GoImplement<recorderImplLogger, EventRecorderLogger>(Pointer = true)]
[assembly: GoImplement<recorderImplLogger, EventRecorderLogger>]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(EventCorrelateResult))]
[assembly: GoFieldAccess(typeof(config))]
[assembly: GoFieldAccess(typeof(eventBroadcasterImpl))]
[assembly: GoFieldAccess(typeof(go.k8s.io.api.core.v1_package.Event))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/record/event.go", "event.cs", "AGHIApiCzKKopKaCzKKmgpTKgoKelKSOkoK4poKmgqaCkr6CgriCggATLqKCpLiCgta2goKCgpSClIKCgpSCgoKqgoKUtIIAChSygoKCloSClISCqpaCpIKUlAAIDoKqgpQAAxCigqS8ooKIgpSSgoK0grSClIKGlMioggALFJSigoKCpoKCpoKUgp6CgoKUgriCpqKmoqaigoKClAAVKpSCpqKmoraC", "224-227:1;242-244:1;251-253:1;257-259:1;284-286:1;382-384:1;394-396:1;410-430:1", "", "119=WithLogger/1/1/1;133=NewLongQueueBroadcaster/1/1/1;429=UnixNano/1/1/2,GenerateEventName/1/1/2", "334:21")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/record/events_cache.go", "events_cache.cs", "AC1oggAPIqIAGE6CAAwigpaWgoKogqiWlAAEGKIAESiiAAw2hAAOOLKChISWgoKCgqyCgoKogoKWgqiYABAcAA80gqiymIKUgpaWhIKCgpSCgoKUgoKoAAcSqLKCgoQABxKWgoKCgoKmAA5SgoKCAA0cgoLcAAwcgoKUgpSClIKUgpSClIKUgpSClKiCgpSCgoKUqoI=", "", "", "92=New/1/1/1;166=New/1/1/1;213=UnixNano/1/1/2,Sprintf/1/1/2,Invoke/1/1/9;334=NewEventAggregator/1/1/2,newEventLogger/1/1/10;356=NewEventAggregator/1/1/2,newEventLogger/1/1/9")]
[assembly: GoPositionMap("k8s.io/client-go@v0.37.0/tools/record/fake.go", "fake.cs", "ACNGlIKClMyCgpS4ooLqgqaipqKmgqqC", "", "", "42=GetObjectKind/1/2/1,GroupVersionKind/1/2/1,GetObjectKind/2/2/2,GroupVersionKind/2/2/2,GroupVersion/1/1/2;59=objectString/1/1/1,annotationsString/1/1/1")]
// </GoSourcePositionMaps>

namespace go.k8s.io.client_go.tools;

using static global::go.k8s.io.client_go.tools.record_package;
using internalevents = global::go.k8s.io.client_go.tools.@internal.events.internal_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using logr = global::go.github.com.go_logr.logr_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("record", ImportPath = "k8s.io/client-go/tools/record")]
public static partial class record_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct aggregateRecord {}
    internal partial struct eventBroadcasterImpl {}
    internal partial struct eventLog {}
    [GoBoxViews] internal partial struct eventLogger {}
    internal partial struct recorderImpl {}
    internal partial struct recorderImplLogger {}
    internal partial struct spamRecord {}
    public partial interface EventBroadcaster {}
    public partial interface EventRecorder {}
    public partial interface EventRecorderLogger {}
    public partial interface EventSink {}
    public partial struct CorrelatorOptions {}
    [GoBoxViews] public partial struct EventAggregator {}
    public partial struct EventCorrelateResult {}
    public partial struct EventCorrelator {}
    public partial struct EventRecorderAdapter {}
    public partial struct EventSourceObjectSpamFilter {}
    public partial struct FakeRecorder {}
    public partial struct config {}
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
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapisꓸmetaꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸapiꓸerrors() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.api.errors_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸruntime() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸsets() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.sets_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸutilꓸstrategicpatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapimachineryꓸpkgꓸwatch() => builtin.initPackage(typeof(global::go.k8s.io.apimachinery.pkg.watch_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸapiꓸcoreꓸv1() => builtin.initPackage(typeof(global::go.k8s.io.api.core.v1_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸrest() => builtin.initPackage(typeof(global::go.k8s.io.client_go.rest_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸinternalꓸevents() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.@internal.events.internal_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸrecordꓸutil() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.@record.util_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸtoolsꓸreference() => builtin.initPackage(typeof(global::go.k8s.io.client_go.tools.reference_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸclient_goꓸutilꓸflowcontrol() => builtin.initPackage(typeof(global::go.k8s.io.client_go.util.flowcontrol_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸklogꓸv2() => builtin.initPackage(typeof(global::go.k8s.io.klog.v2.klog_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸclock() => builtin.initPackage(typeof(global::go.k8s.io.utils.clock_package));
    [GoInit] internal static void initᴛᴛimportꓸk8s_ioꓸutilsꓸlru() => builtin.initPackage(typeof(global::go.k8s.io.utils.lru_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸrand() => builtin.initPackage(typeof(math.rand_package));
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
[GoMethodHost(typeof(record_package.EventAggregator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛEventAggregator;
[GoMethodHost(typeof(record_package.EventCorrelator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛEventCorrelator;
[GoMethodHost(typeof(record_package.EventRecorderAdapter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛEventRecorderAdapter;
[GoMethodHost(typeof(record_package.EventSourceObjectSpamFilter)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛEventSourceObjectSpamFilter;
[GoMethodHost(typeof(record_package.FakeRecorder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛFakeRecorder;
[GoMethodHost(typeof(record_package.eventBroadcasterImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛeventBroadcasterImpl;
[GoMethodHost(typeof(record_package.eventLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛeventLogger;
[GoMethodHost(typeof(record_package.recorderImpl)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛrecorderImpl;
[GoMethodHost(typeof(record_package.recorderImplLogger)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class recordᴛrecorderImplLogger;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class recordᴛEventAggregator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (ж<v1.Event>, @string) EventAggregate(this ж<EventAggregator> Ꮡe, ж<v1.Event> ᏑnewEvent) => record_package.EventAggregate⁔(Ꮡe, ᏑnewEvent);
}
partial class recordᴛEventCorrelator {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static (ж<EventCorrelateResult>, error) EventCorrelate(this ref EventCorrelator c, ж<v1.Event> ᏑnewEvent) => record_package.EventCorrelate⁔(ref c, ᏑnewEvent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void UpdateState(this ref EventCorrelator c, ж<v1.Event> Ꮡevent) => record_package.UpdateState⁔(ref c, Ꮡevent);
}
partial class recordᴛEventRecorderAdapter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void Eventf(this ref EventRecorderAdapter a, runtime.Object regarding, runtime.Object _, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => record_package.Eventf⁔(ref a, regarding, _, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static void AnnotatedEventf(this ref EventRecorderAdapter a, runtime.Object regarding, runtime.Object _, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) => record_package.AnnotatedEventf⁔(ref a, regarding, _, annotations, eventtype, reason, action, note, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static internalevents.EventRecorderLogger WithLogger(this ref EventRecorderAdapter a, logr.Logger logger) => record_package.WithLogger⁔(ref a, logger);
}
partial class recordᴛEventSourceObjectSpamFilter {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] public static bool Filter(this ref EventSourceObjectSpamFilter f, ж<v1.Event> Ꮡevent) => record_package.Filter⁔(ref f, Ꮡevent);
}
partial class recordᴛFakeRecorder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void writeEvent(this ref FakeRecorder f, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.writeEvent⁔(ref f, @object, annotations, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Event(this ref FakeRecorder f, runtime.Object @object, @string eventtype, @string reason, @string message) => record_package.Event⁔(ref f, @object, eventtype, reason, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Eventf(this ref FakeRecorder f, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.Eventf⁔(ref f, @object, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void AnnotatedEventf(this ref FakeRecorder f, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.AnnotatedEventf⁔(ref f, @object, annotations, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static EventRecorderLogger WithLogger(this ж<FakeRecorder> Ꮡf, logr.Logger logger) => record_package.WithLogger⁔(Ꮡf, logger);
}
partial class recordᴛeventBroadcasterImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static watch.Interface StartRecordingToSink(this ж<eventBroadcasterImpl> Ꮡe, EventSink sink) => record_package.StartRecordingToSink⁔(Ꮡe, sink);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static void Shutdown(this ref eventBroadcasterImpl e) => record_package.Shutdown⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void recordToSink(this ref eventBroadcasterImpl e, EventSink sink, ж<v1.Event> Ꮡevent, ж<EventCorrelator> ᏑeventCorrelator) => record_package.recordToSink⁔(ref e, sink, Ꮡevent, ᏑeventCorrelator);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static watch.Interface StartLogging(this ж<eventBroadcasterImpl> Ꮡe, Actionꓸꓸꓸ<@string, any> logf) => record_package.StartLogging⁔(Ꮡe, logf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static watch.Interface StartStructuredLogging(this ж<eventBroadcasterImpl> Ꮡe, klog.Level verbosity) => record_package.StartStructuredLogging⁔(Ꮡe, verbosity);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static watch.Interface StartEventWatcher(this ж<eventBroadcasterImpl> Ꮡe, Action<ж<v1.Event>> eventHandler) => record_package.StartEventWatcher⁔(Ꮡe, eventHandler);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventRecorderLogger NewRecorder(this ref eventBroadcasterImpl e, ж<runtime.Scheme> Ꮡscheme, v1.EventSource source) => record_package.NewRecorder⁔(ref e, Ꮡscheme, source);
}
partial class recordᴛeventLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<v1.Event>, slice<byte>, error) eventObserve(this ж<eventLogger> Ꮡe, ж<v1.Event> ᏑnewEvent, @string key) => record_package.eventObserve⁔(Ꮡe, ᏑnewEvent, key);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void updateState(this ж<eventLogger> Ꮡe, ж<v1.Event> Ꮡevent) => record_package.updateState⁔(Ꮡe, Ꮡevent);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static eventLog lastEventObservationFromCache(this ref eventLogger e, @string key) => record_package.lastEventObservationFromCache⁔(ref e, key);
}
partial class recordᴛrecorderImpl {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void generateEvent(this ж<recorderImpl> Ꮡrecorder, logr.Logger logger, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string message) => record_package.generateEvent⁔(Ꮡrecorder, logger, @object, annotations, eventtype, reason, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Event(this ж<recorderImpl> Ꮡrecorder, runtime.Object @object, @string eventtype, @string reason, @string message) => record_package.Event⁔(Ꮡrecorder, @object, eventtype, reason, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Eventf(this ж<recorderImpl> Ꮡrecorder, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.Eventf⁔(Ꮡrecorder, @object, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AnnotatedEventf(this ж<recorderImpl> Ꮡrecorder, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.AnnotatedEventf⁔(Ꮡrecorder, @object, annotations, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static ж<v1.Event> makeEvent(this ref recorderImpl recorder, ж<v1.ObjectReference> Ꮡref, map<@string, @string> annotations, @string eventtype, @string reason, @string message) => record_package.makeEvent⁔(ref recorder, Ꮡref, annotations, eventtype, reason, message);
}
partial class recordᴛrecorderImplLogger {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Event(this recorderImplLogger recorder, runtime.Object @object, @string eventtype, @string reason, @string message) => record_package.Event⁔(recorder, @object, eventtype, reason, message);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Eventf(this recorderImplLogger recorder, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.Eventf⁔(recorder, @object, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void AnnotatedEventf(this recorderImplLogger recorder, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) => record_package.AnnotatedEventf⁔(recorder, @object, annotations, eventtype, reason, messageFmt, argsʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static EventRecorderLogger WithLogger(this recorderImplLogger recorder, logr.Logger logger) => record_package.WithLogger⁔(recorder, logger);
}
// </MethodForwarders>
