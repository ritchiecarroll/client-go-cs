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

global using ClusterTrustBundleIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>>;
global using ClusterTrustBundleHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>>;
global using ClusterTrustBundleDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>>;
global using ClusterTrustBundleFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>>;
global using ClusterTrustBundleIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>;
global using DeletedClusterTrustBundle = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>>;

namespace go.k8s.io.client_go.informers.certificates;

using context = context_package;
using time = time_package;
using apicertificatesv1alpha1 = global::go.k8s.io.api.certificates.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using certificatesv1alpha1 = global::go.k8s.io.client_go.listers.certificates.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.certificates;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;

partial class v1alpha1_package {

partial interface ClusterTrustBundleInformer {
    cache.SharedIndexInformer Informer();
    certificatesv1alpha1.ClusterTrustBundleLister Lister();
}

partial interface TypedClusterTrustBundleInformer {
    cache.SharedIndexInformer Informer();
    ClusterTrustBundleIndexInformer TypedInformer();
    certificatesv1alpha1.ClusterTrustBundleLister Lister();
}

partial struct clusterTrustBundleInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewClusterTrustBundleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewClusterTrustBundleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ClusterTrustBundleIndexInformer NewTypedClusterTrustBundleInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterTrustBundleIndexers indexers) {
    return NewTypedClusterTrustBundleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredClusterTrustBundleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterTrustBundleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ClusterTrustBundleIndexInformer NewTypedFilteredClusterTrustBundleInformer(kubernetes.Interface client, time.Duration resyncPeriod, ClusterTrustBundleIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedClusterTrustBundleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewClusterTrustBundleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedClusterTrustBundleInformerWithOptions(client, options);
}

public static ClusterTrustBundleIndexInformer NewTypedClusterTrustBundleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "certificates.k8s.io", Version: "v1alpha1", Resource: "clustertrustbundles");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1alpha1.ClusterTrustBundle>, cache.ObjectΔshapeDyn<ж<apicertificatesv1alpha1.ClusterTrustBundle>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedClusterTrustBundleInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CertificatesV1alpha1().ClusterTrustBundles().List(context.Background(), opts);
                return (new apicertificatesv1alpha1.ClusterTrustBundleListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedClusterTrustBundleInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CertificatesV1alpha1().ClusterTrustBundles().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedClusterTrustBundleInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CertificatesV1alpha1().ClusterTrustBundles().List(ctx, opts);
                return (new apicertificatesv1alpha1.ClusterTrustBundleListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedClusterTrustBundleInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CertificatesV1alpha1().ClusterTrustBundles().Watch(ctx, opts);
            }
        )), client),
        new apicertificatesv1alpha1.ClusterTrustBundleжObject(Ꮡ(new apicertificatesv1alpha1.ClusterTrustBundle())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref clusterTrustBundleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedClusterTrustBundleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<clusterTrustBundleInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ClusterTrustBundleIndexInformer TypedInformer⁔(/*this*/ ж<clusterTrustBundleInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1alpha1.ClusterTrustBundle>, cache.ObjectΔshapeDyn<ж<apicertificatesv1alpha1.ClusterTrustBundle>>>(f.factory.InformerFor(new apicertificatesv1alpha1.ClusterTrustBundleжObject(Ꮡ(new apicertificatesv1alpha1.ClusterTrustBundle())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial certificatesv1alpha1.ClusterTrustBundleLister Lister⁔(/*this*/ ж<clusterTrustBundleInformer> Ꮡf) {
    return certificatesv1alpha1.NewClusterTrustBundleLister(Ꮡf.Informer().GetIndexer());
}

public static TypedClusterTrustBundleInformer ToTypedClusterTrustBundleInformer(ClusterTrustBundleInformer informer) {
    var (informerΔ1, ok) = informer._<TypedClusterTrustBundleInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new clusterTrustBundleTypedInformerAdapterжTypedClusterTrustBundleInformer(Ꮡ(new clusterTrustBundleTypedInformerAdapter(informer)));
}

partial struct clusterTrustBundleTypedInformerAdapter {
    /*embed*/ public ClusterTrustBundleInformer ClusterTrustBundleInformer;
}

internal static ClusterTrustBundleIndexInformer TypedInformer⁔(/*this*/ ref clusterTrustBundleTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1alpha1.ClusterTrustBundle>, cache.ObjectΔshapeDyn<ж<apicertificatesv1alpha1.ClusterTrustBundle>>>(a.ClusterTrustBundleInformer.Informer());
}

public static ClusterTrustBundleIndexInformer ToClusterTrustBundleIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ClusterTrustBundleIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1alpha1.ClusterTrustBundle>, cache.ObjectΔshapeDyn<ж<apicertificatesv1alpha1.ClusterTrustBundle>>>(informer);
}

} // end v1alpha1_package
