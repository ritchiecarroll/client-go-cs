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

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using slices = slices_package;
using strings = strings_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using time = time_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using synctrack = global::go.k8s.io.client_go.tools.cache.synctrack_package;
using buffer = global::go.k8s.io.utils.buffer_package;
using clock = global::go.k8s.io.utils.clock_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using utiltrace = global::go.k8s.io.utils.trace_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clientgofeaturegate = global::go.k8s.io.client_go.features_package;
using features = global::go.k8s.io.client_go.features_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.tools.cache;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.sync;
using logr = github.com.go_logr.logr_package;
using trace = global::go.k8s.io.utils.trace_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸDoneChecker = variadic<cache_package.DoneChecker>;
using ꓸꓸꓸHandlerOptions = variadic<cache_package.HandlerOptions>;
using ꓸꓸꓸInformerSynced = variadic<cache_package.InformerSynced>;

partial class cache_package {

partial interface SharedInformer {
    (ResourceEventHandlerRegistration, error) AddEventHandler(ResourceEventHandler handler);
    (ResourceEventHandlerRegistration, error) AddEventHandlerWithResyncPeriod(ResourceEventHandler handler, time.Duration resyncPeriod);
    (ResourceEventHandlerRegistration, error) AddEventHandlerWithOptions(ResourceEventHandler handler, HandlerOptions options);
    error RemoveEventHandler(ResourceEventHandlerRegistration handle);
    Store GetStore();
    Controller GetController();
    void Run(/*<-*/channel<EmptyStruct> stopCh);
    void RunWithContext(context.Context ctx);
    bool HasSynced();
    DoneChecker HasSyncedChecker();
    @string LastSyncResourceVersion();
    error SetWatchErrorHandler(WatchErrorHandler handler);
    error SetWatchErrorHandlerWithContext(WatchErrorHandlerWithContext handler);
    error SetTransform(TransformFunc handler);
    bool IsStopped();
}

partial interface ResourceEventHandlerRegistration {
    bool HasSynced();
    DoneChecker HasSyncedChecker();
}

partial struct HandlerOptions {
    public ж<logr.Logger> Logger;
    public ж<time.Duration> ResyncPeriod;
}

partial interface SharedIndexInformer :
    SharedInformer
{
    error AddIndexers(Indexers indexers);
    Indexer GetIndexer();
}

partial interface TypedSharedIndexInformer<T, TΔObject> :
    SharedIndexInformer

    where TΔObject : struct, ObjectΔshape<T>{
    (ResourceEventHandlerRegistration, error) AddTypedEventHandler(TypedResourceEventHandler<T, TΔObject> handler, params ꓸꓸꓸHandlerOptions optionsʗp);
    error AddTypedIndexers(TypedIndexers<T> indexers);
    TypedIndexer<T> GetTypedIndexer();
}

public static TypedSharedIndexInformer<T, TΔObject> NewTypedSharedIndexInformer<T, TΔObject>(SharedIndexInformer informer)
    where TΔObject : struct, ObjectΔshape<T>
{
    return new typedSharedIndexInformerжTypedSharedIndexInformer<T, TΔObject>(Ꮡ(new typedSharedIndexInformer<T, TΔObject>(SharedIndexInformer: informer)));
}

partial struct typedSharedIndexInformer<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    /*embed*/ public SharedIndexInformer SharedIndexInformer;
}

internal static (ResourceEventHandlerRegistration, error) AddTypedEventHandler⁔<T, TΔObject>(/*this*/ typedSharedIndexInformer<T, TΔObject> s, TypedResourceEventHandler<T, TΔObject> handler, params ꓸꓸꓸHandlerOptions optionsʗp)
    where TΔObject : struct, ObjectΔshape<T>
{
    var options = optionsʗp.sslice();

    HandlerOptions o = default;
    switch (len(options)) {
    case 0: {
        break;
    }
    case 1: {
        o = options[0];
        break;
    }
    default: {
        return (default, fmt.Errorf("at most one HandlerOptions may be passed, got %d"u8, len(options)));
    }}

    return s.SharedIndexInformer.AddEventHandlerWithOptions(new typedResourceEventHandlerжResourceEventHandler<T, TΔObject>(Ꮡ(new typedResourceEventHandler<T, TΔObject>(handler))), o);
}

internal static error AddTypedIndexers⁔<T, TΔObject>(/*this*/ typedSharedIndexInformer<T, TΔObject> s, TypedIndexers<T> indexers)
    where TΔObject : struct, ObjectΔshape<T>
{
    return s.SharedIndexInformer.AddIndexers(TypedIndexersToIndexers(indexers));
}

internal static TypedIndexer<T> GetTypedIndexer⁔<T, TΔObject>(/*this*/ typedSharedIndexInformer<T, TΔObject> s)
    where TΔObject : struct, ObjectΔshape<T>
{
    return new typedIndexerжTypedIndexer<T>(Ꮡ(new typedIndexer<T>(s.SharedIndexInformer.GetIndexer())));
}

partial struct typedResourceEventHandler<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    internal TypedResourceEventHandler<T, TΔObject> handler;
}

internal static ResourceEventHandler _ᴛ15ʗ = new typedResourceEventHandlerжResourceEventHandler<ж<k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>(Ꮡ(new typedResourceEventHandler<ж<metav1.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>()));

internal static partial void OnAdd⁔<T, TΔObject>(/*this*/ ref typedResourceEventHandler<T, TΔObject> h, any obj, bool isInitialList)
    where TΔObject : struct, ObjectΔshape<T>
{
    h.handler.OnAdd(obj._<T>(), isInitialList);
}

