/*
Copyright 2019 The Kubernetes Authors.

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
using os = os_package;
using sync = sync_package;
using time = time_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using strategicpatch = global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using typedv1core = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using typedeventsv1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using Δrecord = global::go.k8s.io.client_go.tools.record_package;
using util = global::go.k8s.io.client_go.tools.@record.util_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using github.com.go_logr;
using global::go.k8s.io.api.events;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.kubernetes;
using global::go.k8s.io.client_go.kubernetes.typed.core;
using global::go.k8s.io.client_go.kubernetes.typed.events;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.tools.@record;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using logr = github.com.go_logr.logr_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;

partial class events_package {

internal static UntypedInt maxTriesPerEvent => 12;
internal static time.Duration finishTime => /* 6 * time.Minute */ 360000000000;
internal static time.Duration refreshTime => /* 30 * time.Minute */ 1800000000000;
internal static UntypedInt maxQueuedEvents => 1000;

internal static time.Duration defaultSleepDuration = (time.Duration)(10000000000L);

partial struct eventKey {
    internal @string eventType;
    internal @string action;
    internal @string reason;
    internal @string reportingController;
    internal @string reportingInstance;
    internal corev1.ObjectReference regarding;
    internal corev1.ObjectReference related;
}

partial struct eventBroadcasterImpl {
    /*embed*/ public ж<global::go.k8s.io.apimachinery.pkg.watch_package.Broadcaster> Broadcaster;
    internal sync.Mutex mu;
    internal map<eventKey, ж<eventsv1.Event>> eventCache;
    internal time.Duration sleepDuration;
    internal EventSink sink;
}

partial struct EventSinkImpl {
    public typedeventsv1.EventsV1Interface Interface;
}

internal static partial (ж<eventsv1.Event>, error) Create⁔(/*this*/ ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (@event.Namespace == ""u8) {
        return (default, fmt.Errorf("can't create an event with empty namespace"u8));
    }
    return e.Interface.Events(@event.Namespace).Create(ctx, Ꮡevent, new metav1.CreateOptions());
}

internal static partial (ж<eventsv1.Event>, error) Update⁔(/*this*/ ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (@event.Namespace == ""u8) {
        return (default, fmt.Errorf("can't update an event with empty namespace"u8));
    }
    return e.Interface.Events(@event.Namespace).Update(ctx, Ꮡevent, new metav1.UpdateOptions());
}

internal static partial (ж<eventsv1.Event>, error) Patch⁔(/*this*/ ref EventSinkImpl e, context.Context ctx, ж<eventsv1.Event> Ꮡevent, slice<byte> data) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    if (@event.Namespace == ""u8) {
        return (default, fmt.Errorf("can't patch an event with empty namespace"u8));
    }
    return e.Interface.Events(@event.Namespace).Patch(ctx, @event.Name, types.StrategicMergePatchType, data, new metav1.PatchOptions());
}

public static EventBroadcaster NewBroadcaster(EventSink sink) {
    return newBroadcaster(sink, defaultSleepDuration, new map<eventKey, ж<eventsv1.Event>>{});
}

internal static EventBroadcaster newBroadcaster(EventSink sink, time.Duration sleepDuration, map<eventKey, ж<eventsv1.Event>> eventCache) {
    return new eventBroadcasterImplжEventBroadcaster(Ꮡ(new eventBroadcasterImpl(
        Broadcaster: watch.NewBroadcaster(maxQueuedEvents, watch.DropIfChannelFull),
        eventCache: eventCache,
        sleepDuration: sleepDuration,
        sink: sink
    )));
}

internal static void Shutdown⁔(/*this*/ ref eventBroadcasterImpl e) {
    e.Broadcaster.Shutdown();
}

