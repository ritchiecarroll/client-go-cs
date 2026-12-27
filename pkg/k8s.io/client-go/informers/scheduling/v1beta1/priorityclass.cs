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

global using PriorityClassIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>>;
global using PriorityClassHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>>;
global using PriorityClassDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>>;
global using PriorityClassFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>>;
global using PriorityClassIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>;
global using DeletedPriorityClass = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.scheduling.v1beta1_package.PriorityClass>>>;

namespace go.k8s.io.client_go.informers.scheduling;

using context = context_package;
using time = time_package;
using apischedulingv1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using schedulingv1beta1 = global::go.k8s.io.client_go.listers.scheduling.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.scheduling;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.scheduling.v1beta1_package;

partial class v1beta1_package {

partial interface PriorityClassInformer {
    cache.SharedIndexInformer Informer();
    schedulingv1beta1.PriorityClassLister Lister();
}

partial interface TypedPriorityClassInformer {
    cache.SharedIndexInformer Informer();
    PriorityClassIndexInformer TypedInformer();
    schedulingv1beta1.PriorityClassLister Lister();
}

partial struct priorityClassInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewPriorityClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPriorityClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PriorityClassIndexInformer NewTypedPriorityClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, PriorityClassIndexers indexers) {
    return NewTypedPriorityClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPriorityClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPriorityClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PriorityClassIndexInformer NewTypedFilteredPriorityClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, PriorityClassIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPriorityClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPriorityClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedPriorityClassInformerWithOptions(client, options);
}

public static PriorityClassIndexInformer NewTypedPriorityClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "scheduling.k8s.io", Version: "v1beta1", Resource: "priorityclasss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1beta1.PriorityClass>, cache.ObjectΔshapeDyn<ж<apischedulingv1beta1.PriorityClass>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPriorityClassInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.SchedulingV1beta1().PriorityClasses().List(context.Background(), opts);
                return (new apischedulingv1beta1.PriorityClassListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPriorityClassInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.SchedulingV1beta1().PriorityClasses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPriorityClassInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.SchedulingV1beta1().PriorityClasses().List(ctx, opts);
                return (new apischedulingv1beta1.PriorityClassListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPriorityClassInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.SchedulingV1beta1().PriorityClasses().Watch(ctx, opts);
            }
        )), client),
        new apischedulingv1beta1.PriorityClassжObject(Ꮡ(new apischedulingv1beta1.PriorityClass())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref priorityClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedPriorityClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<priorityClassInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PriorityClassIndexInformer TypedInformer⁔(/*this*/ ж<priorityClassInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1beta1.PriorityClass>, cache.ObjectΔshapeDyn<ж<apischedulingv1beta1.PriorityClass>>>(f.factory.InformerFor(new apischedulingv1beta1.PriorityClassжObject(Ꮡ(new apischedulingv1beta1.PriorityClass())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial schedulingv1beta1.PriorityClassLister Lister⁔(/*this*/ ж<priorityClassInformer> Ꮡf) {
    return schedulingv1beta1.NewPriorityClassLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPriorityClassInformer ToTypedPriorityClassInformer(PriorityClassInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPriorityClassInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new priorityClassTypedInformerAdapterжTypedPriorityClassInformer(Ꮡ(new priorityClassTypedInformerAdapter(informer)));
}

partial struct priorityClassTypedInformerAdapter {
    /*embed*/ public PriorityClassInformer PriorityClassInformer;
}

internal static PriorityClassIndexInformer TypedInformer⁔(/*this*/ ref priorityClassTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1beta1.PriorityClass>, cache.ObjectΔshapeDyn<ж<apischedulingv1beta1.PriorityClass>>>(a.PriorityClassInformer.Informer());
}

public static PriorityClassIndexInformer ToPriorityClassIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PriorityClassIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apischedulingv1beta1.PriorityClass>, cache.ObjectΔshapeDyn<ж<apischedulingv1beta1.PriorityClass>>>(informer);
}

} // end v1beta1_package
