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

global using VolumeAttachmentIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>;
global using VolumeAttachmentHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>;
global using VolumeAttachmentDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>;
global using VolumeAttachmentFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>;
global using VolumeAttachmentIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>;
global using DeletedVolumeAttachment = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>>;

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

partial interface VolumeAttachmentInformer {
    cache.SharedIndexInformer Informer();
    storagev1alpha1.VolumeAttachmentLister Lister();
}

partial interface TypedVolumeAttachmentInformer {
    cache.SharedIndexInformer Informer();
    VolumeAttachmentIndexInformer TypedInformer();
    storagev1alpha1.VolumeAttachmentLister Lister();
}

partial struct volumeAttachmentInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewVolumeAttachmentInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewVolumeAttachmentInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static VolumeAttachmentIndexInformer NewTypedVolumeAttachmentInformer(kubernetes.Interface client, time.Duration resyncPeriod, VolumeAttachmentIndexers indexers) {
    return NewTypedVolumeAttachmentInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredVolumeAttachmentInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedVolumeAttachmentInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static VolumeAttachmentIndexInformer NewTypedFilteredVolumeAttachmentInformer(kubernetes.Interface client, time.Duration resyncPeriod, VolumeAttachmentIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedVolumeAttachmentInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewVolumeAttachmentInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedVolumeAttachmentInformerWithOptions(client, options);
}

public static VolumeAttachmentIndexInformer NewTypedVolumeAttachmentInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "storage.k8s.io", Version: "v1alpha1", Resource: "volumeattachments");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttachment>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttachment>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedVolumeAttachmentInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.StorageV1alpha1().VolumeAttachments().List(context.Background(), opts);
                return (new apistoragev1alpha1.VolumeAttachmentListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedVolumeAttachmentInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.StorageV1alpha1().VolumeAttachments().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedVolumeAttachmentInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.StorageV1alpha1().VolumeAttachments().List(ctx, opts);
                return (new apistoragev1alpha1.VolumeAttachmentListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedVolumeAttachmentInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.StorageV1alpha1().VolumeAttachments().Watch(ctx, opts);
            }
        )), client),
        new apistoragev1alpha1.VolumeAttachmentжObject(Ꮡ(new apistoragev1alpha1.VolumeAttachment())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref volumeAttachmentInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedVolumeAttachmentInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<volumeAttachmentInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial VolumeAttachmentIndexInformer TypedInformer⁔(/*this*/ ж<volumeAttachmentInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttachment>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttachment>>>(f.factory.InformerFor(new apistoragev1alpha1.VolumeAttachmentжObject(Ꮡ(new apistoragev1alpha1.VolumeAttachment())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial storagev1alpha1.VolumeAttachmentLister Lister⁔(/*this*/ ж<volumeAttachmentInformer> Ꮡf) {
    return storagev1alpha1.NewVolumeAttachmentLister(Ꮡf.Informer().GetIndexer());
}

public static TypedVolumeAttachmentInformer ToTypedVolumeAttachmentInformer(VolumeAttachmentInformer informer) {
    var (informerΔ1, ok) = informer._<TypedVolumeAttachmentInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new volumeAttachmentTypedInformerAdapterжTypedVolumeAttachmentInformer(Ꮡ(new volumeAttachmentTypedInformerAdapter(informer)));
}

partial struct volumeAttachmentTypedInformerAdapter {
    /*embed*/ public VolumeAttachmentInformer VolumeAttachmentInformer;
}

internal static VolumeAttachmentIndexInformer TypedInformer⁔(/*this*/ ref volumeAttachmentTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttachment>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttachment>>>(a.VolumeAttachmentInformer.Informer());
}

public static VolumeAttachmentIndexInformer ToVolumeAttachmentIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<VolumeAttachmentIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apistoragev1alpha1.VolumeAttachment>, cache.ObjectΔshapeDyn<ж<apistoragev1alpha1.VolumeAttachment>>>(informer);
}

} // end v1alpha1_package
