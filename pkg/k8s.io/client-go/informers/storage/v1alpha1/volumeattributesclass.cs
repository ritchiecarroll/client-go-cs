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

global using VolumeAttributesClassIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>;
global using VolumeAttributesClassHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>;
global using VolumeAttributesClassDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>;
global using VolumeAttributesClassFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>;
global using VolumeAttributesClassIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>;
global using DeletedVolumeAttributesClass = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttributesClass>>>;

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

partial interface VolumeAttributesClassInformer {
    cache.SharedIndexInformer Informer();
    storagev1alpha1.VolumeAttributesClassLister Lister();
}

partial interface TypedVolumeAttributesClassInformer {
    cache.SharedIndexInformer Informer();
    VolumeAttributesClassIndexInformer TypedInformer();
    storagev1alpha1.VolumeAttributesClassLister Lister();
}

partial struct volumeAttributesClassInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewVolumeAttributesClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewVolumeAttributesClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static VolumeAttributesClassIndexInformer NewTypedVolumeAttributesClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, VolumeAttributesClassIndexers indexers) {
    return NewTypedVolumeAttributesClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredVolumeAttributesClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedVolumeAttributesClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static VolumeAttributesClassIndexInformer NewTypedFilteredVolumeAttributesClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, VolumeAttributesClassIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedVolumeAttributesClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewVolumeAttributesClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedVolumeAttributesClassInformerWithOptions(client, options);
}

public static VolumeAttributesClassIndexInformer NewTypedVolumeAttributesClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1alpha1", Resource: "volumeattributesclasss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttributesClass>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttributesClass>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedVolumeAttributesClassInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1alpha1().VolumeAttributesClasses().List(context.Background(), opts);
                return (new apistoragev1alpha1.VolumeAttributesClassListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedVolumeAttributesClassInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1alpha1().VolumeAttributesClasses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedVolumeAttributesClassInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1alpha1().VolumeAttributesClasses().List(ctx, opts);
                return (new apistoragev1alpha1.VolumeAttributesClassListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedVolumeAttributesClassInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1alpha1().VolumeAttributesClasses().Watch(ctx, opts);
            }
        )), client),
        new apistoragev1alpha1.VolumeAttributesClassжObject(Ꮡ(new apistoragev1alpha1.VolumeAttributesClass())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref volumeAttributesClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedVolumeAttributesClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<volumeAttributesClassInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial VolumeAttributesClassIndexInformer TypedInformer⁔(/*this*/ ж<volumeAttributesClassInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttributesClass>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttributesClass>>>(f.factory.InformerFor(new apistoragev1alpha1.VolumeAttributesClassжObject(Ꮡ(new apistoragev1alpha1.VolumeAttributesClass())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1alpha1.VolumeAttributesClassLister Lister⁔(/*this*/ ж<volumeAttributesClassInformer> Ꮡf) {
    return storagev1alpha1.NewVolumeAttributesClassLister(Ꮡf.Informer().GetIndexer());
}

public static TypedVolumeAttributesClassInformer ToTypedVolumeAttributesClassInformer(VolumeAttributesClassInformer informer) {
    var (informerΔ1, ok) = informer._<TypedVolumeAttributesClassInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new volumeAttributesClassTypedInformerAdapterжTypedVolumeAttributesClassInformer(Ꮡ(new volumeAttributesClassTypedInformerAdapter(informer)));
}

partial struct volumeAttributesClassTypedInformerAdapter {
    /*embed*/ public VolumeAttributesClassInformer VolumeAttributesClassInformer;
}

internal static VolumeAttributesClassIndexInformer TypedInformer⁔(/*this*/ ref volumeAttributesClassTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttributesClass>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttributesClass>>>(a.VolumeAttributesClassInformer.Informer());
}

public static VolumeAttributesClassIndexInformer ToVolumeAttributesClassIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<VolumeAttributesClassIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttributesClass>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttributesClass>>>(informer);
}

} // end v1alpha1_package
