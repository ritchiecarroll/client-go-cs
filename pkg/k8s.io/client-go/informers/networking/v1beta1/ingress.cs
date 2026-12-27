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

global using IngressIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>>;
global using IngressHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>>;
global using IngressDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>>;
global using IngressFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>>;
global using IngressIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>;
global using DeletedIngress = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.Ingress>>>;

namespace go.k8s.io.client_go.informers.networking;

using context = context_package;
using time = time_package;
using apinetworkingv1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using networkingv1beta1 = global::go.k8s.io.client_go.listers.networking.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.networking;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.networking.v1beta1_package;

partial class v1beta1_package {

partial interface IngressInformer {
    cache.SharedIndexInformer Informer();
    networkingv1beta1.IngressLister Lister();
}

partial interface TypedIngressInformer {
    cache.SharedIndexInformer Informer();
    IngressIndexInformer TypedInformer();
    networkingv1beta1.IngressLister Lister();
}

partial struct ingressInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewIngressInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewIngressInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static IngressIndexInformer NewTypedIngressInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, IngressIndexers indexers) {
    return NewTypedIngressInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredIngressInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedIngressInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static IngressIndexInformer NewTypedFilteredIngressInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, IngressIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedIngressInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewIngressInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedIngressInformerWithOptions(client, @namespace, options);
}

public static IngressIndexInformer NewTypedIngressInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "networking.k8s.io", Version: "v1beta1", Resource: "ingresss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.Ingress>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.Ingress>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedIngressInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.NetworkingV1beta1().Ingresses(@namespace).List(context.Background(), opts);
                return (new apinetworkingv1beta1.IngressListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedIngressInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.NetworkingV1beta1().Ingresses(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedIngressInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.NetworkingV1beta1().Ingresses(@namespace).List(ctx, opts);
                return (new apinetworkingv1beta1.IngressListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedIngressInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.NetworkingV1beta1().Ingresses(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apinetworkingv1beta1.IngressжObject(Ꮡ(new apinetworkingv1beta1.Ingress())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref ingressInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedIngressInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<ingressInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial IngressIndexInformer TypedInformer⁔(/*this*/ ж<ingressInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.Ingress>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.Ingress>>>(f.factory.InformerFor(new apinetworkingv1beta1.IngressжObject(Ꮡ(new apinetworkingv1beta1.Ingress())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial networkingv1beta1.IngressLister Lister⁔(/*this*/ ж<ingressInformer> Ꮡf) {
    return networkingv1beta1.NewIngressLister(Ꮡf.Informer().GetIndexer());
}

public static TypedIngressInformer ToTypedIngressInformer(IngressInformer informer) {
    var (informerΔ1, ok) = informer._<TypedIngressInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new ingressTypedInformerAdapterжTypedIngressInformer(Ꮡ(new ingressTypedInformerAdapter(informer)));
}

partial struct ingressTypedInformerAdapter {
    /*embed*/ public IngressInformer IngressInformer;
}

internal static IngressIndexInformer TypedInformer⁔(/*this*/ ref ingressTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.Ingress>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.Ingress>>>(a.IngressInformer.Informer());
}

public static IngressIndexInformer ToIngressIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<IngressIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.Ingress>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.Ingress>>>(informer);
}

} // end v1beta1_package
