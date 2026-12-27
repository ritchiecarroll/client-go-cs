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

global using NetworkPolicyIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>;
global using NetworkPolicyHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>;
global using NetworkPolicyDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>;
global using NetworkPolicyFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>;
global using NetworkPolicyIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>;
global using DeletedNetworkPolicy = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.NetworkPolicy>>>;

namespace go.k8s.io.client_go.informers.extensions;

using context = context_package;
using time = time_package;
using apiextensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.listers.extensions.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.extensions;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface NetworkPolicyInformer {
    cache.SharedIndexInformer Informer();
    extensionsv1beta1.NetworkPolicyLister Lister();
}

partial interface TypedNetworkPolicyInformer {
    cache.SharedIndexInformer Informer();
    NetworkPolicyIndexInformer TypedInformer();
    extensionsv1beta1.NetworkPolicyLister Lister();
}

partial struct networkPolicyInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewNetworkPolicyInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewNetworkPolicyInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static NetworkPolicyIndexInformer NewTypedNetworkPolicyInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, NetworkPolicyIndexers indexers) {
    return NewTypedNetworkPolicyInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredNetworkPolicyInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedNetworkPolicyInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static NetworkPolicyIndexInformer NewTypedFilteredNetworkPolicyInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, NetworkPolicyIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedNetworkPolicyInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewNetworkPolicyInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedNetworkPolicyInformerWithOptions(client, @namespace, options);
}

public static NetworkPolicyIndexInformer NewTypedNetworkPolicyInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "extensions", Version: "v1beta1", Resource: "networkpolicys");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.NetworkPolicy>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.NetworkPolicy>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedNetworkPolicyInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ExtensionsV1beta1().NetworkPolicies(@namespace).List(context.Background(), opts);
                return (new apiextensionsv1beta1.NetworkPolicyListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedNetworkPolicyInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ExtensionsV1beta1().NetworkPolicies(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedNetworkPolicyInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ExtensionsV1beta1().NetworkPolicies(@namespace).List(ctx, opts);
                return (new apiextensionsv1beta1.NetworkPolicyListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedNetworkPolicyInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ExtensionsV1beta1().NetworkPolicies(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiextensionsv1beta1.NetworkPolicyжObject(Ꮡ(new apiextensionsv1beta1.NetworkPolicy())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref networkPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedNetworkPolicyInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<networkPolicyInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial NetworkPolicyIndexInformer TypedInformer⁔(/*this*/ ж<networkPolicyInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.NetworkPolicy>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.NetworkPolicy>>>(f.factory.InformerFor(new apiextensionsv1beta1.NetworkPolicyжObject(Ꮡ(new apiextensionsv1beta1.NetworkPolicy())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial extensionsv1beta1.NetworkPolicyLister Lister⁔(/*this*/ ж<networkPolicyInformer> Ꮡf) {
    return extensionsv1beta1.NewNetworkPolicyLister(Ꮡf.Informer().GetIndexer());
}

public static TypedNetworkPolicyInformer ToTypedNetworkPolicyInformer(NetworkPolicyInformer informer) {
    var (informerΔ1, ok) = informer._<TypedNetworkPolicyInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new networkPolicyTypedInformerAdapterжTypedNetworkPolicyInformer(Ꮡ(new networkPolicyTypedInformerAdapter(informer)));
}

partial struct networkPolicyTypedInformerAdapter {
    /*embed*/ public NetworkPolicyInformer NetworkPolicyInformer;
}

internal static NetworkPolicyIndexInformer TypedInformer⁔(/*this*/ ref networkPolicyTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.NetworkPolicy>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.NetworkPolicy>>>(a.NetworkPolicyInformer.Informer());
}

public static NetworkPolicyIndexInformer ToNetworkPolicyIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<NetworkPolicyIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.NetworkPolicy>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.NetworkPolicy>>>(informer);
}

} // end v1beta1_package
