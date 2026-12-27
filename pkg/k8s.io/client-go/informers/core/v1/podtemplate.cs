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

global using PodTemplateIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>;
global using PodTemplateHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>;
global using PodTemplateDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>;
global using PodTemplateFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>;
global using PodTemplateIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>;
global using DeletedPodTemplate = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.core.v1_package.PodTemplate>>>;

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

partial interface PodTemplateInformer {
    cache.SharedIndexInformer Informer();
    corev1.PodTemplateLister Lister();
}

partial interface TypedPodTemplateInformer {
    cache.SharedIndexInformer Informer();
    PodTemplateIndexInformer TypedInformer();
    corev1.PodTemplateLister Lister();
}

partial struct podTemplateInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewPodTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPodTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PodTemplateIndexInformer NewTypedPodTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodTemplateIndexers indexers) {
    return NewTypedPodTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPodTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PodTemplateIndexInformer NewTypedFilteredPodTemplateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodTemplateIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodTemplateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPodTemplateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedPodTemplateInformerWithOptions(client, @namespace, options);
}

public static PodTemplateIndexInformer NewTypedPodTemplateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "", Version: "v1", Resource: "podtemplates");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PodTemplate>, cache.ObjectΔshapeDyn<ж<apicorev1.PodTemplate>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPodTemplateInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoreV1().PodTemplates(@namespace).List(context.Background(), opts);
                return (new apicorev1.PodTemplateListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPodTemplateInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoreV1().PodTemplates(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPodTemplateInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoreV1().PodTemplates(@namespace).List(ctx, opts);
                return (new apicorev1.PodTemplateListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPodTemplateInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoreV1().PodTemplates(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicorev1.PodTemplateжObject(Ꮡ(new apicorev1.PodTemplate())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref podTemplateInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedPodTemplateInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<podTemplateInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PodTemplateIndexInformer TypedInformer⁔(/*this*/ ж<podTemplateInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PodTemplate>, cache.ObjectΔshapeDyn<ж<apicorev1.PodTemplate>>>(f.factory.InformerFor(new apicorev1.PodTemplateжObject(Ꮡ(new apicorev1.PodTemplate())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial corev1.PodTemplateLister Lister⁔(/*this*/ ж<podTemplateInformer> Ꮡf) {
    return corev1.NewPodTemplateLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPodTemplateInformer ToTypedPodTemplateInformer(PodTemplateInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPodTemplateInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new podTemplateTypedInformerAdapterжTypedPodTemplateInformer(Ꮡ(new podTemplateTypedInformerAdapter(informer)));
}

partial struct podTemplateTypedInformerAdapter {
    /*embed*/ public PodTemplateInformer PodTemplateInformer;
}

internal static PodTemplateIndexInformer TypedInformer⁔(/*this*/ ref podTemplateTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PodTemplate>, cache.ObjectΔshapeDyn<ж<apicorev1.PodTemplate>>>(a.PodTemplateInformer.Informer());
}

public static PodTemplateIndexInformer ToPodTemplateIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PodTemplateIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicorev1.PodTemplate>, cache.ObjectΔshapeDyn<ж<apicorev1.PodTemplate>>>(informer);
}

} // end v1_package