internal static void refreshExistingEventSeries⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var e = ref Ꮡe.DerefOrNull();

    e.mu.Lock();
    /* defer e.mu.Unlock() */ ᒐd1 = true;
    foreach (var (isomorphicKey, @event) in e.eventCache) {
        if (@event.Series != nil) {
            var (recordedEvent, retry) = recordEvent(ctx, e.sink, @event); if (!retry) {
                if (recordedEvent != nil) {
                    e.eventCache[isomorphicKey] = recordedEvent;
                }
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡe.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void finishSeries⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var e = ref Ꮡe.DerefOrNull();

    e.mu.Lock();
    /* defer e.mu.Unlock() */ ᒐd1 = true;
    foreach (var (isomorphicKey, @event) in e.eventCache) {
        var eventSerie = @event.Series;
        if (eventSerie != nil) {
            var evalᴛ1 = time.Now();
            var evalᴛ2 = evalᴛ1.Add(-finishTime);
            if (eventSerie.LastObservedTime.Time.Before(evalᴛ2)) {
                var (_, retry) = recordEvent(ctx, e.sink, @event); if (!retry) {
                    delete(e.eventCache, isomorphicKey);
                }
            }
        } else {
            var evalᴛ3 = time.Now();
            var evalᴛ4 = evalᴛ3.Add(-finishTime);
            if (@event.EventTime.Time.Before(evalᴛ4)) {
                delete(e.eventCache, isomorphicKey);
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡe.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static EventRecorderLogger NewRecorder⁔(/*this*/ ref eventBroadcasterImpl e, ж<runtime.Scheme> scheme, @string reportingController) {
    var (hostname, _) = os.Hostname();
    ref var reportingInstance = ref heap<@string>(reportingController + "-"u8 + hostname, out var ᏑreportingInstance);
    var evalᴛ1 = new clock.RealClock();
    var evalᴛ2 = klog.Background();
    return new recorderImplLoggerжEventRecorderLogger(Ꮡ(new recorderImplLogger(recorderImpl: Ꮡ(new recorderImpl(scheme, reportingController, reportingInstance, e.Broadcaster, new clock_RealClockᴠClock(evalᴛ1))), logger: evalᴛ2)));
}

internal static partial void recordToSink⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, context.Context ctx, ж<eventsv1.Event> @event, clock.Clock clockΔ1) {
    var eventCopy = @event.DeepCopy();
    var eventCopyʗ1 = eventCopy;
    goǃ([GoFunc("(*eventBroadcasterImpl).recordToSink.func1")] () => {
        var eventCopyʗ2 = eventCopyʗ1;
        var evToRecord = func([GoFunc("(*eventBroadcasterImpl).recordToSink.func1.1")] ж<eventsv1.Event> () => { GoFrame ᒐ = default; try {
            Ꮡe.Value.mu.Lock();
            defer(Ꮡe.Ꮡmu.Unlock, ref ᒐ);
            ref var eventKey = ref heap<eventKey>(getKey(ref (eventCopyʗ2).DerefOrNull()), out var ᏑeventKey);
            var (isomorphicEvent, isIsomorphic) = Ꮡe.Value.eventCache[eventKey, ꟷ];
            if (isIsomorphic) {
                if (isomorphicEvent.Series != nil) {
                    isomorphicEvent.Series.Count++;
                    var evalᴛ1 = clockΔ1.Now();
                    isomorphicEvent.Series.LastObservedTime = new metav1.MicroTime(Time: evalᴛ1);
                    return default;
                }
                isomorphicEvent.Series = Ꮡ(new eventsv1.EventSeries(
                    Count: 2,
                    LastObservedTime: new metav1.MicroTime(Time: clockΔ1.Now())
                ));
                return isomorphicEvent.DeepCopy();
            }
            Ꮡe.Value.eventCache[eventKey] = eventCopyʗ2;
            return eventCopyʗ2.DeepCopy();
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
        if (evToRecord != nil) {
            Ꮡe.Value.attemptRecording(ctx, evToRecord);
        }
    });
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object eventˢ = (@string)"event"u8;

internal static void attemptRecording⁔(/*this*/ ref eventBroadcasterImpl e, context.Context ctx, ж<eventsv1.Event> @event) {
    nint tries = 0;
    for (;;) {
        var (_, retry) = recordEvent(ctx, e.sink, @event); if (!retry) {
            return;
        }
        tries++;
        if (tries >= maxTriesPerEvent) {
            klog.FromContext(ctx).Error(default, "Unable to write event (retry limit exceeded!)", eventˢ, @event.OrTypedNil());
            return;
        }
        var selᴛ1 = ctx.Done();
        var selᴛ2 = time.After(wait.Jitter(e.sleepDuration, 0.25D));
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return;
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            break;
        }}
    }
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static (ж<eventsv1.Event>, bool) recordEvent(context.Context ctx, EventSink sink, ж<eventsv1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    ж<eventsv1.Event> newEvent = default;
    error err = default;
    var isEventSeries = @event.Series != nil;
    if (isEventSeries) {
        var (patch, patchBytesErr) = createPatchBytesForSeries(Ꮡevent);
        if (patchBytesErr != nil) {
            klog.FromContext(ctx).Error(patchBytesErr, "Unable to calculate diff, no merge is possible");
            return (default, false);
        }
        (newEvent, err) = sink.Patch(ctx, Ꮡevent, patch);
    }
    if (!isEventSeries || util.IsKeyNotFoundError(err)) {
        @event.ResourceVersion = "";
        (newEvent, err) = sink.Create(ctx, Ꮡevent);
    }
    if (err == nil) {
        return (newEvent, false);
    }
    switch (err.type()) {
    case ж<restclient.RequestConstructionError>: {
        klog.FromContext(ctx).Error(err, "Unable to construct event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil());
        return (default, false);
    }
    case ж<errors.StatusError>: {
        if (errors.IsAlreadyExists(err)) {
            if (isEventSeries) {
                return (default, true);
            }
            klog.FromContext(ctx).V(5).Info("Server rejected event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil(), errˢ, err);
        } else {
            klog.FromContext(ctx).Error(err, "Server rejected event (will not retry!)", eventˢ, Ꮡevent.OrTypedNil());
        }
        return (default, false);
    }
    case ж<errors.UnexpectedObjectError>: {
        break;
    }
    default: {
        break;
    }}

    klog.FromContext(ctx).Error(err, "Unable to write event (may retry after sleeping)");
    return (default, true);
}

internal static (slice<byte>, error) createPatchBytesForSeries(ж<eventsv1.Event> @event) {
    var oldEvent = @event.DeepCopy();
    oldEvent.Series = default;
    var (oldData, err) = json.Marshal(oldEvent.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    (var newData, err) = json.Marshal(@event.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    return strategicpatch.CreateTwoWayMergePatch(oldData, newData, new eventsv1.Event());
}

internal static eventKey getKey(ref eventsv1.Event @event) {
    var key = new eventKey(
        eventType: @event.Type,
        action: @event.Action,
        reason: @event.Reason,
        reportingController: @event.ReportingController,
        reportingInstance: @event.ReportingInstance,
        regarding: @event.Regarding
    );
    if (@event.Related != nil) {
        key.related = @event.Related.Value;
    }
    return key;
}

internal static Action StartStructuredLogging⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, klog.Level verbosity) {
    var logger = klog.Background().V((nint)verbosity);
    var (stopWatcher, err) = Ꮡe.StartLogging(logger);
    if (err != nil) {
        logger.Error(err, "Failed to start event watcher");
        return [GoFunc("(*eventBroadcasterImpl).StartStructuredLogging.func1")] () => {
        };
    }
    return stopWatcher;
}

internal static (Action, error) StartLogging⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, logr.Logger logger) {
        var loggerʗ1 = logger;
    return Ꮡe.startEventWatcher(logger,
        [GoFunc("(*eventBroadcasterImpl).StartLogging.func1")] (runtime.Object obj) => {
            var (@event, ok) = obj._<ж<eventsv1.Event>>(ᐧ);
            if (!ok) {
                loggerʗ1.Error(default, "unexpected type, expected eventsv1.Event");
                return;
            }
            loggerʗ1.Info("Event occurred", "object", klog.KRef(@event.Regarding.Namespace, @event.Regarding.Name), "kind", @event.Regarding.Kind, "apiVersion", @event.Regarding.APIVersion, "type", @event.Type, "reason", @event.Reason, "action", @event.Action, "note", @event.Note);
        });
}

internal static (Action, error) StartEventWatcher⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, Action<runtime.Object> eventHandler) {
    return Ꮡe.startEventWatcher(klog.Background(), eventHandler);
}

internal static partial (Action, error) startEventWatcher⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, logr.Logger logger, Action<runtime.Object> eventHandler) {
    ref var e = ref Ꮡe.DerefOrNull();

    var (watcher, err) = e.Broadcaster.Watch();
    if (err != nil) {
        return (default, err);
    }
    var loggerʗ1 = logger;
    var watcherʗ1 = watcher;
    goǃ([GoFunc("(*eventBroadcasterImpl).startEventWatcher.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), loggerʗ1, ref ᒐ);
        for (;;) {
            ref var watchEvent = ref heap<watch.Event>(out var ᏑwatchEvent);
            (watchEvent, var ok) = ᐸꟷ(watcherʗ1.ResultChan(), ꟷ);
            if (!ok) {
                return;
            }
            eventHandler(watchEvent.Object);
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    return (watcher.Stop, default);
}

internal static partial error startRecordingEvents⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) {
    var eventHandler = [GoFunc("(*eventBroadcasterImpl).startRecordingEvents.func1")] (runtime.Object obj) => {
        var (@event, ok) = obj._<ж<eventsv1.Event>>(ᐧ);
        if (!ok) {
            klog.FromContext(ctx).Error(default, "unexpected type, expected eventsv1.Event");
            return;
        }
        Ꮡe.recordToSink(ctx, @event, new clock_RealClockᴠClock(new clock.RealClock()));
    };
    var (stopWatcher, err) = Ꮡe.StartEventWatcher(eventHandler);
    if (err != nil) {
        return err;
    }
    var stopWatcherʗ1 = stopWatcher;
    goǃ([GoFunc("(*eventBroadcasterImpl).startRecordingEvents.func2")] () => {
        ᐸꟷ(ctx.Done());
        stopWatcherʗ1();
    });
    return default;
}

internal static void StartRecordingToSink⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, /*<-*/channel<EmptyStruct> stopCh) {
    var err = Ꮡe.StartRecordingToSinkWithContext(wait.ContextForChannel(stopCh));
    if (err != nil) {
        klog.Background().Error(err, "Failed to start recording to sink");
    }
}

internal static partial error StartRecordingToSinkWithContext⁔(/*this*/ ж<eventBroadcasterImpl> Ꮡe, context.Context ctx) {
    goǃ((ᴛ1, ᴛ2) => wait.UntilWithContext(ᴛ1, ᴛ2, refreshTime), ctx, Ꮡe.refreshExistingEventSeries);
    goǃ((ᴛ1, ᴛ2) => wait.UntilWithContext(ᴛ1, ᴛ2, finishTime), ctx, Ꮡe.finishSeries);
    return Ꮡe.startRecordingEvents(ctx);
}

partial struct eventBroadcasterAdapterImpl {
    internal typedv1core.EventsGetter coreClient;
    internal Δrecord.EventBroadcaster coreBroadcaster;
    internal typedeventsv1.EventsV1Interface eventsv1Client;
    internal EventBroadcaster eventsv1Broadcaster;
}

public static partial EventBroadcasterAdapter NewEventBroadcasterAdapter(clientset.Interface client) {
    return NewEventBroadcasterAdapterWithContext(context.Background(), client);
}

public static partial EventBroadcasterAdapter NewEventBroadcasterAdapterWithContext(context.Context ctx, clientset.Interface client) {
    var eventClient = Ꮡ(new eventBroadcasterAdapterImpl());
    var (_, err) = client.Discovery().ServerResourcesForGroupVersionWithContext(ctx, eventsv1.SchemeGroupVersion.String()); if (err == nil) {
        eventClient.eventsv1Client = client.EventsV1();
        eventClient.eventsv1Broadcaster = NewBroadcaster(new EventSinkImplжEventSink(Ꮡ(new EventSinkImpl(Interface: eventClient.eventsv1Client))));
    }
    eventClient.coreClient = client.CoreV1();
    eventClient.coreBroadcaster = Δrecord.NewBroadcaster(Δrecord.WithContext(ctx));
    return new eventBroadcasterAdapterImplжEventBroadcasterAdapter(eventClient);
}

internal static partial void StartRecordingToSink⁔(/*this*/ ref eventBroadcasterAdapterImpl e, /*<-*/channel<EmptyStruct> stopCh) {
    if (e.eventsv1Broadcaster != nil && e.eventsv1Client != nil) {
        e.eventsv1Broadcaster.StartRecordingToSink(stopCh);
    }
    if (e.coreBroadcaster != nil && e.coreClient != nil) {
        var evalᴛ1 = e.coreClient.Events("");
        e.coreBroadcaster.StartRecordingToSink(new v1_EventSinkImplжEventSink(Ꮡ(new typedv1core.EventSinkImpl(Interface: evalᴛ1))));
    }
}

internal static partial EventRecorderLogger NewRecorder⁔(/*this*/ ref eventBroadcasterAdapterImpl e, @string name) {
    if (e.eventsv1Broadcaster != nil && e.eventsv1Client != nil) {
        return e.eventsv1Broadcaster.NewRecorder(scheme.Scheme, name);
    }
    return new Δrecord.EventRecorderAdapterжEventRecorderLogger(Δrecord.NewEventRecorderAdapter(e.DeprecatedNewLegacyRecorder(name)));
}

internal static partial Δrecord.EventRecorderLogger DeprecatedNewLegacyRecorder⁔(/*this*/ ref eventBroadcasterAdapterImpl e, @string name) {
    return e.coreBroadcaster.NewRecorder(scheme.Scheme, new corev1.EventSource(Component: name));
}

internal static partial void Shutdown⁔(/*this*/ ref eventBroadcasterAdapterImpl e) {
    if (e.coreBroadcaster != nil) {
        e.coreBroadcaster.Shutdown();
    }
    if (e.eventsv1Broadcaster != nil) {
        e.eventsv1Broadcaster.Shutdown();
    }
}

} // end events_package