internal static partial void OnUpdate⁔<T, TΔObject>(/*this*/ ref typedResourceEventHandler<T, TΔObject> h, any oldObj, any newObj)
    where TΔObject : struct, ObjectΔshape<T>
{
    h.handler.OnUpdate(oldObj._<T>(), newObj._<T>());
}

internal static partial void OnDelete⁔<T, TΔObject>(/*this*/ ref typedResourceEventHandler<T, TΔObject> h, any obj)
    where TΔObject : struct, ObjectΔshape<T>
{
    ref var tomb = ref heap<DeletedFinalStateUnknown>(out var Ꮡtomb);
    (tomb, var ok) = obj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
        if (tomb.Obj == nil) {
            h.handler.OnDelete(new DeletedObject<T, TΔObject>(FinalStateUnknown: Ꮡtomb, OptionalObj: golib.GoTypeArgZero.Of<T>()));
            return;
        }
        h.handler.OnDelete(new DeletedObject<T, TΔObject>(OptionalObj: tomb.Obj._<T>(), FinalStateUnknown: Ꮡtomb));
        return;
    }
    h.handler.OnDelete(new DeletedObject<T, TΔObject>(OptionalObj: obj._<T>()));
}

partial struct typedIndexer<T> {
    /*embed*/ public Indexer Indexer;
}

internal static (slice<T>, error) TypedIndex⁔<T>(/*this*/ typedIndexer<T> i, @string indexName, T obj) {
    obj = obj.ΔCopy();

    var (untyped, err) = i.Indexer.Index(indexName, (obj).OrTypedNilOf());
    if (err != nil) {
        return (default, err);
    }
    var typed = new slice<T>(len(untyped));
    foreach (var (iΔ1, objΔ1) in range(untyped)) {
        assign(ref typed[iΔ1], objΔ1._<T>([]));
    }
    return (typed, default);
}

internal static (slice<T>, error) ByTypedIndex⁔<T>(/*this*/ typedIndexer<T> i, @string indexName, @string indexedValue) {
    var (untyped, err) = i.Indexer.ByIndex(indexName, indexedValue);
    if (err != nil) {
        return (default, err);
    }
    var typed = new slice<T>(len(untyped));
    foreach (var (iΔ1, obj) in range(untyped)) {
        assign(ref typed[iΔ1], obj._<T>([]));
    }
    return (typed, default);
}

internal static error AddTypedIndexers⁔<T>(/*this*/ typedIndexer<T> i, TypedIndexers<T> newIndexers) {
    var untyped = new Indexers(len(newIndexers));
    foreach (var (iΔ1, indexer) in newIndexers) {
        var indexerʗ1 = indexer;
        untyped[iΔ1] = [GoFunc("typedIndexer[...].AddTypedIndexers.func1")] (any obj) => indexerʗ1(obj._<T>([]));
    }
    return i.Indexer.AddIndexers(untyped);
}

public static SharedInformer NewSharedInformer(ListerWatcher lw, runtime.Object exampleObject, time.Duration defaultEventHandlerResyncPeriod) {
    return NewSharedIndexInformer(lw, exampleObject, defaultEventHandlerResyncPeriod, new Indexers(new map<@string, IndexFunc>{}));
}

public static SharedIndexInformer NewSharedIndexInformer(ListerWatcher lw, runtime.Object exampleObject, time.Duration defaultEventHandlerResyncPeriod, Indexers indexers) {
    return NewSharedIndexInformerWithOptions(
        lw,
        exampleObject,
        new SharedIndexInformerOptions(
            ResyncPeriod: defaultEventHandlerResyncPeriod,
            Indexers: indexers
        ));
}

public static SharedIndexInformer NewSharedIndexInformerWithOptions(ListerWatcher lw, runtime.Object exampleObject, SharedIndexInformerOptions options) {
    var realClock = Ꮡ(new clock.RealClock());

    var processor = Ꮡ(new sharedProcessor(clock: new clock.RealClockжClock(realClock)));
    processor.listenersRCond = sync.NewCond(processor.ᏑlistenersLock.RLocker());

    return new sharedIndexInformerжSharedIndexInformer(Ꮡ(new sharedIndexInformer(
        indexer: NewIndexer(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), options.Indexers, WithStoreMetrics(options.Identifier, options.InformerMetricsProvider)),
        processor: processor,
        synced: new channel<EmptyStruct>(0),
        listerWatcher: lw,
        objectType: exampleObject,
        objectDescription: options.ObjectDescription,
        resyncCheckPeriod: options.ResyncPeriod,
        defaultEventHandlerResyncPeriod: options.ResyncPeriod,
        clock: new clock.RealClockжClock(realClock),
        cacheMutationDetector: NewCacheMutationDetector(fmt.Sprintf("%T"u8, exampleObject)),
        identifier: options.Identifier,
        informerMetricsProvider: options.InformerMetricsProvider,
        keyFunc: new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)
    )));
}

partial struct SharedIndexInformerOptions {
    public time.Duration ResyncPeriod;
    public Indexers Indexers;
    public @string ObjectDescription;
    public InformerNameAndResource Identifier;
    public InformerMetricsProvider InformerMetricsProvider;
}

public delegate bool InformerSynced();

internal static time.Duration syncedPollPeriod => /* 100 * time.Millisecond */ 100000000;
internal static UntypedInt initialBufferSize => 1024;

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object controllerˢ = (@string)"controller"u8;

