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

global using CompositePodGroupIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>;
global using CompositePodGroupHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>;
global using CompositePodGroupDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>;
global using CompositePodGroupFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>;
global using CompositePodGroupIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>;
global using DeletedCompositePodGroup = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1alpha3_package.CompositePodGroup>>>;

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

partial interface CompositePodGroupInformer {
    cache.SharedIndexInformer Informer();
    schedulingv1alpha3.CompositePodGroupLister Lister();
}

partial interface TypedCompositePodGroupInformer {
    cache.SharedIndexInformer Informer();
    CompositePodGroupIndexInformer TypedInformer();
    schedulingv1alpha3.CompositePodGroupLister Lister();
}

partial struct compositePodGroupInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewCompositePodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCompositePodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CompositePodGroupIndexInformer NewTypedCompositePodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CompositePodGroupIndexers indexers) {
    return NewTypedCompositePodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCompositePodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCompositePodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CompositePodGroupIndexInformer NewTypedFilteredCompositePodGroupInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CompositePodGroupIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCompositePodGroupInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCompositePodGroupInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedCompositePodGroupInformerWithOptions(client, @namespace, options);
}

public static CompositePodGroupIndexInformer NewTypedCompositePodGroupInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "scheduling.k8s.io", Version: "v1alpha3", Resource: "compositepodgroups");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.CompositePodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.CompositePodGroup>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCompositePodGroupInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.SchedulingV1alpha3().CompositePodGroups(@namespace).List(context.Background(), opts);
                return (new apischedulingv1alpha3.CompositePodGroupListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCompositePodGroupInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.SchedulingV1alpha3().CompositePodGroups(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCompositePodGroupInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.SchedulingV1alpha3().CompositePodGroups(@namespace).List(ctx, opts);
                return (new apischedulingv1alpha3.CompositePodGroupListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCompositePodGroupInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.SchedulingV1alpha3().CompositePodGroups(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apischedulingv1alpha3.CompositePodGroupжObject(Ꮡ(new apischedulingv1alpha3.CompositePodGroup())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref compositePodGroupInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedCompositePodGroupInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<compositePodGroupInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CompositePodGroupIndexInformer TypedInformer⁔(/*this*/ ж<compositePodGroupInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.CompositePodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.CompositePodGroup>>>(f.factory.InformerFor(new apischedulingv1alpha3.CompositePodGroupжObject(Ꮡ(new apischedulingv1alpha3.CompositePodGroup())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial schedulingv1alpha3.CompositePodGroupLister Lister⁔(/*this*/ ж<compositePodGroupInformer> Ꮡf) {
    return schedulingv1alpha3.NewCompositePodGroupLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCompositePodGroupInformer ToTypedCompositePodGroupInformer(CompositePodGroupInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCompositePodGroupInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new compositePodGroupTypedInformerAdapterжTypedCompositePodGroupInformer(Ꮡ(new compositePodGroupTypedInformerAdapter(informer)));
}

partial struct compositePodGroupTypedInformerAdapter {
    /*embed*/ public CompositePodGroupInformer CompositePodGroupInformer;
}

internal static CompositePodGroupIndexInformer TypedInformer⁔(/*this*/ ref compositePodGroupTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.CompositePodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.CompositePodGroup>>>(a.CompositePodGroupInformer.Informer());
}

public static CompositePodGroupIndexInformer ToCompositePodGroupIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CompositePodGroupIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1alpha3.CompositePodGroup>, cache.ObjectΔshapeDyn<ж<apischedulingv1alpha3.CompositePodGroup>>>(informer);
}

} // end v1alpha3_package
