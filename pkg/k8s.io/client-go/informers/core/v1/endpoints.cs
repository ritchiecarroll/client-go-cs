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

global using EndpointsIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>;
global using EndpointsHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>;
global using EndpointsDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>;
global using EndpointsFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>;
global using EndpointsIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>;
global using DeletedEndpoints = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Endpoints>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Endpoints>>>;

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

partial interface EndpointsInformer {
    cache.SharedIndexInformer Informer();
    corev1.EndpointsLister Lister();
}

partial interface TypedEndpointsInformer {
    cache.SharedIndexInformer Informer();
    EndpointsIndexInformer TypedInformer();
    corev1.EndpointsLister Lister();
}

partial struct endpointsInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewEndpointsInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewEndpointsInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static EndpointsIndexInformer NewTypedEndpointsInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EndpointsIndexers indexers) {
    return NewTypedEndpointsInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredEndpointsInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEndpointsInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static EndpointsIndexInformer NewTypedFilteredEndpointsInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EndpointsIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEndpointsInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewEndpointsInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedEndpointsInformerWithOptions(client, @namespace, options);
}

public static EndpointsIndexInformer NewTypedEndpointsInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "endpointss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Endpoints>, cache.ObjectΔshapeDyn<ж<apicorev1.Endpoints>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedEndpointsInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().Endpoints(@namespace).List(context.Background(), opts);
                return (new apicorev1.EndpointsListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedEndpointsInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().Endpoints(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedEndpointsInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().Endpoints(@namespace).List(ctx, opts);
                return (new apicorev1.EndpointsListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedEndpointsInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().Endpoints(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicorev1.EndpointsжObject(Ꮡ(new apicorev1.Endpoints())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref endpointsInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedEndpointsInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<endpointsInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial EndpointsIndexInformer TypedInformer⁔(/*this*/ ж<endpointsInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Endpoints>, cache.ObjectΔshapeDyn<ж<apicorev1.Endpoints>>>(f.factory.InformerFor(new apicorev1.EndpointsжObject(Ꮡ(new apicorev1.Endpoints())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.EndpointsLister Lister⁔(/*this*/ ж<endpointsInformer> Ꮡf) {
    return corev1.NewEndpointsLister(Ꮡf.Informer().GetIndexer());
}

public static TypedEndpointsInformer ToTypedEndpointsInformer(EndpointsInformer informer) {
    var (informerΔ1, ok) = informer._<TypedEndpointsInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new endpointsTypedInformerAdapterжTypedEndpointsInformer(Ꮡ(new endpointsTypedInformerAdapter(informer)));
}

partial struct endpointsTypedInformerAdapter {
    /*embed*/ public EndpointsInformer EndpointsInformer;
}

internal static EndpointsIndexInformer TypedInformer⁔(/*this*/ ref endpointsTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Endpoints>, cache.ObjectΔshapeDyn<ж<apicorev1.Endpoints>>>(a.EndpointsInformer.Informer());
}

public static EndpointsIndexInformer ToEndpointsIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<EndpointsIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Endpoints>, cache.ObjectΔshapeDyn<ж<apicorev1.Endpoints>>>(informer);
}

} // end v1_package