public static bool WaitForNamedCacheSync(@string controllerName, /*<-*/channel<EmptyStruct> stopCh, params ꓸꓸꓸInformerSynced cacheSyncsʗp) {
    var cacheSyncs = cacheSyncsʗp;

    klog.Background().Info("Waiting for caches to sync", controllerˢ, controllerName);

    if (!WaitForCacheSync(stopCh, cacheSyncs.ꓸꓸꓸ)) {
        utilruntime.HandleErrorWithContext(context.Background(), default, "Unable to sync caches", "controller", controllerName);
        return false;
    }

    klog.Background().Info("Caches are synced", controllerˢ, controllerName);
    return true;
}

public static partial bool WaitForNamedCacheSyncWithContext(context.Context ctx, params ꓸꓸꓸInformerSynced cacheSyncsʗp) {
    var cacheSyncs = cacheSyncsʗp;

    var logger = klog.FromContext(ctx);
    logger.Info("Waiting for caches to sync");

    if (!WaitForCacheSync(ctx.Done(), cacheSyncs.ꓸꓸꓸ)) {
        utilruntime.HandleErrorWithContext(ctx, default, "Unable to sync caches");
        return false;
    }

    logger.Info("Caches are synced");
    return true;
}

public static bool WaitForCacheSync(/*<-*/channel<EmptyStruct> stopCh, params ꓸꓸꓸInformerSynced cacheSyncsʗp) {
    var cacheSyncs = cacheSyncsʗp.slice();

        var cacheSyncsʗ1 = cacheSyncs;
    var err = wait.PollImmediateUntil(syncedPollPeriod,
        [GoFunc("WaitForCacheSync.func1")] () => {
            foreach (var (_, syncFunc) in range(cacheSyncsʗ1)) {
                if (!syncFunc()) {
                    return (false, default);
                }
            }
            return (true, default);
        },
        stopCh);
    if (err != nil) {
        return false;
    }

    return true;
}

internal partial struct WaitFor_result /*dyn*/ {
    internal DoneChecker checker;
    internal bool done;
}

public static bool WaitFor(context.Context ctx, @string what, params ꓸꓸꓸDoneChecker checkersʗp) {
    var checkers = checkersʗp.sslice();

    var logger = klog.FromContext(ctx);
    if (what != ""u8) {
        var (helper, l) = logger.WithCallStackHelper();
        logger = l;
        helper();
        logger.Info("Waiting", "for", what);
    }

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    var doneChecker = new channel<WaitFor_result>(0);
    foreach (var (_, checker) in range(checkers)) {
        var checkerʗ1 = checker;
        var doneCheckerʗ1 = doneChecker;
        Ꮡwg.Go([GoFunc("WaitFor.func1")] () => {
            var selᴛ19 = checkerʗ1.Done();
            var selᴛ20 = ctx.Done();
            switch (select(ᐸꟷ(selᴛ19, ꓸꓸꓸ), ᐸꟷ(selᴛ20, ꓸꓸꓸ))) {
            case 0 when selᴛ19.ꟷᐳ(out _): {
                doneCheckerʗ1.ᐸꟷ(new WaitFor_result(checkerʗ1, true));
                break;
            }
            case 1 when selᴛ20.ꟷᐳ(out _): {
                var selᴛ21 = checkerʗ1.Done();
                switch (builtin.trySelect(ᐸꟷ(selᴛ21, ꓸꓸꓸ))) {
                case 0 when selᴛ21.ꟷᐳ(out _): {
                    doneCheckerʗ1.ᐸꟷ(new WaitFor_result(checkerʗ1, true));
                    break;
                }
                default: {
                    doneCheckerʗ1.ᐸꟷ(new WaitFor_result(checkerʗ1, false));
                    break;
                }}
                break;
            }}
        });
    }
    var instances = new slice<@string>(0, len(checkers));
    foreach (var _ᴛ1 in range(len(checkers))) {
        var result = ᐸꟷ(doneChecker);
        if (result.done) {
            if (what != ""u8) {
                logger.Info("Done waiting", "for", what, "instance", result.checker.Name());
            }
        } else {
            instances = append(instances, result.checker.Name());
        }
    }
    Ꮡwg.Wait();

    if (what != ""u8 && len(instances) > 0) {
        slices.Sort<slice<@string>, @string>(instances);
        logger.Info("Timed out waiting", "for", what, "cause", context.Cause(ctx), "instances", instances);
    }

    var done = len(instances) == 0;
    return done;
}

partial interface DoneChecker {
    @string Name();
    /*<-*/channel<EmptyStruct> Done();
}

public static bool IsDone(DoneChecker checker) {
    var selᴛ22 = checker.Done();
    switch (builtin.trySelect(ᐸꟷ(selᴛ22, ꓸꓸꓸ))) {
    case 0 when selᴛ22.ꟷᐳ(out _): {
        return true;
    }
    default: {
        return false;
    }}
}

partial struct SyncResult {
    public error Err;
    public map<reflect.Type, bool> Synced;
}

internal static error AsError⁔(/*this*/ SyncResult c) {
    if (c.Err == nil) {
        return default;
    }

    var unsynced = new slice<@string>(0, len(c.Synced));
    foreach (var (t, synced) in c.Synced) {
        if (!synced) {
            unsynced = append(unsynced, t.String());
        }
    }
    slices.Sort<slice<@string>, @string>(unsynced);

    return fmt.Errorf("failed to sync all caches: %s: %w"u8, strings.Join(unsynced, ", "), c.Err);
}

partial struct sharedIndexInformer {
    internal Indexer indexer;
    internal Controller controller;
    internal channel<EmptyStruct> synced;
    internal ж<sharedProcessor> processor;
    internal MutationDetector cacheMutationDetector;
    internal ListerWatcher listerWatcher;
    internal runtime.Object objectType;
    internal @string objectDescription;
    internal time.Duration resyncCheckPeriod;
    internal time.Duration defaultEventHandlerResyncPeriod;
    internal clock.Clock clock;
    internal bool started, stopped;
    internal sync.Mutex startedLock;
    internal sync.Mutex blockDeltas;
    internal WatchErrorHandlerWithContext watchErrorHandler;
    internal TransformFunc transform;
    internal InformerNameAndResource identifier;
    internal InformerMetricsProvider informerMetricsProvider;
    internal KeyFunc keyFunc;
}

