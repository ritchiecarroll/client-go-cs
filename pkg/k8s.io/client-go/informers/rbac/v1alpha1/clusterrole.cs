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

global using ClusterRoleIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>;
global using ClusterRoleHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>;
global using ClusterRoleDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>;
global using ClusterRoleFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>;
global using ClusterRoleIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>;
global using DeletedClusterRole = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.ClusterRole>>>;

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

partial interface ClusterRoleInformer {
    cache.SharedIndexInformer Informer();
    rbacv1alpha1.ClusterRoleLister Lister();
}

partial interface TypedClusterRoleInformer {
    cache.SharedIndexInformer Informer();
    ClusterRoleIndexInformer TypedInformer();
    rbacv1alpha1.ClusterRoleLister Lister();
}

partial struct clusterRoleInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewClusterRoleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewClusterRoleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ClusterRoleIndexInformer NewTypedClusterRoleInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterRoleIndexers indexers) {
    return NewTypedClusterRoleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredClusterRoleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterRoleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ClusterRoleIndexInformer NewTypedFilteredClusterRoleInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterRoleIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterRoleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewClusterRoleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedClusterRoleInformerWithOptions(client, options);
}

public static ClusterRoleIndexInformer NewTypedClusterRoleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "rbac.authorization.k8s.io", Version: "v1alpha1", Resource: "clusterroles");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRole>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRole>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedClusterRoleInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.RbacV1alpha1().ClusterRoles().List(context.Background(), opts);
                return (new apirbacv1alpha1.ClusterRoleListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedClusterRoleInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.RbacV1alpha1().ClusterRoles().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedClusterRoleInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.RbacV1alpha1().ClusterRoles().List(ctx, opts);
                return (new apirbacv1alpha1.ClusterRoleListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedClusterRoleInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.RbacV1alpha1().ClusterRoles().Watch(ctx, opts);
            }
        )), client),
        new apirbacv1alpha1.ClusterRoleжObject(Ꮡ(new apirbacv1alpha1.ClusterRole())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref clusterRoleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedClusterRoleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<clusterRoleInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ClusterRoleIndexInformer TypedInformer⁔(/*this*/ ж<clusterRoleInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRole>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRole>>>(f.factory.InformerFor(new apirbacv1alpha1.ClusterRoleжObject(Ꮡ(new apirbacv1alpha1.ClusterRole())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial rbacv1alpha1.ClusterRoleLister Lister⁔(/*this*/ ж<clusterRoleInformer> Ꮡf) {
    return rbacv1alpha1.NewClusterRoleLister(Ꮡf.Informer().GetIndexer());
}

public static TypedClusterRoleInformer ToTypedClusterRoleInformer(ClusterRoleInformer informer) {
    var (informerΔ1, ok) = informer._<TypedClusterRoleInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new clusterRoleTypedInformerAdapterжTypedClusterRoleInformer(Ꮡ(new clusterRoleTypedInformerAdapter(informer)));
}

partial struct clusterRoleTypedInformerAdapter {
    /*embed*/ public ClusterRoleInformer ClusterRoleInformer;
}

internal static ClusterRoleIndexInformer TypedInformer⁔(/*this*/ ref clusterRoleTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRole>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRole>>>(a.ClusterRoleInformer.Informer());
}

public static ClusterRoleIndexInformer ToClusterRoleIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ClusterRoleIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.ClusterRole>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.ClusterRole>>>(informer);
}

} // end v1alpha1_package
