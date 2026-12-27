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

global using CSIStorageCapacityIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>;
global using CSIStorageCapacityHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>;
global using CSIStorageCapacityDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>;
global using CSIStorageCapacityFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>;
global using CSIStorageCapacityIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>;
global using DeletedCSIStorageCapacity = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>>;

namespace go.k8s.io.client_go.informers.storage;

using context = context_package;
using time = time_package;
using apistoragev1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using storagev1alpha1 = global::go.k8s.io.client_go.listers.storage.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.storage;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;

partial class v1alpha1_package {

partial interface CSIStorageCapacityInformer {
    cache.SharedIndexInformer Informer();
    storagev1alpha1.CSIStorageCapacityLister Lister();
}

partial interface TypedCSIStorageCapacityInformer {
    cache.SharedIndexInformer Informer();
    CSIStorageCapacityIndexInformer TypedInformer();
    storagev1alpha1.CSIStorageCapacityLister Lister();
}

partial struct cSIStorageCapacityInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewCSIStorageCapacityInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCSIStorageCapacityInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CSIStorageCapacityIndexInformer NewTypedCSIStorageCapacityInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CSIStorageCapacityIndexers indexers) {
    return NewTypedCSIStorageCapacityInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCSIStorageCapacityInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSIStorageCapacityInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CSIStorageCapacityIndexInformer NewTypedFilteredCSIStorageCapacityInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CSIStorageCapacityIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSIStorageCapacityInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCSIStorageCapacityInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedCSIStorageCapacityInformerWithOptions(client, @namespace, options);
}

public static CSIStorageCapacityIndexInformer NewTypedCSIStorageCapacityInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1alpha1", Resource: "csistoragecapacitys");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.CSIStorageCapacity>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.CSIStorageCapacity>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCSIStorageCapacityInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1alpha1().CSIStorageCapacities(@namespace).List(context.Background(), opts);
                return (new apistoragev1alpha1.CSIStorageCapacityListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCSIStorageCapacityInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1alpha1().CSIStorageCapacities(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCSIStorageCapacityInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1alpha1().CSIStorageCapacities(@namespace).List(ctx, opts);
                return (new apistoragev1alpha1.CSIStorageCapacityListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCSIStorageCapacityInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1alpha1().CSIStorageCapacities(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apistoragev1alpha1.CSIStorageCapacityжObject(Ꮡ(new apistoragev1alpha1.CSIStorageCapacity())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref cSIStorageCapacityInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedCSIStorageCapacityInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<cSIStorageCapacityInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CSIStorageCapacityIndexInformer TypedInformer⁔(/*this*/ ж<cSIStorageCapacityInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.CSIStorageCapacity>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.CSIStorageCapacity>>>(f.factory.InformerFor(new apistoragev1alpha1.CSIStorageCapacityжObject(Ꮡ(new apistoragev1alpha1.CSIStorageCapacity())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1alpha1.CSIStorageCapacityLister Lister⁔(/*this*/ ж<cSIStorageCapacityInformer> Ꮡf) {
    return storagev1alpha1.NewCSIStorageCapacityLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCSIStorageCapacityInformer ToTypedCSIStorageCapacityInformer(CSIStorageCapacityInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCSIStorageCapacityInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new cSIStorageCapacityTypedInformerAdapterжTypedCSIStorageCapacityInformer(Ꮡ(new cSIStorageCapacityTypedInformerAdapter(informer)));
}

partial struct cSIStorageCapacityTypedInformerAdapter {
    /*embed*/ public CSIStorageCapacityInformer CSIStorageCapacityInformer;
}

internal static CSIStorageCapacityIndexInformer TypedInformer⁔(/*this*/ ref cSIStorageCapacityTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.CSIStorageCapacity>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.CSIStorageCapacity>>>(a.CSIStorageCapacityInformer.Informer());
}

public static CSIStorageCapacityIndexInformer ToCSIStorageCapacityIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CSIStorageCapacityIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.CSIStorageCapacity>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.CSIStorageCapacity>>>(informer);
}

} // end v1alpha1_package
