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

global using EndpointSliceIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>>;
global using EndpointSliceHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>>;
global using EndpointSliceDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>>;
global using EndpointSliceFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>>;
global using EndpointSliceIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>;
global using DeletedEndpointSlice = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.discovery.v1beta1_package.EndpointSlice>>>;

namespace go.k8s.io.client_go.informers.discovery;

using context = context_package;
using time = time_package;
using apidiscoveryv1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using discoveryv1beta1 = global::go.k8s.io.client_go.listers.discovery.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.discovery;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.discovery.v1beta1_package;

partial class v1beta1_package {

partial interface EndpointSliceInformer {
    cache.SharedIndexInformer Informer();
    discoveryv1beta1.EndpointSliceLister Lister();
}

partial interface TypedEndpointSliceInformer {
    cache.SharedIndexInformer Informer();
    EndpointSliceIndexInformer TypedInformer();
    discoveryv1beta1.EndpointSliceLister Lister();
}

partial struct endpointSliceInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewEndpointSliceInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewEndpointSliceInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static EndpointSliceIndexInformer NewTypedEndpointSliceInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EndpointSliceIndexers indexers) {
    return NewTypedEndpointSliceInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredEndpointSliceInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEndpointSliceInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static EndpointSliceIndexInformer NewTypedFilteredEndpointSliceInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EndpointSliceIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEndpointSliceInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewEndpointSliceInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedEndpointSliceInformerWithOptions(client, @namespace, options);
}

public static EndpointSliceIndexInformer NewTypedEndpointSliceInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "discovery.k8s.io", Version: "v1beta1", Resource: "endpointslices");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apidiscoveryv1beta1.EndpointSlice>, cache.ObjectΔshapeDyn<ж<apidiscoveryv1beta1.EndpointSlice>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedEndpointSliceInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.DiscoveryV1beta1().EndpointSlices(@namespace).List(context.Background(), opts);
                return (new apidiscoveryv1beta1.EndpointSliceListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedEndpointSliceInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.DiscoveryV1beta1().EndpointSlices(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedEndpointSliceInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.DiscoveryV1beta1().EndpointSlices(@namespace).List(ctx, opts);
                return (new apidiscoveryv1beta1.EndpointSliceListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedEndpointSliceInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.DiscoveryV1beta1().EndpointSlices(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apidiscoveryv1beta1.EndpointSliceжObject(Ꮡ(new apidiscoveryv1beta1.EndpointSlice())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref endpointSliceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedEndpointSliceInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<endpointSliceInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial EndpointSliceIndexInformer TypedInformer⁔(/*this*/ ж<endpointSliceInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apidiscoveryv1beta1.EndpointSlice>, cache.ObjectΔshapeDyn<ж<apidiscoveryv1beta1.EndpointSlice>>>(f.factory.InformerFor(new apidiscoveryv1beta1.EndpointSliceжObject(Ꮡ(new apidiscoveryv1beta1.EndpointSlice())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial discoveryv1beta1.EndpointSliceLister Lister⁔(/*this*/ ж<endpointSliceInformer> Ꮡf) {
    return discoveryv1beta1.NewEndpointSliceLister(Ꮡf.Informer().GetIndexer());
}

public static TypedEndpointSliceInformer ToTypedEndpointSliceInformer(EndpointSliceInformer informer) {
    var (informerΔ1, ok) = informer._<TypedEndpointSliceInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new endpointSliceTypedInformerAdapterжTypedEndpointSliceInformer(Ꮡ(new endpointSliceTypedInformerAdapter(informer)));
}

partial struct endpointSliceTypedInformerAdapter {
    /*embed*/ public EndpointSliceInformer EndpointSliceInformer;
}

internal static EndpointSliceIndexInformer TypedInformer⁔(/*this*/ ref endpointSliceTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apidiscoveryv1beta1.EndpointSlice>, cache.ObjectΔshapeDyn<ж<apidiscoveryv1beta1.EndpointSlice>>>(a.EndpointSliceInformer.Informer());
}

public static EndpointSliceIndexInformer ToEndpointSliceIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<EndpointSliceIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apidiscoveryv1beta1.EndpointSlice>, cache.ObjectΔshapeDyn<ж<apidiscoveryv1beta1.EndpointSlice>>>(informer);
}

} // end v1beta1_package
