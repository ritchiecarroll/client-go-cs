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

global using ResourceSliceIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>;
global using ResourceSliceHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>;
global using ResourceSliceDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>;
global using ResourceSliceFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>;
global using ResourceSliceIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>;
global using DeletedResourceSlice = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceSlice>>>;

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

partial interface ResourceSliceInformer {
    cache.SharedIndexInformer Informer();
    resourcev1beta2.ResourceSliceLister Lister();
}

partial interface TypedResourceSliceInformer {
    cache.SharedIndexInformer Informer();
    ResourceSliceIndexInformer TypedInformer();
    resourcev1beta2.ResourceSliceLister Lister();
}

partial struct resourceSliceInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewResourceSliceInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewResourceSliceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ResourceSliceIndexInformer NewTypedResourceSliceInformer(kubernetes.Interface client, time.Duration resyncPeriod, ResourceSliceIndexers indexers) {
    return NewTypedResourceSliceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredResourceSliceInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceSliceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ResourceSliceIndexInformer NewTypedFilteredResourceSliceInformer(kubernetes.Interface client, time.Duration resyncPeriod, ResourceSliceIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceSliceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewResourceSliceInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedResourceSliceInformerWithOptions(client, options);
}

public static ResourceSliceIndexInformer NewTypedResourceSliceInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1beta2", Resource: "resourceslices");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceSlice>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceSlice>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedResourceSliceInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1beta2().ResourceSlices().List(context.Background(), opts);
                return (new apiresourcev1beta2.ResourceSliceListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedResourceSliceInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceSlices().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedResourceSliceInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1beta2().ResourceSlices().List(ctx, opts);
                return (new apiresourcev1beta2.ResourceSliceListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedResourceSliceInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceSlices().Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1beta2.ResourceSliceжObject(Ꮡ(new apiresourcev1beta2.ResourceSlice())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref resourceSliceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedResourceSliceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<resourceSliceInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ResourceSliceIndexInformer TypedInformer⁔(/*this*/ ж<resourceSliceInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceSlice>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceSlice>>>(f.factory.InformerFor(new apiresourcev1beta2.ResourceSliceжObject(Ꮡ(new apiresourcev1beta2.ResourceSlice())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1beta2.ResourceSliceLister Lister⁔(/*this*/ ж<resourceSliceInformer> Ꮡf) {
    return resourcev1beta2.NewResourceSliceLister(Ꮡf.Informer().GetIndexer());
}

public static TypedResourceSliceInformer ToTypedResourceSliceInformer(ResourceSliceInformer informer) {
    var (informerΔ1, ok) = informer._<TypedResourceSliceInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new resourceSliceTypedInformerAdapterжTypedResourceSliceInformer(Ꮡ(new resourceSliceTypedInformerAdapter(informer)));
}

partial struct resourceSliceTypedInformerAdapter {
    /*embed*/ public ResourceSliceInformer ResourceSliceInformer;
}

internal static ResourceSliceIndexInformer TypedInformer⁔(/*this*/ ref resourceSliceTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceSlice>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceSlice>>>(a.ResourceSliceInformer.Informer());
}

public static ResourceSliceIndexInformer ToResourceSliceIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ResourceSliceIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceSlice>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceSlice>>>(informer);
}

} // end v1beta2_package
