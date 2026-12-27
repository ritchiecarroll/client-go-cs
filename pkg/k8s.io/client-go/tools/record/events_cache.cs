/*
Copyright 2015 The Kubernetes Authors.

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

using json = encoding.json_package;
using fmt = fmt_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using strategicpatch = global::go.k8s.io.apimachinery.pkg.util.strategicpatch_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using clock = global::go.k8s.io.utils.clock_package;
using lru = global::go.k8s.io.utils.lru_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.utils;
using golang_lru = global::go.k8s.io.utils.@internal.third_party.forked.golang.golang_lru.golang_lru_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;

partial class record_package {

internal static UntypedInt maxLruCacheEntries => 4096;
internal static UntypedInt defaultAggregateMaxEvents => 10;
internal static UntypedInt defaultAggregateIntervalInSeconds => 600;
internal static UntypedInt defaultSpamBurst => 25;
internal static UntypedFloat defaultSpamQPS => /* 1. / 300. */ 0.0033333333333333335;

internal static @string getEventKey(ref v1.Event @event) {
    return strings.Join([
        @event.Source.Component,
        @event.Source.Host,
        @event.InvolvedObject.Kind,
        @event.InvolvedObject.Namespace,
        @event.InvolvedObject.Name,
        @event.InvolvedObject.FieldPath,
        (@string)@event.InvolvedObject.UID,
        @event.InvolvedObject.APIVersion,
        @event.Type,
        @event.Reason,
        @event.Message
    ],
        "");
}

internal static @string getSpamKey(ж<v1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    return strings.Join([
        @event.Source.Component,
        @event.Source.Host,
        @event.InvolvedObject.Kind,
        @event.InvolvedObject.Namespace,
        @event.InvolvedObject.Name,
        (@string)@event.InvolvedObject.UID,
        @event.InvolvedObject.APIVersion,
        @event.Type
    ],
        "");
}

public delegate @string EventSpamKeyFunc(ж<v1.Event> @event);

public delegate bool EventFilterFunc(ж<v1.Event> @event);

partial struct EventSourceObjectSpamFilter {
    internal ж<lru.Cache> cache;
    internal nint burst;
    internal float32 qps;
    internal clock.PassiveClock clock;
    internal EventSpamKeyFunc spamKeyFunc;
}

public static ж<EventSourceObjectSpamFilter> NewEventSourceObjectSpamFilter(nint lruCacheSize, nint burst, float32 qps, clock.PassiveClock clockΔ1, EventSpamKeyFunc spamKeyFunc) {
    return Ꮡ(new EventSourceObjectSpamFilter(
        cache: lru.New(lruCacheSize),
        burst: burst,
        qps: qps,
        clock: clockΔ1,
        spamKeyFunc: spamKeyFunc
    ));
}

partial struct spamRecord {
    internal flowcontrol.PassiveRateLimiter rateLimiter;
}

internal static partial bool Filter⁔(/*this*/ ref EventSourceObjectSpamFilter f, ж<v1.Event> @event) {
    spamRecord record = default;

    @string eventKey = f.spamKeyFunc(@event);

    var (value, found) = f.cache.Get(eventKey);
    if (found) {
        record = value._<spamRecord>();
    }

    if (record.rateLimiter == nil) {
        record.rateLimiter = flowcontrol.NewTokenBucketPassiveRateLimiterWithClock(f.qps, f.burst, f.clock);
    }

    var filter = !record.rateLimiter.TryAccept();

    f.cache.Add(eventKey, record);

    return filter;
}

public delegate (@string aggregateKey, @string localKey) EventAggregatorKeyFunc(ж<v1.Event> @event);

public static (@string, @string) EventAggregatorByReasonFunc(ж<v1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    return (strings.Join([
        @event.Source.Component,
        @event.Source.Host,
        @event.InvolvedObject.Kind,
        @event.InvolvedObject.Namespace,
        @event.InvolvedObject.Name,
        (@string)@event.InvolvedObject.UID,
        @event.InvolvedObject.APIVersion,
        @event.Type,
        @event.Reason,
        @event.ReportingController,
        @event.ReportingInstance
    ],
        ""), @event.Message);
}

public delegate @string EventAggregatorMessageFunc(ж<v1.Event> @event);

public static @string EventAggregatorByReasonMessageFunc(ж<v1.Event> Ꮡevent) {
    ref var @event = ref Ꮡevent.DerefOrNull();

    return "(combined from similar events): "u8 + @event.Message;
}

partial struct EventAggregator {
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal ж<lru.Cache> cache;
    internal EventAggregatorKeyFunc keyFunc;
    internal EventAggregatorMessageFunc messageFunc;
    internal nuint maxEvents;
    internal nuint maxIntervalInSeconds;
    internal clock.PassiveClock clock;
}

public static ж<EventAggregator> NewEventAggregator(nint lruCacheSize, EventAggregatorKeyFunc keyFunc, EventAggregatorMessageFunc messageFunc, nint maxEvents, nint maxIntervalInSeconds, clock.PassiveClock clockΔ1) {
    return Ꮡ(new EventAggregator(
        cache: lru.New(lruCacheSize),
        keyFunc: keyFunc,
        messageFunc: messageFunc,
        maxEvents: (nuint)maxEvents,
        maxIntervalInSeconds: (nuint)maxIntervalInSeconds,
        clock: clockΔ1
    ));
}

