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
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using clientgofeaturegate = global::go.k8s.io.client_go.features_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using features = global::go.k8s.io.client_go.features_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

partial struct Config {
    /*embed*/ public Queue Queue;
    /*embed*/ public ListerWatcher ListerWatcher;
    public ProcessFunc Process;
    public ProcessBatchFunc ProcessBatch;
    public runtime.Object ObjectType;
    public @string ObjectDescription;
    public time.Duration FullResyncPeriod;
    public time.Duration MinWatchTimeout;
    public ShouldResyncFunc ShouldResync;
    public WatchErrorHandler WatchErrorHandler;
    public WatchErrorHandlerWithContext WatchErrorHandlerWithContext;
    public int64 WatchListPageSize;
}

public delegate bool ShouldResyncFunc();

public delegate error ProcessFunc(any obj, bool isInInitialList);

public delegate error ProcessBatchFunc(slice<Delta> deltas, bool isInInitialList);

partial struct controller {
    internal Config config;
    internal ж<Reflector> reflector;
    internal sync.RWMutex reflectorMutex;
    internal clock.Clock clock;
}

partial interface Controller {
    void RunWithContext(context.Context ctx);
    void Run(/*<-*/channel<EmptyStruct> stopCh);
    bool HasSynced();
    DoneChecker HasSyncedChecker();
    @string LastSyncResourceVersion();
}

public static Controller New(ж<Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    var ctlr = Ꮡ(new controller(
        config: c,
        clock: new clock.RealClockжClock(Ꮡ(new clock.RealClock()))
    ));
    return new controllerжController(ctlr);
}

internal static void Run⁔(/*this*/ ж<controller> Ꮡc, /*<-*/channel<EmptyStruct> stopCh) {
    Ꮡc.RunWithContext(wait.ContextForChannel(stopCh));
}

internal static partial void RunWithContext⁔(/*this*/ ж<controller> Ꮡc, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
    goǃ([GoFunc("(*controller).RunWithContext.func1")] () => {
        ᐸꟷ(ctx.Done());
        Ꮡc.Value.config.Queue.Close();
    });
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    var r = NewReflectorWithOptions(
        c.config.ListerWatcher,
        c.config.ObjectType,
        c.config.Queue,
        new ReflectorOptions(
            Logger: Ꮡlogger,
            ResyncPeriod: c.config.FullResyncPeriod,
            MinWatchTimeout: c.config.MinWatchTimeout,
            TypeDescription: c.config.ObjectDescription,
            Clock: c.clock
        ));
    r.ShouldResync = (c.config.ShouldResync is {} fnᴛ1 ? new Func<bool>(fnᴛ1) : null);
    r.WatchListPageSize = c.config.WatchListPageSize;
    if (c.config.WatchErrorHandler != nil) {
        r.watchErrorHandler = [GoFunc("(*controller).RunWithContext.func2")] (context.Context _, ж<Reflector> rΔ1, error err) => {
            Ꮡc.Value.config.WatchErrorHandler(rΔ1, err);
        };
    } else if (c.config.WatchErrorHandlerWithContext != nil) {
        r.watchErrorHandler = c.config.WatchErrorHandlerWithContext;
    }

    Ꮡc.ᏑreflectorMutex.Lock();
    c.reflector = r;
    Ꮡc.ᏑreflectorMutex.Unlock();

    ref var wg = ref heap(new wait.Group(), out var Ꮡwg);

    Ꮡwg.StartWithContext(ctx, r.RunWithContext);

    wait.UntilWithContext(ctx, Ꮡc.processLoop, time.Second);
    Ꮡwg.Wait();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial bool HasSynced⁔(/*this*/ ref controller c) {
    return c.config.Queue.HasSynced();
}

internal static partial DoneChecker HasSyncedChecker⁔(/*this*/ ref controller c) {
    return c.config.Queue.HasSyncedChecker();
}

internal static @string LastSyncResourceVersion⁔(/*this*/ ж<controller> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.ᏑreflectorMutex.RLock();
    /* defer c.reflectorMutex.RUnlock() */ ᒐd1 = true;
    if (c.reflector == nil) {
        return "";
    }
    return c.reflector.LastSyncResourceVersion();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.ᏑreflectorMutex.RUnlock(); ᒐ.Run(); } }

