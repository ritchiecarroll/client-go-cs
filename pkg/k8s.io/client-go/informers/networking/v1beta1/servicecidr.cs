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

global using ServiceCIDRIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>>;
global using ServiceCIDRHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>>;
global using ServiceCIDRDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>>;
global using ServiceCIDRFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>>;
global using ServiceCIDRIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>;
global using DeletedServiceCIDR = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.networking.v1beta1_package.ServiceCIDR>>>;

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

partial interface ServiceCIDRInformer {
    cache.SharedIndexInformer Informer();
    networkingv1beta1.ServiceCIDRLister Lister();
}

partial interface TypedServiceCIDRInformer {
    cache.SharedIndexInformer Informer();
    ServiceCIDRIndexInformer TypedInformer();
    networkingv1beta1.ServiceCIDRLister Lister();
}

partial struct serviceCIDRInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewServiceCIDRInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewServiceCIDRInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ServiceCIDRIndexInformer NewTypedServiceCIDRInformer(kubernetes.Interface client, time.Duration resyncPeriod, ServiceCIDRIndexers indexers) {
    return NewTypedServiceCIDRInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredServiceCIDRInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedServiceCIDRInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ServiceCIDRIndexInformer NewTypedFilteredServiceCIDRInformer(kubernetes.Interface client, time.Duration resyncPeriod, ServiceCIDRIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedServiceCIDRInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewServiceCIDRInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedServiceCIDRInformerWithOptions(client, options);
}

public static ServiceCIDRIndexInformer NewTypedServiceCIDRInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "networking.k8s.io", Version: "v1beta1", Resource: "servicecidrs");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.ServiceCIDR>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.ServiceCIDR>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedServiceCIDRInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.NetworkingV1beta1().ServiceCIDRs().List(context.Background(), opts);
                return (new apinetworkingv1beta1.ServiceCIDRListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedServiceCIDRInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.NetworkingV1beta1().ServiceCIDRs().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedServiceCIDRInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.NetworkingV1beta1().ServiceCIDRs().List(ctx, opts);
                return (new apinetworkingv1beta1.ServiceCIDRListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedServiceCIDRInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.NetworkingV1beta1().ServiceCIDRs().Watch(ctx, opts);
            }
        )), client),
        new apinetworkingv1beta1.ServiceCIDRжObject(Ꮡ(new apinetworkingv1beta1.ServiceCIDR())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref serviceCIDRInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedServiceCIDRInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<serviceCIDRInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ServiceCIDRIndexInformer TypedInformer⁔(/*this*/ ж<serviceCIDRInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.ServiceCIDR>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.ServiceCIDR>>>(f.factory.InformerFor(new apinetworkingv1beta1.ServiceCIDRжObject(Ꮡ(new apinetworkingv1beta1.ServiceCIDR())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial networkingv1beta1.ServiceCIDRLister Lister⁔(/*this*/ ж<serviceCIDRInformer> Ꮡf) {
    return networkingv1beta1.NewServiceCIDRLister(Ꮡf.Informer().GetIndexer());
}

public static TypedServiceCIDRInformer ToTypedServiceCIDRInformer(ServiceCIDRInformer informer) {
    var (informerΔ1, ok) = informer._<TypedServiceCIDRInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new serviceCIDRTypedInformerAdapterжTypedServiceCIDRInformer(Ꮡ(new serviceCIDRTypedInformerAdapter(informer)));
}

partial struct serviceCIDRTypedInformerAdapter {
    /*embed*/ public ServiceCIDRInformer ServiceCIDRInformer;
}

internal static ServiceCIDRIndexInformer TypedInformer⁔(/*this*/ ref serviceCIDRTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.ServiceCIDR>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.ServiceCIDR>>>(a.ServiceCIDRInformer.Informer());
}

public static ServiceCIDRIndexInformer ToServiceCIDRIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ServiceCIDRIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apinetworkingv1beta1.ServiceCIDR>, cache.ObjectΔshapeDyn<ж<apinetworkingv1beta1.ServiceCIDR>>>(informer);
}

} // end v1beta1_package
