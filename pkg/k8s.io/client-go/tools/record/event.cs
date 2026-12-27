/*
Copyright 2014 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.tools;

using context = context_package;
using fmt = fmt_package;
using rand = math.rand_package;
using time = time_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using internalevents = global::go.k8s.io.client_go.tools.@internal.events.internal_package;
using util = global::go.k8s.io.client_go.tools.@record.util_package;
using @ref = global::go.k8s.io.client_go.tools.reference_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.client_go.tools.@record;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using math;
using Δinternal = global::go.k8s.io.client_go.tools.@internal.events.internal_package;
using ꓸꓸꓸBroadcasterOption = variadic<record_package.BroadcasterOption>;
using ꓸꓸꓸany = variadic<any>;

partial class record_package {

internal static UntypedInt maxTriesPerEvent => 12;

internal static time.Duration defaultSleepDuration = (time.Duration)(10000000000L);

internal static UntypedInt maxQueuedEvents => 1000;

partial interface EventSink {
    (ж<v1.Event>, error) Create(ж<v1.Event> @event);
    (ж<v1.Event>, error) Update(ж<v1.Event> @event);
    (ж<v1.Event>, error) Patch(ж<v1.Event> oldEvent, slice<byte> data);
}

partial struct CorrelatorOptions {
    public nint LRUCacheSize;
    public nint BurstSize;
    public float32 QPS;
    public EventAggregatorKeyFunc KeyFunc;
    public EventAggregatorMessageFunc MessageFunc;
    public nint MaxEvents;
    public nint MaxIntervalInSeconds;
    public clock.PassiveClock Clock;
    public EventSpamKeyFunc SpamKeyFunc;
}

partial interface EventRecorder {
    void Event(runtime.Object @object, @string eventtype, @string reason, @string message);
    void Eventf(runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp);
    void AnnotatedEventf(runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp);
}

partial interface EventRecorderLogger :
    EventRecorder
{
    EventRecorderLogger WithLogger(logr.Logger logger);
}

partial interface EventBroadcaster {
    watch.Interface StartEventWatcher(Action<ж<v1.Event>> eventHandler);
    watch.Interface StartRecordingToSink(EventSink sink);
    watch.Interface StartLogging(Actionꓸꓸꓸ<@string, any> logf);
    watch.Interface StartStructuredLogging(klog.Level verbosity);
    EventRecorderLogger NewRecorder(ж<runtime.Scheme> scheme, v1.EventSource source);
    void Shutdown();
}

partial struct EventRecorderAdapter {
    internal EventRecorderLogger recorder;
}

internal static internalevents.EventRecorder _ᴛ1ʗ = new EventRecorderAdapterжEventRecorder(Ꮡ(new EventRecorderAdapter()));

public static ж<EventRecorderAdapter> NewEventRecorderAdapter(EventRecorderLogger recorder) {
    return Ꮡ(new EventRecorderAdapter(
        recorder: recorder
    ));
}

internal static partial void Eventf⁔(/*this*/ ref EventRecorderAdapter a, runtime.Object regarding, runtime.Object _, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    a.recorder.Eventf(regarding, eventtype, reason, note, args.ꓸꓸꓸ);
}

internal static partial void AnnotatedEventf⁔(/*this*/ ref EventRecorderAdapter a, runtime.Object regarding, runtime.Object _, map<@string, @string> annotations, @string eventtype, @string reason, @string action, @string note, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    a.recorder.AnnotatedEventf(regarding, annotations, eventtype, reason, note, args.ꓸꓸꓸ);
}

internal static partial internalevents.EventRecorderLogger WithLogger⁔(/*this*/ ref EventRecorderAdapter a, logr.Logger logger) {
    return new EventRecorderAdapterжEventRecorderLogger(Ꮡ(new EventRecorderAdapter(
        recorder: a.recorder.WithLogger(logger)
    )));
}

public static partial EventBroadcaster NewBroadcaster(params ꓸꓸꓸBroadcasterOption optsʗp) {
    var opts = optsʗp.sslice();

    ref var c = ref heap<config>(new config(
        sleepDuration: defaultSleepDuration
    ), out var Ꮡc);
    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡc);
    }
    var eventBroadcaster = Ꮡ(new eventBroadcasterImpl(
        Broadcaster: watch.NewLongQueueBroadcaster(maxQueuedEvents, watch.DropIfChannelFull),
        sleepDuration: c.sleepDuration,
        options: c.CorrelatorOptions
    ));
    var ctx = c.Context;
    if (ctx == nil) {
        ctx = context.Background();
    }
    var haveCtxCancelation = ctx.Done() != nil;

    (eventBroadcaster.cancelationCtx, var eventBroadcasterᴛ1) = context.WithCancel(ctx);
    eventBroadcaster.cancel = (eventBroadcasterᴛ1 is {} fnᴛ1 ? new Action(fnᴛ1) : null);

    if (haveCtxCancelation) {
        var eventBroadcasterʗ1 = eventBroadcaster;
        goǃ([GoFunc("NewBroadcaster.func1")] () => {
            ᐸꟷ(eventBroadcasterʗ1.cancelationCtx.Done());
            eventBroadcasterʗ1.Broadcaster.Shutdown();
        });
    }

    return new eventBroadcasterImplжEventBroadcaster(eventBroadcaster);
}

