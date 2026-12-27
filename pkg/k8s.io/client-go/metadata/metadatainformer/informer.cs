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

namespace go.k8s.io.client_go.metadata;

using context = context_package;
using sync = sync_package;
using time = time_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using informers = global::go.k8s.io.client_go.informers_package;
using metadata = global::go.k8s.io.client_go.metadata_package;
using metadatalister = global::go.k8s.io.client_go.metadata.metadatalister_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.metadata;
using global::go.k8s.io.client_go.tools;
using ꓸꓸꓸSharedInformerOption = variadic<metadatainformer_package.SharedInformerOption>;

partial class metadatainformer_package {

public delegate ж<metadataSharedInformerFactory> SharedInformerOption(ж<metadataSharedInformerFactory> _);

public static SharedInformerOption WithTransform(cache.TransformFunc transform) {
    return [GoFunc("WithTransform.func1")] (ж<metadataSharedInformerFactory> factory) => {
        factory.transform = transform;
        return factory;
    };
}

public static SharedInformerFactory NewSharedInformerFactory(metadata.Interface client, time.Duration defaultResync) {
    return NewFilteredSharedInformerFactory(client, defaultResync, metav1.NamespaceAll, default);
}

public static SharedInformerFactory NewFilteredSharedInformerFactory(metadata.Interface client, time.Duration defaultResync, @string @namespace, TweakListOptionsFunc tweakListOptions) {
    return new metadataSharedInformerFactoryжSharedInformerFactory(Ꮡ(new metadataSharedInformerFactory(
        client: client,
        defaultResync: defaultResync,
        @namespace: @namespace,
        informers: new map<schema.GroupVersionResource, informers.GenericInformer>{},
        startedInformers: new map<schema.GroupVersionResource, bool>(),
        tweakListOptions: tweakListOptions
    )));
}

public static SharedInformerFactory NewSharedInformerFactoryWithOptions(metadata.Interface client, time.Duration defaultResync, params ꓸꓸꓸSharedInformerOption optionsʗp) {
    var options = optionsʗp.sslice();

    var factory = Ꮡ(new metadataSharedInformerFactory(
        client: client,
        @namespace: v1.NamespaceAll,
        defaultResync: defaultResync,
        informers: new map<schema.GroupVersionResource, informers.GenericInformer>{},
        startedInformers: new map<schema.GroupVersionResource, bool>()
    ));

    foreach (var (_, opt) in range(options)) {
        factory = opt(factory);
    }

    return new metadataSharedInformerFactoryжSharedInformerFactory(factory);
}

public partial struct metadataSharedInformerFactory {
    internal metadata.Interface client;
    internal time.Duration defaultResync;
    internal @string @namespace;
    internal cache.TransformFunc transform;
    internal sync.Mutex @lock;
    internal map<schema.GroupVersionResource, informers.GenericInformer> informers;
    internal map<schema.GroupVersionResource, bool> startedInformers;
    internal TweakListOptionsFunc tweakListOptions;
    internal sync.WaitGroup wg;
    internal bool shuttingDown;
}

internal static SharedInformerFactory _ᴛ1ʗ = new metadataSharedInformerFactoryжSharedInformerFactory(Ꮡ(new metadataSharedInformerFactory()));

internal static informers.GenericInformer ForResource⁔(/*this*/ ж<metadataSharedInformerFactory> Ꮡf, schema.GroupVersionResource gvr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var key = gvr;
    var (informer, exists) = f.informers[key, ꟷ];
    if (exists) {
        return informer;
    }

    informer = NewFilteredMetadataInformer(f.client, gvr, f.@namespace, f.defaultResync, new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), f.tweakListOptions);
    informer.Informer().SetTransform(f.transform);
    f.informers[key] = informer;

    return informer;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void Start⁔(/*this*/ ж<metadataSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) {
    Ꮡf.StartWithContext(wait.ContextForChannel(stopCh));
}

internal static partial void StartWithContext⁔(/*this*/ ж<metadataSharedInformerFactory> Ꮡf, context.Context ctx) { GoFrame ᒐ = default; try {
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
            goǃ([GoFunc("(*metadataSharedInformerFactory).StartWithContext.func1")] () => { GoFrame ᒐ = default; try {
                defer(Ꮡf.Ꮡwg.Done, ref ᒐ);
                informerʗ1.RunWithContext(ctx);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
            f.startedInformers[informerType] = true;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static map<schema.GroupVersionResource, bool> WaitForCacheSync⁔(/*this*/ ж<metadataSharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) {
    var informers = func([GoFunc("(*metadataSharedInformerFactory).WaitForCacheSync.func1")] map<schema.GroupVersionResource, cache.SharedIndexInformer> () => { GoFrame ᒐ = default; try {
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

internal static void Shutdown⁔(/*this*/ ж<metadataSharedInformerFactory> Ꮡf) { GoFrame ᒐ = default; try {
    ref var f = ref Ꮡf.DerefOrNull();

    defer(Ꮡf.Ꮡwg.Wait, ref ᒐ);

    f.@lock.Lock();
    defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);
    f.shuttingDown = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static informers.GenericInformer NewFilteredMetadataInformer(metadata.Interface client, schema.GroupVersionResource gvr, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, TweakListOptionsFunc tweakListOptions) {
                var gvrʗ1 = gvr;

                var gvrʗ2 = gvr;

                var gvrʗ3 = gvr;

                var gvrʗ4 = gvr;
    return new metadataInformerжGenericInformer(Ꮡ(new metadataInformer(
        gvr: gvr,
        informer: cache.NewSharedIndexInformer(
            cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
                ListFunc: [GoFunc("NewFilteredMetadataInformer.func1")] (metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    var (ᴛ1, ᴛ2) = client.Resource(gvrʗ1).Namespace(@namespace).List(context.Background(), options);
                    return (new metav1.PartialObjectMetadataListжObject(ᴛ1), ᴛ2);
                },
                WatchFunc: [GoFunc("NewFilteredMetadataInformer.func2")] (metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    return client.Resource(gvrʗ2).Namespace(@namespace).Watch(context.Background(), options);
                },
                ListWithContextFunc: [GoFunc("NewFilteredMetadataInformer.func3")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    var (ᴛ3, ᴛ4) = client.Resource(gvrʗ3).Namespace(@namespace).List(ctx, options);
                    return (new metav1.PartialObjectMetadataListжObject(ᴛ3), ᴛ4);
                },
                WatchFuncWithContext: [GoFunc("NewFilteredMetadataInformer.func4")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
                    ref var options = ref heap(optionsʗp, out var Ꮡoptions);
                    if (tweakListOptions != nil) {
                        tweakListOptions(Ꮡoptions);
                    }
                    return client.Resource(gvrʗ4).Namespace(@namespace).Watch(ctx, options);
                }
            )), client),
            new metav1.PartialObjectMetadataжObject(Ꮡ(new metav1.PartialObjectMetadata())),
            resyncPeriod,
            indexers)
    )));
}

partial struct metadataInformer {
    internal cache.SharedIndexInformer informer;
    internal schema.GroupVersionResource gvr;
}

internal static informers.GenericInformer _ᴛ2ʗ = new metadataInformerжGenericInformer(Ꮡ(new metadataInformer()));

internal static cache.SharedIndexInformer Informer⁔(/*this*/ ref metadataInformer d) {
    return d.informer;
}

internal static partial cache.GenericLister Lister⁔(/*this*/ ref metadataInformer d) {
    return metadatalister.NewRuntimeObjectShim(metadatalister.New(d.informer.GetIndexer(), d.gvr));
}

} // end metadatainformer_package
