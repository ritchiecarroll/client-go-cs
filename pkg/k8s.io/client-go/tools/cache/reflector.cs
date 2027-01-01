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
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using rand = global::go.math.rand_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using metav1beta1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using naming = global::go.k8s.io.apimachinery.pkg.util.naming_package;
using utilnet = global::go.k8s.io.apimachinery.pkg.util.net_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using clientfeatures = global::go.k8s.io.client_go.features_package;
using pager = global::go.k8s.io.client_go.tools.pager_package;
using watchlist = global::go.k8s.io.client_go.util.watchlist_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using trace = global::go.k8s.io.utils.trace_package;
using consistencydetector = global::go.k8s.io.client_go.util.consistencydetector_package;
using features = global::go.k8s.io.client_go.features_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.math;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

internal static readonly @string defaultExpectedTypeName = "<unspecified>"u8;

internal static time.Duration defaultMinWatchTimeout = (time.Duration)(300000000000L);
internal static time.Duration defaultMaxWatchTimeout = 2 * defaultMinWatchTimeout;
internal static time.Duration defaultBackoffInit = 800 * time.Millisecond;
internal static time.Duration defaultBackoffMax = (time.Duration)(30000000000L);
internal static time.Duration defaultBackoffReset = (time.Duration)(120000000000L);
internal static float64 defaultBackoffFactor = 2.0D;
internal static float64 defaultBackoffJitter = 1.0D;

partial interface ReflectorStore {
    error Add(any obj);
    error Update(any obj);
    error Delete(any obj);
    error Replace(slice<any> _Δp0, @string _Δp1);
    error Resync();
}

partial interface ReflectorBookmarkStore {
    error Bookmark(@string resourceVersion);
}

partial interface TransformingStore :
    ReflectorStore
{
    TransformFunc Transformer();
}

partial struct Reflector {
    internal logr.Logger logger;
    internal @string name;
    internal @string typeDescription;
    internal reflect.Type expectedType;
    internal ж<schema.GroupVersionKind> expectedGVK;
    internal ReflectorStore store;
    internal ListerWatcherWithContext listerWatcher;
    internal time.Duration resyncPeriod;
    internal wait.DelayFunc delayHandler;
    internal time.Duration minWatchTimeout;
    internal time.Duration maxWatchTimeout;
    internal clock.Clock clock;
    internal bool paginatedResult;
    internal @string lastSyncResourceVersion;
    internal bool isLastSyncResourceVersionUnavailable;
    internal sync.RWMutex lastSyncResourceVersionMutex;
    internal WatchErrorHandlerWithContext watchErrorHandler;
    public int64 WatchListPageSize;
    public Func<bool> ShouldResync;
    public time.Duration MaxInternalErrorRetryDuration;
    internal bool useWatchList;
}

internal static @string Name⁔(/*this*/ ref Reflector r) {
    return r.name;
}

internal static @string TypeDescription⁔(/*this*/ ref Reflector r) {
    return r.typeDescription;
}

partial interface ResourceVersionUpdater {
    void UpdateResourceVersion(@string resourceVersion);
}

public delegate void WatchErrorHandler(ж<Reflector> r, error err);

public delegate void WatchErrorHandlerWithContext(context.Context ctx, ж<Reflector> r, error err);

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object reflectorˢ = (@string)"reflector"u8;
internal static readonly object typeˢ = (@string)"type"u8;

public static void DefaultWatchErrorHandler(context.Context ctx, ж<Reflector> Ꮡr, error err) {
    ref var r = ref Ꮡr.DerefOrNull();

    switch (ᐧ) {
    case {} when isExpiredError(err): {
        klog.FromContext(ctx).V(4).Info("Watch closed", reflectorˢ, r.name, typeˢ, r.typeDescription, errˢ, err);
        break;
    }
    case {} when AreEqual(err, io.EOF): {
        break;
    }
    case {} when AreEqual(err, io.ErrUnexpectedEOF): {
        klog.FromContext(ctx).V(1).Info("Watch closed with unexpected EOF", reflectorˢ, r.name, typeˢ, r.typeDescription, errˢ, err);
        break;
    }
    default: {
        utilruntime.HandleErrorWithContext(ctx, err, "Failed to watch", "reflector", r.name, "type", r.typeDescription);
        break;
    }}

}

public static (Indexer indexer, ж<Reflector> reflector) NewNamespaceKeyedIndexerAndReflector(ListerWatcher lw, any expectedType, time.Duration resyncPeriod) {
    Indexer indexer = default;
    ж<Reflector> reflector = default;

    indexer = NewIndexer(new KeyFunc(MetaNamespaceKeyFunc), new Indexers(new map<@string, IndexFunc>{[NamespaceIndex] = MetaNamespaceIndexFunc}));
    reflector = NewReflector(lw, expectedType, IndexerᴠReflectorStore.ᐧFrom(indexer), resyncPeriod);
    return (indexer, reflector);
}

public static partial ж<Reflector> NewReflector(ListerWatcher lw, any expectedType, ReflectorStore store, time.Duration resyncPeriod) {
    return NewReflectorWithOptions(lw, expectedType, store, new ReflectorOptions(ResyncPeriod: resyncPeriod));
}

public static partial ж<Reflector> NewNamedReflector(@string name, ListerWatcher lw, any expectedType, ReflectorStore store, time.Duration resyncPeriod) {
    return NewReflectorWithOptions(lw, expectedType, store, new ReflectorOptions(Name: name, ResyncPeriod: resyncPeriod));
}

