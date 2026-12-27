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

global using ComponentStatusIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>;
global using ComponentStatusHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>;
global using ComponentStatusDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>;
global using ComponentStatusFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>;
global using ComponentStatusIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>;
global using DeletedComponentStatus = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ComponentStatus>>>;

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

partial interface ComponentStatusInformer {
    cache.SharedIndexInformer Informer();
    corev1.ComponentStatusLister Lister();
}

partial interface TypedComponentStatusInformer {
    cache.SharedIndexInformer Informer();
    ComponentStatusIndexInformer TypedInformer();
    corev1.ComponentStatusLister Lister();
}

partial struct componentStatusInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewComponentStatusInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewComponentStatusInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ComponentStatusIndexInformer NewTypedComponentStatusInformer(kubernetes.Interface client, time.Duration resyncPeriod, ComponentStatusIndexers indexers) {
    return NewTypedComponentStatusInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredComponentStatusInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedComponentStatusInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ComponentStatusIndexInformer NewTypedFilteredComponentStatusInformer(kubernetes.Interface client, time.Duration resyncPeriod, ComponentStatusIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedComponentStatusInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewComponentStatusInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedComponentStatusInformerWithOptions(client, options);
}

public static ComponentStatusIndexInformer NewTypedComponentStatusInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "componentstatuss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ComponentStatus>, cache.ObjectΔshapeDyn<ж<apicorev1.ComponentStatus>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedComponentStatusInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().ComponentStatuses().List(context.Background(), opts);
                return (new apicorev1.ComponentStatusListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedComponentStatusInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().ComponentStatuses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedComponentStatusInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().ComponentStatuses().List(ctx, opts);
                return (new apicorev1.ComponentStatusListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedComponentStatusInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().ComponentStatuses().Watch(ctx, opts);
            }
        )), client),
        new apicorev1.ComponentStatusжObject(Ꮡ(new apicorev1.ComponentStatus())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref componentStatusInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedComponentStatusInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<componentStatusInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ComponentStatusIndexInformer TypedInformer⁔(/*this*/ ж<componentStatusInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ComponentStatus>, cache.ObjectΔshapeDyn<ж<apicorev1.ComponentStatus>>>(f.factory.InformerFor(new apicorev1.ComponentStatusжObject(Ꮡ(new apicorev1.ComponentStatus())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.ComponentStatusLister Lister⁔(/*this*/ ж<componentStatusInformer> Ꮡf) {
    return corev1.NewComponentStatusLister(Ꮡf.Informer().GetIndexer());
}

public static TypedComponentStatusInformer ToTypedComponentStatusInformer(ComponentStatusInformer informer) {
    var (informerΔ1, ok) = informer._<TypedComponentStatusInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new componentStatusTypedInformerAdapterжTypedComponentStatusInformer(Ꮡ(new componentStatusTypedInformerAdapter(informer)));
}

partial struct componentStatusTypedInformerAdapter {
    /*embed*/ public ComponentStatusInformer ComponentStatusInformer;
}

internal static ComponentStatusIndexInformer TypedInformer⁔(/*this*/ ref componentStatusTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ComponentStatus>, cache.ObjectΔshapeDyn<ж<apicorev1.ComponentStatus>>>(a.ComponentStatusInformer.Informer());
}

public static ComponentStatusIndexInformer ToComponentStatusIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ComponentStatusIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ComponentStatus>, cache.ObjectΔshapeDyn<ж<apicorev1.ComponentStatus>>>(informer);
}

} // end v1_package
