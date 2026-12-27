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

global using PodGroupIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>;
global using PodGroupHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>;
global using PodGroupDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>;
global using PodGroupFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>;
global using PodGroupIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>;
global using DeletedPodGroup = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.PodGroup>>>;

namespace go.k8s.io.client_go.informers.scheduling;

using context = context_package;
using time = time_package;
using apischedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using schedulingv1alpha3 = global::go.k8s.io.client_go.listers.scheduling.v1alpha3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.scheduling;
using global::go.k8s.io.client_go.tools;
using v1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1alpha3_package;

partial class v1alpha3_package {

partial interface PodGroupInformer {
    cache.SharedIndexInformer Informer();
    schedulingv1alpha3.PodGroupLister Lister();
}

partial interface TypedPodGroupInformer {
    cache.SharedIndexInformer Informer();
    PodGroupIndexInformer TypedInformer();
    schedulingv1alpha3.PodGroupLister Lister();
}

partial struct podGroupInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewPodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PodGroupIndexInformer NewTypedPodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodGroupIndexers indexers) {
    return NewTypedPodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PodGroupIndexInformer NewTypedFilteredPodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodGroupIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPodGroupInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedPodGroupInformerWithOptions(client, @namespace, options);
}

public static PodGroupIndexInformer NewTypedPodGroupInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "scheduling.k8s.io", Version: "v1alpha3", Resource: "podgroups");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.PodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.PodGroup>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPodGroupInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.SchedulingV1alpha3().PodGroups(@namespace).List(context.Background(), opts);
                return (new apischedulingv1alpha3.PodGroupListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPodGroupInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.SchedulingV1alpha3().PodGroups(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPodGroupInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.SchedulingV1alpha3().PodGroups(@namespace).List(ctx, opts);
                return (new apischedulingv1alpha3.PodGroupListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPodGroupInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.SchedulingV1alpha3().PodGroups(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apischedulingv1alpha3.PodGroupжObject(Ꮡ(new apischedulingv1alpha3.PodGroup())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref podGroupInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedPodGroupInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<podGroupInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PodGroupIndexInformer TypedInformer⁔(/*this*/ ж<podGroupInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.PodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.PodGroup>>>(f.factory.InformerFor(new apischedulingv1alpha3.PodGroupжObject(Ꮡ(new apischedulingv1alpha3.PodGroup())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial schedulingv1alpha3.PodGroupLister Lister⁔(/*this*/ ж<podGroupInformer> Ꮡf) {
    return schedulingv1alpha3.NewPodGroupLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPodGroupInformer ToTypedPodGroupInformer(PodGroupInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPodGroupInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new podGroupTypedInformerAdapterжTypedPodGroupInformer(Ꮡ(new podGroupTypedInformerAdapter(informer)));
}

partial struct podGroupTypedInformerAdapter {
    /*embed*/ public PodGroupInformer PodGroupInformer;
}

internal static PodGroupIndexInformer TypedInformer⁔(/*this*/ ref podGroupTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.PodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.PodGroup>>>(a.PodGroupInformer.Informer());
}

public static PodGroupIndexInformer ToPodGroupIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PodGroupIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.PodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.PodGroup>>>(informer);
}

} // end v1alpha3_package
