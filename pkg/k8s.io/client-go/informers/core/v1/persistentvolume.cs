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

global using PersistentVolumeIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>;
global using PersistentVolumeHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>;
global using PersistentVolumeDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>;
global using PersistentVolumeFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>;
global using PersistentVolumeIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>;
global using DeletedPersistentVolume = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolume>>>;

namespace go.k8s.io.client_go.informers.core;

using context = context_package;
using time = time_package;
using apicorev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using corev1 = global::go.k8s.io.client_go.listers.core.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.core;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;

partial class v1_package {

partial interface PersistentVolumeInformer {
    cache.SharedIndexInformer Informer();
    corev1.PersistentVolumeLister Lister();
}

partial interface TypedPersistentVolumeInformer {
    cache.SharedIndexInformer Informer();
    PersistentVolumeIndexInformer TypedInformer();
    corev1.PersistentVolumeLister Lister();
}

partial struct persistentVolumeInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewPersistentVolumeInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPersistentVolumeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PersistentVolumeIndexInformer NewTypedPersistentVolumeInformer(kubernetes.Interface client, time.Duration resyncPeriod, PersistentVolumeIndexers indexers) {
    return NewTypedPersistentVolumeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPersistentVolumeInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPersistentVolumeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PersistentVolumeIndexInformer NewTypedFilteredPersistentVolumeInformer(kubernetes.Interface client, time.Duration resyncPeriod, PersistentVolumeIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPersistentVolumeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPersistentVolumeInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedPersistentVolumeInformerWithOptions(client, options);
}

public static PersistentVolumeIndexInformer NewTypedPersistentVolumeInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "persistentvolumes");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolume>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolume>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPersistentVolumeInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().PersistentVolumes().List(context.Background(), opts);
                return (new apicorev1.PersistentVolumeListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPersistentVolumeInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().PersistentVolumes().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPersistentVolumeInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().PersistentVolumes().List(ctx, opts);
                return (new apicorev1.PersistentVolumeListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPersistentVolumeInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().PersistentVolumes().Watch(ctx, opts);
            }
        )), client),
        new apicorev1.PersistentVolumeжObject(Ꮡ(new apicorev1.PersistentVolume())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref persistentVolumeInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedPersistentVolumeInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<persistentVolumeInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PersistentVolumeIndexInformer TypedInformer⁔(/*this*/ ж<persistentVolumeInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolume>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolume>>>(f.factory.InformerFor(new apicorev1.PersistentVolumeжObject(Ꮡ(new apicorev1.PersistentVolume())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.PersistentVolumeLister Lister⁔(/*this*/ ж<persistentVolumeInformer> Ꮡf) {
    return corev1.NewPersistentVolumeLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPersistentVolumeInformer ToTypedPersistentVolumeInformer(PersistentVolumeInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPersistentVolumeInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new persistentVolumeTypedInformerAdapterжTypedPersistentVolumeInformer(Ꮡ(new persistentVolumeTypedInformerAdapter(informer)));
}

partial struct persistentVolumeTypedInformerAdapter {
    /*embed*/ public PersistentVolumeInformer PersistentVolumeInformer;
}

internal static PersistentVolumeIndexInformer TypedInformer⁔(/*this*/ ref persistentVolumeTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolume>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolume>>>(a.PersistentVolumeInformer.Informer());
}

public static PersistentVolumeIndexInformer ToPersistentVolumeIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PersistentVolumeIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolume>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolume>>>(informer);
}

} // end v1_package
