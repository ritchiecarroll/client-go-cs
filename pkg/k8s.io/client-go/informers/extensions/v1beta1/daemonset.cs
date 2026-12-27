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

global using DaemonSetIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>;
global using DaemonSetHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>;
global using DaemonSetDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>;
global using DaemonSetFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>;
global using DaemonSetIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>;
global using DeletedDaemonSet = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.DaemonSet>>>;

namespace go.k8s.io.client_go.informers.extensions;

using context = context_package;
using time = time_package;
using apiextensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.listers.extensions.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.extensions;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface DaemonSetInformer {
    cache.SharedIndexInformer Informer();
    extensionsv1beta1.DaemonSetLister Lister();
}

partial interface TypedDaemonSetInformer {
    cache.SharedIndexInformer Informer();
    DaemonSetIndexInformer TypedInformer();
    extensionsv1beta1.DaemonSetLister Lister();
}

partial struct daemonSetInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewDaemonSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewDaemonSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static DaemonSetIndexInformer NewTypedDaemonSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, DaemonSetIndexers indexers) {
    return NewTypedDaemonSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredDaemonSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDaemonSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static DaemonSetIndexInformer NewTypedFilteredDaemonSetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, DaemonSetIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDaemonSetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewDaemonSetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedDaemonSetInformerWithOptions(client, @namespace, options);
}

public static DaemonSetIndexInformer NewTypedDaemonSetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "extensions", Version: "v1beta1", Resource: "daemonsets");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.DaemonSet>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.DaemonSet>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedDaemonSetInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ExtensionsV1beta1().DaemonSets(@namespace).List(context.Background(), opts);
                return (new apiextensionsv1beta1.DaemonSetListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedDaemonSetInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ExtensionsV1beta1().DaemonSets(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedDaemonSetInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ExtensionsV1beta1().DaemonSets(@namespace).List(ctx, opts);
                return (new apiextensionsv1beta1.DaemonSetListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedDaemonSetInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ExtensionsV1beta1().DaemonSets(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiextensionsv1beta1.DaemonSetжObject(Ꮡ(new apiextensionsv1beta1.DaemonSet())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref daemonSetInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedDaemonSetInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<daemonSetInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial DaemonSetIndexInformer TypedInformer⁔(/*this*/ ж<daemonSetInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.DaemonSet>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.DaemonSet>>>(f.factory.InformerFor(new apiextensionsv1beta1.DaemonSetжObject(Ꮡ(new apiextensionsv1beta1.DaemonSet())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial extensionsv1beta1.DaemonSetLister Lister⁔(/*this*/ ж<daemonSetInformer> Ꮡf) {
    return extensionsv1beta1.NewDaemonSetLister(Ꮡf.Informer().GetIndexer());
}

public static TypedDaemonSetInformer ToTypedDaemonSetInformer(DaemonSetInformer informer) {
    var (informerΔ1, ok) = informer._<TypedDaemonSetInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new daemonSetTypedInformerAdapterжTypedDaemonSetInformer(Ꮡ(new daemonSetTypedInformerAdapter(informer)));
}

partial struct daemonSetTypedInformerAdapter {
    /*embed*/ public DaemonSetInformer DaemonSetInformer;
}

internal static DaemonSetIndexInformer TypedInformer⁔(/*this*/ ref daemonSetTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.DaemonSet>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.DaemonSet>>>(a.DaemonSetInformer.Informer());
}

public static DaemonSetIndexInformer ToDaemonSetIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<DaemonSetIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.DaemonSet>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.DaemonSet>>>(informer);
}

} // end v1beta1_package