partial struct dummyController {
    internal ж<sharedIndexInformer> informer;
}

internal static void RunWithContext⁔(/*this*/ ref dummyController v, context.Context _) {
}

internal static void Run⁔(/*this*/ ref dummyController v, /*<-*/channel<EmptyStruct> stopCh) {
}

internal static bool HasSynced⁔(/*this*/ ref dummyController v) {
    return v.informer.HasSynced();
}

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ref dummyController v) {
    return v.informer.HasSyncedChecker();
}

internal static partial @string LastSyncResourceVersion⁔(/*this*/ ref dummyController v) {
    if (clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.InformerResourceVersion)) {
        return v.informer.LastSyncResourceVersion();
    }

    return "";
}

partial struct updateNotification {
    internal any oldObj;
    internal any newObj;
}

partial struct addNotification {
    internal any newObj;
    internal bool isInInitialList;
}

partial struct deleteNotification {
    internal any oldObj;
}

internal static error SetWatchErrorHandler⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, WatchErrorHandler handler) {
    return Ꮡs.SetWatchErrorHandlerWithContext([GoFunc("(*sharedIndexInformer).SetWatchErrorHandler.func1")] (context.Context _, ж<Reflector> r, error err) => {
        handler(r, err);
    });
}

internal static error SetWatchErrorHandlerWithContext⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, WatchErrorHandlerWithContext handler) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    if (s.started) {
        return fmt.Errorf("informer has already started"u8);
    }

    s.watchErrorHandler = handler;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static error SetTransform⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, TransformFunc handler) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    if (s.started) {
        return fmt.Errorf("informer has already started"u8);
    }

    s.transform = handler;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static void Run⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, /*<-*/channel<EmptyStruct> stopCh) {
    Ꮡs.RunWithContext(wait.ContextForChannel(stopCh));
}

