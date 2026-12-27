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

global using StorageVersionIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>>;
global using StorageVersionHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>>;
global using StorageVersionDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>>;
global using StorageVersionFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>>;
global using StorageVersionIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>;
global using DeletedStorageVersion = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>>;

namespace go.k8s.io.client_go.informers.apiserverinternal;

using context = context_package;
using time = time_package;
using apiapiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.client_go.listers.apiserverinternal.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;

partial class v1alpha1_package {

partial interface StorageVersionInformer {
    cache.SharedIndexInformer Informer();
    apiserverinternalv1alpha1.StorageVersionLister Lister();
}

partial interface TypedStorageVersionInformer {
    cache.SharedIndexInformer Informer();
    StorageVersionIndexInformer TypedInformer();
    apiserverinternalv1alpha1.StorageVersionLister Lister();
}

partial struct storageVersionInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewStorageVersionInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewStorageVersionInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static StorageVersionIndexInformer NewTypedStorageVersionInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageVersionIndexers indexers) {
    return NewTypedStorageVersionInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredStorageVersionInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageVersionInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static StorageVersionIndexInformer NewTypedFilteredStorageVersionInformer(kubernetes.Interface client, time.Duration resyncPeriod, StorageVersionIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStorageVersionInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewStorageVersionInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedStorageVersionInformerWithOptions(client, options);
}

public static StorageVersionIndexInformer NewTypedStorageVersionInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "internal.apiserver.k8s.io", Version: "v1alpha1", Resource: "storageversions");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiapiserverinternalv1alpha1.StorageVersion>, cache.ObjectΔshapeDyn<ж<apiapiserverinternalv1alpha1.StorageVersion>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedStorageVersionInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.InternalV1alpha1().StorageVersions().List(context.Background(), opts);
                return (new apiapiserverinternalv1alpha1.StorageVersionListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedStorageVersionInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.InternalV1alpha1().StorageVersions().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedStorageVersionInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.InternalV1alpha1().StorageVersions().List(ctx, opts);
                return (new apiapiserverinternalv1alpha1.StorageVersionListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedStorageVersionInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.InternalV1alpha1().StorageVersions().Watch(ctx, opts);
            }
        )), client),
        new apiapiserverinternalv1alpha1.StorageVersionжObject(Ꮡ(new apiapiserverinternalv1alpha1.StorageVersion())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref storageVersionInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedStorageVersionInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<storageVersionInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial StorageVersionIndexInformer TypedInformer⁔(/*this*/ ж<storageVersionInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiapiserverinternalv1alpha1.StorageVersion>, cache.ObjectΔshapeDyn<ж<apiapiserverinternalv1alpha1.StorageVersion>>>(f.factory.InformerFor(new apiapiserverinternalv1alpha1.StorageVersionжObject(Ꮡ(new apiapiserverinternalv1alpha1.StorageVersion())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial apiserverinternalv1alpha1.StorageVersionLister Lister⁔(/*this*/ ж<storageVersionInformer> Ꮡf) {
    return apiserverinternalv1alpha1.NewStorageVersionLister(Ꮡf.Informer().GetIndexer());
}

public static TypedStorageVersionInformer ToTypedStorageVersionInformer(StorageVersionInformer informer) {
    var (informerΔ1, ok) = informer._<TypedStorageVersionInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new storageVersionTypedInformerAdapterжTypedStorageVersionInformer(Ꮡ(new storageVersionTypedInformerAdapter(informer)));
}

partial struct storageVersionTypedInformerAdapter {
    /*embed*/ public StorageVersionInformer StorageVersionInformer;
}

internal static StorageVersionIndexInformer TypedInformer⁔(/*this*/ ref storageVersionTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiapiserverinternalv1alpha1.StorageVersion>, cache.ObjectΔshapeDyn<ж<apiapiserverinternalv1alpha1.StorageVersion>>>(a.StorageVersionInformer.Informer());
}

public static StorageVersionIndexInformer ToStorageVersionIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<StorageVersionIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiapiserverinternalv1alpha1.StorageVersion>, cache.ObjectΔshapeDyn<ж<apiapiserverinternalv1alpha1.StorageVersion>>>(informer);
}

} // end v1alpha1_package