internal static void processLoop⁔(/*this*/ ref controller c, context.Context ctx) {
    var useBatchProcess = false;
    var (batchQueue, ok) = c.config.Queue._<QueueWithBatch>(ᐧ);
    if (ok && c.config.ProcessBatch != nil && clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.InOrderInformersBatchProcess)) {
        useBatchProcess = true;
    }
    for (;;) {
        var selᴛ1 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return;
        }
        default: {
            error err = default;
            if (useBatchProcess) {
                err = batchQueue.PopBatch(c.config.ProcessBatch, c.config.Process is {} fnᴛ1 ? new PopProcessFunc(fnᴛ1) : null);
            } else {
                (_, err) = c.config.Queue.Pop(c.config.Process is {} fnᴛ2 ? new PopProcessFunc(fnᴛ2) : null);
            }
            if (err != nil) {
                if (errors.Is(err, ErrFIFOClosed)) {
                    return;
                }
            }
            break;
        }}
    }
}

partial interface ResourceEventHandler {
    void OnAdd(any obj, bool isInInitialList);
    void OnUpdate(any oldObj, any newObj);
    void OnDelete(any obj);
}

partial interface Object {
    @string GetName();
    @string GetNamespace();
}

partial interface TypedResourceEventHandler<T, TΔObject> 
    where TΔObject : struct, ObjectΔshape<T>{
    void OnAdd(T obj, bool isInInitialList);
    void OnUpdate(T oldObj, T newObj);
    void OnDelete(DeletedObject<T, TΔObject> obj);
}

partial struct DeletedObject<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    public T OptionalObj;
    public ж<DeletedFinalStateUnknown> FinalStateUnknown;
}

internal static partial ObjectName GetObjectName⁔<T, TΔObject>(/*this*/ DeletedObject<T, TΔObject> d)
    where TΔObject : struct, ObjectΔshape<T>
{
    d = d.ΔClone();

    if (d.FinalStateUnknown != nil) {
        var (@namespace, name, found) = strings.Cut(d.FinalStateUnknown.Key, "/");
        if (!found) {
            return new ObjectName(Name: @namespace);
        }
        return new ObjectName(Namespace: @namespace, Name: name);
    }
    T @null = builtin.GoZero<T>();
    if (AreEqual(d.OptionalObj, @null)) {
        return new ObjectName();
    }
    {
        @string @namespace = TΔObject.GetNamespace(d.OptionalObj); if (len(@namespace) > 0) {
            return new ObjectName(Namespace: @namespace, Name: TΔObject.GetName(d.OptionalObj));
        }
    }
    return new ObjectName(Name: TΔObject.GetName(d.OptionalObj));
}

internal static @string GetName⁔<T, TΔObject>(/*this*/ DeletedObject<T, TΔObject> d)
    where TΔObject : struct, ObjectΔshape<T>
{
    return d.GetObjectName().Name;
}

internal static @string GetNamespace⁔<T, TΔObject>(/*this*/ DeletedObject<T, TΔObject> d)
    where TΔObject : struct, ObjectΔshape<T>
{
    return d.GetObjectName().Namespace;
}

internal static partial @string GetKey⁔<T, TΔObject>(/*this*/ DeletedObject<T, TΔObject> d)
    where TΔObject : struct, ObjectΔshape<T>
{
    d = d.ΔClone();

    if (d.FinalStateUnknown != nil) {
        return d.FinalStateUnknown.Key;
    }
    T @null = builtin.GoZero<T>();
    if (AreEqual(d.OptionalObj, @null)) {
        return "";
    }
    @string @namespace = TΔObject.GetNamespace(d.OptionalObj); if (len(@namespace) > 0) {
        return @namespace + "/"u8 + TΔObject.GetName(d.OptionalObj);
    }
    return TΔObject.GetName(d.OptionalObj);
}

partial struct ResourceEventHandlerFuncs {
    public Action<any> AddFunc;
    public Action<any, any> UpdateFunc;
    public Action<any> DeleteFunc;
}

internal static partial void OnAdd⁔(/*this*/ ResourceEventHandlerFuncs r, any obj, bool isInInitialList) {
    if (r.AddFunc != nil) {
        r.AddFunc(obj);
    }
}

