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

global using RoleBindingIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>;
global using RoleBindingHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>;
global using RoleBindingDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>;
global using RoleBindingFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>;
global using RoleBindingIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>;
global using DeletedRoleBinding = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.rbac.v1alpha1_package.RoleBinding>>>;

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

partial interface RoleBindingInformer {
    cache.SharedIndexInformer Informer();
    rbacv1alpha1.RoleBindingLister Lister();
}

partial interface TypedRoleBindingInformer {
    cache.SharedIndexInformer Informer();
    RoleBindingIndexInformer TypedInformer();
    rbacv1alpha1.RoleBindingLister Lister();
}

partial struct roleBindingInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewRoleBindingInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewRoleBindingInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static RoleBindingIndexInformer NewTypedRoleBindingInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, RoleBindingIndexers indexers) {
    return NewTypedRoleBindingInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredRoleBindingInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRoleBindingInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static RoleBindingIndexInformer NewTypedFilteredRoleBindingInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, RoleBindingIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedRoleBindingInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewRoleBindingInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedRoleBindingInformerWithOptions(client, @namespace, options);
}

public static RoleBindingIndexInformer NewTypedRoleBindingInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "rbac.authorization.k8s.io", Version: "v1alpha1", Resource: "rolebindings");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.RoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.RoleBinding>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedRoleBindingInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.RbacV1alpha1().RoleBindings(@namespace).List(context.Background(), opts);
                return (new apirbacv1alpha1.RoleBindingListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedRoleBindingInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.RbacV1alpha1().RoleBindings(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedRoleBindingInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.RbacV1alpha1().RoleBindings(@namespace).List(ctx, opts);
                return (new apirbacv1alpha1.RoleBindingListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedRoleBindingInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.RbacV1alpha1().RoleBindings(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apirbacv1alpha1.RoleBindingжObject(Ꮡ(new apirbacv1alpha1.RoleBinding())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref roleBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedRoleBindingInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<roleBindingInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial RoleBindingIndexInformer TypedInformer⁔(/*this*/ ж<roleBindingInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.RoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.RoleBinding>>>(f.factory.InformerFor(new apirbacv1alpha1.RoleBindingжObject(Ꮡ(new apirbacv1alpha1.RoleBinding())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial rbacv1alpha1.RoleBindingLister Lister⁔(/*this*/ ж<roleBindingInformer> Ꮡf) {
    return rbacv1alpha1.NewRoleBindingLister(Ꮡf.Informer().GetIndexer());
}

public static TypedRoleBindingInformer ToTypedRoleBindingInformer(RoleBindingInformer informer) {
    var (informerΔ1, ok) = informer._<TypedRoleBindingInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new roleBindingTypedInformerAdapterжTypedRoleBindingInformer(Ꮡ(new roleBindingTypedInformerAdapter(informer)));
}

partial struct roleBindingTypedInformerAdapter {
    /*embed*/ public RoleBindingInformer RoleBindingInformer;
}

internal static RoleBindingIndexInformer TypedInformer⁔(/*this*/ ref roleBindingTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.RoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.RoleBinding>>>(a.RoleBindingInformer.Informer());
}

public static RoleBindingIndexInformer ToRoleBindingIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<RoleBindingIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apirbacv1alpha1.RoleBinding>, cache.ObjectΔshapeDyn<ж<apirbacv1alpha1.RoleBinding>>>(informer);
}

} // end v1alpha1_package
