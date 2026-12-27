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

global using RoleIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>;
global using RoleHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>;
global using RoleDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>;
global using RoleFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>;
global using RoleIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>;
global using DeletedRole = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.Role>>>;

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

partial interface RoleInformer {
    cache.SharedIndexInformer Informer();
    rbacv1alpha1.RoleLister Lister();
}

partial interface TypedRoleInformer {
    cache.SharedIndexInformer Informer();
    RoleIndexInformer TypedInformer();
    rbacv1alpha1.RoleLister Lister();
}

partial struct roleInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewRoleInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewRoleInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static RoleIndexInformer NewTypedRoleInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, RoleIndexers indexers) {
    return NewTypedRoleInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredRoleInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRoleInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static RoleIndexInformer NewTypedFilteredRoleInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, RoleIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRoleInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewRoleInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedRoleInformerWithOptions(client, @namespace, options);
}

public static RoleIndexInformer NewTypedRoleInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "rbac.authorization.k8s.io", Version: "v1alpha1", Resource: "roles");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.Role>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.Role>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedRoleInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.RbacV1alpha1().Roles(@namespace).List(context.Background(), opts);
                return (new apirbacv1alpha1.RoleListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedRoleInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.RbacV1alpha1().Roles(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedRoleInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.RbacV1alpha1().Roles(@namespace).List(ctx, opts);
                return (new apirbacv1alpha1.RoleListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedRoleInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.RbacV1alpha1().Roles(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apirbacv1alpha1.RoleжObject(Ꮡ(new apirbacv1alpha1.Role())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref roleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedRoleInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<roleInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial RoleIndexInformer TypedInformer⁔(/*this*/ ж<roleInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.Role>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.Role>>>(f.factory.InformerFor(new apirbacv1alpha1.RoleжObject(Ꮡ(new apirbacv1alpha1.Role())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial rbacv1alpha1.RoleLister Lister⁔(/*this*/ ж<roleInformer> Ꮡf) {
    return rbacv1alpha1.NewRoleLister(Ꮡf.Informer().GetIndexer());
}

public static TypedRoleInformer ToTypedRoleInformer(RoleInformer informer) {
    var (informerΔ1, ok) = informer._<TypedRoleInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new roleTypedInformerAdapterжTypedRoleInformer(Ꮡ(new roleTypedInformerAdapter(informer)));
}

partial struct roleTypedInformerAdapter {
    /*embed*/ public RoleInformer RoleInformer;
}

internal static RoleIndexInformer TypedInformer⁔(/*this*/ ref roleTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.Role>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.Role>>>(a.RoleInformer.Informer());
}

public static RoleIndexInformer ToRoleIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<RoleIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.Role>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.Role>>>(informer);
}

} // end v1alpha1_package
