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

global using StorageVersionMigrationIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>>;
global using StorageVersionMigrationHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>>;
global using StorageVersionMigrationDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>>;
global using StorageVersionMigrationFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>>;
global using StorageVersionMigrationIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>;
global using DeletedStorageVersionMigration = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>>;

namespace go.k8s.io.client_go.informers.storagemigration;

using context = context_package;
using time = time_package;
using apistoragemigrationv1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using storagemigrationv1beta1 = global::go.k8s.io.client_go.listers.storagemigration.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.storagemigration;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;

partial class v1beta1_package {

partial interface StorageVersionMigrationInformer {
    cache.SharedIndexInformer Informer();
    storagemigrationv1beta1.StorageVersionMigrationLister Lister();
}

partial interface TypedStorageVersionMigrationInformer {
    cache.SharedIndexInformer Informer();
    StorageVersionMigrationIndexInformer TypedInformer();
    storagemigrationv1beta1.StorageVersionMigrationLister Lister();
}

partial struct storageVersionMigrationInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewStorageVersionMigrationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewStorageVersionMigrationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static StorageVersionMigrationIndexInformer NewTypedStorageVersionMigrationInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageVersionMigrationIndexers indexers) {
    return NewTypedStorageVersionMigrationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredStorageVersionMigrationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageVersionMigrationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static StorageVersionMigrationIndexInformer NewTypedFilteredStorageVersionMigrationInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageVersionMigrationIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageVersionMigrationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewStorageVersionMigrationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedStorageVersionMigrationInformerWithOptions(client, options);
}

public static StorageVersionMigrationIndexInformer NewTypedStorageVersionMigrationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storagemigration.k8s.io", Version: "v1beta1", Resource: "storageversionmigrations");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragemigrationv1beta1.StorageVersionMigration>, cache.ObjectΔshapeDyn<ж<apistoragemigrationv1beta1.StorageVersionMigration>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedStorageVersionMigrationInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StoragemigrationV1beta1().StorageVersionMigrations().List(context.Background(), opts);
                return (new apistoragemigrationv1beta1.StorageVersionMigrationListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedStorageVersionMigrationInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StoragemigrationV1beta1().StorageVersionMigrations().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedStorageVersionMigrationInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StoragemigrationV1beta1().StorageVersionMigrations().List(ctx, opts);
                return (new apistoragemigrationv1beta1.StorageVersionMigrationListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedStorageVersionMigrationInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StoragemigrationV1beta1().StorageVersionMigrations().Watch(ctx, opts);
            }
        )), client),
        new apistoragemigrationv1beta1.StorageVersionMigrationжObject(Ꮡ(new apistoragemigrationv1beta1.StorageVersionMigration())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref storageVersionMigrationInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedStorageVersionMigrationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<storageVersionMigrationInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial StorageVersionMigrationIndexInformer TypedInformer⁔(/*this*/ ж<storageVersionMigrationInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragemigrationv1beta1.StorageVersionMigration>, cache.ObjectΔshapeDyn<ж<apistoragemigrationv1beta1.StorageVersionMigration>>>(f.factory.InformerFor(new apistoragemigrationv1beta1.StorageVersionMigrationжObject(Ꮡ(new apistoragemigrationv1beta1.StorageVersionMigration())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagemigrationv1beta1.StorageVersionMigrationLister Lister⁔(/*this*/ ж<storageVersionMigrationInformer> Ꮡf) {
    return storagemigrationv1beta1.NewStorageVersionMigrationLister(Ꮡf.Informer().GetIndexer());
}

public static TypedStorageVersionMigrationInformer ToTypedStorageVersionMigrationInformer(StorageVersionMigrationInformer informer) {
    var (informerΔ1, ok) = informer._<TypedStorageVersionMigrationInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new storageVersionMigrationTypedInformerAdapterжTypedStorageVersionMigrationInformer(Ꮡ(new storageVersionMigrationTypedInformerAdapter(informer)));
}

partial struct storageVersionMigrationTypedInformerAdapter {
    /*embed*/ public StorageVersionMigrationInformer StorageVersionMigrationInformer;
}

internal static StorageVersionMigrationIndexInformer TypedInformer⁔(/*this*/ ref storageVersionMigrationTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragemigrationv1beta1.StorageVersionMigration>, cache.ObjectΔshapeDyn<ж<apistoragemigrationv1beta1.StorageVersionMigration>>>(a.StorageVersionMigrationInformer.Informer());
}

public static StorageVersionMigrationIndexInformer ToStorageVersionMigrationIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<StorageVersionMigrationIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragemigrationv1beta1.StorageVersionMigration>, cache.ObjectΔshapeDyn<ж<apistoragemigrationv1beta1.StorageVersionMigration>>>(informer);
}

} // end v1beta1_package
