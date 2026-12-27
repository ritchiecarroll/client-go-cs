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

global using NamespaceIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>;
global using NamespaceHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>;
global using NamespaceDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>;
global using NamespaceFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>;
global using NamespaceIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.Namespace>>;
global using DeletedNamespace = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.Namespace>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.Namespace>>>;

namespace go.k8s.io.client_go.informers.core;

using context = context_package;
using time = time_package;
using apicorev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using corev1 = global::go.k8s.io.client_go.listers.core.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.core;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;

partial class v1_package {

partial interface NamespaceInformer {
    cache.SharedIndexInformer Informer();
    corev1.NamespaceLister Lister();
}

partial interface TypedNamespaceInformer {
    cache.SharedIndexInformer Informer();
    NamespaceIndexInformer TypedInformer();
    corev1.NamespaceLister Lister();
}

partial struct namespaceInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewNamespaceInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewNamespaceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static NamespaceIndexInformer NewTypedNamespaceInformer(kubernetes.Interface client, time.Duration resyncPeriod, NamespaceIndexers indexers) {
    return NewTypedNamespaceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredNamespaceInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedNamespaceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static NamespaceIndexInformer NewTypedFilteredNamespaceInformer(kubernetes.Interface client, time.Duration resyncPeriod, NamespaceIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedNamespaceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewNamespaceInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedNamespaceInformerWithOptions(client, options);
}

public static NamespaceIndexInformer NewTypedNamespaceInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "namespaces");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Namespace>, cache.ObjectΔshapeDyn<ж<apicorev1.Namespace>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedNamespaceInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().Namespaces().List(context.Background(), opts);
                return (new apicorev1.NamespaceListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedNamespaceInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().Namespaces().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedNamespaceInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().Namespaces().List(ctx, opts);
                return (new apicorev1.NamespaceListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedNamespaceInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().Namespaces().Watch(ctx, opts);
            }
        )), client),
        new apicorev1.NamespaceжObject(Ꮡ(new apicorev1.Namespace())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref namespaceInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedNamespaceInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<namespaceInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial NamespaceIndexInformer TypedInformer⁔(/*this*/ ж<namespaceInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Namespace>, cache.ObjectΔshapeDyn<ж<apicorev1.Namespace>>>(f.factory.InformerFor(new apicorev1.NamespaceжObject(Ꮡ(new apicorev1.Namespace())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.NamespaceLister Lister⁔(/*this*/ ж<namespaceInformer> Ꮡf) {
    return corev1.NewNamespaceLister(Ꮡf.Informer().GetIndexer());
}

public static TypedNamespaceInformer ToTypedNamespaceInformer(NamespaceInformer informer) {
    var (informerΔ1, ok) = informer._<TypedNamespaceInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new namespaceTypedInformerAdapterжTypedNamespaceInformer(Ꮡ(new namespaceTypedInformerAdapter(informer)));
}

partial struct namespaceTypedInformerAdapter {
    /*embed*/ public NamespaceInformer NamespaceInformer;
}

internal static NamespaceIndexInformer TypedInformer⁔(/*this*/ ref namespaceTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Namespace>, cache.ObjectΔshapeDyn<ж<apicorev1.Namespace>>>(a.NamespaceInformer.Informer());
}

public static NamespaceIndexInformer ToNamespaceIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<NamespaceIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.Namespace>, cache.ObjectΔshapeDyn<ж<apicorev1.Namespace>>>(informer);
}

} // end v1_package
