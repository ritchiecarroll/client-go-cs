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

global using EvictionRequestIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>;
global using EvictionRequestHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>;
global using EvictionRequestDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>;
global using EvictionRequestFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>;
global using EvictionRequestIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>;
global using DeletedEvictionRequest = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.lifecycle.v1alpha1_package.EvictionRequest>>>;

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

partial interface EvictionRequestInformer {
    cache.SharedIndexInformer Informer();
    lifecyclev1alpha1.EvictionRequestLister Lister();
}

partial interface TypedEvictionRequestInformer {
    cache.SharedIndexInformer Informer();
    EvictionRequestIndexInformer TypedInformer();
    lifecyclev1alpha1.EvictionRequestLister Lister();
}

partial struct evictionRequestInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewEvictionRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewEvictionRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static EvictionRequestIndexInformer NewTypedEvictionRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EvictionRequestIndexers indexers) {
    return NewTypedEvictionRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredEvictionRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEvictionRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static EvictionRequestIndexInformer NewTypedFilteredEvictionRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EvictionRequestIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEvictionRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewEvictionRequestInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedEvictionRequestInformerWithOptions(client, @namespace, options);
}

public static EvictionRequestIndexInformer NewTypedEvictionRequestInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "lifecycle.k8s.io", Version: "v1alpha1", Resource: "evictionrequests");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.EvictionRequest>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.EvictionRequest>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedEvictionRequestInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.LifecycleV1alpha1().EvictionRequests(@namespace).List(context.Background(), opts);
                return (new apilifecyclev1alpha1.EvictionRequestListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedEvictionRequestInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.LifecycleV1alpha1().EvictionRequests(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedEvictionRequestInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.LifecycleV1alpha1().EvictionRequests(@namespace).List(ctx, opts);
                return (new apilifecyclev1alpha1.EvictionRequestListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedEvictionRequestInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.LifecycleV1alpha1().EvictionRequests(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apilifecyclev1alpha1.EvictionRequestжObject(Ꮡ(new apilifecyclev1alpha1.EvictionRequest())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref evictionRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedEvictionRequestInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<evictionRequestInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial EvictionRequestIndexInformer TypedInformer⁔(/*this*/ ж<evictionRequestInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.EvictionRequest>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.EvictionRequest>>>(f.factory.InformerFor(new apilifecyclev1alpha1.EvictionRequestжObject(Ꮡ(new apilifecyclev1alpha1.EvictionRequest())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial lifecyclev1alpha1.EvictionRequestLister Lister⁔(/*this*/ ж<evictionRequestInformer> Ꮡf) {
    return lifecyclev1alpha1.NewEvictionRequestLister(Ꮡf.Informer().GetIndexer());
}

public static TypedEvictionRequestInformer ToTypedEvictionRequestInformer(EvictionRequestInformer informer) {
    var (informerΔ1, ok) = informer._<TypedEvictionRequestInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new evictionRequestTypedInformerAdapterжTypedEvictionRequestInformer(Ꮡ(new evictionRequestTypedInformerAdapter(informer)));
}

partial struct evictionRequestTypedInformerAdapter {
    /*embed*/ public EvictionRequestInformer EvictionRequestInformer;
}

internal static EvictionRequestIndexInformer TypedInformer⁔(/*this*/ ref evictionRequestTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.EvictionRequest>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.EvictionRequest>>>(a.EvictionRequestInformer.Informer());
}

public static EvictionRequestIndexInformer ToEvictionRequestIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<EvictionRequestIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apilifecyclev1alpha1.EvictionRequest>, cache.ObjectΔshapeDyn<ж<apilifecyclev1alpha1.EvictionRequest>>>(informer);
}

} // end v1alpha1_package
