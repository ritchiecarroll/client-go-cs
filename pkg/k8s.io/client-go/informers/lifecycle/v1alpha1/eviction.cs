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

global using EvictionIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>;
global using EvictionHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>;
global using EvictionDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>;
global using EvictionFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>;
global using EvictionIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>;
global using DeletedEviction = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.Eviction>>>;

namespace go.k8s.io.client_go.informers.lifecycle;

using context = context_package;
using time = time_package;
using apilifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using lifecyclev1alpha1 = global::go.k8s.io.client_go.listers.lifecycle.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.lifecycle;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.lifecycle.v1alpha1_package;

partial class v1alpha1_package {

partial interface EvictionInformer {
    cache.SharedIndexInformer Informer();
    lifecyclev1alpha1.EvictionLister Lister();
}

partial interface TypedEvictionInformer {
    cache.SharedIndexInformer Informer();
    EvictionIndexInformer TypedInformer();
    lifecyclev1alpha1.EvictionLister Lister();
}

partial struct evictionInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewEvictionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewEvictionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static EvictionIndexInformer NewTypedEvictionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EvictionIndexers indexers) {
    return NewTypedEvictionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredEvictionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEvictionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static EvictionIndexInformer NewTypedFilteredEvictionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EvictionIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEvictionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewEvictionInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedEvictionInformerWithOptions(client, @namespace, options);
}

public static EvictionIndexInformer NewTypedEvictionInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "lifecycle.k8s.io", Version: "v1alpha1", Resource: "evictions");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.Eviction>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.Eviction>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedEvictionInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.LifecycleV1alpha1().Evictions(@namespace).List(context.Background(), opts);
                return (new apilifecyclev1alpha1.EvictionListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedEvictionInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.LifecycleV1alpha1().Evictions(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedEvictionInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.LifecycleV1alpha1().Evictions(@namespace).List(ctx, opts);
                return (new apilifecyclev1alpha1.EvictionListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedEvictionInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.LifecycleV1alpha1().Evictions(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apilifecyclev1alpha1.EvictionжObject(Ꮡ(new apilifecyclev1alpha1.Eviction())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref evictionInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedEvictionInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<evictionInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial EvictionIndexInformer TypedInformer⁔(/*this*/ ж<evictionInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.Eviction>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.Eviction>>>(f.factory.InformerFor(new apilifecyclev1alpha1.EvictionжObject(Ꮡ(new apilifecyclev1alpha1.Eviction())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial lifecyclev1alpha1.EvictionLister Lister⁔(/*this*/ ж<evictionInformer> Ꮡf) {
    return lifecyclev1alpha1.NewEvictionLister(Ꮡf.Informer().GetIndexer());
}

public static TypedEvictionInformer ToTypedEvictionInformer(EvictionInformer informer) {
    var (informerΔ1, ok) = informer._<TypedEvictionInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new evictionTypedInformerAdapterжTypedEvictionInformer(Ꮡ(new evictionTypedInformerAdapter(informer)));
}

partial struct evictionTypedInformerAdapter {
    /*embed*/ public EvictionInformer EvictionInformer;
}

internal static EvictionIndexInformer TypedInformer⁔(/*this*/ ref evictionTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.Eviction>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.Eviction>>>(a.EvictionInformer.Informer());
}

public static EvictionIndexInformer ToEvictionIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<EvictionIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.Eviction>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.Eviction>>>(informer);
}

} // end v1alpha1_package