public static EventBroadcaster NewBroadcasterForTests(time.Duration sleepDuration) {
    return NewBroadcaster(WithSleepDuration(sleepDuration));
}

public static EventBroadcaster NewBroadcasterWithCorrelatorOptions(CorrelatorOptions options) {
    return NewBroadcaster(WithCorrelatorOptions(options));
}

public static BroadcasterOption WithCorrelatorOptions(CorrelatorOptions options) {
    var optionsʗ1 = options;
    return [GoFunc("WithCorrelatorOptions.func1")] (ж<config> c) => {
        c.CorrelatorOptions = optionsʗ1;
    };
}

public static BroadcasterOption WithContext(context.Context ctx) {
    return [GoFunc("WithContext.func1")] (ж<config> c) => {
        c.Context = ctx;
    };
}

public static BroadcasterOption WithSleepDuration(time.Duration sleepDuration) {
    return [GoFunc("WithSleepDuration.func1")] (ж<config> c) => {
        c.sleepDuration = sleepDuration;
    };
}

public delegate void BroadcasterOption(ж<config> _);

public partial struct config {
    /*embed*/ public CorrelatorOptions CorrelatorOptions;
    /*embed*/ public context_package.Context Context;
    internal time.Duration sleepDuration;
}

partial struct eventBroadcasterImpl {
    /*embed*/ public ж<global::go.k8s.io.apimachinery.pkg.watch_package.Broadcaster> Broadcaster;
    internal time.Duration sleepDuration;
    internal CorrelatorOptions options;
    internal context.Context cancelationCtx;
    internal Action cancel;
}

internal static watch.Interface StartRecordingToSink⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, EventSink sink) {
    ref var e = ref Ꮡe.DerefOrNull();

    var eventCorrelator = NewEventCorrelatorWithOptions(e.options);
        var eventCorrelatorʗ1 = eventCorrelator;
    return Ꮡe.StartEventWatcher(
        [GoFunc("(*eventBroadcasterImpl).StartRecordingToSink.func1")] (ж<v1.Event> @event) => {
            Ꮡe.Value.recordToSink(sink, @event, eventCorrelatorʗ1);
        });
}