internal static partial void OnUpdate⁔(/*this*/ ResourceEventHandlerFuncs r, any oldObj, any newObj) {
    if (r.UpdateFunc != nil) {
        r.UpdateFunc(oldObj, newObj);
    }
}

internal static partial void OnDelete⁔(/*this*/ ResourceEventHandlerFuncs r, any obj) {
    if (r.DeleteFunc != nil) {
        r.DeleteFunc(obj);
    }
}

partial struct TypedResourceEventHandlerFuncs<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    public Action<T> AddFunc;
    public Action<T, T> UpdateFunc;
    public Action<DeletedObject<T, TΔObject>> DeleteFunc;
}

internal static TypedResourceEventHandler<ж<metav1.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape> _ᴛ1ʗ = new TypedResourceEventHandlerFuncs<ж<metav1.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>();

internal static partial void OnAdd⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerFuncs<T, TΔObject> r, T obj, bool isInInitialList)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.AddFunc != nil) {
        r.AddFunc(obj);
    }
}

internal static partial void OnUpdate⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerFuncs<T, TΔObject> r, T oldObj, T newObj)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.UpdateFunc != nil) {
        r.UpdateFunc(oldObj, newObj);
    }
}

internal static partial void OnDelete⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerFuncs<T, TΔObject> r, DeletedObject<T, TΔObject> obj)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.DeleteFunc != nil) {
        r.DeleteFunc(obj);
    }
}

partial struct ResourceEventHandlerDetailedFuncs {
    public Action<any, bool> AddFunc;
    public Action<any, any> UpdateFunc;
    public Action<any> DeleteFunc;
}

internal static partial void OnAdd⁔(/*this*/ ResourceEventHandlerDetailedFuncs r, any obj, bool isInInitialList) {
    if (r.AddFunc != nil) {
        r.AddFunc(obj, isInInitialList);
    }
}

internal static partial void OnUpdate⁔(/*this*/ ResourceEventHandlerDetailedFuncs r, any oldObj, any newObj) {
    if (r.UpdateFunc != nil) {
        r.UpdateFunc(oldObj, newObj);
    }
}

internal static partial void OnDelete⁔(/*this*/ ResourceEventHandlerDetailedFuncs r, any obj) {
    if (r.DeleteFunc != nil) {
        r.DeleteFunc(obj);
    }
}

partial struct TypedResourceEventHandlerDetailedFuncs<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    public Action<T, bool> AddFunc;
    public Action<T, T> UpdateFunc;
    public Action<DeletedObject<T, TΔObject>> DeleteFunc;
}

internal static TypedResourceEventHandler<ж<metav1.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape> _ᴛ2ʗ = new TypedResourceEventHandlerDetailedFuncs<ж<metav1.ObjectMeta>, v1ꓸObjectMetaжObjectΔshape>();

internal static partial void OnAdd⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, T obj, bool isInInitialList)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.AddFunc != nil) {
        r.AddFunc(obj, isInInitialList);
    }
}

internal static partial void OnUpdate⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, T oldObj, T newObj)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.UpdateFunc != nil) {
        r.UpdateFunc(oldObj, newObj);
    }
}

internal static partial void OnDelete⁔<T, TΔObject>(/*this*/ TypedResourceEventHandlerDetailedFuncs<T, TΔObject> r, DeletedObject<T, TΔObject> obj)
    where TΔObject : struct, ObjectΔshape<T>
{
    if (r.DeleteFunc != nil) {
        r.DeleteFunc(obj);
    }
}

partial struct FilteringResourceEventHandler {
    public Func<any, bool> FilterFunc;
    public ResourceEventHandler Handler;
}

internal static partial void OnAdd⁔(/*this*/ FilteringResourceEventHandler r, any obj, bool isInInitialList) {
    if (!r.FilterFunc(obj)) {
        return;
    }
    r.Handler.OnAdd(obj, isInInitialList);
}

