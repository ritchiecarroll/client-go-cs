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

global using CSINodeIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>>;
global using CSINodeHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>>;
global using CSINodeDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>>;
global using CSINodeFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>>;
global using CSINodeIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>;
global using DeletedCSINode = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1beta1_package.CSINode>>>;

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

partial interface CSINodeInformer {
    cache.SharedIndexInformer Informer();
    storagev1beta1.CSINodeLister Lister();
}

partial interface TypedCSINodeInformer {
    cache.SharedIndexInformer Informer();
    CSINodeIndexInformer TypedInformer();
    storagev1beta1.CSINodeLister Lister();
}

partial struct cSINodeInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewCSINodeInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCSINodeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CSINodeIndexInformer NewTypedCSINodeInformer(kubernetes.Interface client, time.Duration resyncPeriod, CSINodeIndexers indexers) {
    return NewTypedCSINodeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCSINodeInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSINodeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CSINodeIndexInformer NewTypedFilteredCSINodeInformer(kubernetes.Interface client, time.Duration resyncPeriod, CSINodeIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCSINodeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCSINodeInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedCSINodeInformerWithOptions(client, options);
}

public static CSINodeIndexInformer NewTypedCSINodeInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1beta1", Resource: "csinodes");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSINode>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSINode>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCSINodeInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1beta1().CSINodes().List(context.Background(), opts);
                return (new apistoragev1beta1.CSINodeListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCSINodeInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1beta1().CSINodes().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCSINodeInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1beta1().CSINodes().List(ctx, opts);
                return (new apistoragev1beta1.CSINodeListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCSINodeInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1beta1().CSINodes().Watch(ctx, opts);
            }
        )), client),
        new apistoragev1beta1.CSINodeжObject(Ꮡ(new apistoragev1beta1.CSINode())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref cSINodeInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedCSINodeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<cSINodeInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CSINodeIndexInformer TypedInformer⁔(/*this*/ ж<cSINodeInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSINode>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSINode>>>(f.factory.InformerFor(new apistoragev1beta1.CSINodeжObject(Ꮡ(new apistoragev1beta1.CSINode())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1beta1.CSINodeLister Lister⁔(/*this*/ ж<cSINodeInformer> Ꮡf) {
    return storagev1beta1.NewCSINodeLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCSINodeInformer ToTypedCSINodeInformer(CSINodeInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCSINodeInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new cSINodeTypedInformerAdapterжTypedCSINodeInformer(Ꮡ(new cSINodeTypedInformerAdapter(informer)));
}

partial struct cSINodeTypedInformerAdapter {
    /*embed*/ public CSINodeInformer CSINodeInformer;
}

internal static CSINodeIndexInformer TypedInformer⁔(/*this*/ ref cSINodeTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSINode>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSINode>>>(a.CSINodeInformer.Informer());
}

public static CSINodeIndexInformer ToCSINodeIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CSINodeIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1beta1.CSINode>, cache.ObjectΔshapeDyn<ж<apistoragev1beta1.CSINode>>>(informer);
}

} // end v1beta1_package
