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

global using ReplicationControllerIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>;
global using ReplicationControllerHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>;
global using ReplicationControllerDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>;
global using ReplicationControllerFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>;
global using ReplicationControllerIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>;
global using DeletedReplicationController = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ReplicationController>>>;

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

partial interface ReplicationControllerInformer {
    cache.SharedIndexInformer Informer();
    corev1.ReplicationControllerLister Lister();
}

partial interface TypedReplicationControllerInformer {
    cache.SharedIndexInformer Informer();
    ReplicationControllerIndexInformer TypedInformer();
    corev1.ReplicationControllerLister Lister();
}

partial struct replicationControllerInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewReplicationControllerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewReplicationControllerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ReplicationControllerIndexInformer NewTypedReplicationControllerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ReplicationControllerIndexers indexers) {
    return NewTypedReplicationControllerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredReplicationControllerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedReplicationControllerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ReplicationControllerIndexInformer NewTypedFilteredReplicationControllerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ReplicationControllerIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedReplicationControllerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewReplicationControllerInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedReplicationControllerInformerWithOptions(client, @namespace, options);
}

public static ReplicationControllerIndexInformer NewTypedReplicationControllerInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "replicationcontrollers");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ReplicationController>, cache.ObjectΔshapeDyn<ж<apicorev1.ReplicationController>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedReplicationControllerInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().ReplicationControllers(@namespace).List(context.Background(), opts);
                return (new apicorev1.ReplicationControllerListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedReplicationControllerInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().ReplicationControllers(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedReplicationControllerInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().ReplicationControllers(@namespace).List(ctx, opts);
                return (new apicorev1.ReplicationControllerListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedReplicationControllerInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().ReplicationControllers(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicorev1.ReplicationControllerжObject(Ꮡ(new apicorev1.ReplicationController())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref replicationControllerInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedReplicationControllerInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<replicationControllerInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ReplicationControllerIndexInformer TypedInformer⁔(/*this*/ ж<replicationControllerInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ReplicationController>, cache.ObjectΔshapeDyn<ж<apicorev1.ReplicationController>>>(f.factory.InformerFor(new apicorev1.ReplicationControllerжObject(Ꮡ(new apicorev1.ReplicationController())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.ReplicationControllerLister Lister⁔(/*this*/ ж<replicationControllerInformer> Ꮡf) {
    return corev1.NewReplicationControllerLister(Ꮡf.Informer().GetIndexer());
}

public static TypedReplicationControllerInformer ToTypedReplicationControllerInformer(ReplicationControllerInformer informer) {
    var (informerΔ1, ok) = informer._<TypedReplicationControllerInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new replicationControllerTypedInformerAdapterжTypedReplicationControllerInformer(Ꮡ(new replicationControllerTypedInformerAdapter(informer)));
}

partial struct replicationControllerTypedInformerAdapter {
    /*embed*/ public ReplicationControllerInformer ReplicationControllerInformer;
}

internal static ReplicationControllerIndexInformer TypedInformer⁔(/*this*/ ref replicationControllerTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ReplicationController>, cache.ObjectΔshapeDyn<ж<apicorev1.ReplicationController>>>(a.ReplicationControllerInformer.Informer());
}

public static ReplicationControllerIndexInformer ToReplicationControllerIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ReplicationControllerIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ReplicationController>, cache.ObjectΔshapeDyn<ж<apicorev1.ReplicationController>>>(informer);
}

} // end v1_package
