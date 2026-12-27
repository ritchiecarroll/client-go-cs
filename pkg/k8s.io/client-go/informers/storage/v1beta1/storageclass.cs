/*
Copyright The Kubernetes Authors.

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

global using StorageClassIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>>;
global using StorageClassHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>>;
global using StorageClassDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>>;
global using StorageClassFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>>;
global using StorageClassIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>;
global using DeletedStorageClass = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.StorageClass>>>;

namespace go.k8s.io.client_go.informers.storage;

using context = context_package;
using time = time_package;
using apistoragev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using storagev1beta1 = global::go.k8s.io.client_go.listers.storage.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.storage;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;

partial class v1beta1_package {

partial interface StorageClassInformer {
    cache.SharedIndexInformer Informer();
    storagev1beta1.StorageClassLister Lister();
}

partial interface TypedStorageClassInformer {
    cache.SharedIndexInformer Informer();
    StorageClassIndexInformer TypedInformer();
    storagev1beta1.StorageClassLister Lister();
}

partial struct storageClassInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewStorageClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewStorageClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static StorageClassIndexInformer NewTypedStorageClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageClassIndexers indexers) {
    return NewTypedStorageClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredStorageClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static StorageClassIndexInformer NewTypedFilteredStorageClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageClassIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewStorageClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedStorageClassInformerWithOptions(client, options);
}

public static StorageClassIndexInformer NewTypedStorageClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1beta1", Resource: "storageclasss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.StorageClass>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.StorageClass>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedStorageClassInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1beta1().StorageClasses().List(context.Background(), opts);
                return (new apistoragev1beta1.StorageClassListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedStorageClassInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1beta1().StorageClasses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedStorageClassInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1beta1().StorageClasses().List(ctx, opts);
                return (new apistoragev1beta1.StorageClassListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedStorageClassInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1beta1().StorageClasses().Watch(ctx, opts);
            }
        )), client),
        new apistoragev1beta1.StorageClassжObject(Ꮡ(new apistoragev1beta1.StorageClass())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref storageClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedStorageClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<storageClassInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial StorageClassIndexInformer TypedInformer⁔(/*this*/ ж<storageClassInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.StorageClass>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.StorageClass>>>(f.factory.InformerFor(new apistoragev1beta1.StorageClassжObject(Ꮡ(new apistoragev1beta1.StorageClass())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1beta1.StorageClassLister Lister⁔(/*this*/ ж<storageClassInformer> Ꮡf) {
    return storagev1beta1.NewStorageClassLister(Ꮡf.Informer().GetIndexer());
}

public static TypedStorageClassInformer ToTypedStorageClassInformer(StorageClassInformer informer) {
    var (informerΔ1, ok) = informer._<TypedStorageClassInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new storageClassTypedInformerAdapterжTypedStorageClassInformer(Ꮡ(new storageClassTypedInformerAdapter(informer)));
}

partial struct storageClassTypedInformerAdapter {
    /*embed*/ public StorageClassInformer StorageClassInformer;
}

internal static StorageClassIndexInformer TypedInformer⁔(/*this*/ ref storageClassTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.StorageClass>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.StorageClass>>>(a.StorageClassInformer.Informer());
}

public static StorageClassIndexInformer ToStorageClassIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<StorageClassIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.StorageClass>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.StorageClass>>>(informer);
}

} // end v1beta1_package