partial struct aggregateRecord {
    internal sets.Set<@string> localKeys;
    internal metav1.Time lastTimestamp;
}

internal static (ж<v1.Event>, @string) EventAggregate⁔(/*this*/ ж<EventAggregator> Ꮡe, ж<v1.Event> ᏑnewEvent) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var newEvent = ref ᏑnewEvent.DerefOrNull();

    ref var now = ref heap<metav1.Time>(metav1.NewTime(e.clock.Now()), out var Ꮡnow);
    aggregateRecord record = new();
    @string eventKey = getEventKey(ref (ᏑnewEvent).DerefOrNull());
    var (aggregateKey, localKey) = e.keyFunc(ᏑnewEvent);

    Ꮡe.of(EventAggregator.ᏑRWMutex).Lock();
    /* defer e.Unlock() */ ᒐd1 = true;
    var (value, found) = e.cache.Get(aggregateKey);
    if (found) {
        record = value._<aggregateRecord>();
    }

    var maxInterval = ((time.Duration)(int64)e.maxIntervalInSeconds) * time.Second;
    var interval = now.ΔTime.Sub(record.lastTimestamp.ΔTime);
    if (interval > maxInterval) {
        record = new aggregateRecord(localKeys: sets.New<@string>());
    }

    record.localKeys.Insert(localKey);
    record.lastTimestamp = now;
    e.cache.Add(aggregateKey, record);

    if ((nuint)record.localKeys.Len() < e.maxEvents) {
        return (ᏑnewEvent, eventKey);
    }

    record.localKeys.PopAny();

    var evalᴛ1 = now.ΔTime.UnixNano();
    var evalᴛ2 = fmt.Sprintf("%v.%x"u8, newEvent.InvolvedObject.Name, evalᴛ1);
    var evalᴛ3 = e.messageFunc(ᏑnewEvent);
    var eventCopy = Ꮡ(new v1.Event(
        ObjectMeta: new metav1.ObjectMeta(
            Name: evalᴛ2,
            Namespace: newEvent.Namespace
        ),
        Count: 1,
        FirstTimestamp: now,
        InvolvedObject: newEvent.InvolvedObject,
        LastTimestamp: now,
        Message: evalᴛ3,
        Type: newEvent.Type,
        Reason: newEvent.Reason,
        Source: newEvent.Source
    ));
    return (eventCopy, aggregateKey);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡe.of(EventAggregator.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

partial struct eventLog {
    internal nuint count;
    internal metav1.Time firstTimestamp;
    internal @string name;
    internal @string resourceVersion;
}

partial struct eventLogger {
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal ж<lru.Cache> cache;
    internal clock.PassiveClock clock;
}

internal static ж<eventLogger> newEventLogger(nint lruCacheEntries, clock.PassiveClock clockΔ1) {
    return Ꮡ(new eventLogger(cache: lru.New(lruCacheEntries), clock: clockΔ1));
}

internal static (ж<v1.Event>, slice<byte>, error) eventObserve⁔(/*this*/ ж<eventLogger> Ꮡe, ж<v1.Event> ᏑnewEvent, @string key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var newEvent = ref ᏑnewEvent.DerefOrNull();

    slice<byte> patch = default;
    error err = default;
    ref var eventCopy = ref heap<v1.Event>(newEvent, out var ᏑeventCopy);
    var @event = ᏑeventCopy;

    Ꮡe.of(eventLogger.ᏑRWMutex).Lock();
    /* defer e.Unlock() */ ᒐd1 = true;

    var lastObservation = e.lastEventObservationFromCache(key);

    if (lastObservation.count > 0) {
        @event.Name = lastObservation.name;
        @event.ResourceVersion = lastObservation.resourceVersion;
        @event.FirstTimestamp = lastObservation.firstTimestamp;
        @event.Count = (int32)lastObservation.count + 1;

        var eventCopy2 = @event.Value;
        eventCopy2.Count = 0;
        eventCopy2.LastTimestamp = metav1.NewTime(time.Unix(0, 0));
        eventCopy2.Message = "";

        var (newData, _) = json.Marshal(@event.OrTypedNil());
        var (oldData, _) = json.Marshal(eventCopy2);
        (patch, err) = strategicpatch.CreateTwoWayMergePatch(oldData, newData, @event.OrTypedNil());
    }

    e.cache.Add(
        key,
        new eventLog(
            count: (nuint)@event.Count,
            firstTimestamp: @event.FirstTimestamp,
            name: @event.Name,
            resourceVersion: @event.ResourceVersion
        ));
    return (@event, patch, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡe.of(eventLogger.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void updateState⁔(/*this*/ ж<eventLogger> Ꮡe, ж<v1.Event> Ꮡevent) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var e = ref Ꮡe.DerefOrNull();
    ref var @event = ref Ꮡevent.DerefOrNull();

    @string key = getEventKey(ref (Ꮡevent).DerefOrNull());
    Ꮡe.of(eventLogger.ᏑRWMutex).Lock();
    /* defer e.Unlock() */ ᒐd1 = true;
    e.cache.Add(
        key,
        new eventLog(
            count: (nuint)@event.Count,
            firstTimestamp: @event.FirstTimestamp,
            name: @event.Name,
            resourceVersion: @event.ResourceVersion
        ));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡe.of(eventLogger.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static eventLog lastEventObservationFromCache⁔(/*this*/ ref eventLogger e, @string key) {
    var (value, ok) = e.cache.Get(key);
    if (ok) {
        var (observationValue, okΔ1) = value._<eventLog>(ᐧ);
        if (okΔ1) {
            return observationValue;
        }
    }
    return new eventLog();
}

partial struct EventCorrelator {
    internal EventFilterFunc filterFunc;
    internal ж<EventAggregator> aggregator;
    internal ж<eventLogger> logger;
}

partial struct EventCorrelateResult {
    public ж<v1.Event> Event;
    public slice<byte> Patch;
    public bool Skip;
}

public static ж<EventCorrelator> NewEventCorrelator(clock.PassiveClock clockΔ1) {
    nint cacheSize = maxLruCacheEntries;
    var spamFilter = NewEventSourceObjectSpamFilter(cacheSize, defaultSpamBurst, defaultSpamQPS, clockΔ1, new EventSpamKeyFunc(getSpamKey));
    return Ꮡ(new EventCorrelator(
        filterFunc: new EventFilterFunc(spamFilter.Filter),
        aggregator: NewEventAggregator(
            cacheSize,
            new EventAggregatorKeyFunc(EventAggregatorByReasonFunc),
            new EventAggregatorMessageFunc(EventAggregatorByReasonMessageFunc),
            defaultAggregateMaxEvents,
            defaultAggregateIntervalInSeconds,
            clockΔ1),

        logger: newEventLogger(cacheSize, clockΔ1)
    ));
}

public static ж<EventCorrelator> NewEventCorrelatorWithOptions(CorrelatorOptions options) {
    var optionsWithDefaults = populateDefaults(options);
    var spamFilter = NewEventSourceObjectSpamFilter(
        optionsWithDefaults.LRUCacheSize,
        optionsWithDefaults.BurstSize,
        optionsWithDefaults.QPS,
        optionsWithDefaults.Clock,
        optionsWithDefaults.SpamKeyFunc);
    return Ꮡ(new EventCorrelator(
        filterFunc: new EventFilterFunc(spamFilter.Filter),
        aggregator: NewEventAggregator(
            optionsWithDefaults.LRUCacheSize,
            optionsWithDefaults.KeyFunc,
            optionsWithDefaults.MessageFunc,
            optionsWithDefaults.MaxEvents,
            optionsWithDefaults.MaxIntervalInSeconds,
            optionsWithDefaults.Clock),
        logger: newEventLogger(optionsWithDefaults.LRUCacheSize, optionsWithDefaults.Clock)
    ));
}

internal static CorrelatorOptions populateDefaults(CorrelatorOptions options) {
    if (options.LRUCacheSize == 0) {
        options.LRUCacheSize = maxLruCacheEntries;
    }
    if (options.BurstSize == 0) {
        options.BurstSize = defaultSpamBurst;
    }
    if (options.QPS == 0F) {
        options.QPS = defaultSpamQPS;
    }
    if (options.KeyFunc == nil) {
        options.KeyFunc = EventAggregatorByReasonFunc;
    }
    if (options.MessageFunc == nil) {
        options.MessageFunc = EventAggregatorByReasonMessageFunc;
    }
    if (options.MaxEvents == 0) {
        options.MaxEvents = defaultAggregateMaxEvents;
    }
    if (options.MaxIntervalInSeconds == 0) {
        options.MaxIntervalInSeconds = defaultAggregateIntervalInSeconds;
    }
    if (options.Clock == nil) {
        options.Clock = new clock_RealClockᴠPassiveClock(new clock.RealClock());
    }
    if (options.SpamKeyFunc == nil) {
        options.SpamKeyFunc = getSpamKey;
    }
    return options;
}

internal static partial (ж<EventCorrelateResult>, error) EventCorrelate⁔(/*this*/ ref EventCorrelator c, ж<v1.Event> newEvent) {
    if (newEvent == nil) {
        return (default, fmt.Errorf("event is nil"u8));
    }
    var (aggregateEvent, ckey) = c.aggregator.EventAggregate(newEvent);
    var (observedEvent, patch, err) = c.logger.eventObserve(aggregateEvent, ckey);
    if (c.filterFunc(observedEvent)) {
        return (Ꮡ(new EventCorrelateResult(Skip: true)), default);
    }
    return (Ꮡ(new EventCorrelateResult(Event: observedEvent, Patch: patch)), err);
}

internal static void UpdateState⁔(/*this*/ ref EventCorrelator c, ж<v1.Event> @event) {
    c.logger.updateState(@event);
}

} // end record_package
