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

global using ResourceClaimIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>;
global using ResourceClaimHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>;
global using ResourceClaimDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>;
global using ResourceClaimFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>;
global using ResourceClaimIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>;
global using DeletedResourceClaim = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaim>>>;

namespace go.k8s.io.client_go.informers.resource;

using context = context_package;
using time = time_package;
using apiresourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1beta2 = global::go.k8s.io.client_go.listers.resource.v1beta2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.resource;
using global::go.k8s.io.client_go.tools;
using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;

partial class v1beta2_package {

partial interface ResourceClaimInformer {
    cache.SharedIndexInformer Informer();
    resourcev1beta2.ResourceClaimLister Lister();
}

partial interface TypedResourceClaimInformer {
    cache.SharedIndexInformer Informer();
    ResourceClaimIndexInformer TypedInformer();
    resourcev1beta2.ResourceClaimLister Lister();
}

partial struct resourceClaimInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewResourceClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewResourceClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ResourceClaimIndexInformer NewTypedResourceClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceClaimIndexers indexers) {
    return NewTypedResourceClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredResourceClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ResourceClaimIndexInformer NewTypedFilteredResourceClaimInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceClaimIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceClaimInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewResourceClaimInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedResourceClaimInformerWithOptions(client, @namespace, options);
}

public static ResourceClaimIndexInformer NewTypedResourceClaimInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1beta2", Resource: "resourceclaims");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaim>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaim>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedResourceClaimInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1beta2().ResourceClaims(@namespace).List(context.Background(), opts);
                return (new apiresourcev1beta2.ResourceClaimListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedResourceClaimInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceClaims(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedResourceClaimInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1beta2().ResourceClaims(@namespace).List(ctx, opts);
                return (new apiresourcev1beta2.ResourceClaimListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedResourceClaimInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceClaims(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1beta2.ResourceClaimжObject(Ꮡ(new apiresourcev1beta2.ResourceClaim())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref resourceClaimInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedResourceClaimInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<resourceClaimInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ResourceClaimIndexInformer TypedInformer⁔(/*this*/ ж<resourceClaimInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaim>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaim>>>(f.factory.InformerFor(new apiresourcev1beta2.ResourceClaimжObject(Ꮡ(new apiresourcev1beta2.ResourceClaim())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1beta2.ResourceClaimLister Lister⁔(/*this*/ ж<resourceClaimInformer> Ꮡf) {
    return resourcev1beta2.NewResourceClaimLister(Ꮡf.Informer().GetIndexer());
}

public static TypedResourceClaimInformer ToTypedResourceClaimInformer(ResourceClaimInformer informer) {
    var (informerΔ1, ok) = informer._<TypedResourceClaimInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new resourceClaimTypedInformerAdapterжTypedResourceClaimInformer(Ꮡ(new resourceClaimTypedInformerAdapter(informer)));
}

partial struct resourceClaimTypedInformerAdapter {
    /*embed*/ public ResourceClaimInformer ResourceClaimInformer;
}

internal static ResourceClaimIndexInformer TypedInformer⁔(/*this*/ ref resourceClaimTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaim>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaim>>>(a.ResourceClaimInformer.Informer());
}

public static ResourceClaimIndexInformer ToResourceClaimIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ResourceClaimIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaim>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaim>>>(informer);
}

} // end v1beta2_package