partial struct ReflectorOptions {
    public ж<logr.Logger> Logger;
    public @string Name;
    public @string TypeDescription;
    public time.Duration ResyncPeriod;
    public time.Duration MinWatchTimeout;
    public clock.Clock Clock;
    public ж<wait.Backoff> Backoff;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object minWatchTimeoutˢ = (@string)"minWatchTimeout"u8;
internal static readonly object maxWatchTimeoutˢ = (@string)"maxWatchTimeout"u8;
internal static readonly object featureˢ = (@string)"feature"u8;

public static partial ж<Reflector> NewReflectorWithOptions(ListerWatcher lw, any expectedType, ReflectorStore store, ReflectorOptions options) {
    var reflectorClock = options.Clock;
    if (reflectorClock == nil) {
        reflectorClock = new clock_RealClockᴠClock(new clock.RealClock());
    }

    ref var minWatchTimeout = ref heap<time.Duration>(defaultMinWatchTimeout, out var ᏑminWatchTimeout);
    ref var maxWatchTimeout = ref heap<time.Duration>(defaultMaxWatchTimeout, out var ᏑmaxWatchTimeout);
    if (options.MinWatchTimeout > defaultMinWatchTimeout) {
        minWatchTimeout = options.MinWatchTimeout;
        maxWatchTimeout = 2 * minWatchTimeout;
    }
    if (maxWatchTimeout < minWatchTimeout) {
        klog.TODO().V(3).Info(
            "maxWatchTimeout was less than minWatchTimeout, overriding to minWatchTimeout. Watch timeout randomization is disabled.",
            minWatchTimeoutˢ, minWatchTimeout,
            maxWatchTimeoutˢ, maxWatchTimeout);
        maxWatchTimeout = minWatchTimeout;
    }

    var backoff = options.Backoff;
    if (backoff == nil) {
        var evalᴛ1 = math.Ceil((float64)defaultBackoffMax / (float64)defaultBackoffInit);
        backoff = Ꮡ(new wait.Backoff(
            Duration: defaultBackoffInit,
            Cap: defaultBackoffMax,
            Steps: trunc<nint>(evalᴛ1),
            Factor: defaultBackoffFactor,
            Jitter: defaultBackoffJitter
        ));
    }

    var r = Ꮡ(new Reflector(
        name: options.Name,
        resyncPeriod: options.ResyncPeriod,
        minWatchTimeout: minWatchTimeout,
        maxWatchTimeout: maxWatchTimeout,
        typeDescription: options.TypeDescription,
        listerWatcher: ToListerWatcherWithContext(lw),
        store: store,
        delayHandler: backoff.DelayWithReset(reflectorClock, defaultBackoffReset),
        clock: reflectorClock,
        watchErrorHandler: new WatchErrorHandlerWithContext(DefaultWatchErrorHandler),
        expectedType: reflect.TypeOf(expectedType)
    ));

    if (r.name == ""u8) {
        r.name = naming.GetNameFromCallsite(internalPackages.ꓸꓸꓸ);
    }

    var logger = klog.Background();
    if (options.Logger != nil) {
        logger = options.Logger.Value;
    }
    logger = klog.LoggerWithName(logger, r.name);
    r.logger = logger;

    if (r.typeDescription == ""u8) {
        r.typeDescription = getTypeDescriptionFromObject(expectedType);
    }

    if (r.expectedGVK == nil) {
        r.expectedGVK = getExpectedGVKFromObject(expectedType);
    }

    r.useWatchList = clientfeatures.FeatureGates().Enabled(clientfeatures.WatchListClient);
    if (r.useWatchList && watchlist.DoesClientNotSupportWatchListSemantics(lw)) {
        r.logger.V(2).Info(
            "The client used to build this informer/reflector doesn't support WatchList semantics. The feature will be disabled. This is expected in unit tests but not in production. For details, see the documentation of watchlist.DoesClientNotSupportWatchListSemantics().",
            featureˢ, clientfeatures.WatchListClient);
        r.useWatchList = false;
    }

    return r;
}

internal static partial @string getTypeDescriptionFromObject(any expectedType) {
    if (expectedType == nil) {
        return defaultExpectedTypeName;
    }

    @string reflectDescription = reflect.TypeOf(expectedType).String();

    var (obj, ok) = expectedType._<ж<unstructured.Unstructured>>(ᐧ);
    if (!ok) {
        return reflectDescription;
    }

    var gvk = obj.GroupVersionKind();
    if (gvk.Empty()) {
        return reflectDescription;
    }

    return gvk.String();
}

internal static ж<schema.GroupVersionKind> getExpectedGVKFromObject(any expectedType) {
    var (obj, ok) = expectedType._<ж<unstructured.Unstructured>>(ᐧ);
    if (!ok) {
        return default;
    }

    ref var gvk = ref heap<schema.GroupVersionKind>(obj.GroupVersionKind(), out var Ꮡgvk);
    if (gvk.Empty()) {
        return default;
    }

    return Ꮡgvk;
}

internal static slice<@string> internalPackages = ["client-go/tools/cache/"];

internal static void Run⁔(/*this*/ ж<Reflector> Ꮡr, /*<-*/channel<EmptyStruct> stopCh) {
    Ꮡr.RunWithContext(wait.ContextForChannel(stopCh));
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object resyncPeriodˢ = (@string)"resyncPeriod"u8;

internal static void RunWithContext⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx) {
    ref var r = ref Ꮡr.DerefOrNull();

    var logger = klog.FromContext(ctx);
    logger.V(3).Info("Starting reflector", typeˢ, r.typeDescription, resyncPeriodˢ, r.resyncPeriod, reflectorˢ, r.name);
    _ = r.delayHandler.Until(ctx, true, true, [GoFunc("(*Reflector).RunWithContext.func1")] (context.Context ctxΔ1) => {
        var err = Ꮡr.ListAndWatchWithContext(ctxΔ1); if (err != nil) {
            Ꮡr.Value.watchErrorHandler(ctxΔ1, Ꮡr, err);
        }
        return (false, default);
    });
    logger.V(3).Info("Stopping reflector", typeˢ, r.typeDescription, resyncPeriodˢ, r.resyncPeriod, reflectorˢ, r.name);
}

internal static error errorStopRequested = errors.New("stop requested");

internal static (/*<-*/channel<time.Time>, Func<bool>) resyncChan⁔(/*this*/ ref Reflector r) {
    if (r.resyncPeriod == 0) {
        return (default, [GoFunc("(*Reflector).resyncChan.func1")] () => false);
    }
    var t = r.clock.NewTimer(r.resyncPeriod);
    return (t.C(), t.Stop);
}

internal static error ListAndWatch⁔(/*this*/ ж<Reflector> Ꮡr, /*<-*/channel<EmptyStruct> stopCh) {
    return Ꮡr.ListAndWatchWithContext(wait.ContextForChannel(stopCh));
}

internal static error ListAndWatchWithContext⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var logger = klog.FromContext(ctx);
    logger.V(3).Info("Listing and watching", typeˢ, r.typeDescription, reflectorˢ, r.name);
    error err = default;
    ref var w = ref heap<watch.Interface>(out var Ꮡw);
    var fallbackToList = !r.useWatchList;

