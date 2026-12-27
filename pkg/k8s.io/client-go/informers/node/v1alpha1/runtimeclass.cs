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

global using RuntimeClassIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>>;
global using RuntimeClassHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>>;
global using RuntimeClassDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>>;
global using RuntimeClassFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>>;
global using RuntimeClassIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>;
global using DeletedRuntimeClass = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.node.v1alpha1_package.RuntimeClass>>>;

namespace go.k8s.io.client_go.informers.node;

using context = context_package;
using time = time_package;
using apinodev1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using nodev1alpha1 = global::go.k8s.io.client_go.listers.node.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.node;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.node.v1alpha1_package;

partial class v1alpha1_package {

partial interface RuntimeClassInformer {
    cache.SharedIndexInformer Informer();
    nodev1alpha1.RuntimeClassLister Lister();
}

partial interface TypedRuntimeClassInformer {
    cache.SharedIndexInformer Informer();
    RuntimeClassIndexInformer TypedInformer();
    nodev1alpha1.RuntimeClassLister Lister();
}

partial struct runtimeClassInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewRuntimeClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewRuntimeClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static RuntimeClassIndexInformer NewTypedRuntimeClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, RuntimeClassIndexers indexers) {
    return NewTypedRuntimeClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredRuntimeClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRuntimeClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static RuntimeClassIndexInformer NewTypedFilteredRuntimeClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, RuntimeClassIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRuntimeClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewRuntimeClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedRuntimeClassInformerWithOptions(client, options);
}

public static RuntimeClassIndexInformer NewTypedRuntimeClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "node.k8s.io", Version: "v1alpha1", Resource: "runtimeclasss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apinodev1alpha1.RuntimeClass>, cache.ObjectΔshapeDyn<ж<apinodev1alpha1.RuntimeClass>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedRuntimeClassInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.NodeV1alpha1().RuntimeClasses().List(context.Background(), opts);
                return (new apinodev1alpha1.RuntimeClassListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedRuntimeClassInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.NodeV1alpha1().RuntimeClasses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedRuntimeClassInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.NodeV1alpha1().RuntimeClasses().List(ctx, opts);
                return (new apinodev1alpha1.RuntimeClassListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedRuntimeClassInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.NodeV1alpha1().RuntimeClasses().Watch(ctx, opts);
            }
        )), client),
        new apinodev1alpha1.RuntimeClassжObject(Ꮡ(new apinodev1alpha1.RuntimeClass())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref runtimeClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedRuntimeClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<runtimeClassInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial RuntimeClassIndexInformer TypedInformer⁔(/*this*/ ж<runtimeClassInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apinodev1alpha1.RuntimeClass>, cache.ObjectΔshapeDyn<ж<apinodev1alpha1.RuntimeClass>>>(f.factory.InformerFor(new apinodev1alpha1.RuntimeClassжObject(Ꮡ(new apinodev1alpha1.RuntimeClass())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial nodev1alpha1.RuntimeClassLister Lister⁔(/*this*/ ж<runtimeClassInformer> Ꮡf) {
    return nodev1alpha1.NewRuntimeClassLister(Ꮡf.Informer().GetIndexer());
}

public static TypedRuntimeClassInformer ToTypedRuntimeClassInformer(RuntimeClassInformer informer) {
    var (informerΔ1, ok) = informer._<TypedRuntimeClassInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new runtimeClassTypedInformerAdapterжTypedRuntimeClassInformer(Ꮡ(new runtimeClassTypedInformerAdapter(informer)));
}

partial struct runtimeClassTypedInformerAdapter {
    /*embed*/ public RuntimeClassInformer RuntimeClassInformer;
}

internal static RuntimeClassIndexInformer TypedInformer⁔(/*this*/ ref runtimeClassTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apinodev1alpha1.RuntimeClass>, cache.ObjectΔshapeDyn<ж<apinodev1alpha1.RuntimeClass>>>(a.RuntimeClassInformer.Informer());
}

public static RuntimeClassIndexInformer ToRuntimeClassIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<RuntimeClassIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apinodev1alpha1.RuntimeClass>, cache.ObjectΔshapeDyn<ж<apinodev1alpha1.RuntimeClass>>>(informer);
}

} // end v1alpha1_package
