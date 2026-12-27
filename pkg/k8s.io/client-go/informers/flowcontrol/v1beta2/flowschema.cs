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

global using FlowSchemaIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>>;
global using FlowSchemaHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>>;
global using FlowSchemaDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>>;
global using FlowSchemaFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>>;
global using FlowSchemaIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>;
global using DeletedFlowSchema = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.flowcontrol.v1beta2_package.FlowSchema>>>;

namespace go.k8s.io.client_go.informers.flowcontrol;

using context = context_package;
using time = time_package;
using apiflowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using flowcontrolv1beta2 = global::go.k8s.io.client_go.listers.flowcontrol.v1beta2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.flowcontrol;
using global::go.k8s.io.client_go.tools;
using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta2_package;

partial class v1beta2_package {

partial interface FlowSchemaInformer {
    cache.SharedIndexInformer Informer();
    flowcontrolv1beta2.FlowSchemaLister Lister();
}

partial interface TypedFlowSchemaInformer {
    cache.SharedIndexInformer Informer();
    FlowSchemaIndexInformer TypedInformer();
    flowcontrolv1beta2.FlowSchemaLister Lister();
}

partial struct flowSchemaInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewFlowSchemaInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewFlowSchemaInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static FlowSchemaIndexInformer NewTypedFlowSchemaInformer(kubernetes.Interface client, time.Duration resyncPeriod, FlowSchemaIndexers indexers) {
    return NewTypedFlowSchemaInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredFlowSchemaInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedFlowSchemaInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static FlowSchemaIndexInformer NewTypedFilteredFlowSchemaInformer(kubernetes.Interface client, time.Duration resyncPeriod, FlowSchemaIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedFlowSchemaInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewFlowSchemaInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedFlowSchemaInformerWithOptions(client, options);
}

public static FlowSchemaIndexInformer NewTypedFlowSchemaInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta2", Resource: "flowschemas");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta2.FlowSchema>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta2.FlowSchema>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedFlowSchemaInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.FlowcontrolV1beta2().FlowSchemas().List(context.Background(), opts);
                return (new apiflowcontrolv1beta2.FlowSchemaListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedFlowSchemaInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.FlowcontrolV1beta2().FlowSchemas().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedFlowSchemaInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.FlowcontrolV1beta2().FlowSchemas().List(ctx, opts);
                return (new apiflowcontrolv1beta2.FlowSchemaListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedFlowSchemaInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.FlowcontrolV1beta2().FlowSchemas().Watch(ctx, opts);
            }
        )), client),
        new apiflowcontrolv1beta2.FlowSchemaжObject(Ꮡ(new apiflowcontrolv1beta2.FlowSchema())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref flowSchemaInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedFlowSchemaInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<flowSchemaInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial FlowSchemaIndexInformer TypedInformer⁔(/*this*/ ж<flowSchemaInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta2.FlowSchema>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta2.FlowSchema>>>(f.factory.InformerFor(new apiflowcontrolv1beta2.FlowSchemaжObject(Ꮡ(new apiflowcontrolv1beta2.FlowSchema())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial flowcontrolv1beta2.FlowSchemaLister Lister⁔(/*this*/ ж<flowSchemaInformer> Ꮡf) {
    return flowcontrolv1beta2.NewFlowSchemaLister(Ꮡf.Informer().GetIndexer());
}

public static TypedFlowSchemaInformer ToTypedFlowSchemaInformer(FlowSchemaInformer informer) {
    var (informerΔ1, ok) = informer._<TypedFlowSchemaInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new flowSchemaTypedInformerAdapterжTypedFlowSchemaInformer(Ꮡ(new flowSchemaTypedInformerAdapter(informer)));
}

partial struct flowSchemaTypedInformerAdapter {
    /*embed*/ public FlowSchemaInformer FlowSchemaInformer;
}

internal static FlowSchemaIndexInformer TypedInformer⁔(/*this*/ ref flowSchemaTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta2.FlowSchema>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta2.FlowSchema>>>(a.FlowSchemaInformer.Informer());
}

public static FlowSchemaIndexInformer ToFlowSchemaIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<FlowSchemaIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiflowcontrolv1beta2.FlowSchema>, cache.ObjectΔshapeDyn<ж<apiflowcontrolv1beta2.FlowSchema>>>(informer);
}

} // end v1beta2_package
