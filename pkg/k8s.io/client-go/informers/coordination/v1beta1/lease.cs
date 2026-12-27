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

global using LeaseIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>>;
global using LeaseHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>>;
global using LeaseDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>>;
global using LeaseFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>>;
global using LeaseIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>;
global using DeletedLease = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.coordination.v1beta1_package.Lease>>>;

namespace go.k8s.io.client_go.informers.coordination;

using context = context_package;
using time = time_package;
using apicoordinationv1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using coordinationv1beta1 = global::go.k8s.io.client_go.listers.coordination.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.coordination;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;

partial class v1beta1_package {

partial interface LeaseInformer {
    cache.SharedIndexInformer Informer();
    coordinationv1beta1.LeaseLister Lister();
}

partial interface TypedLeaseInformer {
    cache.SharedIndexInformer Informer();
    LeaseIndexInformer TypedInformer();
    coordinationv1beta1.LeaseLister Lister();
}

partial struct leaseInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewLeaseInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewLeaseInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static LeaseIndexInformer NewTypedLeaseInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, LeaseIndexers indexers) {
    return NewTypedLeaseInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredLeaseInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedLeaseInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static LeaseIndexInformer NewTypedFilteredLeaseInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, LeaseIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedLeaseInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewLeaseInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedLeaseInformerWithOptions(client, @namespace, options);
}

public static LeaseIndexInformer NewTypedLeaseInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "coordination.k8s.io", Version: "v1beta1", Resource: "leases");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1beta1.Lease>, cache.ObjectΔshapeDyn<ж<apicoordinationv1beta1.Lease>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedLeaseInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CoordinationV1beta1().Leases(@namespace).List(context.Background(), opts);
                return (new apicoordinationv1beta1.LeaseListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedLeaseInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CoordinationV1beta1().Leases(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedLeaseInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CoordinationV1beta1().Leases(@namespace).List(ctx, opts);
                return (new apicoordinationv1beta1.LeaseListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedLeaseInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CoordinationV1beta1().Leases(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicoordinationv1beta1.LeaseжObject(Ꮡ(new apicoordinationv1beta1.Lease())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref leaseInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedLeaseInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<leaseInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial LeaseIndexInformer TypedInformer⁔(/*this*/ ж<leaseInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1beta1.Lease>, cache.ObjectΔshapeDyn<ж<apicoordinationv1beta1.Lease>>>(f.factory.InformerFor(new apicoordinationv1beta1.LeaseжObject(Ꮡ(new apicoordinationv1beta1.Lease())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial coordinationv1beta1.LeaseLister Lister⁔(/*this*/ ж<leaseInformer> Ꮡf) {
    return coordinationv1beta1.NewLeaseLister(Ꮡf.Informer().GetIndexer());
}

public static TypedLeaseInformer ToTypedLeaseInformer(LeaseInformer informer) {
    var (informerΔ1, ok) = informer._<TypedLeaseInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new leaseTypedInformerAdapterжTypedLeaseInformer(Ꮡ(new leaseTypedInformerAdapter(informer)));
}

partial struct leaseTypedInformerAdapter {
    /*embed*/ public LeaseInformer LeaseInformer;
}

internal static LeaseIndexInformer TypedInformer⁔(/*this*/ ref leaseTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1beta1.Lease>, cache.ObjectΔshapeDyn<ж<apicoordinationv1beta1.Lease>>>(a.LeaseInformer.Informer());
}

public static LeaseIndexInformer ToLeaseIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<LeaseIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicoordinationv1beta1.Lease>, cache.ObjectΔshapeDyn<ж<apicoordinationv1beta1.Lease>>>(informer);
}

} // end v1beta1_package