internal static void OnUpdate⁔(/*this*/ FilteringResourceEventHandler r, any oldObj, any newObj) {
    var newer = r.FilterFunc(newObj);
    var older = r.FilterFunc(oldObj);
    switch (ᐧ) {
    case {} when newer && older: {
        r.Handler.OnUpdate(oldObj, newObj);
        break;
    }
    case {} when newer && !older: {
        r.Handler.OnAdd(newObj, false);
        break;
    }
    case {} when !newer && older: {
        r.Handler.OnDelete(oldObj);
        break;
    }
    default: {
        break;
    }}

}

internal static partial void OnDelete⁔(/*this*/ FilteringResourceEventHandler r, any obj) {
    if (!r.FilterFunc(obj)) {
        return;
    }
    r.Handler.OnDelete(obj);
}

partial struct TypedFilteringResourceEventHandler<T, TΔObject>
    where TΔObject : struct, ObjectΔshape<T>
{
    public Func<T, bool> FilterFunc;
    public TypedResourceEventHandler<T, TΔObject> Handler;
}

internal static partial void OnAdd⁔<T, TΔObject>(/*this*/ TypedFilteringResourceEventHandler<T, TΔObject> r, T obj, bool isInInitialList)
    where TΔObject : struct, ObjectΔshape<T>
{
    obj = obj.ΔCopy();

    if (!r.FilterFunc(obj)) {
        return;
    }
    r.Handler.OnAdd(obj, isInInitialList);
}

internal static void OnUpdate⁔<T, TΔObject>(/*this*/ TypedFilteringResourceEventHandler<T, TΔObject> r, T oldObj, T newObj)
    where TΔObject : struct, ObjectΔshape<T>
{
    oldObj = oldObj.ΔCopy();
    newObj = newObj.ΔCopy();

    var newer = r.FilterFunc(newObj);
    var older = r.FilterFunc(oldObj);
    switch (ᐧ) {
    case {} when newer && older: {
        r.Handler.OnUpdate(oldObj, newObj);
        break;
    }
    case {} when newer && !older: {
        r.Handler.OnAdd(newObj, false);
        break;
    }
    case {} when !newer && older: {
        r.Handler.OnDelete(new DeletedObject<T, TΔObject>(OptionalObj: oldObj.ΔCopy()));
        break;
    }
    default: {
        break;
    }}

}

internal static partial void OnDelete⁔<T, TΔObject>(/*this*/ TypedFilteringResourceEventHandler<T, TΔObject> r, DeletedObject<T, TΔObject> obj)
    where TΔObject : struct, ObjectΔshape<T>
{
    obj = obj.ΔClone();

    if (!r.FilterFunc(obj.OptionalObj)) {
        return;
    }
    r.Handler.OnDelete(obj);
}

public static (@string, error) DeletionHandlingMetaNamespaceKeyFunc(any obj) {
    var (d, ok) = obj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
        return (d.Key, default);
    }
    return MetaNamespaceKeyFunc(obj);
}

public static (ObjectName, error) DeletionHandlingObjectToName(any obj) {
    var (d, ok) = obj._<DeletedFinalStateUnknown>(ᐧ); if (ok) {
        return ParseObjectName(d.Key);
    }
    return ObjectToName(obj);
}

partial struct InformerOptions {
    public ж<logr.Logger> Logger;
    public ListerWatcher ListerWatcher;
    public runtime.Object ObjectType;
    public ResourceEventHandler Handler;
    public time.Duration ResyncPeriod;
    public time.Duration MinWatchTimeout;
    public Indexers Indexers;
    public TransformFunc Transform;
    public InformerNameAndResource Identifier;
    public InformerMetricsProvider InformerMetricsProvider;
}

public static (Store, Controller) NewInformerWithOptions(InformerOptions options) {
    Store clientState = default;
    if (options.Indexers == nil) {
        clientState = NewStore(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), WithStoreMetrics(options.Identifier, options.InformerMetricsProvider));
    } else {
        clientState = NewIndexer(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), options.Indexers, WithStoreMetrics(options.Identifier, options.InformerMetricsProvider));
    }
    return (clientState, newInformer(clientState, options, new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)));
}

public static (Store, Controller) NewInformer(ListerWatcher lw, runtime.Object objType, time.Duration resyncPeriod, ResourceEventHandler h) {
    var clientState = NewStore(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc));

    var options = new InformerOptions(
        ListerWatcher: lw,
        ObjectType: objType,
        Handler: h,
        ResyncPeriod: resyncPeriod
    );
    return (clientState, newInformer(clientState, options, new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)));
}