internal static void RunWithContext⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);

    if (Ꮡs.HasStarted()) {
        logger.Info("Warning: the sharedIndexInformer has started, run more than once is not allowed");
        return;
    }

    var loggerʗ1 = logger;
    func([GoFunc("(*sharedIndexInformer).RunWithContext.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡs.Value.startedLock.Lock();
        defer(Ꮡs.ᏑstartedLock.Unlock, ref ᒐ);

        ref var loggerΔ1 = ref heap<logr.Logger>(out var ᏑloggerΔ1);
        (loggerΔ1, var fifo) = newQueueFIFO(loggerʗ1, Ꮡs.Value.objectType, Ꮡs.Value.indexer, Ꮡs.Value.transform, Ꮡs.Value.identifier, Ꮡs.Value.informerMetricsProvider);

            var loggerʗ2 = loggerΔ1;

            var loggerʗ3 = loggerΔ1;
        var cfg = Ꮡ(new Config(
            Queue: fifo,
            ListerWatcher: Ꮡs.Value.listerWatcher,
            ObjectType: Ꮡs.Value.objectType,
            ObjectDescription: Ꮡs.Value.objectDescription,
            FullResyncPeriod: Ꮡs.Value.resyncCheckPeriod,
            ShouldResync: new ShouldResyncFunc(Ꮡs.Value.processor.shouldResync),

            Process: [GoFunc("(*sharedIndexInformer).RunWithContext.func1.1")] (any obj, bool isInInitialList) => Ꮡs.handleDeltas(loggerʗ2, obj, isInInitialList),
            ProcessBatch: [GoFunc("(*sharedIndexInformer).RunWithContext.func1.2")] (slice<Delta> deltas, bool isInInitialList) => Ꮡs.handleBatchDeltas(loggerʗ3, deltas, isInInitialList),
            WatchErrorHandlerWithContext: Ꮡs.Value.watchErrorHandler
        ));

        Ꮡs.Value.controller = New(cfg);
        Ꮡs.Value.controller._<ж<controller>>().clock = Ꮡs.Value.clock;
        Ꮡs.Value.started = true;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();

    var (processorStopCtx, stopProcessor) = context.WithCancelCause(context.WithoutCancel(ctx));
    ref var wg = ref heap(new wait.Group(), out var Ꮡwg);
    defer(Ꮡwg.Wait, ref ᒐ);
    var stopProcessorʗ1 = stopProcessor;
    defer((stopProcessorʗ1 is {} fnᴛ1 ? new Action<error>(fnᴛ1) : null), errors.New("informer is stopping"), ref ᒐ);
    Ꮡwg.StartWithChannel(processorStopCtx.Done(), s.cacheMutationDetector.Run);
    Ꮡwg.StartWithContext(processorStopCtx, s.processor.run);
    Ꮡwg.Start([GoFunc("(*sharedIndexInformer).RunWithContext.func2")] () => {
        var selᴛ23 = ctx.Done();
        var selᴛ24 = Ꮡs.Value.controller.HasSyncedChecker().Done();
        switch (select(ᐸꟷ(selᴛ23, ꓸꓸꓸ), ᐸꟷ(selᴛ24, ꓸꓸꓸ))) {
        case 0 when selᴛ23.ꟷᐳ(out _): {
            break;
        }
        case 1 when selᴛ24.ꟷᐳ(out _): {
            close(Ꮡs.Value.synced);
            break;
        }}
    });

    defer([GoFunc("(*sharedIndexInformer).RunWithContext.func3")] () => { GoFrame ᒐ = default; try {
        Ꮡs.Value.startedLock.Lock();
        defer(Ꮡs.ᏑstartedLock.Unlock, ref ᒐ);
        Ꮡs.Value.stopped = true;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }, ref ᒐ);
    s.controller.RunWithContext(ctx);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool HasStarted⁔(/*this*/ ж<sharedIndexInformer> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;
    return s.started;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static bool HasSynced⁔(/*this*/ ref sharedIndexInformer s) {
    var selᴛ25 = s.synced;
    switch (builtin.trySelect(ᐸꟷ(selᴛ25, ꓸꓸꓸ))) {
    case 0 when selᴛ25.ꟷᐳ(out _): {
        return true;
    }
    default: {
        return false;
    }}
}

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ж<sharedIndexInformer> Ꮡs) {
    return new sharedIndexInformerDoneжDoneChecker(Ꮡ(new sharedIndexInformerDone(
        s: Ꮡs
    )));
}

partial struct sharedIndexInformerDone {
    internal ж<sharedIndexInformer> s;
}

internal static @string Name⁔(/*this*/ ref sharedIndexInformerDone sd) {
    return fmt.Sprintf("SharedIndexInformer %T"u8, sd.s.objectType);
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref sharedIndexInformerDone sd) {
    return sd.s.synced.AsRecvOnly();
}

internal static @string LastSyncResourceVersion⁔(/*this*/ ж<sharedIndexInformer> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    if (s.controller == nil) {
        return "";
    }
    return s.controller.LastSyncResourceVersion();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static Store GetStore⁔(/*this*/ ref sharedIndexInformer s) {
    return s.indexer;
}

internal static Indexer GetIndexer⁔(/*this*/ ref sharedIndexInformer s) {
    return s.indexer;
}

internal static error AddIndexers⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, Indexers indexers) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    if (s.stopped) {
        return fmt.Errorf("indexer was not added because it has stopped already"u8);
    }

    return s.indexer.AddIndexers(indexers);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static Controller GetController⁔(/*this*/ ж<sharedIndexInformer> Ꮡs) {
    return new dummyControllerжController(Ꮡ(new dummyController(informer: Ꮡs)));
}

internal static (ResourceEventHandlerRegistration, error) AddEventHandler⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler) {
    return Ꮡs.AddEventHandlerWithOptions(handler, new HandlerOptions());
}

internal static time.Duration determineResyncPeriod(logr.Logger logger, time.Duration desired, time.Duration check) {
    if (desired == 0) {
        return desired;
    }
    if (check == 0) {
        logger.Info("Warning: the specified resyncPeriod is invalid because this shared informer doesn't support resyncing", "desired", desired);
        return 0;
    }
    if (desired < check) {
        logger.Info("Warning: the specified resyncPeriod is being increased to the minimum resyncCheckPeriod", "desired", desired, "resyncCheckPeriod", check);
        return check;
    }
    return desired;
}

internal static time.Duration minimumResyncPeriod => /* 1 * time.Second */ 1000000000;

internal static (ResourceEventHandlerRegistration, error) AddEventHandlerWithResyncPeriod⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler, time.Duration resyncPeriodʗp) {
    ref var resyncPeriod = ref heap(resyncPeriodʗp, out var ᏑresyncPeriod);

    return Ꮡs.AddEventHandlerWithOptions(handler, new HandlerOptions(ResyncPeriod: ᏑresyncPeriod));
}

internal static (ResourceEventHandlerRegistration, error) AddEventHandlerWithOptions⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, ResourceEventHandler handler, HandlerOptions options) { GoFrame ᒐ = default; bool ᒐd1 = false; bool ᒐd2 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    if (s.stopped) {
        return (default, fmt.Errorf("handler %v was not added to shared informer because it has stopped already"u8, handler));
    }

    var logger = ptr.Deref(options.Logger, klog.Background());
    var resyncPeriod = ptr.Deref(options.ResyncPeriod, s.defaultEventHandlerResyncPeriod);
    if (resyncPeriod > 0) {
        if (resyncPeriod < minimumResyncPeriod) {
            logger.Info("Warning: resync period is too small. Changing it to the minimum allowed value", "resyncPeriod", resyncPeriod, "minimumResyncPeriod", minimumResyncPeriod);
            resyncPeriod = minimumResyncPeriod;
        }

        if (resyncPeriod < s.resyncCheckPeriod) {
            if (s.started) {
                logger.Info("Warning: resync period is smaller than resync check period and the informer has already started. Changing it to the resync check period", "resyncPeriod", resyncPeriod, "resyncCheckPeriod", s.resyncCheckPeriod);

                resyncPeriod = s.resyncCheckPeriod;
            } else {
                s.resyncCheckPeriod = resyncPeriod;
                s.processor.resyncCheckPeriodChanged(logger, resyncPeriod);
            }
        }
    }

    var listener = newProcessListener(logger, handler, resyncPeriod, determineResyncPeriod(logger, resyncPeriod, s.resyncCheckPeriod), s.clock.Now(), initialBufferSize, Ꮡs.HasSyncedChecker());

    if (!s.started) {
        var (handleΔ1, _) = s.processor.addListener(listener);
        return (handleΔ1, default);
    }

    s.blockDeltas.Lock();
    /* defer s.blockDeltas.Unlock() */ ᒐd2 = true;

    var (handle, started) = s.processor.addListener(listener);
    foreach (var (_, item) in range(s.indexer.List())) {
        listener.add(new addNotification(newObj: item, isInInitialList: true));
    }

    if (started) {
        s.processor.Ꮡwg.Start(listener.watchSynced);
    }

    return (handle, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd2) Ꮡs.DerefOrNull().blockDeltas.Unlock(); if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static error handleDeltas⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, logr.Logger logger, any obj, bool isInInitialList) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.blockDeltas.Lock();
    /* defer s.blockDeltas.Unlock() */ ᒐd1 = true;

    var (deltas, ok) = obj._<Deltas>(ᐧ); if (ok) {
        return processDeltas(logger, new sharedIndexInformerжResourceEventHandler(Ꮡs), s.indexer, deltas, isInInitialList, s.keyFunc);
    }
    return errors.New("object given as Process argument is not Deltas");
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().blockDeltas.Unlock(); ᒐ.Run(); } }

