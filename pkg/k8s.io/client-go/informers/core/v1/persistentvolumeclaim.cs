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

global using PersistentVolumeClaimIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>;
global using PersistentVolumeClaimHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>;
global using PersistentVolumeClaimDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>;
global using PersistentVolumeClaimFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>;
global using PersistentVolumeClaimIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>;
global using DeletedPersistentVolumeClaim = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PersistentVolumeClaim>>>;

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

partial interface PersistentVolumeClaimInformer {
    cache.SharedIndexInformer Informer();
    corev1.PersistentVolumeClaimLister Lister();
}

partial interface TypedPersistentVolumeClaimInformer {
    cache.SharedIndexInformer Informer();
    PersistentVolumeClaimIndexInformer TypedInformer();
    corev1.PersistentVolumeClaimLister Lister();
}

partial struct persistentVolumeClaimInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewPersistentVolumeClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPersistentVolumeClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PersistentVolumeClaimIndexInformer NewTypedPersistentVolumeClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PersistentVolumeClaimIndexers indexers) {
    return NewTypedPersistentVolumeClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPersistentVolumeClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPersistentVolumeClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PersistentVolumeClaimIndexInformer NewTypedFilteredPersistentVolumeClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PersistentVolumeClaimIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPersistentVolumeClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPersistentVolumeClaimInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedPersistentVolumeClaimInformerWithOptions(client, @namespace, options);
}

public static PersistentVolumeClaimIndexInformer NewTypedPersistentVolumeClaimInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "persistentvolumeclaims");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolumeClaim>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolumeClaim>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPersistentVolumeClaimInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().PersistentVolumeClaims(@namespace).List(context.Background(), opts);
                return (new apicorev1.PersistentVolumeClaimListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPersistentVolumeClaimInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().PersistentVolumeClaims(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPersistentVolumeClaimInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().PersistentVolumeClaims(@namespace).List(ctx, opts);
                return (new apicorev1.PersistentVolumeClaimListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPersistentVolumeClaimInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().PersistentVolumeClaims(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicorev1.PersistentVolumeClaimжObject(Ꮡ(new apicorev1.PersistentVolumeClaim())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref persistentVolumeClaimInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedPersistentVolumeClaimInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<persistentVolumeClaimInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PersistentVolumeClaimIndexInformer TypedInformer⁔(/*this*/ ж<persistentVolumeClaimInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolumeClaim>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolumeClaim>>>(f.factory.InformerFor(new apicorev1.PersistentVolumeClaimжObject(Ꮡ(new apicorev1.PersistentVolumeClaim())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.PersistentVolumeClaimLister Lister⁔(/*this*/ ж<persistentVolumeClaimInformer> Ꮡf) {
    return corev1.NewPersistentVolumeClaimLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPersistentVolumeClaimInformer ToTypedPersistentVolumeClaimInformer(PersistentVolumeClaimInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPersistentVolumeClaimInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new persistentVolumeClaimTypedInformerAdapterжTypedPersistentVolumeClaimInformer(Ꮡ(new persistentVolumeClaimTypedInformerAdapter(informer)));
}

partial struct persistentVolumeClaimTypedInformerAdapter {
    /*embed*/ public PersistentVolumeClaimInformer PersistentVolumeClaimInformer;
}

internal static PersistentVolumeClaimIndexInformer TypedInformer⁔(/*this*/ ref persistentVolumeClaimTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolumeClaim>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolumeClaim>>>(a.PersistentVolumeClaimInformer.Informer());
}

public static PersistentVolumeClaimIndexInformer ToPersistentVolumeClaimIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PersistentVolumeClaimIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PersistentVolumeClaim>, cache.ObjectΔshapeDyn<ж<apicorev1.PersistentVolumeClaim>>>(informer);
}

} // end v1_package