public static (Indexer, Controller) NewIndexerInformer(ListerWatcher lw, runtime.Object objType, time.Duration resyncPeriod, ResourceEventHandler h, Indexers indexers) {
    var clientState = NewIndexer(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), indexers);

    var options = new InformerOptions(
        ListerWatcher: lw,
        ObjectType: objType,
        Handler: h,
        ResyncPeriod: resyncPeriod,
        Indexers: indexers
    );
    return (clientState, newInformer(clientState, options, new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)));
}

public static (Store, Controller) NewTransformingInformer(ListerWatcher lw, runtime.Object objType, time.Duration resyncPeriod, ResourceEventHandler h, TransformFunc transformer) {
    var clientState = NewStore(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc));

    var options = new InformerOptions(
        ListerWatcher: lw,
        ObjectType: objType,
        Handler: h,
        ResyncPeriod: resyncPeriod,
        Transform: transformer
    );
    return (clientState, newInformer(clientState, options, new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)));
}

public static (Indexer, Controller) NewTransformingIndexerInformer(ListerWatcher lw, runtime.Object objType, time.Duration resyncPeriod, ResourceEventHandler h, Indexers indexers, TransformFunc transformer) {
    var clientState = NewIndexer(new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc), indexers);

    var options = new InformerOptions(
        ListerWatcher: lw,
        ObjectType: objType,
        Handler: h,
        ResyncPeriod: resyncPeriod,
        Indexers: indexers,
        Transform: transformer
    );
    return (clientState, newInformer(clientState, options, new KeyFunc(DeletionHandlingMetaNamespaceKeyFunc)));
}

internal static error processDeltas(logr.Logger logger, ResourceEventHandler handler, Store clientState, Deltas deltas, bool isInInitialList, KeyFunc keyFunc) {
    foreach (var (_, d) in range<Delta>(deltas)) {
        var obj = d.Object;

        var exprᴛ1 = d.Type;
        switch (ᐧ) {
        case {} when exprᴛ1 == ReplacedAll: {
            var (info, ok) = obj._<ReplacedAllInfo>(ᐧ);
            if (!ok) {
                return fmt.Errorf("ReplacedAll did not contain ReplacedAllInfo: %T"u8, obj);
            }
            {
                var err = processReplacedAllInfo(logger, handler, info, clientState, isInInitialList, keyFunc); if (err != nil) {
                    return err;
                }
            }
            break;
        }
        case {} when exprᴛ1 == SyncAll: {
            var (_, ok) = obj._<SyncAllInfo>(ᐧ);
            if (!ok) {
                return fmt.Errorf("SyncAll did not contain SyncAllInfo: %T"u8, obj);
            }
            var objs = clientState.List();
            foreach (var (_, objΔ2) in range(objs)) {
                handler.OnUpdate(objΔ2, objΔ2);
            }
            return default;
        }
        case {} when exprᴛ1 == Sync || exprᴛ1 == Replaced || exprᴛ1 == Added || exprᴛ1 == Updated: {
            {
                var (old, exists, err) = clientState.Get(obj); if (err == nil && exists) {
                    var errΔ1 = clientState.Update(obj); if (errΔ1 != nil) {
                        return errΔ1;
                    }
                    handler.OnUpdate(old, obj);
                } else {
                    var errΔ2 = clientState.Add(obj); if (errΔ2 != nil) {
                        return errΔ2;
                    }
                    handler.OnAdd(obj, isInInitialList);
                }
            }
            break;
        }
        case {} when exprᴛ1 == Deleted: {
            {
                var err = clientState.Delete(obj); if (err != nil) {
                    return err;
                }
            }
            handler.OnDelete(obj);
            break;
        }
        case {} when exprᴛ1 == Bookmark: {
            var (info, ok) = obj._<BookmarkInfo>(ᐧ);
            if (!ok) {
                return fmt.Errorf("bookmark delta did not contain BookmarkInfo: %T"u8, obj);
            }
            clientState.Bookmark(info.ResourceVersion);
            break;
        }}

    }
    return default;
}

