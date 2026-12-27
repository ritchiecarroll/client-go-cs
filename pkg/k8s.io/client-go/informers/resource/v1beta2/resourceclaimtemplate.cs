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

global using ResourceClaimTemplateIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>;
global using ResourceClaimTemplateHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>;
global using ResourceClaimTemplateDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>;
global using ResourceClaimTemplateFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>;
global using ResourceClaimTemplateIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>;
global using DeletedResourceClaimTemplate = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.ResourceClaimTemplate>>>;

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

partial interface ResourceClaimTemplateInformer {
    cache.SharedIndexInformer Informer();
    resourcev1beta2.ResourceClaimTemplateLister Lister();
}

partial interface TypedResourceClaimTemplateInformer {
    cache.SharedIndexInformer Informer();
    ResourceClaimTemplateIndexInformer TypedInformer();
    resourcev1beta2.ResourceClaimTemplateLister Lister();
}

partial struct resourceClaimTemplateInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewResourceClaimTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewResourceClaimTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ResourceClaimTemplateIndexInformer NewTypedResourceClaimTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceClaimTemplateIndexers indexers) {
    return NewTypedResourceClaimTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredResourceClaimTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceClaimTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ResourceClaimTemplateIndexInformer NewTypedFilteredResourceClaimTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceClaimTemplateIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceClaimTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewResourceClaimTemplateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedResourceClaimTemplateInformerWithOptions(client, @namespace, options);
}

public static ResourceClaimTemplateIndexInformer NewTypedResourceClaimTemplateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1beta2", Resource: "resourceclaimtemplates");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaimTemplate>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaimTemplate>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedResourceClaimTemplateInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1beta2().ResourceClaimTemplates(@namespace).List(context.Background(), opts);
                return (new apiresourcev1beta2.ResourceClaimTemplateListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedResourceClaimTemplateInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceClaimTemplates(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedResourceClaimTemplateInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1beta2().ResourceClaimTemplates(@namespace).List(ctx, opts);
                return (new apiresourcev1beta2.ResourceClaimTemplateListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedResourceClaimTemplateInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1beta2().ResourceClaimTemplates(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1beta2.ResourceClaimTemplateжObject(Ꮡ(new apiresourcev1beta2.ResourceClaimTemplate())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref resourceClaimTemplateInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedResourceClaimTemplateInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<resourceClaimTemplateInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ResourceClaimTemplateIndexInformer TypedInformer⁔(/*this*/ ж<resourceClaimTemplateInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaimTemplate>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaimTemplate>>>(f.factory.InformerFor(new apiresourcev1beta2.ResourceClaimTemplateжObject(Ꮡ(new apiresourcev1beta2.ResourceClaimTemplate())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1beta2.ResourceClaimTemplateLister Lister⁔(/*this*/ ж<resourceClaimTemplateInformer> Ꮡf) {
    return resourcev1beta2.NewResourceClaimTemplateLister(Ꮡf.Informer().GetIndexer());
}

public static TypedResourceClaimTemplateInformer ToTypedResourceClaimTemplateInformer(ResourceClaimTemplateInformer informer) {
    var (informerΔ1, ok) = informer._<TypedResourceClaimTemplateInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new resourceClaimTemplateTypedInformerAdapterжTypedResourceClaimTemplateInformer(Ꮡ(new resourceClaimTemplateTypedInformerAdapter(informer)));
}

partial struct resourceClaimTemplateTypedInformerAdapter {
    /*embed*/ public ResourceClaimTemplateInformer ResourceClaimTemplateInformer;
}

internal static ResourceClaimTemplateIndexInformer TypedInformer⁔(/*this*/ ref resourceClaimTemplateTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaimTemplate>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaimTemplate>>>(a.ResourceClaimTemplateInformer.Informer());
}

public static ResourceClaimTemplateIndexInformer ToResourceClaimTemplateIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ResourceClaimTemplateIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.ResourceClaimTemplate>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.ResourceClaimTemplate>>>(informer);
}

} // end v1beta2_package
