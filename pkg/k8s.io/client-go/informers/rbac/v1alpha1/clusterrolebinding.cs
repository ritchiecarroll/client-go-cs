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

global using ClusterRoleBindingIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>;
global using ClusterRoleBindingHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>;
global using ClusterRoleBindingDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>;
global using ClusterRoleBindingFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>;
global using ClusterRoleBindingIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>;
global using DeletedClusterRoleBinding = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRoleBinding>>>;

namespace go.k8s.io.client_go.informers.rbac;

using context = context_package;
using time = time_package;
using apirbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using rbacv1alpha1 = global::go.k8s.io.client_go.listers.rbac.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.rbac;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.rbac.v1alpha1_package;

partial class v1alpha1_package {

partial interface ClusterRoleBindingInformer {
    cache.SharedIndexInformer Informer();
    rbacv1alpha1.ClusterRoleBindingLister Lister();
}

partial interface TypedClusterRoleBindingInformer {
    cache.SharedIndexInformer Informer();
    ClusterRoleBindingIndexInformer TypedInformer();
    rbacv1alpha1.ClusterRoleBindingLister Lister();
}

partial struct clusterRoleBindingInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewClusterRoleBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewClusterRoleBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ClusterRoleBindingIndexInformer NewTypedClusterRoleBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterRoleBindingIndexers indexers) {
    return NewTypedClusterRoleBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredClusterRoleBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterRoleBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ClusterRoleBindingIndexInformer NewTypedFilteredClusterRoleBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterRoleBindingIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterRoleBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewClusterRoleBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedClusterRoleBindingInformerWithOptions(client, options);
}

public static ClusterRoleBindingIndexInformer NewTypedClusterRoleBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "rbac.authorization.k8s.io", Version: "v1alpha1", Resource: "clusterrolebindings");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRoleBinding>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedClusterRoleBindingInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.RbacV1alpha1().ClusterRoleBindings().List(context.Background(), opts);
                return (new apirbacv1alpha1.ClusterRoleBindingListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedClusterRoleBindingInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.RbacV1alpha1().ClusterRoleBindings().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedClusterRoleBindingInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.RbacV1alpha1().ClusterRoleBindings().List(ctx, opts);
                return (new apirbacv1alpha1.ClusterRoleBindingListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedClusterRoleBindingInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.RbacV1alpha1().ClusterRoleBindings().Watch(ctx, opts);
            }
        )), client),
        new apirbacv1alpha1.ClusterRoleBindingжObject(Ꮡ(new apirbacv1alpha1.ClusterRoleBinding())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref clusterRoleBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedClusterRoleBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<clusterRoleBindingInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ClusterRoleBindingIndexInformer TypedInformer⁔(/*this*/ ж<clusterRoleBindingInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRoleBinding>>>(f.factory.InformerFor(new apirbacv1alpha1.ClusterRoleBindingжObject(Ꮡ(new apirbacv1alpha1.ClusterRoleBinding())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial rbacv1alpha1.ClusterRoleBindingLister Lister⁔(/*this*/ ж<clusterRoleBindingInformer> Ꮡf) {
    return rbacv1alpha1.NewClusterRoleBindingLister(Ꮡf.Informer().GetIndexer());
}

public static TypedClusterRoleBindingInformer ToTypedClusterRoleBindingInformer(ClusterRoleBindingInformer informer) {
    var (informerΔ1, ok) = informer._<TypedClusterRoleBindingInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new clusterRoleBindingTypedInformerAdapterжTypedClusterRoleBindingInformer(Ꮡ(new clusterRoleBindingTypedInformerAdapter(informer)));
}

partial struct clusterRoleBindingTypedInformerAdapter {
    /*embed*/ public ClusterRoleBindingInformer ClusterRoleBindingInformer;
}

internal static ClusterRoleBindingIndexInformer TypedInformer⁔(/*this*/ ref clusterRoleBindingTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRoleBinding>>>(a.ClusterRoleBindingInformer.Informer());
}

public static ClusterRoleBindingIndexInformer ToClusterRoleBindingIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ClusterRoleBindingIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRoleBinding>>>(informer);
}

} // end v1alpha1_package