internal static error processDeltasInBatch(logr.Logger logger, ResourceEventHandler handler, Store clientState, slice<Delta> deltas, bool isInInitialList, KeyFunc keyFunc) {
    var txns = new slice<Transaction>(0);
    var callbacks = new slice<Action>(0);
    var (txnStore, txnSupported) = clientState._<TransactionStore>(ᐧ);
    if (!txnSupported) {
        slice<error> errs = default;
        foreach (var (_, delta) in range(deltas)) {
            var errΔ1 = processDeltas(logger, handler, clientState, new Deltas(new Delta[]{delta}.slice()), isInInitialList, keyFunc); if (errΔ1 != nil) {
                errs = append(errs, errΔ1);
            }
        }
        if (len(errs) > 0) {
            return fmt.Errorf("unexpected error when handling deltas: %v"u8, errs);
        }
        return default;
    }
    foreach (var (_, d) in range(deltas)) {
        var obj = d.Object;
        var exprᴛ1 = d.Type;
        switch (ᐧ) {
        case {} when exprᴛ1 == Sync || exprᴛ1 == Replaced || exprᴛ1 == Added || exprᴛ1 == Updated: {
            {
                var (old, exists, errΔ3) = clientState.Get(obj); if (errΔ3 == nil && exists) {
                    var txn = new Transaction(
                        Type: TransactionTypeUpdate,
                        Object: obj
                    );
                    txns = append(txns, txn);
                    var objʗ1 = obj;
                    var oldʗ1 = old;
                    callbacks = append(callbacks, [GoFunc("processDeltasInBatch.func1")] () => {
                        handler.OnUpdate(oldʗ1, objʗ1);
                    });
                } else {
                    var txn = new Transaction(
                        Type: TransactionTypeAdd,
                        Object: obj
                    );
                    txns = append(txns, txn);
                    var objʗ2 = obj;
                    callbacks = append(callbacks, [GoFunc("processDeltasInBatch.func2")] () => {
                        handler.OnAdd(objʗ2, isInInitialList);
                    });
                }
            }
            break;
        }
        case {} when exprᴛ1 == Deleted: {
            var txn = new Transaction(
                Type: TransactionTypeDelete,
                Object: obj
            );
            txns = append(txns, txn);
            var objʗ3 = obj;
            callbacks = append(callbacks, [GoFunc("processDeltasInBatch.func3")] () => {
                handler.OnDelete(objʗ3);
            });
            break;
        }
        default: {
            return fmt.Errorf("Delta type %s is not supported in batch processing"u8, d.Type);
        }}

    }

    var err = txnStore.Transaction(txns.ꓸꓸꓸ);
    if (err != nil) {
        foreach (var (_, i) in range(err.SuccessfulIndices)) {
            if (i < len(callbacks)) {
                callbacks[i]();
            }
        }
        return fmt.Errorf("not all items in the batch successfully processed: %s"u8, err.Error());
    }
    foreach (var (_, callback) in range(callbacks)) {
        callback();
    }
    return default;
}

internal partial struct processReplacedAllInfo_replacement /*dyn*/ {
    internal any oldObj;
    internal any newObj;
}

