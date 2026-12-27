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

global using HorizontalPodAutoscalerIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>>;
global using HorizontalPodAutoscalerHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>>;
global using HorizontalPodAutoscalerDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>>;
global using HorizontalPodAutoscalerFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>>;
global using HorizontalPodAutoscalerIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>;
global using DeletedHorizontalPodAutoscaler = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>>;

namespace go.k8s.io.client_go.informers.autoscaling;

using context = context_package;
using time = time_package;
using apiautoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using autoscalingv1 = global::go.k8s.io.client_go.listers.autoscaling.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.autoscaling;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;

partial class v1_package {

partial interface HorizontalPodAutoscalerInformer {
    cache.SharedIndexInformer Informer();
    autoscalingv1.HorizontalPodAutoscalerLister Lister();
}

partial interface TypedHorizontalPodAutoscalerInformer {
    cache.SharedIndexInformer Informer();
    HorizontalPodAutoscalerIndexInformer TypedInformer();
    autoscalingv1.HorizontalPodAutoscalerLister Lister();
}

partial struct horizontalPodAutoscalerInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewHorizontalPodAutoscalerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewHorizontalPodAutoscalerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static HorizontalPodAutoscalerIndexInformer NewTypedHorizontalPodAutoscalerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, HorizontalPodAutoscalerIndexers indexers) {
    return NewTypedHorizontalPodAutoscalerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredHorizontalPodAutoscalerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedHorizontalPodAutoscalerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static HorizontalPodAutoscalerIndexInformer NewTypedFilteredHorizontalPodAutoscalerInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, HorizontalPodAutoscalerIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedHorizontalPodAutoscalerInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewHorizontalPodAutoscalerInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedHorizontalPodAutoscalerInformerWithOptions(client, @namespace, options);
}

public static HorizontalPodAutoscalerIndexInformer NewTypedHorizontalPodAutoscalerInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "autoscaling", Version: "v1", Resource: "horizontalpodautoscalers");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiautoscalingv1.HorizontalPodAutoscaler>, cache.ObjectΔshapeDyn<ж<apiautoscalingv1.HorizontalPodAutoscaler>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedHorizontalPodAutoscalerInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AutoscalingV1().HorizontalPodAutoscalers(@namespace).List(context.Background(), opts);
                return (new apiautoscalingv1.HorizontalPodAutoscalerListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedHorizontalPodAutoscalerInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AutoscalingV1().HorizontalPodAutoscalers(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedHorizontalPodAutoscalerInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AutoscalingV1().HorizontalPodAutoscalers(@namespace).List(ctx, opts);
                return (new apiautoscalingv1.HorizontalPodAutoscalerListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedHorizontalPodAutoscalerInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AutoscalingV1().HorizontalPodAutoscalers(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiautoscalingv1.HorizontalPodAutoscalerжObject(Ꮡ(new apiautoscalingv1.HorizontalPodAutoscaler())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref horizontalPodAutoscalerInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedHorizontalPodAutoscalerInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<horizontalPodAutoscalerInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial HorizontalPodAutoscalerIndexInformer TypedInformer⁔(/*this*/ ж<horizontalPodAutoscalerInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiautoscalingv1.HorizontalPodAutoscaler>, cache.ObjectΔshapeDyn<ж<apiautoscalingv1.HorizontalPodAutoscaler>>>(f.factory.InformerFor(new apiautoscalingv1.HorizontalPodAutoscalerжObject(Ꮡ(new apiautoscalingv1.HorizontalPodAutoscaler())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial autoscalingv1.HorizontalPodAutoscalerLister Lister⁔(/*this*/ ж<horizontalPodAutoscalerInformer> Ꮡf) {
    return autoscalingv1.NewHorizontalPodAutoscalerLister(Ꮡf.Informer().GetIndexer());
}

public static TypedHorizontalPodAutoscalerInformer ToTypedHorizontalPodAutoscalerInformer(HorizontalPodAutoscalerInformer informer) {
    var (informerΔ1, ok) = informer._<TypedHorizontalPodAutoscalerInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new horizontalPodAutoscalerTypedInformerAdapterжTypedHorizontalPodAutoscalerInformer(Ꮡ(new horizontalPodAutoscalerTypedInformerAdapter(informer)));
}

partial struct horizontalPodAutoscalerTypedInformerAdapter {
    /*embed*/ public HorizontalPodAutoscalerInformer HorizontalPodAutoscalerInformer;
}

internal static HorizontalPodAutoscalerIndexInformer TypedInformer⁔(/*this*/ ref horizontalPodAutoscalerTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiautoscalingv1.HorizontalPodAutoscaler>, cache.ObjectΔshapeDyn<ж<apiautoscalingv1.HorizontalPodAutoscaler>>>(a.HorizontalPodAutoscalerInformer.Informer());
}

public static HorizontalPodAutoscalerIndexInformer ToHorizontalPodAutoscalerIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<HorizontalPodAutoscalerIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiautoscalingv1.HorizontalPodAutoscaler>, cache.ObjectΔshapeDyn<ж<apiautoscalingv1.HorizontalPodAutoscaler>>>(informer);
}

} // end v1_package
