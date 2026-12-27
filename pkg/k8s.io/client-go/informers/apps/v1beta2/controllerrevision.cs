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

global using ControllerRevisionIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>>;
global using ControllerRevisionHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>>;
global using ControllerRevisionDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>>;
global using ControllerRevisionFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>>;
global using ControllerRevisionIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>;
global using DeletedControllerRevision = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.apps.v1beta2_package.ControllerRevision>>>;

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

partial interface ControllerRevisionInformer {
    cache.SharedIndexInformer Informer();
    appsv1beta2.ControllerRevisionLister Lister();
}

partial interface TypedControllerRevisionInformer {
    cache.SharedIndexInformer Informer();
    ControllerRevisionIndexInformer TypedInformer();
    appsv1beta2.ControllerRevisionLister Lister();
}

partial struct controllerRevisionInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewControllerRevisionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewControllerRevisionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ControllerRevisionIndexInformer NewTypedControllerRevisionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ControllerRevisionIndexers indexers) {
    return NewTypedControllerRevisionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredControllerRevisionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedControllerRevisionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ControllerRevisionIndexInformer NewTypedFilteredControllerRevisionInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, ControllerRevisionIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedControllerRevisionInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewControllerRevisionInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedControllerRevisionInformerWithOptions(client, @namespace, options);
}

public static ControllerRevisionIndexInformer NewTypedControllerRevisionInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "apps", Version: "v1beta2", Resource: "controllerrevisions");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.ControllerRevision>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.ControllerRevision>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedControllerRevisionInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AppsV1beta2().ControllerRevisions(@namespace).List(context.Background(), opts);
                return (new apiappsv1beta2.ControllerRevisionListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedControllerRevisionInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AppsV1beta2().ControllerRevisions(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedControllerRevisionInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AppsV1beta2().ControllerRevisions(@namespace).List(ctx, opts);
                return (new apiappsv1beta2.ControllerRevisionListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedControllerRevisionInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AppsV1beta2().ControllerRevisions(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiappsv1beta2.ControllerRevisionжObject(Ꮡ(new apiappsv1beta2.ControllerRevision())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref controllerRevisionInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedControllerRevisionInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<controllerRevisionInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ControllerRevisionIndexInformer TypedInformer⁔(/*this*/ ж<controllerRevisionInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.ControllerRevision>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.ControllerRevision>>>(f.factory.InformerFor(new apiappsv1beta2.ControllerRevisionжObject(Ꮡ(new apiappsv1beta2.ControllerRevision())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial appsv1beta2.ControllerRevisionLister Lister⁔(/*this*/ ж<controllerRevisionInformer> Ꮡf) {
    return appsv1beta2.NewControllerRevisionLister(Ꮡf.Informer().GetIndexer());
}

public static TypedControllerRevisionInformer ToTypedControllerRevisionInformer(ControllerRevisionInformer informer) {
    var (informerΔ1, ok) = informer._<TypedControllerRevisionInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new controllerRevisionTypedInformerAdapterжTypedControllerRevisionInformer(Ꮡ(new controllerRevisionTypedInformerAdapter(informer)));
}

partial struct controllerRevisionTypedInformerAdapter {
    /*embed*/ public ControllerRevisionInformer ControllerRevisionInformer;
}

internal static ControllerRevisionIndexInformer TypedInformer⁔(/*this*/ ref controllerRevisionTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.ControllerRevision>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.ControllerRevision>>>(a.ControllerRevisionInformer.Informer());
}

public static ControllerRevisionIndexInformer ToControllerRevisionIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ControllerRevisionIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiappsv1beta2.ControllerRevision>, cache.ObjectΔshapeDyn<ж<apiappsv1beta2.ControllerRevision>>>(informer);
}

} // end v1beta2_package