internal static error handleBatchDeltas⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, logr.Logger logger, slice<Delta> deltas, bool isInInitialList) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.blockDeltas.Lock();
    /* defer s.blockDeltas.Unlock() */ ᒐd1 = true;
    return processDeltasInBatch(logger, new sharedIndexInformerжResourceEventHandler(Ꮡs), s.indexer, deltas, isInInitialList, s.keyFunc);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().blockDeltas.Unlock(); ᒐ.Run(); } }

internal static partial void OnAdd⁔(/*this*/ ref sharedIndexInformer s, any obj, bool isInInitialList) {
    s.cacheMutationDetector.AddObject(obj);
    s.processor.distribute(new addNotification(newObj: obj, isInInitialList: isInInitialList), false);
}

internal static partial void OnUpdate⁔(/*this*/ ref sharedIndexInformer s, any old, any @new) {
    var isSync = false;

    var (accessor, err) = meta.Accessor(@new); if (err == nil) {
        var (oldAccessor, errΔ1) = meta.Accessor(old); if (errΔ1 == nil) {
            isSync = accessor.GetResourceVersion() == oldAccessor.GetResourceVersion();
        }
    }

    s.cacheMutationDetector.AddObject(@new);
    s.processor.distribute(new updateNotification(oldObj: old, newObj: @new), isSync);
}

internal static void OnDelete⁔(/*this*/ ref sharedIndexInformer s, any old) {
    s.processor.distribute(new deleteNotification(oldObj: old), false);
}

internal static bool IsStopped⁔(/*this*/ ж<sharedIndexInformer> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;
    return s.stopped;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal static error RemoveEventHandler⁔(/*this*/ ж<sharedIndexInformer> Ꮡs, ResourceEventHandlerRegistration handle) { GoFrame ᒐ = default; bool ᒐd1 = false; bool ᒐd2 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.startedLock.Lock();
    /* defer s.startedLock.Unlock() */ ᒐd1 = true;

    s.blockDeltas.Lock();
    /* defer s.blockDeltas.Unlock() */ ᒐd2 = true;
    return s.processor.removeListener(handle);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd2) Ꮡs.DerefOrNull().blockDeltas.Unlock(); if (ᒐd1) Ꮡs.DerefOrNull().startedLock.Unlock(); ᒐ.Run(); } }

internal partial interface ShutDownEventHandler_type /*dyn*/ {
    /*<-*/channel<EmptyStruct> ShutdownChan();
}

public static partial error ShutDownEventHandler(SharedInformer informer, ResourceEventHandlerRegistration handle) {
    var err = informer.RemoveEventHandler(handle); if (err != nil) {
        return err;
    }
    var (s, ok) = handle._<ShutDownEventHandler_type>(ᐧ); if (ok) {
        ᐸꟷ(s.ShutdownChan());
    } else {
        return fmt.Errorf("handle does not support ShutdownChan()"u8);
    }
    return default;
}

partial struct sharedProcessor {
    internal bool listenersStarted;
    internal sync.RWMutex listenersLock;
    internal ж<sync.Cond> listenersRCond;
    internal map<ж<processorListener>, bool> listeners;
    internal clock.Clock clock;
    internal wait.Group wg;
}

internal static ж<processorListener> getListener⁔(/*this*/ ж<sharedProcessor> Ꮡp, ResourceEventHandlerRegistration registration) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.RLock();
    /* defer p.listenersLock.RUnlock() */ ᒐd1 = true;

    if (p.listeners == nil) {
        return default;
    }

    var (result, ok) = registration._<ж<processorListener>>(ᐧ); if (ok) {
        var (_, exists) = p.listeners[result, ꟷ]; if (exists) {
            return result;
        }
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.RUnlock(); ᒐ.Run(); } }

internal static (ResourceEventHandlerRegistration, bool) addListener⁔(/*this*/ ж<sharedProcessor> Ꮡp, ж<processorListener> listener) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.Lock();
    /* defer p.listenersLock.Unlock() */ ᒐd1 = true;

    if (p.listeners == nil) {
        p.listeners = new map<ж<processorListener>, bool>();
    }

    p.listeners[listener] = true;

    if (p.listenersStarted) {
        Ꮡp.Ꮡwg.Start(listener.run);
        Ꮡp.Ꮡwg.Start(listener.pop);
    }

    return (new processorListenerжResourceEventHandlerRegistration(listener), p.listenersStarted);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.Unlock(); ᒐ.Run(); } }

internal static error removeListener⁔(/*this*/ ж<sharedProcessor> Ꮡp, ResourceEventHandlerRegistration handle) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.Lock();
    /* defer p.listenersLock.Unlock() */ ᒐd1 = true;

    var (listener, ok) = handle._<ж<processorListener>>(ᐧ);
    if (!ok) {
        return fmt.Errorf("invalid key type %t"u8, handle);
    } else if (p.listeners == nil) {
        return default;
    } else if (p.listeners[listener, ꟷ] is not (_, true)) {
        return default;
    }

    delete(p.listeners, listener);

    if (p.listenersStarted) {
        close(listener.addCh);
    } else {
        close(listener.runFinished);
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.Unlock(); ᒐ.Run(); } }

