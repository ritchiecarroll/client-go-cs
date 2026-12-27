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

global using CSIDriverIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>>;
global using CSIDriverHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>>;
global using CSIDriverDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>>;
global using CSIDriverFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>>;
global using CSIDriverIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>;
global using DeletedCSIDriver = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSIDriver>>>;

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

partial interface CSIDriverInformer {
    cache.SharedIndexInformer Informer();
    storagev1beta1.CSIDriverLister Lister();
}

partial interface TypedCSIDriverInformer {
    cache.SharedIndexInformer Informer();
    CSIDriverIndexInformer TypedInformer();
    storagev1beta1.CSIDriverLister Lister();
}

partial struct cSIDriverInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewCSIDriverInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCSIDriverInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CSIDriverIndexInformer NewTypedCSIDriverInformer(kubernetes.Interface client, time.Duration resyncPeriod, CSIDriverIndexers indexers) {
    return NewTypedCSIDriverInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCSIDriverInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSIDriverInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CSIDriverIndexInformer NewTypedFilteredCSIDriverInformer(kubernetes.Interface client, time.Duration resyncPeriod, CSIDriverIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSIDriverInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCSIDriverInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedCSIDriverInformerWithOptions(client, options);
}

public static CSIDriverIndexInformer NewTypedCSIDriverInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1beta1", Resource: "csidrivers");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSIDriver>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSIDriver>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCSIDriverInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1beta1().CSIDrivers().List(context.Background(), opts);
                return (new apistoragev1beta1.CSIDriverListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCSIDriverInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1beta1().CSIDrivers().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCSIDriverInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1beta1().CSIDrivers().List(ctx, opts);
                return (new apistoragev1beta1.CSIDriverListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCSIDriverInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1beta1().CSIDrivers().Watch(ctx, opts);
            }
        )), client),
        new apistoragev1beta1.CSIDriverжObject(Ꮡ(new apistoragev1beta1.CSIDriver())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref cSIDriverInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedCSIDriverInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<cSIDriverInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CSIDriverIndexInformer TypedInformer⁔(/*this*/ ж<cSIDriverInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSIDriver>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSIDriver>>>(f.factory.InformerFor(new apistoragev1beta1.CSIDriverжObject(Ꮡ(new apistoragev1beta1.CSIDriver())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1beta1.CSIDriverLister Lister⁔(/*this*/ ж<cSIDriverInformer> Ꮡf) {
    return storagev1beta1.NewCSIDriverLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCSIDriverInformer ToTypedCSIDriverInformer(CSIDriverInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCSIDriverInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new cSIDriverTypedInformerAdapterжTypedCSIDriverInformer(Ꮡ(new cSIDriverTypedInformerAdapter(informer)));
}

partial struct cSIDriverTypedInformerAdapter {
    /*embed*/ public CSIDriverInformer CSIDriverInformer;
}

internal static CSIDriverIndexInformer TypedInformer⁔(/*this*/ ref cSIDriverTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSIDriver>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSIDriver>>>(a.CSIDriverInformer.Informer());
}

public static CSIDriverIndexInformer ToCSIDriverIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CSIDriverIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSIDriver>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSIDriver>>>(informer);
}

} // end v1beta1_package
