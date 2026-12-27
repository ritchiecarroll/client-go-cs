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

global using PriorityLevelConfigurationIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>>;
global using PriorityLevelConfigurationHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>>;
global using PriorityLevelConfigurationDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>>;
global using PriorityLevelConfigurationFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>>;
global using PriorityLevelConfigurationIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>;
global using DeletedPriorityLevelConfiguration = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta3_package.PriorityLevelConfiguration>>>;

namespace go.k8s.io.client_go.informers.flowcontrol;

using context = context_package;
using time = time_package;
using apiflowcontrolv1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.listers.flowcontrol.v1beta3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.flowcontrol;
using global::go.k8s.io.client_go.tools;
using v1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;

partial class v1beta3_package {

partial interface PriorityLevelConfigurationInformer {
    cache.SharedIndexInformer Informer();
    flowcontrolv1beta3.PriorityLevelConfigurationLister Lister();
}

partial interface TypedPriorityLevelConfigurationInformer {
    cache.SharedIndexInformer Informer();
    PriorityLevelConfigurationIndexInformer TypedInformer();
    flowcontrolv1beta3.PriorityLevelConfigurationLister Lister();
}

partial struct priorityLevelConfigurationInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewPriorityLevelConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPriorityLevelConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PriorityLevelConfigurationIndexInformer NewTypedPriorityLevelConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, PriorityLevelConfigurationIndexers indexers) {
    return NewTypedPriorityLevelConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPriorityLevelConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPriorityLevelConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PriorityLevelConfigurationIndexInformer NewTypedFilteredPriorityLevelConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, PriorityLevelConfigurationIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPriorityLevelConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPriorityLevelConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedPriorityLevelConfigurationInformerWithOptions(client, options);
}

public static PriorityLevelConfigurationIndexInformer NewTypedPriorityLevelConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta3", Resource: "prioritylevelconfigurations");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPriorityLevelConfigurationInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.FlowcontrolV1beta3().PriorityLevelConfigurations().List(context.Background(), opts);
                return (new apiflowcontrolv1beta3.PriorityLevelConfigurationListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPriorityLevelConfigurationInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.FlowcontrolV1beta3().PriorityLevelConfigurations().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPriorityLevelConfigurationInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.FlowcontrolV1beta3().PriorityLevelConfigurations().List(ctx, opts);
                return (new apiflowcontrolv1beta3.PriorityLevelConfigurationListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPriorityLevelConfigurationInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.FlowcontrolV1beta3().PriorityLevelConfigurations().Watch(ctx, opts);
            }
        )), client),
        new apiflowcontrolv1beta3.PriorityLevelConfigurationжObject(Ꮡ(new apiflowcontrolv1beta3.PriorityLevelConfiguration())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref priorityLevelConfigurationInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedPriorityLevelConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<priorityLevelConfigurationInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PriorityLevelConfigurationIndexInformer TypedInformer⁔(/*this*/ ж<priorityLevelConfigurationInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>>>(f.factory.InformerFor(new apiflowcontrolv1beta3.PriorityLevelConfigurationжObject(Ꮡ(new apiflowcontrolv1beta3.PriorityLevelConfiguration())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial flowcontrolv1beta3.PriorityLevelConfigurationLister Lister⁔(/*this*/ ж<priorityLevelConfigurationInformer> Ꮡf) {
    return flowcontrolv1beta3.NewPriorityLevelConfigurationLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPriorityLevelConfigurationInformer ToTypedPriorityLevelConfigurationInformer(PriorityLevelConfigurationInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPriorityLevelConfigurationInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new priorityLevelConfigurationTypedInformerAdapterжTypedPriorityLevelConfigurationInformer(Ꮡ(new priorityLevelConfigurationTypedInformerAdapter(informer)));
}

partial struct priorityLevelConfigurationTypedInformerAdapter {
    /*embed*/ public PriorityLevelConfigurationInformer PriorityLevelConfigurationInformer;
}

internal static PriorityLevelConfigurationIndexInformer TypedInformer⁔(/*this*/ ref priorityLevelConfigurationTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>>>(a.PriorityLevelConfigurationInformer.Informer());
}

public static PriorityLevelConfigurationIndexInformer ToPriorityLevelConfigurationIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PriorityLevelConfigurationIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta3.PriorityLevelConfiguration>>>(informer);
}

} // end v1beta3_package