internal static error processReplacedAllInfo(logr.Logger logger, ResourceEventHandler handler, ReplacedAllInfo info, Store clientState, bool isInInitialList, KeyFunc keyFunc) {
    ref var deletions = ref heap<slice<DeletedFinalStateUnknown>>(out var Ꮡdeletions);
    ref var replacements = ref heap<slice<processReplacedAllInfo_replacement>>(new slice<processReplacedAllInfo_replacement>(0, len(info.Objects)), out var Ꮡreplacements);

    var err = reconcileReplacement(logger, default, StoreᴠKeyListerGetter.ᐧFrom(clientState), info.Objects, (keyFunc is {} fnᴛ1 ? new Func<any, (@string, error)>(fnᴛ1) : null),
        [GoFunc("processReplacedAllInfo.func1")] (DeletedFinalStateUnknown obj) => {
            Ꮡdeletions.ValueSlot = append(Ꮡdeletions.ValueSlot, obj);
            return default;
        },
        [GoFunc("processReplacedAllInfo.func2")] (any obj) => {
            var (old, exists, errΔ1) = clientState.Get(obj); if (errΔ1 == nil && exists) {
                Ꮡreplacements.ValueSlot = append(Ꮡreplacements.ValueSlot, new processReplacedAllInfo_replacement(newObj: obj, oldObj: old));
            } else {
                Ꮡreplacements.ValueSlot = append(Ꮡreplacements.ValueSlot, new processReplacedAllInfo_replacement(newObj: obj));
            }
            return default;
        });
    if (err != nil) {
        return err;
    }

    var errΔ2 = clientState.Replace(info.Objects, info.ResourceVersion); if (errΔ2 != nil) {
        return errΔ2;
    }
    foreach (var (_, objToDelete) in range(deletions)) {
        handler.OnDelete(objToDelete);
    }
    foreach (var (_, r) in range(replacements)) {
        if (r.oldObj != nil) {
            handler.OnUpdate(r.oldObj, r.newObj);
        } else {
            handler.OnAdd(r.newObj, isInInitialList);
        }
    }
    return default;
}

internal static Controller newInformer(Store clientState, InformerOptions options, KeyFunc keyFunc) {
    ref var logger = ref heap<logr.Logger>(klog.Background(), out var Ꮡlogger);
    if (options.Logger != nil) {
        logger = options.Logger.Value;
    }
    (logger, var fifo) = newQueueFIFO(logger, options.ObjectType, clientState, options.Transform, options.Identifier, options.InformerMetricsProvider);

        var loggerʗ1 = logger;
        var optionsʗ1 = options;

        var loggerʗ2 = logger;
        var optionsʗ2 = options;
    var cfg = Ꮡ(new Config(
        Queue: fifo,
        ListerWatcher: options.ListerWatcher,
        ObjectType: options.ObjectType,
        FullResyncPeriod: options.ResyncPeriod,
        MinWatchTimeout: options.MinWatchTimeout,

        Process: [GoFunc("newInformer.func1")] (any obj, bool isInInitialList) => {
            var (deltas, ok) = obj._<Deltas>(ᐧ); if (ok) {
                return processDeltas(loggerʗ1, optionsʗ1.Handler, clientState, deltas, isInInitialList, keyFunc);
            }
            return errors.New("object given as Process argument is not Deltas");
        },
        ProcessBatch: [GoFunc("newInformer.func2")] (slice<Delta> deltaList, bool isInInitialList) => processDeltasInBatch(loggerʗ2, optionsʗ2.Handler, clientState, deltaList, isInInitialList, keyFunc)
    ));
    return New(cfg);
}

internal static partial (logr.Logger, Queue) newQueueFIFO(logr.Logger loggerʗp, any objectType, Store clientState, TransformFunc transform, InformerNameAndResource identifier, InformerMetricsProvider metricsProvider) {
    ref var logger = ref heap(loggerʗp, out var Ꮡlogger);

    if (clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.InOrderInformers)) {
        var options = new RealFIFOOptions(
            Logger: Ꮡlogger,
            Name: fmt.Sprintf("RealFIFO %T"u8, objectType),
            KeyFunction: new KeyFunc(MetaNamespaceKeyFunc),
            Transformer: transform,
            Identifier: identifier,
            MetricsProvider: metricsProvider
        );
        if (clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.AtomicFIFO)) {
            options.AtomicEvents = true;
            options.UnlockWhileProcessing = clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.UnlockWhileProcessingFIFO);
            options.EmitDeltaTypeBookmark = true;
        } else {
            options.KnownObjects = StoreᴠKeyListerGetter.ᐧFrom(clientState);
        }
        var f = NewRealFIFOWithOptions(options);
        return (f.logger, new RealFIFOжQueue(f));
    } else {
        var f = NewDeltaFIFOWithOptions(new DeltaFIFOOptions(
            Logger: Ꮡlogger,
            Name: fmt.Sprintf("DeltaFIFO %T"u8, objectType),
            KnownObjects: StoreᴠKeyListerGetter.ᐧFrom(clientState),
            EmitDeltaTypeReplaced: true,
            Transformer: transform
        ));
        return (f.logger, new DeltaFIFOжQueue(f));
    }
}

} // end cache_package
