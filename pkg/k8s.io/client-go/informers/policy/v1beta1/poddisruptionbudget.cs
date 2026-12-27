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

global using PodDisruptionBudgetIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>>;
global using PodDisruptionBudgetHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>>;
global using PodDisruptionBudgetDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>>;
global using PodDisruptionBudgetFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>>;
global using PodDisruptionBudgetIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>;
global using DeletedPodDisruptionBudget = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.policy.v1beta1_package.PodDisruptionBudget>>>;

namespace go.k8s.io.client_go.informers.policy;

using context = context_package;
using time = time_package;
using apipolicyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using policyv1beta1 = global::go.k8s.io.client_go.listers.policy.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.policy;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;

partial class v1beta1_package {

partial interface PodDisruptionBudgetInformer {
    cache.SharedIndexInformer Informer();
    policyv1beta1.PodDisruptionBudgetLister Lister();
}

partial interface TypedPodDisruptionBudgetInformer {
    cache.SharedIndexInformer Informer();
    PodDisruptionBudgetIndexInformer TypedInformer();
    policyv1beta1.PodDisruptionBudgetLister Lister();
}

partial struct podDisruptionBudgetInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewPodDisruptionBudgetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPodDisruptionBudgetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PodDisruptionBudgetIndexInformer NewTypedPodDisruptionBudgetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodDisruptionBudgetIndexers indexers) {
    return NewTypedPodDisruptionBudgetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPodDisruptionBudgetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodDisruptionBudgetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PodDisruptionBudgetIndexInformer NewTypedFilteredPodDisruptionBudgetInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodDisruptionBudgetIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodDisruptionBudgetInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPodDisruptionBudgetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedPodDisruptionBudgetInformerWithOptions(client, @namespace, options);
}

public static PodDisruptionBudgetIndexInformer NewTypedPodDisruptionBudgetInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "policy", Version: "v1beta1", Resource: "poddisruptionbudgets");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apipolicyv1beta1.PodDisruptionBudget>, cache.ObjectΔshapeDyn<ж<apipolicyv1beta1.PodDisruptionBudget>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPodDisruptionBudgetInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.PolicyV1beta1().PodDisruptionBudgets(@namespace).List(context.Background(), opts);
                return (new apipolicyv1beta1.PodDisruptionBudgetListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPodDisruptionBudgetInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.PolicyV1beta1().PodDisruptionBudgets(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPodDisruptionBudgetInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.PolicyV1beta1().PodDisruptionBudgets(@namespace).List(ctx, opts);
                return (new apipolicyv1beta1.PodDisruptionBudgetListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPodDisruptionBudgetInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.PolicyV1beta1().PodDisruptionBudgets(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apipolicyv1beta1.PodDisruptionBudgetжObject(Ꮡ(new apipolicyv1beta1.PodDisruptionBudget())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref podDisruptionBudgetInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedPodDisruptionBudgetInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<podDisruptionBudgetInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PodDisruptionBudgetIndexInformer TypedInformer⁔(/*this*/ ж<podDisruptionBudgetInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apipolicyv1beta1.PodDisruptionBudget>, cache.ObjectΔshapeDyn<ж<apipolicyv1beta1.PodDisruptionBudget>>>(f.factory.InformerFor(new apipolicyv1beta1.PodDisruptionBudgetжObject(Ꮡ(new apipolicyv1beta1.PodDisruptionBudget())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial policyv1beta1.PodDisruptionBudgetLister Lister⁔(/*this*/ ж<podDisruptionBudgetInformer> Ꮡf) {
    return policyv1beta1.NewPodDisruptionBudgetLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPodDisruptionBudgetInformer ToTypedPodDisruptionBudgetInformer(PodDisruptionBudgetInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPodDisruptionBudgetInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new podDisruptionBudgetTypedInformerAdapterжTypedPodDisruptionBudgetInformer(Ꮡ(new podDisruptionBudgetTypedInformerAdapter(informer)));
}

partial struct podDisruptionBudgetTypedInformerAdapter {
    /*embed*/ public PodDisruptionBudgetInformer PodDisruptionBudgetInformer;
}

internal static PodDisruptionBudgetIndexInformer TypedInformer⁔(/*this*/ ref podDisruptionBudgetTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apipolicyv1beta1.PodDisruptionBudget>, cache.ObjectΔshapeDyn<ж<apipolicyv1beta1.PodDisruptionBudget>>>(a.PodDisruptionBudgetInformer.Informer());
}

public static PodDisruptionBudgetIndexInformer ToPodDisruptionBudgetIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PodDisruptionBudgetIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apipolicyv1beta1.PodDisruptionBudget>, cache.ObjectΔshapeDyn<ж<apipolicyv1beta1.PodDisruptionBudget>>>(informer);
}

} // end v1beta1_package