internal static partial void Shutdown⁔(/*this*/ ref eventBroadcasterImpl e) {
    e.Broadcaster.Shutdown();
    e.cancel();
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object eventˢ = (@string)"event"u8;

internal static void recordToSink⁔(/*this*/ ref eventBroadcasterImpl e, EventSink sink, ж<v1.Event> Ꮡevent, ж<EventCorrelator> ᏑeventCorrelator) {
    ref var @event = ref Ꮡevent.DerefOrNull();
    ref var eventCorrelator = ref ᏑeventCorrelator.DerefOrNull();

    ref var eventCopy = ref heap<v1.Event>(@event, out var ᏑeventCopy);
    Ꮡevent = ᏑeventCopy; @event = ref Ꮡevent.DerefOrNull();
    var (result, err) = eventCorrelator.EventCorrelate(Ꮡevent);
    if (err != nil) {
        utilruntime.HandleErrorWithContext(e.cancelationCtx, err, "Event correlation failed");
    }
    if (result.Skip) {
        return;
    }
    nint tries = 0;
    for (;;) {
        if (recordEvent(e.cancelationCtx, sink, result.Event, result.Patch, result.Event.Count > 1, ᏑeventCorrelator)) {
            break;
        }
        tries++;
        if (tries >= maxTriesPerEvent) {
            klog.FromContext(e.cancelationCtx).Error(default, "Unable to write event (retry limit exceeded!)", eventˢ, Ꮡevent.OrTypedNil());
            break;
        }

        var delay = e.sleepDuration;
        if (tries == 1) {
            delay = (time.Duration)(int64)((float64)delay * rand.Float64());
        }
        var selᴛ1 = e.cancelationCtx.Done();
        var selᴛ2 = time.After(delay);
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            klog.FromContext(e.cancelationCtx).Error(default, "Unable to write event (broadcaster is shut down)", eventˢ, Ꮡevent.OrTypedNil());
            return;
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            break;
        }}
    }
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static bool recordEvent(context.Context ctx, EventSink sink, ж<v1.Event> Ꮡevent, slice<byte> patch, bool updateExistingEvent, ж<EventCorrelator> ᏑeventCorrelator) {
    ref var @event = ref Ꮡevent.DerefOrNull();
    ref var eventCorrelator = ref ᏑeventCorrelator.DerefOrNull();

    ж<v1.Event> newEvent = default;
    error err = default;
    if (updateExistingEvent) {
        (newEvent, err) = sink.Patch(Ꮡevent, patch);
    }
    if (!updateExistingEvent || util.IsKeyNotFoundError(err)) {
        @event.ResourceVersion = "";
        (newEvent, err) = sink.Create(Ꮡevent);
    }
    if (err == nil) {
        eventCorrelator.UpdateState(newEvent);
        return true;
    }

    switch (err.type()) {
    case ж<restclient.RequestConstructionError>: {
        klog.FromContext(ctx).Error(err, "Unable to construct event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil());
        return true;
    }
    case ж<errors.StatusError>: {
        if (errors.IsAlreadyExists(err) || errors.HasStatusCause(err, v1.NamespaceTerminatingCause)) {
            klog.FromContext(ctx).V(5).Info("Server rejected event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil(), errˢ, err);
        } else {
            klog.FromContext(ctx).Error(err, "Server rejected event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil());
        }
        return true;
    }
    case ж<errors.UnexpectedObjectError>: {
        break;
    }
    default: {
        break;
    }}

    klog.FromContext(ctx).Error(err, "Unable to write event (may retry after sleeping)", eventˢ, Ꮡevent.OrTypedNil());
    return false;
}

internal static watch.Interface StartLogging⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, Actionꓸꓸꓸ<@string, any> logf) {
    return Ꮡe.StartEventWatcher(
        [GoFunc("(*eventBroadcasterImpl).StartLogging.func1")] (ж<v1.Event> eΔ1) => {
            logf("Event(%#v): type: '%v' reason: '%v' %v", eΔ1.InvolvedObject, eΔ1.Type, eΔ1.Reason, eΔ1.Message);
        });
}

internal static watch.Interface StartStructuredLogging⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, klog.Level verbosity) {
    ref var e = ref Ꮡe.DerefOrNull();

    ref var loggerV = ref heap<github.com.go_logr.logr_package.Logger>(klog.FromContext(e.cancelationCtx).V((nint)verbosity), out var ᏑloggerV);
        var loggerVʗ1 = loggerV;
    return Ꮡe.StartEventWatcher(
        [GoFunc("(*eventBroadcasterImpl).StartStructuredLogging.func1")] (ж<v1.Event> eΔ1) => {
            loggerVʗ1.Info("Event occurred", "object", klog.KRef(eΔ1.InvolvedObject.Namespace, eΔ1.InvolvedObject.Name), "fieldPath", eΔ1.InvolvedObject.FieldPath, "kind", eΔ1.InvolvedObject.Kind, "apiVersion", eΔ1.InvolvedObject.APIVersion, "type", eΔ1.Type, "reason", eΔ1.Reason, "message", eΔ1.Message);
        });
}

internal static partial watch.Interface StartEventWatcher⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, Action<ж<v1.Event>> eventHandler) {
    ref var e = ref Ꮡe.DerefOrNull();

    var (watcher, err) = e.Broadcaster.Watch();
    if (err != nil) {
        klog.FromContext(e.cancelationCtx).Error(err, "Unable start event watcher (will not retry!)");
        return watch.NewEmptyWatch();
    }
    var watcherʗ1 = watcher;
    goǃ([GoFunc("(*eventBroadcasterImpl).StartEventWatcher.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), Ꮡe.Value.cancelationCtx, ref ᒐ);
        for (;;) {
            var selᴛ3 = Ꮡe.Value.cancelationCtx.Done();
            var selᴛ4 = watcherʗ1.ResultChan();
            switch (select(ᐸꟷ(selᴛ3, ꓸꓸꓸ), ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
            case 0 when selᴛ3.ꟷᐳ(out _): {
                watcherʗ1.Stop();
                return;
            }
            case 1 when selᴛ4.ꟷᐳ(out var watchEventᴛ1, out var ok): {
                ref var watchEvent = ref heap(watchEventᴛ1, out var ᏑwatchEvent);
                if (!ok) {
                    return;
                }
                (var @event, ok) = watchEvent.Object._<ж<v1.Event>>(ᐧ);
                if (!ok) {
                    continue;
                }
                eventHandler(@event);
                break;
            }}
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    return watcher;
}

internal static EventRecorderLogger NewRecorder⁔(/*this*/ ref eventBroadcasterImpl e, ж<runtime.Scheme> scheme, v1.EventSource source) {
    var evalᴛ1 = new clock.RealClock();
    var evalᴛ2 = klog.Background();
    return new recorderImplLoggerжEventRecorderLogger(Ꮡ(new recorderImplLogger(recorderImpl: Ꮡ(new recorderImpl(scheme, source, e.Broadcaster, new clock_RealClockᴠPassiveClock(evalᴛ1))), logger: evalᴛ2)));
}

partial struct recorderImpl {
    internal ж<runtime.Scheme> scheme;
    internal v1.EventSource source;
    /*embed*/ public ж<global::go.k8s.io.apimachinery.pkg.watch_package.Broadcaster> Broadcaster;
    internal clock.PassiveClock clock;
}

internal static EventRecorder _ᴛ2ʗ = new recorderImplжEventRecorder(Ꮡ(new recorderImpl()));

internal static void generateEvent⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, logr.Logger logger, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string message) {
    ref var recorder = ref Ꮡrecorder.DerefOrNull();

    var (refΔ1, err) = @ref.GetReference(recorder.scheme, @object);
    if (err != nil) {
        logger.Error(err, "Could not construct reference, will not report event", "object", @object, "eventType", eventtype, "reason", reason, "message", message);
        return;
    }

    if (!util.ValidateEventType(eventtype)) {
        logger.Error(default, "Unsupported event type", "eventType", eventtype);
        return;
    }

    var @event = recorder.makeEvent(refΔ1, annotations, eventtype, reason, message);
    @event.Source = recorder.source;

    @event.ReportingInstance = recorder.source.Host;
    @event.ReportingController = recorder.source.Component;

    (var sent, err) = recorder.Broadcaster.ActionOrDrop(watch.Added, new v1.EventжObject(@event));
    if (err != nil) {
        logger.Error(err, "Unable to record event (will not retry!)");
        return;
    }
    if (!sent) {
        logger.Error(default, "Unable to record event: too many queued events, dropped event", "event", @event.OrTypedNil());
    }
}

internal static void Event⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, runtime.Object @object, @string eventtype, @string reason, @string message) {
    Ꮡrecorder.generateEvent(klog.Background(), @object, default, eventtype, reason, message);
}

internal static void Eventf⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡrecorder.Event(@object, eventtype, reason, fmt.Sprintf(messageFmt, args.ꓸꓸꓸ));
}

internal static void AnnotatedEventf⁔(/*this*/ ж<recorderImpl> Ꮡrecorder, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    Ꮡrecorder.generateEvent(klog.Background(), @object, annotations, eventtype, reason, fmt.Sprintf(messageFmt, args.ꓸꓸꓸ));
}

internal static partial ж<v1.Event> makeEvent⁔(/*this*/ ref recorderImpl recorder, ж<v1.ObjectReference> Ꮡref, map<@string, @string> annotations, @string eventtype, @string reason, @string message) {
    ref var @ref = ref Ꮡref.DerefOrNull();

    ref var t = ref heap<metav1.Time>(new metav1.Time(ΔTime: recorder.clock.Now()), out var Ꮡt);
    @string @namespace = @ref.Namespace;
    if (@namespace == ""u8) {
        @namespace = metav1.NamespaceDefault;
    }
    var evalᴛ1 = t.ΔTime.UnixNano();
    return Ꮡ(new v1.Event(
        ObjectMeta: new metav1.ObjectMeta(
            Name: util.GenerateEventName(@ref.Name, evalᴛ1),
            Namespace: @namespace,
            Annotations: annotations
        ),
        InvolvedObject: @ref,
        Reason: reason,
        Message: message,
        FirstTimestamp: t,
        LastTimestamp: t,
        Count: 1,
        Type: eventtype
    ));
}

partial struct recorderImplLogger {
    /*embed*/ internal ж<recorderImpl> recorderImpl;
    internal logr.Logger logger;
}

internal static EventRecorderLogger _ᴛ3ʗ = new recorderImplLoggerжEventRecorderLogger(Ꮡ(new recorderImplLogger()));

internal static void Event⁔(/*this*/ recorderImplLogger recorder, runtime.Object @object, @string eventtype, @string reason, @string message) {
    recorder.recorderImpl.generateEvent(recorder.logger, @object, default, eventtype, reason, message);
}

internal static void Eventf⁔(/*this*/ recorderImplLogger recorder, runtime.Object @object, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    recorder.Event(@object, eventtype, reason, fmt.Sprintf(messageFmt, args.ꓸꓸꓸ));
}

internal static void AnnotatedEventf⁔(/*this*/ recorderImplLogger recorder, runtime.Object @object, map<@string, @string> annotations, @string eventtype, @string reason, @string messageFmt, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    var evalᴛ1 = fmt.Sprintf(messageFmt, args.ꓸꓸꓸ);
    recorder.generateEvent(recorder.logger, @object, annotations, eventtype, reason, evalᴛ1);
}

internal static EventRecorderLogger WithLogger⁔(/*this*/ recorderImplLogger recorder, logr.Logger logger) {
    return new recorderImplLogger(recorderImpl: recorder.recorderImpl, logger: logger);
}

} // end record_package
