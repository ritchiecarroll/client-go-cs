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

global using StatefulSetIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>>;
global using StatefulSetHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>>;
global using StatefulSetDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>>;
global using StatefulSetFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>>;
global using StatefulSetIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>;
global using DeletedStatefulSet = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.StatefulSet>>>;

namespace go.k8s.io.client_go.informers.apps;

using context = context_package;
using time = time_package;
using apiappsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using appsv1beta2 = global::go.k8s.io.client_go.listers.apps.v1beta2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.apps;
using global::go.k8s.io.client_go.tools;
using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;

partial class v1beta2_package {

partial interface StatefulSetInformer {
    cache.SharedIndexInformer Informer();
    appsv1beta2.StatefulSetLister Lister();
}

partial interface TypedStatefulSetInformer {
    cache.SharedIndexInformer Informer();
    StatefulSetIndexInformer TypedInformer();
    appsv1beta2.StatefulSetLister Lister();
}

partial struct statefulSetInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewStatefulSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewStatefulSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static StatefulSetIndexInformer NewTypedStatefulSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, StatefulSetIndexers indexers) {
    return NewTypedStatefulSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredStatefulSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStatefulSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static StatefulSetIndexInformer NewTypedFilteredStatefulSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, StatefulSetIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedStatefulSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewStatefulSetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedStatefulSetInformerWithOptions(client, @namespace, options);
}

public static StatefulSetIndexInformer NewTypedStatefulSetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "apps", Version: "v1beta2", Resource: "statefulsets");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.StatefulSet>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.StatefulSet>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedStatefulSetInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AppsV1beta2().StatefulSets(@namespace).List(context.Background(), opts);
                return (new apiappsv1beta2.StatefulSetListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedStatefulSetInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AppsV1beta2().StatefulSets(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedStatefulSetInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AppsV1beta2().StatefulSets(@namespace).List(ctx, opts);
                return (new apiappsv1beta2.StatefulSetListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedStatefulSetInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AppsV1beta2().StatefulSets(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiappsv1beta2.StatefulSetжObject(Ꮡ(new apiappsv1beta2.StatefulSet())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref statefulSetInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedStatefulSetInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<statefulSetInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial StatefulSetIndexInformer TypedInformer⁔(/*this*/ ж<statefulSetInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.StatefulSet>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.StatefulSet>>>(f.factory.InformerFor(new apiappsv1beta2.StatefulSetжObject(Ꮡ(new apiappsv1beta2.StatefulSet())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial appsv1beta2.StatefulSetLister Lister⁔(/*this*/ ж<statefulSetInformer> Ꮡf) {
    return appsv1beta2.NewStatefulSetLister(Ꮡf.Informer().GetIndexer());
}

public static TypedStatefulSetInformer ToTypedStatefulSetInformer(StatefulSetInformer informer) {
    var (informerΔ1, ok) = informer._<TypedStatefulSetInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new statefulSetTypedInformerAdapterжTypedStatefulSetInformer(Ꮡ(new statefulSetTypedInformerAdapter(informer)));
}

partial struct statefulSetTypedInformerAdapter {
    /*embed*/ public StatefulSetInformer StatefulSetInformer;
}

internal static StatefulSetIndexInformer TypedInformer⁔(/*this*/ ref statefulSetTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.StatefulSet>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.StatefulSet>>>(a.StatefulSetInformer.Informer());
}

public static StatefulSetIndexInformer ToStatefulSetIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<StatefulSetIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.StatefulSet>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.StatefulSet>>>(informer);
}

} // end v1beta2_package
