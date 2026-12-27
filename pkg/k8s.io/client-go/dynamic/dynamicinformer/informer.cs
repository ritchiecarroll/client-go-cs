/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.dynamic;

using context = context_package;
using sync = sync_package;
using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using dynamic = global::go.k8s.io.client_go.dynamic_package;
using dynamiclister = global::go.k8s.io.client_go.dynamic.dynamiclister_package;
using informers = global::go.k8s.io.client_go.informers_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.dynamic;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class dynamicinformer_package {

public static DynamicSharedInformerFactory NewDynamicSharedInformerFactory(dynamic.Interface client, time.Duration defaultResync) {
    return NewFilteredDynamicSharedInformerFactory(client, defaultResync, metav1.NamespaceAll, default);
}

public static DynamicSharedInformerFactory NewFilteredDynamicSharedInformerFactory(dynamic.Interface client, time.Duration defaultResync, @string @namespace, TweakListOptionsFunc tweakListOptions) {
    return new dynamicSharedInformerFactoryжDynamicSharedInformerFactory(Ꮡ(new dynamicSharedInformerFactory(
        client: client,
        defaultResync: defaultResync,
        @namespace: @namespace,
        informers: new map<schema.GroupVersionResource, informers.GenericInformer>{},
        startedInformers: new map<schema.GroupVersionResource, bool>(),
        tweakListOptions: tweakListOptions
    )));
}

partial struct dynamicSharedInformerFactory {
    internal dynamic.Interface client;
    internal time.Duration defaultResync;
    internal @string @namespace;
    internal sync.Mutex @lock;
    internal map<schema.GroupVersionResource, informers.GenericInformer> informers;
    internal map<schema.GroupVersionResource, bool> startedInformers;
    internal TweakListOptionsFunc tweakListOptions;
    internal sync.WaitGroup wg;
    internal bool shuttingDown;
}

internal static DynamicSharedInformerFactory _ᴛ1ʗ = new dynamicSharedInformerFactoryжDynamicSharedInformerFactory(Ꮡ(new dynamicSharedInformerFactory()));

internal static informers.GenericInformer ForResource⁔(/*this*/ ж<dynamicSharedInformerFactory> Ꮡf, schema.GroupVersionResource gvr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var key = gvr;
    var (informer, exists) = f.informers[key, ꟷ];
    if (exists) {
        return informer;
    }

    informer = NewFilteredDynamicInformer(f.client, gvr, f.@namespace, f.defaultResync, new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), f.tweakListOptions);
    f.informers[key] = informer;

    return informer;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static partial void Start⁔(/*this*/ ж<dynamicSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);

    if (f.shuttingDown) {
        return;
    }

    foreach (var (informerType, informer) in f.informers) {
        if (!f.startedInformers[informerType]) {
            Ꮡf.Ꮡwg.Add(1);
            var informerΔ1 = informer.Informer();
            var informerʗ1 = informerΔ1;
            var stopChʗ1 = stopCh;
            goǃ([GoFunc("(*dynamicSharedInformerFactory).Start.func1")] () => { GoFrame ᒐ = default; try {
                defer(Ꮡf.Ꮡwg.Done, ref ᒐ);
                informerʗ1.Run(stopChʗ1);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
            f.startedInformers[informerType] = true;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static map<schema.GroupVersionResource, bool> WaitForCacheSync⁔(/*this*/ ж<dynamicSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) {
    var informers = func([GoFunc("(*dynamicSharedInformerFactory).WaitForCacheSync.func1")] map<schema.GroupVersionResource, cache.SharedIndexInformer> () => { GoFrame ᒐ = default; try {
        Ꮡf.Value.@lock.Lock();
        defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);

        var informersΔ1 = new map<schema.GroupVersionResource, cache.SharedIndexInformer>{};
        foreach (var (informerType, informer) in Ꮡf.Value.informers) {
            if (Ꮡf.Value.startedInformers[informerType]) {
                informersΔ1[informerType] = informer.Informer();
            }
        }
        return informersΔ1;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();

    var res = new map<schema.GroupVersionResource, bool>{};
    foreach (var (informType, informer) in informers) {
        res[informType] = cache.WaitForCacheSync(stopCh, new cache.InformerSynced(informer.HasSynced));
    }
    return res;
}

internal static void Shutdown⁔(/*this*/ ж<dynamicSharedInformerFactory> Ꮡf) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    defer(Ꮡf.Ꮡwg.Wait, ref ᒐ);

    f.@lock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);
    f.shuttingDown = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static informers.GenericInformer NewFilteredDynamicInformer(dynamic.Interface client, schema.GroupVersionResource gvr, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, TweakListOptionsFunc tweakListOptions) {
                var gvrʗ1 = gvr;

                var gvrʗ2 = gvr;

                var gvrʗ3 = gvr;

                var gvrʗ4 = gvr;
    return new dynamicInformerжGenericInformer(Ꮡ(new dynamicInformer(
        gvr: gvr,
        informer: cache.NewSharedIndexInformerWithOptions(
            cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
                ListFunc: [GoFunc("NewFilteredDynamicInformer.func1")] (metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    var (ᴛ1, ᴛ2) = client.Resource(gvrʗ1).Namespace(@namespace).List(context.Background(), options);
                    return (new unstructured.UnstructuredListжObject(ᴛ1), ᴛ2);
                },
                WatchFunc: [GoFunc("NewFilteredDynamicInformer.func2")] (metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    return client.Resource(gvrʗ2).Namespace(@namespace).Watch(context.Background(), options);
                },
                ListWithContextFunc: [GoFunc("NewFilteredDynamicInformer.func3")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    var (ᴛ3, ᴛ4) = client.Resource(gvrʗ3).Namespace(@namespace).List(ctx, options);
                    return (new unstructured.UnstructuredListжObject(ᴛ3), ᴛ4);
                },
                WatchFuncWithContext: [GoFunc("NewFilteredDynamicInformer.func4")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    return client.Resource(gvrʗ4).Namespace(@namespace).Watch(ctx, options);
                }
            )), client),
            new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured())),
            new cache.SharedIndexInformerOptions(
                ResyncPeriod: resyncPeriod,
                Indexers: indexers,
                ObjectDescription: gvr.String()
            ))
    )));
}

partial struct dynamicInformer {
    internal cache.SharedIndexInformer informer;
    internal schema.GroupVersionResource gvr;
}

internal static informers.GenericInformer _ᴛ2ʗ = new dynamicInformerжGenericInformer(Ꮡ(new dynamicInformer()));

internal static cache.SharedIndexInformer Informer⁔(/*this*/ ref dynamicInformer d) {
    return d.informer;
}

internal static partial cache.GenericLister Lister⁔(/*this*/ ref dynamicInformer d) {
    return dynamiclister.NewRuntimeObjectShim(dynamiclister.New(d.informer.GetIndexer(), d.gvr));
}

} // end dynamicinformer_package
