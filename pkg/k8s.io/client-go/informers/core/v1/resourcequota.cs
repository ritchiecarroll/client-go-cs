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

global using ResourceQuotaIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>;
global using ResourceQuotaHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>;
global using ResourceQuotaDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>;
global using ResourceQuotaFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>;
global using ResourceQuotaIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>;
global using DeletedResourceQuota = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.ResourceQuota>>>;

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

partial interface ResourceQuotaInformer {
    cache.SharedIndexInformer Informer();
    corev1.ResourceQuotaLister Lister();
}

partial interface TypedResourceQuotaInformer {
    cache.SharedIndexInformer Informer();
    ResourceQuotaIndexInformer TypedInformer();
    corev1.ResourceQuotaLister Lister();
}

partial struct resourceQuotaInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewResourceQuotaInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewResourceQuotaInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ResourceQuotaIndexInformer NewTypedResourceQuotaInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceQuotaIndexers indexers) {
    return NewTypedResourceQuotaInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredResourceQuotaInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceQuotaInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ResourceQuotaIndexInformer NewTypedFilteredResourceQuotaInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ResourceQuotaIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedResourceQuotaInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewResourceQuotaInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedResourceQuotaInformerWithOptions(client, @namespace, options);
}

public static ResourceQuotaIndexInformer NewTypedResourceQuotaInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "resourcequotas");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ResourceQuota>, cache.ObjectΔshapeDyn<ж<apicorev1.ResourceQuota>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedResourceQuotaInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().ResourceQuotas(@namespace).List(context.Background(), opts);
                return (new apicorev1.ResourceQuotaListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedResourceQuotaInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().ResourceQuotas(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedResourceQuotaInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().ResourceQuotas(@namespace).List(ctx, opts);
                return (new apicorev1.ResourceQuotaListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedResourceQuotaInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().ResourceQuotas(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicorev1.ResourceQuotaжObject(Ꮡ(new apicorev1.ResourceQuota())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref resourceQuotaInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedResourceQuotaInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<resourceQuotaInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ResourceQuotaIndexInformer TypedInformer⁔(/*this*/ ж<resourceQuotaInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ResourceQuota>, cache.ObjectΔshapeDyn<ж<apicorev1.ResourceQuota>>>(f.factory.InformerFor(new apicorev1.ResourceQuotaжObject(Ꮡ(new apicorev1.ResourceQuota())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.ResourceQuotaLister Lister⁔(/*this*/ ж<resourceQuotaInformer> Ꮡf) {
    return corev1.NewResourceQuotaLister(Ꮡf.Informer().GetIndexer());
}

public static TypedResourceQuotaInformer ToTypedResourceQuotaInformer(ResourceQuotaInformer informer) {
    var (informerΔ1, ok) = informer._<TypedResourceQuotaInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new resourceQuotaTypedInformerAdapterжTypedResourceQuotaInformer(Ꮡ(new resourceQuotaTypedInformerAdapter(informer)));
}

partial struct resourceQuotaTypedInformerAdapter {
    /*embed*/ public ResourceQuotaInformer ResourceQuotaInformer;
}

internal static ResourceQuotaIndexInformer TypedInformer⁔(/*this*/ ref resourceQuotaTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ResourceQuota>, cache.ObjectΔshapeDyn<ж<apicorev1.ResourceQuota>>>(a.ResourceQuotaInformer.Informer());
}

public static ResourceQuotaIndexInformer ToResourceQuotaIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ResourceQuotaIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.ResourceQuota>, cache.ObjectΔshapeDyn<ж<apicorev1.ResourceQuota>>>(informer);
}

} // end v1_package
