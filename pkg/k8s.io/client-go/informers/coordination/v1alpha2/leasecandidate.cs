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

global using LeaseCandidateIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>>;
global using LeaseCandidateHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>>;
global using LeaseCandidateDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>>;
global using LeaseCandidateFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>>;
global using LeaseCandidateIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>;
global using DeletedLeaseCandidate = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>>;

namespace go.k8s.io.client_go.informers.coordination;

using context = context_package;
using time = time_package;
using apicoordinationv1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.listers.coordination.v1alpha2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.coordination;
using global::go.k8s.io.client_go.tools;
using v1alpha2 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1alpha2_package;

partial class v1alpha2_package {

partial interface LeaseCandidateInformer {
    cache.SharedIndexInformer Informer();
    coordinationv1alpha2.LeaseCandidateLister Lister();
}

partial interface TypedLeaseCandidateInformer {
    cache.SharedIndexInformer Informer();
    LeaseCandidateIndexInformer TypedInformer();
    coordinationv1alpha2.LeaseCandidateLister Lister();
}

partial struct leaseCandidateInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewLeaseCandidateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewLeaseCandidateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static LeaseCandidateIndexInformer NewTypedLeaseCandidateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, LeaseCandidateIndexers indexers) {
    return NewTypedLeaseCandidateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredLeaseCandidateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedLeaseCandidateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static LeaseCandidateIndexInformer NewTypedFilteredLeaseCandidateInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, LeaseCandidateIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedLeaseCandidateInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewLeaseCandidateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedLeaseCandidateInformerWithOptions(client, @namespace, options);
}

public static LeaseCandidateIndexInformer NewTypedLeaseCandidateInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "coordination.k8s.io", Version: "v1alpha2", Resource: "leasecandidates");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1alpha2.LeaseCandidate>, cache.ObjectΔshapeDyn<ж<apicoordinationv1alpha2.LeaseCandidate>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedLeaseCandidateInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoordinationV1alpha2().LeaseCandidates(@namespace).List(context.Background(), opts);
                return (new apicoordinationv1alpha2.LeaseCandidateListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedLeaseCandidateInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoordinationV1alpha2().LeaseCandidates(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedLeaseCandidateInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoordinationV1alpha2().LeaseCandidates(@namespace).List(ctx, opts);
                return (new apicoordinationv1alpha2.LeaseCandidateListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedLeaseCandidateInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoordinationV1alpha2().LeaseCandidates(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicoordinationv1alpha2.LeaseCandidateжObject(Ꮡ(new apicoordinationv1alpha2.LeaseCandidate())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref leaseCandidateInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedLeaseCandidateInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<leaseCandidateInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial LeaseCandidateIndexInformer TypedInformer⁔(/*this*/ ж<leaseCandidateInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1alpha2.LeaseCandidate>, cache.ObjectΔshapeDyn<ж<apicoordinationv1alpha2.LeaseCandidate>>>(f.factory.InformerFor(new apicoordinationv1alpha2.LeaseCandidateжObject(Ꮡ(new apicoordinationv1alpha2.LeaseCandidate())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial coordinationv1alpha2.LeaseCandidateLister Lister⁔(/*this*/ ж<leaseCandidateInformer> Ꮡf) {
    return coordinationv1alpha2.NewLeaseCandidateLister(Ꮡf.Informer().GetIndexer());
}

public static TypedLeaseCandidateInformer ToTypedLeaseCandidateInformer(LeaseCandidateInformer informer) {
    var (informerΔ1, ok) = informer._<TypedLeaseCandidateInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new leaseCandidateTypedInformerAdapterжTypedLeaseCandidateInformer(Ꮡ(new leaseCandidateTypedInformerAdapter(informer)));
}

partial struct leaseCandidateTypedInformerAdapter {
    /*embed*/ public LeaseCandidateInformer LeaseCandidateInformer;
}

internal static LeaseCandidateIndexInformer TypedInformer⁔(/*this*/ ref leaseCandidateTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1alpha2.LeaseCandidate>, cache.ObjectΔshapeDyn<ж<apicoordinationv1alpha2.LeaseCandidate>>>(a.LeaseCandidateInformer.Informer());
}

public static LeaseCandidateIndexInformer ToLeaseCandidateIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<LeaseCandidateIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1alpha2.LeaseCandidate>, cache.ObjectΔshapeDyn<ж<apicoordinationv1alpha2.LeaseCandidate>>>(informer);
}

} // end v1alpha2_package