internal static void distribute⁔(/*this*/ ж<sharedProcessor> Ꮡp, any obj, bool sync) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.RLock();
    /* defer p.listenersLock.RUnlock() */ ᒐd1 = true;

    while (!p.listenersStarted && len(p.listeners) > 0) {
        p.listenersRCond.Wait();
    }

    foreach (var (listener, isSyncing) in p.listeners) {
        switch (ᐧ) {
        case {} when !sync: {
            listener.add(obj);
            break;
        }
        case {} when isSyncing: {
            listener.add(obj);
            break;
        }
        default: {
            break;
        }}

    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.RUnlock(); ᒐ.Run(); } }

internal static readonly ж<atomic.Pointer<Action>> ᏑsharedProcessorRunHook = new StaticBox<atomic.Pointer<Action>>(default(atomic.Pointer<Action>));
internal static ref atomic.Pointer<Action> sharedProcessorRunHook => ref ((StaticBox<atomic.Pointer<Action>>)ᏑsharedProcessorRunHook).ValueSlot;

internal static void run⁔(/*this*/ ж<sharedProcessor> Ꮡp, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    func([GoFunc("(*sharedProcessor).run.func1")] () => { GoFrame ᒐ = default; try {
        var hook = ᏑsharedProcessorRunHook.Load();
        if (hook != nil) {
            hook.ValueSlot();
        }
        Ꮡp.ᏑlistenersLock.Lock();
        defer(Ꮡp.ᏑlistenersLock.Unlock, ref ᒐ);
        foreach (var (listener, _) in Ꮡp.Value.listeners) {
            Ꮡp.Ꮡwg.Start(listener.watchSynced);
            Ꮡp.Ꮡwg.Start(listener.run);
            Ꮡp.Ꮡwg.Start(listener.pop);
        }
        Ꮡp.Value.listenersStarted = true;
        Ꮡp.Value.listenersRCond.Signal();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();
    ᐸꟷ(ctx.Done());

    Ꮡp.ᏑlistenersLock.Lock();
    defer(Ꮡp.ᏑlistenersLock.Unlock, ref ᒐ);
    foreach (var (listener, _) in p.listeners) {
        close(listener.addCh);
    }

    p.listeners = default;

    p.listenersStarted = false;

    p.listenersRCond.Signal();

    Ꮡp.Ꮡwg.Wait();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool shouldResync⁔(/*this*/ ж<sharedProcessor> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.Lock();
    /* defer p.listenersLock.Unlock() */ ᒐd1 = true;

    var resyncNeeded = false;
    var now = p.clock.Now();
    foreach (var (listener, _) in p.listeners) {
        var shouldResync = listener.shouldResync(now);
        p.listeners[listener] = shouldResync;

        if (shouldResync) {
            resyncNeeded = true;
            listener.determineNextResync(now);
        }
    }
    return resyncNeeded;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.Unlock(); ᒐ.Run(); } }

internal static void resyncCheckPeriodChanged⁔(/*this*/ ж<sharedProcessor> Ꮡp, logr.Logger logger, time.Duration resyncCheckPeriod) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.ᏑlistenersLock.RLock();
    /* defer p.listenersLock.RUnlock() */ ᒐd1 = true;

    foreach (var (listener, _) in p.listeners) {
        var resyncPeriod = determineResyncPeriod(
            logger, listener.requestedResyncPeriod, resyncCheckPeriod);
        listener.setResyncPeriod(resyncPeriod);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.ᏑlistenersLock.RUnlock(); ᒐ.Run(); } }

partial struct processorListener {
    internal logr.Logger logger;
    internal channel<any> nextCh;
    internal channel<any> addCh;
    internal channel<EmptyStruct> done;
    internal channel<EmptyStruct> runFinished;
    internal ResourceEventHandler handler;
    internal @string handlerName;
    internal ж<synctrack.SingleFileTracker> syncTracker;
    internal DoneChecker upstreamHasSynced;
    internal bufferꓸRingGrowing pendingNotifications;
    internal atomic.Int64 pendingNotificationsLength;
    internal time.Duration requestedResyncPeriod;
    internal time.Duration resyncPeriod;
    internal time.Time nextResync;
    internal sync.Mutex resyncLock;
}

internal static partial bool HasSynced⁔(/*this*/ ref processorListener p) {
    return p.syncTracker.HasSynced();
}

internal static DoneChecker HasSyncedChecker⁔(/*this*/ ref processorListener p) {
    return new synctrack_SingleFileTrackerжDoneChecker(p.syncTracker);
}

internal static /*<-*/channel<EmptyStruct> ShutdownChan⁔(/*this*/ ref processorListener p) {
    return p.runFinished.AsRecvOnly();
}

internal static partial ж<processorListener> newProcessListener(logr.Logger logger, ResourceEventHandler handler, time.Duration requestedResyncPeriod, time.Duration resyncPeriod, time.Time now, nint bufferSize, DoneChecker hasSynced) {
    ref var handlerName = ref heap<@string>(nameForHandler(handler), out var ᏑhandlerName);
    var ret = Ꮡ(new processorListener(
        logger: logger,
        nextCh: new channel<any>(0),
        addCh: new channel<any>(0),
        done: new channel<EmptyStruct>(0),
        runFinished: new channel<EmptyStruct>(0),
        upstreamHasSynced: hasSynced,
        handler: handler,
        handlerName: handlerName,
        syncTracker: synctrack.NewSingleFileTracker(fmt.Sprintf("%s + event handler %s"u8, hasSynced.Name(), handlerName)),
        pendingNotifications: buffer.NewRingGrowing(bufferSize).Value,
        requestedResyncPeriod: requestedResyncPeriod,
        resyncPeriod: resyncPeriod
    ));

    ret.determineNextResync(now);

    return ret;
}

internal static void add⁔(/*this*/ ref processorListener p, any notification) {
    var (a, ok) = notification._<addNotification>(ᐧ); if (ok && a.isInInitialList) {
        p.syncTracker.Start();
    }
    p.addCh.ᐸꟷ(notification);
}

internal static void pop⁔(/*this*/ ж<processorListener> Ꮡp) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), Ꮡp.Value.logger, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), Ꮡp.Value.nextCh, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), Ꮡp.Value.done, ref ᒐ);

    channel/*<-*/<any> nextCh = channel/*<-*/<any>.SendOnly;
    any notification = default;
    for (;;) {
        var nextChᴛ1 = nextCh.ᐸꟷ(notification, ꓸꓸꓸ);
        var selᴛ27 = p.addCh;
        switch (select(nextChᴛ1, ᐸꟷ(selᴛ27, ꓸꓸꓸ))) {
        case 0: {
            bool ok = default;
            (notification, ok) = p.pendingNotifications.ReadOne();
            if (ok) {
                Ꮡp.pendingNotificationsLength.Add(-1);
            } else {
                nextCh = default;
            }
            break;
        }
        case 1 when selᴛ27.ꟷᐳ(out var notificationToAdd, out var ok): {
            if (!ok) {
                return;
            }
            if (notification == nil) {
                notification = notificationToAdd;
                nextCh = p.nextCh.AsSendOnly();
            } else {
                p.pendingNotifications.WriteOne(notificationToAdd);
                Ꮡp.pendingNotificationsLength.Add(1);
            }
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void run⁔(/*this*/ ж<processorListener> Ꮡp) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    defer(ᴛ1 => close(ᴛ1), Ꮡp.Value.runFinished, ref ᒐ);
    var sleepAfterCrash = false;
    foreach (var next in p.nextCh) {
        if (sleepAfterCrash) {
            time.Sleep(time.Second);
        }
        var nextʗ1 = next;
        func([GoFunc("(*processorListener).run.func1")] () => { GoFrame ᒐ = default; try {
            sleepAfterCrash = true;
            defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), Ꮡp.Value.logger, ref ᒐ);
            var pendingNotifications = Ꮡp.pendingNotificationsLength.Load();
            if (pendingNotifications > initialBufferSize) {
                var trace = utiltrace.New("processorListener handler",
                    new utiltrace.Field(Key: "handler", Value: Ꮡp.Value.handlerName),
                    new utiltrace.Field(Key: "pendingNotifications", Value: pendingNotifications));
                var traceʗ1 = trace;
                defer(traceʗ1.LogIfLong, 100 * time.Millisecond, ref ᒐ);
            }

            switch (nextʗ1.type()) {
            case updateNotification notification: {
                Ꮡp.Value.handler.OnUpdate(notification.oldObj, notification.newObj);
                break;
            }
            case addNotification notification: {
                Ꮡp.Value.handler.OnAdd(notification.newObj, notification.isInInitialList);
                if (notification.isInInitialList) {
                    Ꮡp.Value.syncTracker.Finished();
                }
                break;
            }
            case deleteNotification notification: {
                Ꮡp.Value.handler.OnDelete(notification.oldObj);
                break;
            }
            default: {
                var notification = nextʗ1;
                var evalᴛ1 = fmt.Sprintf("%T"u8, nextʗ1);
                utilruntime.HandleErrorWithLogger(Ꮡp.Value.logger, default, "unrecognized notification", "notificationType", evalᴛ1);
                break;
            }}
            sleepAfterCrash = false;
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void watchSynced⁔(/*this*/ ref processorListener p) {
    var selᴛ28 = p.upstreamHasSynced.Done();
    var selᴛ29 = p.done;
    switch (select(ᐸꟷ(selᴛ28, ꓸꓸꓸ), ᐸꟷ(selᴛ29, ꓸꓸꓸ))) {
    case 0 when selᴛ28.ꟷᐳ(out _): {
        p.syncTracker.UpstreamHasSynced();
        break;
    }
    case 1 when selᴛ29.ꟷᐳ(out _): {
        break;
    }}
}

internal static bool shouldResync⁔(/*this*/ ж<processorListener> Ꮡp, time.Time now) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.resyncLock.Lock();
    /* defer p.resyncLock.Unlock() */ ᒐd1 = true;

    if (p.resyncPeriod == 0) {
        return false;
    }

    return now.After(p.nextResync) || now.Equal(p.nextResync);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.DerefOrNull().resyncLock.Unlock(); ᒐ.Run(); } }

internal static void determineNextResync⁔(/*this*/ ж<processorListener> Ꮡp, time.Time now) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.resyncLock.Lock();
    /* defer p.resyncLock.Unlock() */ ᒐd1 = true;

    p.nextResync = now.Add(p.resyncPeriod);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.DerefOrNull().resyncLock.Unlock(); ᒐ.Run(); } }

internal static void setResyncPeriod⁔(/*this*/ ж<processorListener> Ꮡp, time.Duration resyncPeriod) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.resyncLock.Lock();
    /* defer p.resyncLock.Unlock() */ ᒐd1 = true;

    p.resyncPeriod = resyncPeriod;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.DerefOrNull().resyncLock.Unlock(); ᒐ.Run(); } }

} // end cache_package
