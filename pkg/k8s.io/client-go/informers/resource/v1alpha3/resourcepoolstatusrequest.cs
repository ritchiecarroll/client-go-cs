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

global using ResourcePoolStatusRequestIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>;
global using ResourcePoolStatusRequestHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>;
global using ResourcePoolStatusRequestDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>;
global using ResourcePoolStatusRequestFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>;
global using ResourcePoolStatusRequestIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>;
global using DeletedResourcePoolStatusRequest = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>>;

namespace go.k8s.io.client_go.informers.resource;

using context = context_package;
using time = time_package;
using apiresourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.listers.resource.v1alpha3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.resource;
using global::go.k8s.io.client_go.tools;
using v1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;

partial class v1alpha3_package {

partial interface ResourcePoolStatusRequestInformer {
    cache.SharedIndexInformer Informer();
    resourcev1alpha3.ResourcePoolStatusRequestLister Lister();
}

partial interface TypedResourcePoolStatusRequestInformer {
    cache.SharedIndexInformer Informer();
    ResourcePoolStatusRequestIndexInformer TypedInformer();
    resourcev1alpha3.ResourcePoolStatusRequestLister Lister();
}

partial struct resourcePoolStatusRequestInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewResourcePoolStatusRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewResourcePoolStatusRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ResourcePoolStatusRequestIndexInformer NewTypedResourcePoolStatusRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, ResourcePoolStatusRequestIndexers indexers) {
    return NewTypedResourcePoolStatusRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredResourcePoolStatusRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourcePoolStatusRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ResourcePoolStatusRequestIndexInformer NewTypedFilteredResourcePoolStatusRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, ResourcePoolStatusRequestIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourcePoolStatusRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewResourcePoolStatusRequestInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedResourcePoolStatusRequestInformerWithOptions(client, options);
}

public static ResourcePoolStatusRequestIndexInformer NewTypedResourcePoolStatusRequestInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1alpha3", Resource: "resourcepoolstatusrequests");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedResourcePoolStatusRequestInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1alpha3().ResourcePoolStatusRequests().List(context.Background(), opts);
                return (new apiresourcev1alpha3.ResourcePoolStatusRequestListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedResourcePoolStatusRequestInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1alpha3().ResourcePoolStatusRequests().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedResourcePoolStatusRequestInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1alpha3().ResourcePoolStatusRequests().List(ctx, opts);
                return (new apiresourcev1alpha3.ResourcePoolStatusRequestListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedResourcePoolStatusRequestInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1alpha3().ResourcePoolStatusRequests().Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1alpha3.ResourcePoolStatusRequestжObject(Ꮡ(new apiresourcev1alpha3.ResourcePoolStatusRequest())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref resourcePoolStatusRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedResourcePoolStatusRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<resourcePoolStatusRequestInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ResourcePoolStatusRequestIndexInformer TypedInformer⁔(/*this*/ ж<resourcePoolStatusRequestInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>>>(f.factory.InformerFor(new apiresourcev1alpha3.ResourcePoolStatusRequestжObject(Ꮡ(new apiresourcev1alpha3.ResourcePoolStatusRequest())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1alpha3.ResourcePoolStatusRequestLister Lister⁔(/*this*/ ж<resourcePoolStatusRequestInformer> Ꮡf) {
    return resourcev1alpha3.NewResourcePoolStatusRequestLister(Ꮡf.Informer().GetIndexer());
}

public static TypedResourcePoolStatusRequestInformer ToTypedResourcePoolStatusRequestInformer(ResourcePoolStatusRequestInformer informer) {
    var (informerΔ1, ok) = informer._<TypedResourcePoolStatusRequestInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new resourcePoolStatusRequestTypedInformerAdapterжTypedResourcePoolStatusRequestInformer(Ꮡ(new resourcePoolStatusRequestTypedInformerAdapter(informer)));
}

partial struct resourcePoolStatusRequestTypedInformerAdapter {
    /*embed*/ public ResourcePoolStatusRequestInformer ResourcePoolStatusRequestInformer;
}

internal static ResourcePoolStatusRequestIndexInformer TypedInformer⁔(/*this*/ ref resourcePoolStatusRequestTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>>>(a.ResourcePoolStatusRequestInformer.Informer());
}

public static ResourcePoolStatusRequestIndexInformer ToResourcePoolStatusRequestIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ResourcePoolStatusRequestIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.ResourcePoolStatusRequest>>>(informer);
}

} // end v1alpha3_package