    defer([GoFunc("(*Reflector).ListAndWatchWithContext.func1")] () => {
        if (Ꮡw.ValueSlot != nil) {
            Ꮡw.ValueSlot.Stop();
        }
    }, ref ᒐ);

    if (r.useWatchList) {
        (w, err) = Ꮡr.watchList(ctx);
        if (w == nil && err == nil) {
            return default;
        }
        if (err != nil) {
            logger.V(4).Info(
                "Data couldn't be fetched in watchlist mode. Falling back to regular list. This is expected if watchlist is not supported or disabled in kube-apiserver.",
                errˢ, err);
            fallbackToList = true;
            w = default;
        }
    }

    if (fallbackToList) {
        err = Ꮡr.list(ctx);
        if (err != nil) {
            return err;
        }
    }

    logger.V(2).Info("Caches populated", typeˢ, r.typeDescription, reflectorˢ, r.name);
    return Ꮡr.watchWithResync(ctx, w);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void startResync⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx, channel<error> resyncerrc) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var logger = klog.FromContext(ctx);
    ref var cleanup = ref heap<Func<bool>>(out var Ꮡcleanup);
    (var resyncCh, cleanup) = r.resyncChan();
    defer([GoFunc("(*Reflector).startResync.func1")] () => {
        Ꮡcleanup.ValueSlot();
    }, ref ᒐ);
    for (;;) {
        var resyncChᴛ1 = resyncCh;
        var selᴛ5 = ctx.Done();
        switch (select(ᐸꟷ(resyncChᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ5, ꓸꓸꓸ))) {
        case 0 when resyncChᴛ1.ꟷᐳ(out _): {
            break;
        }
        case 1 when selᴛ5.ꟷᐳ(out _): {
            return;
        }}
        if (r.ShouldResync == nil || r.ShouldResync()) {
            logger.V(4).Info("Forcing resync", reflectorˢ, r.name);
            var err = r.store.Resync(); if (err != nil) {
                resyncerrc.ᐸꟷ(err);
                return;
            }
        }
        cleanup();
        (resyncCh, cleanup) = r.resyncChan();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static error watchWithResync⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx, watch.Interface w) { GoFrame ᒐ = default; try {
    var resyncerrc = new channel<error>(1);
    var (cancelCtx, cancel) = context.WithCancel(ctx);
    ref var wg = ref heap(new wait.Group(), out var Ꮡwg);
    var cancelʗ1 = cancel;
    defer([GoFunc("(*Reflector).watchWithResync.func1")] () => {
        cancelʗ1();
        Ꮡwg.Wait();
    }, ref ᒐ);
    var cancelCtxʗ1 = cancelCtx;
    var resyncerrcʗ1 = resyncerrc;
    Ꮡwg.Start([GoFunc("(*Reflector).watchWithResync.func2")] () => {
        Ꮡr.startResync(cancelCtxʗ1, resyncerrcʗ1);
    });
    return Ꮡr.watch(ctx, w, resyncerrc);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error watch⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx, watch.Interface w, channel<error> resyncerrc) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var stopCh = ctx.Done();
    var logger = klog.FromContext(ctx);
    error err = default;
    var retry = NewRetryWithDeadline(r.MaxInternalErrorRetryDuration, time.Minute, apierrors.IsInternalError, r.clock);
    defer([GoFunc("(*Reflector).watch.func1")] () => {
        if (w != nil) {
            w.Stop();
        }
    }, ref ᒐ);

    for (;;) {
        var stopChᴛ1 = stopCh;
        switch (builtin.trySelect(ᐸꟷ(stopChᴛ1, ꓸꓸꓸ))) {
        case 0 when stopChᴛ1.ꟷᐳ(out _): {
            return default;
        }
        default: {
            break;
        }}

        var start = r.clock.Now();

        var propagateRVFromStart = true;
        if (w == nil) {
            ref var timeoutSeconds = ref heap<int64>(trunc<int64>(r.minWatchTimeout.Seconds() + rand.Float64() * (r.maxWatchTimeout.Seconds() - r.minWatchTimeout.Seconds())), out var ᏑtimeoutSeconds);
            var options = new metav1.ListOptions(
                ResourceVersion: Ꮡr.LastSyncResourceVersion(),
                TimeoutSeconds: ᏑtimeoutSeconds,
                AllowWatchBookmarks: true
            );
            if (options.ResourceVersion == ""u8 || options.ResourceVersion == "0"u8) {
                propagateRVFromStart = false;
            }

            (w, err) = r.listerWatcher.WatchWithContext(ctx, options);
            if (err != nil) {
                {
                    var canRetry = isWatchErrorRetriable(err); if (canRetry) {
                        logger.V(4).Info("Watch failed - backing off", reflectorˢ, r.name, typeˢ, r.typeDescription, errˢ, err);
                        var stopChᴛ2 = stopCh;
                        var evalᴛ1 = r.delayHandler();
                        var selᴛ8 = r.clock.After(evalᴛ1);
                        switch (select(ᐸꟷ(stopChᴛ2, ꓸꓸꓸ), ᐸꟷ(selᴛ8, ꓸꓸꓸ))) {
                        case 0 when stopChᴛ2.ꟷᐳ(out _): {
                            return default;
                        }
                        case 1 when selᴛ8.ꟷᐳ(out _): {
                            continue;
                            break;
                        }}
                    }
                }
                return err;
            }
        }

        err = handleWatch(ctx, start, w, r.store, r.expectedType, r.expectedGVK, r.name, r.typeDescription,
            [GoFunc("(*Reflector).watch.func2")] (@string rv, bool eventReceivedBesidesAdded) => {
                if (propagateRVFromStart || eventReceivedBesidesAdded) {
                    Ꮡr.setLastSyncResourceVersion(rv);
                    var (rvu, ok) = Ꮡr.Value.store._<ResourceVersionUpdater>(ᐧ); if (ok) {
                        rvu.UpdateResourceVersion(rv);
                    }
                }
            },
            r.clock, resyncerrc);
        w = default;
        retry.After(err);
        if (err != nil) {
            if (!errors.Is(err, errorStopRequested)) {
                switch (ᐧ) {
                case {} when isExpiredError(err): {
                    logger.V(4).Info("Watch closed", reflectorˢ, r.name, typeˢ, r.typeDescription, errˢ, err);
                    break;
                }
                case {} when apierrors.IsTooManyRequests(err): {
                    logger.V(2).Info("Watch returned 429 - backing off", reflectorˢ, r.name, typeˢ, r.typeDescription);
                    var stopChᴛ3 = stopCh;
                    var evalᴛ2 = r.delayHandler();
                    var selᴛ10 = r.clock.After(evalᴛ2);
                    switch (select(ᐸꟷ(stopChᴛ3, ꓸꓸꓸ), ᐸꟷ(selᴛ10, ꓸꓸꓸ))) {
                    case 0 when stopChᴛ3.ꟷᐳ(out _): {
                        return default;
                    }
                    case 1 when selᴛ10.ꟷᐳ(out _): {
                        continue;
                        break;
                    }}
                    break;
                }
                case {} when apierrors.IsInternalError(err) && retry.ShouldRetry(): {
                    logger.V(2).Info("Retrying watch after internal error", reflectorˢ, r.name, typeˢ, r.typeDescription, errˢ, err);
                    continue;
                    break;
                }
                default: {
                    logger.Info("Warning: watch ended with error", "reflector", r.name, "type", r.typeDescription, "err", err);
                    break;
                }}

            }
            return default;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error list⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    @string resourceVersion = default;
    ref var options = ref heap<metav1.ListOptions>(new metav1.ListOptions(ResourceVersion: Ꮡr.relistResourceVersion()), out var Ꮡoptions);

    var initTrace = trace.New("Reflector ListAndWatch", new trace.Field(Key: "name", Value: r.name));
    var initTraceʗ1 = initTrace;
    defer(initTraceʗ1.LogIfLong, (time.Duration)(10000000000L), ref ᒐ);
    ref var list = ref heap<runtime.Object>(out var Ꮡlist);
    bool paginatedResult = default;
    ref var err = ref heap<error>(out var Ꮡerr);
    var listCh = new channel<EmptyStruct>(1);
    var panicCh = new channel<any>(1);
    var listChʗ1 = listCh;
    var optionsʗ1 = options;
    var panicChʗ1 = panicCh;
    goǃ([GoFunc("(*Reflector).list.func1")] () => { GoFrame ᒐ = default; try {
        var panicChʗ2 = panicChʗ1;
        defer([GoFunc("(*Reflector).list.func1.1")] () => {
            var rΔ1 = recover(); if (rΔ1 != nil) {
                panicChʗ2.ᐸꟷ(rΔ1);
            }
        }, ref ᒐ);
        var pagerΔ1 = pager.New(pager.SimplePageFunc([GoFunc("(*Reflector).list.func1.2")] (metav1.ListOptions opts) => Ꮡr.Value.listerWatcher.ListWithContext(ctx, opts)));
        switch (ᐧ) {
        case {} when Ꮡr.Value.WatchListPageSize is not 0: {
            pagerΔ1.PageSize = Ꮡr.Value.WatchListPageSize;
            break;
        }
        case {} when Ꮡr.Value.paginatedResult: {
            break;
        }
        case {} when optionsʗ1.ResourceVersion != ""u8 && optionsʗ1.ResourceVersion != "0"u8: {
            pagerΔ1.PageSize = 0;
            break;
        }}

        (Ꮡlist.ValueSlot, paginatedResult, Ꮡerr.ValueSlot) = pagerΔ1.ListWithAlloc(context.Background(), optionsʗ1);
        if (isExpiredError(Ꮡerr.ValueSlot) || isTooLargeResourceVersionError(Ꮡerr.ValueSlot)) {
            Ꮡr.setIsLastSyncResourceVersionUnavailable(true);
            (Ꮡlist.ValueSlot, paginatedResult, Ꮡerr.ValueSlot) = pagerΔ1.ListWithAlloc(context.Background(), new metav1.ListOptions(ResourceVersion: Ꮡr.relistResourceVersion()));
        }
        if (Ꮡerr.ValueSlot == nil) {
            ref var unsupportedListGVK = ref heap<schema.GroupVersionKind>(out var ᏑunsupportedListGVK);
            (var unsupportedList, unsupportedListGVK) = isUnsupportedTableListObject(Ꮡlist.ValueSlot); if (unsupportedList) {
                Ꮡerr.ValueSlot = fmt.Errorf("unsupported list gvk: %v, type: %v"u8, unsupportedListGVK, Ꮡr.Value.typeDescription);
            }
        }
        close(listChʗ1);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    var selᴛ11 = ctx.Done();
    var panicChᴛ1 = panicCh;
    var listChᴛ1 = listCh;
    switch (select(ᐸꟷ(selᴛ11, ꓸꓸꓸ), ᐸꟷ(panicChᴛ1, ꓸꓸꓸ), ᐸꟷ(listChᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ11.ꟷᐳ(out _): {
        return default;
    }
    case 1 when panicChᴛ1.ꟷᐳ(out var rΔ2): {
        throw panic(rΔ2);
        break;
    }
    case 2 when listChᴛ1.ꟷᐳ(out _): {
        break;
    }}

    var evalᴛ1 = meta.LenList(list);
    initTrace.Step("Objects listed", new trace.Field(Key: "error", Value: err), new trace.Field(Key: "count", Value: evalᴛ1));
    if (err != nil) {
        return fmt.Errorf("failed to list %v: %w"u8, r.typeDescription, err);
    }

    if (options.ResourceVersion == "0"u8 && paginatedResult) {
        r.paginatedResult = true;
    }

    Ꮡr.setIsLastSyncResourceVersionUnavailable(false);
    (var listMetaInterface, err) = meta.ListAccessor(list);
    if (err != nil) {
        return fmt.Errorf("unable to understand list result %#v: %v"u8, list, err);
    }
    resourceVersion = listMetaInterface.GetResourceVersion();
    initTrace.Step("Resource version extracted");
    (var items, err) = meta.ExtractListWithAlloc(list);
    if (err != nil) {
        return fmt.Errorf("unable to understand list result %#v (%v)"u8, list, err);
    }
    initTrace.Step("Objects extracted");
    var errΔ1 = r.syncWith(items, resourceVersion); if (errΔ1 != nil) {
        return fmt.Errorf("unable to sync list result: %v"u8, errΔ1);
    }
    initTrace.Step("SyncWith done");
    Ꮡr.setLastSyncResourceVersion(resourceVersion);
    initTrace.Step("Resource version updated");
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (watch.Interface, error) watchList⁔(/*this*/ ж<Reflector> Ꮡr, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    var stopCh = ctx.Done();
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    watch.Interface w = default;
    error err = default;
    Store temporaryStore = default;
    @string resourceVersion = default;
    var loggerʗ1 = logger;
    [GoFunc("(*Reflector).watchList.func1")] bool isErrorRetriableWithSideEffectsFn(error errΔ1) {
        var canRetry = isWatchErrorRetriable(errΔ1); if (canRetry) {
            loggerʗ1.V(2).Info("watch-list failed - backing off", reflectorˢ, Ꮡr.Value.name, typeˢ, Ꮡr.Value.typeDescription, errˢ, errΔ1);
            var evalᴛ1 = Ꮡr.Value.delayHandler();
            ᐸꟷ(Ꮡr.Value.clock.After(evalᴛ1));
            return true;
        }
        if (isExpiredError(errΔ1) || isTooLargeResourceVersionError(errΔ1)) {
            Ꮡr.setIsLastSyncResourceVersionUnavailable(true);
            return true;
        }
        return false;
    }

    TransformFunc transformer = default;
    var storeOpts = slice<StoreOption>([]);
    var (tr, ok) = r.store._<TransformingStore>(ᐧ); if (ok && tr.Transformer() != nil) {
        transformer = tr.Transformer();
        storeOpts = append(storeOpts, WithTransformer(transformer));
    }

    var initTrace = trace.New("Reflector WatchList", new trace.Field(Key: "name", Value: r.name));
    var initTraceʗ1 = initTrace;
    defer(initTraceʗ1.LogIfLong, (time.Duration)(10000000000L), ref ᒐ);
    for (;;) {
        var stopChᴛ1 = stopCh;
        switch (builtin.trySelect(ᐸꟷ(stopChᴛ1, ꓸꓸꓸ))) {
        case 0 when stopChᴛ1.ꟷᐳ(out _): {
            return (default, default);
        }
        default: {
            break;
        }}

        resourceVersion = "";
        @string lastKnownRV = Ꮡr.rewatchResourceVersion();
        temporaryStore = NewStore(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), storeOpts.ꓸꓸꓸ);
        ref var timeoutSeconds = ref heap<int64>(trunc<int64>(r.minWatchTimeout.Seconds() + rand.Float64() * (r.maxWatchTimeout.Seconds() - r.minWatchTimeout.Seconds())), out var ᏑtimeoutSeconds);
        var options = new metav1.ListOptions(
            ResourceVersion: lastKnownRV,
            AllowWatchBookmarks: true,
            SendInitialEvents: ptr.To(true),
            ResourceVersionMatch: metav1.ResourceVersionMatchNotOlderThan,
            TimeoutSeconds: ᏑtimeoutSeconds
        );
        var start = r.clock.Now();

        (w, err) = r.listerWatcher.WatchWithContext(ctx, options);
        if (err != nil) {
            if (isErrorRetriableWithSideEffectsFn(err)) {
                continue;
            }
            return (default, err);
        }
        var (watchListBookmarkReceived, errΔ2) = handleListWatch(ctx, start, w, temporaryStore, r.expectedType, r.expectedGVK, r.name, r.typeDescription,
            [GoFunc("(*Reflector).watchList.func2")] (@string rv, bool eventReceivedBesidesAdded) => {
                if (eventReceivedBesidesAdded) {
                    resourceVersion = rv;
                }
            },
            r.clock, new channel<error>(0));
        if (errΔ2 != nil) {
            w.Stop();
            if (errors.Is(errΔ2, errorStopRequested)) {
                return (default, default);
            }
            if (isErrorRetriableWithSideEffectsFn(errΔ2)) {
                continue;
            }
            return (default, errΔ2);
        }
        if (watchListBookmarkReceived) {
            break;
        }
    }
    initTrace.Step("Objects streamed", new trace.Field(Key: "count", Value: len(temporaryStore.List())));
    Ꮡr.setIsLastSyncResourceVersionUnavailable(false);

    checkWatchListDataConsistencyIfRequested<runtime.Object, any, runtimeꓸObjectΔshapeOf<runtime.Object>, consistencydetector.runtimeꓸObjectΔshapeOf<runtime.Object>>(ctx, r.name, resourceVersion, new consistencydetector.ListFunc<runtime.Object>(r.listerWatcher.ListWithContext), (transformer is {} fnᴛ1 ? new Func<any, (any, error)>(fnᴛ1) : null), new consistencydetector.RetrieveItemsFunc<any>(temporaryStore.List));

    var evalᴛ2 = temporaryStore.List();
    var errΔ3 = r.store.Replace(evalᴛ2, resourceVersion); if (errΔ3 != nil) {
        return (default, fmt.Errorf("unable to sync watch-list result: %w"u8, errΔ3));
    }
    initTrace.Step("SyncWith done");
    Ꮡr.setLastSyncResourceVersion(resourceVersion);

    return (w, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error syncWith⁔(/*this*/ ref Reflector r, slice<runtime.Object> items, @string resourceVersion) {
    var found = new slice<any>(0, len(items));
    foreach (var (_, item) in range(items)) {
        found = append(found, (any)(item));
    }
    return r.store.Replace(found, resourceVersion);
}

internal static (bool, error) handleListWatch(context.Context ctx, time.Time start, watch.Interface w, Store store, reflect.Type expectedType, ж<schema.GroupVersionKind> expectedGVK, @string name, @string expectedTypeName, Action<@string, bool> setLastSyncResourceVersion, clock.Clock clockΔ1, channel<error> errCh) {
    var exitOnWatchListBookmarkReceived = true;
    return handleAnyWatch(ctx, start, w, StoreᴠReflectorStore.ᐧFrom(store), expectedType, expectedGVK, name, expectedTypeName,
        setLastSyncResourceVersion, exitOnWatchListBookmarkReceived, clockΔ1, errCh);
}

internal static error handleWatch(context.Context ctx, time.Time start, watch.Interface w, ReflectorStore store, reflect.Type expectedType, ж<schema.GroupVersionKind> expectedGVK, @string name, @string expectedTypeName, Action<@string, bool> setLastSyncResourceVersion, clock.Clock clockΔ1, channel<error> errCh) {
    var exitOnWatchListBookmarkReceived = false;
    var (_, err) = handleAnyWatch(ctx, start, w, store, expectedType, expectedGVK, name, expectedTypeName,
        setLastSyncResourceVersion, exitOnWatchListBookmarkReceived, clockΔ1, errCh);
    return err;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object totalItemsˢ = (@string)"totalItems"u8;
internal static readonly object durationˢ = (@string)"duration"u8;

internal static (bool, error) handleAnyWatch(context.Context ctx, time.Time start, watch.Interface w, ReflectorStore store, reflect.Type expectedType, ж<schema.GroupVersionKind> ᏑexpectedGVK, @string name, @string expectedTypeName, Action<@string, bool> setLastSyncResourceVersion, bool exitOnWatchListBookmarkReceived, clock.Clock clockΔ1, channel<error> errCh) { GoFrame ᒐ = default; try {
    ref var expectedGVK = ref ᏑexpectedGVK.DerefOrNull();

    var watchListBookmarkReceived = false;
    var eventReceivedBesidesAdded = false;
    nint eventCount = 0;
    var logger = klog.FromContext(ctx);
    var initialEventsEndBookmarkWarningTicker = newInitialEventsEndBookmarkTicker(logger, name, clockΔ1, start, exitOnWatchListBookmarkReceived);
    defer((~initialEventsEndBookmarkWarningTicker).Ticker.Stop, ref ᒐ);
    var stopWatcher = true;
    defer([GoFunc("handleAnyWatch.func1")] () => {
        if (stopWatcher) {
            w.Stop();
        }
    }, ref ᒐ);

loop:
    for (;;) {
        var selᴛ15 = ctx.Done();
        var errChᴛ1 = errCh;
        var selᴛ17 = w.ResultChan();
        var selᴛ18 = (~initialEventsEndBookmarkWarningTicker).Ticker.C();
        switch (select(ᐸꟷ(selᴛ15, ꓸꓸꓸ), ᐸꟷ(errChᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ17, ꓸꓸꓸ), ᐸꟷ(selᴛ18, ꓸꓸꓸ))) {
        case 0 when selᴛ15.ꟷᐳ(out _): {
            return (watchListBookmarkReceived, errorStopRequested);
        }
        case 1 when errChᴛ1.ꟷᐳ(out var err): {
            return (watchListBookmarkReceived, err);
        }
        case 2 when selᴛ17.ꟷᐳ(out var @event, out var ok): {
            if (!ok) {
                goto break_loop;
            }
            if (@event.Type == watch.Error) {
                return (watchListBookmarkReceived, apierrors.FromObject(@event.Object));
            }
            if (expectedType != nil) {
                var (e, a) = (expectedType, reflect.TypeOf(@event.Object)); if (!AreEqual(e, a)) {
                    utilruntime.HandleErrorWithContext(ctx, default, "Unexpected watch event object type", "reflector", name, "expectedType", e, "actualType", a);
                    continue;
                }
            }
            if (ᏑexpectedGVK != nil) {
                var evalᴛ1 = @event.Object.GetObjectKind();
                var evalᴛ2 = evalᴛ1.GroupVersionKind();
                var (e, a) = (expectedGVK, evalᴛ2); if (e != a) {
                    utilruntime.HandleErrorWithContext(ctx, default, "Unexpected watch event object gvk", "reflector", name, "expectedGVK", e, "actualGVK", a);
                    continue;
                }
            }
            var unsupportedGVK = isUnsupportedTableObject(@event.Object); if (unsupportedGVK) {
                utilruntime.HandleErrorWithContext(ctx, default, "Unsupported watch event object gvk", "reflector", name, "actualGVK", @event.Object.GetObjectKind().GroupVersionKind());
                continue;
            }
            var (metaΔ1, errΔ1) = meta.Accessor(@event.Object);
            if (errΔ1 != nil) {
                utilruntime.HandleErrorWithContext(ctx, errΔ1, "Unable to understand watch event", "reflector", name, "event", @event);
                continue;
            }
            @string resourceVersion = metaΔ1.GetResourceVersion();
            var exprᴛ1 = @event.Type;
            switch (ᐧ) {
            case {} when exprᴛ1 == watch.Added: {
                var errΔ4 = store.Add(@event.Object);
                if (errΔ4 != nil) {
                    utilruntime.HandleErrorWithContext(ctx, errΔ4, "Unable to add watch event object to store", "reflector", name, "object", @event.Object);
                }
                break;
            }
            case {} when exprᴛ1 == watch.Modified: {
                eventReceivedBesidesAdded = true;
                var errΔ5 = store.Update(@event.Object);
                if (errΔ5 != nil) {
                    utilruntime.HandleErrorWithContext(ctx, errΔ5, "Unable to update watch event object to store", "reflector", name, "object", @event.Object);
                }
                break;
            }
            case {} when exprᴛ1 == watch.Deleted: {
                eventReceivedBesidesAdded = true;
                var errΔ6 = store.Delete(@event.Object);
                if (errΔ6 != nil) {
                    utilruntime.HandleErrorWithContext(ctx, errΔ6, "Unable to delete watch event object from store", "reflector", name, "object", @event.Object);
                }
                break;
            }
            case {} when exprᴛ1 == watch.Bookmark: {
                eventReceivedBesidesAdded = true;
                if (metaΔ1.GetAnnotations()[metav1.InitialEventsAnnotationKey] == "true") {
                    watchListBookmarkReceived = true;
                }
                var (bookmarkStore, okΔ2) = store._<ReflectorBookmarkStore>(ᐧ); if (okΔ2) {
                    var errΔ7 = bookmarkStore.Bookmark(resourceVersion);
                    if (errΔ7 != nil) {
                        utilruntime.HandleErrorWithContext(ctx, errΔ7, "Unable to send bookmark event to store", "reflector", name, "object", @event.Object);
                    }
                }
                break;
            }
            default: {
                utilruntime.HandleErrorWithContext(ctx, errΔ1, "Unknown watch event", "reflector", name, "event", @event);
                break;
            }}

            setLastSyncResourceVersion(resourceVersion, eventReceivedBesidesAdded);
            eventCount++;
            if (exitOnWatchListBookmarkReceived && watchListBookmarkReceived) {
                stopWatcher = false;
                var watchDurationΔ1 = clockΔ1.Since(start);
                klog.FromContext(ctx).V(4).Info("Exiting watch because received the bookmark that marks the end of initial events stream", reflectorˢ, name, totalItemsˢ, eventCount, durationˢ, watchDurationΔ1);
                return (watchListBookmarkReceived, default);
            }
            initialEventsEndBookmarkWarningTicker.observeLastEventTimeStamp(clockΔ1.Now());
            break;
        }
        case 3 when selᴛ18.ꟷᐳ(out _): {
            initialEventsEndBookmarkWarningTicker.warnIfExpired();
            break;
        }}
continue_loop:;
    }
break_loop:;

    var watchDuration = clockΔ1.Since(start);
    if (watchDuration < 1 * time.Second && eventCount == 0) {
        return (watchListBookmarkReceived, new VeryShortWatchErrorжerror(Ꮡ(new VeryShortWatchError(Name: name))));
    }
    klog.FromContext(ctx).V(4).Info("Watch close", reflectorˢ, name, typeˢ, expectedTypeName, totalItemsˢ, eventCount);
    return (watchListBookmarkReceived, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string LastSyncResourceVersion⁔(/*this*/ ж<Reflector> Ꮡr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.ᏑlastSyncResourceVersionMutex.RLock();
    /* defer r.lastSyncResourceVersionMutex.RUnlock() */ ᒐd1 = true;
    return r.lastSyncResourceVersion;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.ᏑlastSyncResourceVersionMutex.RUnlock(); ᒐ.Run(); } }

internal static void setLastSyncResourceVersion⁔(/*this*/ ж<Reflector> Ꮡr, @string v) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.ᏑlastSyncResourceVersionMutex.Lock();
    /* defer r.lastSyncResourceVersionMutex.Unlock() */ ᒐd1 = true;
    r.lastSyncResourceVersion = v;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡr.ᏑlastSyncResourceVersionMutex.Unlock(); ᒐ.Run(); } }

internal static @string relistResourceVersion⁔(/*this*/ ж<Reflector> Ꮡr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.ᏑlastSyncResourceVersionMutex.RLock();
    /* defer r.lastSyncResourceVersionMutex.RUnlock() */ ᒐd1 = true;

    if (r.isLastSyncResourceVersionUnavailable) {
        return "";
    }
    if (r.lastSyncResourceVersion == ""u8) {
        return "0";
    }
    return r.lastSyncResourceVersion;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.ᏑlastSyncResourceVersionMutex.RUnlock(); ᒐ.Run(); } }

internal static @string rewatchResourceVersion⁔(/*this*/ ж<Reflector> Ꮡr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.ᏑlastSyncResourceVersionMutex.RLock();
    /* defer r.lastSyncResourceVersionMutex.RUnlock() */ ᒐd1 = true;
    if (r.isLastSyncResourceVersionUnavailable) {
        return "";
    }
    return r.lastSyncResourceVersion;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.ᏑlastSyncResourceVersionMutex.RUnlock(); ᒐ.Run(); } }

internal static void setIsLastSyncResourceVersionUnavailable⁔(/*this*/ ж<Reflector> Ꮡr, bool isUnavailable) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.ᏑlastSyncResourceVersionMutex.Lock();
    /* defer r.lastSyncResourceVersionMutex.Unlock() */ ᒐd1 = true;
    r.isLastSyncResourceVersionUnavailable = isUnavailable;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡr.ᏑlastSyncResourceVersionMutex.Unlock(); ᒐ.Run(); } }

internal static bool isExpiredError(error err) {
    return apierrors.IsResourceExpired(err) || apierrors.IsGone(err);
}

internal static bool isTooLargeResourceVersionError(error err) {
    if (apierrors.HasStatusCause(err, metav1.CauseTypeResourceVersionTooLarge)) {
        return true;
    }
    if (!apierrors.IsTimeout(err)) {
        return false;
    }
    var (apierr, ok) = err._<apierrors.APIStatus>(ᐧ);
    if (!ok || apierr == nil || apierr.Status().Details == nil) {
        return false;
    }
    foreach (var (_, cause) in range(apierr.Status().Details.Causes)) {
        if (cause.Message == "Too large resource version"u8) {
            return true;
        }
    }

    if (strings.Contains(apierr.Status().Message, "Too large resource version")) {
        return true;
    }

    return false;
}

internal static bool isWatchErrorRetriable(error err) {
    if (utilnet.IsConnectionRefused(err) || apierrors.IsTooManyRequests(err)) {
        return true;
    }
    return false;
}

partial struct initialEventsEndBookmarkTicker {
    /*embed*/ public global::go.k8s.io.utils.clock_package.Ticker Ticker;
    internal clock.Clock clock;
    internal @string name;
    internal logr.Logger logger;
    internal time.Time watchStart;
    internal time.Duration tickInterval;
    internal time.Time lastEventObserveTime;
}

internal static partial ж<initialEventsEndBookmarkTicker> newInitialEventsEndBookmarkTicker(logr.Logger logger, @string name, clock.Clock c, time.Time watchStart, bool exitOnWatchListBookmarkReceived) {
    return newInitialEventsEndBookmarkTickerInternal(logger, name, c, watchStart, (time.Duration)(10000000000L), exitOnWatchListBookmarkReceived);
}

internal static partial ж<initialEventsEndBookmarkTicker> newInitialEventsEndBookmarkTickerInternal(logr.Logger logger, @string name, clock.Clock c, time.Time watchStart, time.Duration tickInterval, bool exitOnWatchListBookmarkReceived) {
    var (clockWithTicker, ok) = c._<clock.WithTicker>(ᐧ);
    if (!ok || !exitOnWatchListBookmarkReceived) {
        if (exitOnWatchListBookmarkReceived) {
            logger.Info("Warning: clock does not support WithTicker interface but exitOnInitialEventsEndBookmark was requested");
        }
        return Ꮡ(new initialEventsEndBookmarkTicker(
            Ticker: new noopTickerжTicker(Ꮡ(new noopTicker()))
        ));
    }

    return Ꮡ(new initialEventsEndBookmarkTicker(
        Ticker: clockWithTicker.NewTicker(tickInterval),
        clock: c,
        name: name,
        logger: logger,
        watchStart: watchStart,
        tickInterval: tickInterval
    ));
}

internal static void observeLastEventTimeStamp⁔(/*this*/ ref initialEventsEndBookmarkTicker t, time.Time lastEventObserveTime) {
    t.lastEventObserveTime = lastEventObserveTime;
}

internal static void warnIfExpired⁔(/*this*/ ref initialEventsEndBookmarkTicker t) {
    var err = t.produceWarningIfExpired(); if (err != nil) {
        t.logger.Info("Warning: event bookmark expired", errˢ, err);
    }
}

internal static partial error produceWarningIfExpired⁔(/*this*/ ref initialEventsEndBookmarkTicker t) {
    var (_, ok) = t.Ticker._<ж<noopTicker>>(ᐧ); if (ok) {
        return default;
    }
    if (t.lastEventObserveTime.IsZero()) {
        var evalᴛ1 = t.clock.Since(t.watchStart);
        return fmt.Errorf("%s: awaiting required bookmark event for initial events stream, no events received for %v"u8, t.name, evalᴛ1);
    }
    var elapsedTime = t.clock.Now().Sub(t.lastEventObserveTime);
    var hasBookmarkTimerExpired = elapsedTime >= t.tickInterval;

    if (!hasBookmarkTimerExpired) {
        return default;
    }
    return fmt.Errorf("%s: hasn't received required bookmark event marking the end of initial events stream, received last event %v ago"u8, t.name, elapsedTime);
}

internal static clock.Ticker _ᴛ14ʗ = new noopTickerжTicker(Ꮡ(new noopTicker()));

partial struct noopTicker {
}

internal static /*<-*/channel<time.Time> C⁔(/*this*/ ref noopTicker t) { return default; }

internal static void Stop⁔(/*this*/ ref noopTicker t) { }

partial struct VeryShortWatchError {
    public @string Name;
}

internal static @string Error⁔(/*this*/ ref VeryShortWatchError e) {
    return fmt.Sprintf("very short watch: %s: Unexpected watch close - "u8 + "watch lasted less than a second and no items received"u8, e.Name);
}

internal static map<schema.GroupVersionKind, bool> unsupportedTableGVK;
internal static void initᴛunsupportedTableGVK() { unsupportedTableGVK = new map<schema.GroupVersionKind, bool>{
    [metav1beta1.SchemeGroupVersion.WithKind("Table")] = true,
    [metav1.SchemeGroupVersion.WithKind("Table")] = true
}; }

internal static partial bool isUnsupportedTableObject(runtime.Object rawObject) {
    var (unstructuredObj, ok) = rawObject._<ж<unstructured.Unstructured>>(ᐧ);
    if (!ok) {
        return false;
    }
    if (unstructuredObj.GetKind() != "Table"u8) {
        return false;
    }

    var evalᴛ1 = rawObject.GetObjectKind();
    var evalᴛ2 = evalᴛ1.GroupVersionKind();
    return unsupportedTableGVK[evalᴛ2];
}

internal static partial (bool, schema.GroupVersionKind) isUnsupportedTableListObject(runtime.Object rawObject) {
    var (unstructuredObj, ok) = rawObject._<ж<unstructured.UnstructuredList>>(ᐧ);
    if (!ok) {
        return (false, new schema.GroupVersionKind());
    }

    var evalᴛ1 = unstructuredObj.GetObjectKind();
    var evalᴛ2 = evalᴛ1.GroupVersionKind();
    var evalᴛ3 = unstructuredObj.GetObjectKind();
    var evalᴛ4 = evalᴛ3.GroupVersionKind();
    return (unsupportedTableGVK[evalᴛ2], evalᴛ4);
}

} // end cache_package
