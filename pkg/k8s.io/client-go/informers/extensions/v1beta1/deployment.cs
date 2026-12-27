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

global using DeploymentIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>;
global using DeploymentHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>;
global using DeploymentDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>;
global using DeploymentFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>;
global using DeploymentIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>;
global using DeletedDeployment = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.extensions.v1beta1_package.Deployment>>>;

namespace go.k8s.io.client_go.informers.extensions;

using context = context_package;
using time = time_package;
using apiextensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using extensionsv1beta1 = global::go.k8s.io.client_go.listers.extensions.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.extensions;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.extensions.v1beta1_package;

partial class v1beta1_package {

partial interface DeploymentInformer {
    cache.SharedIndexInformer Informer();
    extensionsv1beta1.DeploymentLister Lister();
}

partial interface TypedDeploymentInformer {
    cache.SharedIndexInformer Informer();
    DeploymentIndexInformer TypedInformer();
    extensionsv1beta1.DeploymentLister Lister();
}

partial struct deploymentInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewDeploymentInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewDeploymentInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static DeploymentIndexInformer NewTypedDeploymentInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, DeploymentIndexers indexers) {
    return NewTypedDeploymentInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredDeploymentInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeploymentInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static DeploymentIndexInformer NewTypedFilteredDeploymentInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, DeploymentIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeploymentInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewDeploymentInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedDeploymentInformerWithOptions(client, @namespace, options);
}

public static DeploymentIndexInformer NewTypedDeploymentInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "extensions", Version: "v1beta1", Resource: "deployments");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.Deployment>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.Deployment>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedDeploymentInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ExtensionsV1beta1().Deployments(@namespace).List(context.Background(), opts);
                return (new apiextensionsv1beta1.DeploymentListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedDeploymentInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ExtensionsV1beta1().Deployments(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedDeploymentInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ExtensionsV1beta1().Deployments(@namespace).List(ctx, opts);
                return (new apiextensionsv1beta1.DeploymentListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedDeploymentInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ExtensionsV1beta1().Deployments(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apiextensionsv1beta1.DeploymentжObject(Ꮡ(new apiextensionsv1beta1.Deployment())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref deploymentInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedDeploymentInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<deploymentInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial DeploymentIndexInformer TypedInformer⁔(/*this*/ ж<deploymentInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.Deployment>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.Deployment>>>(f.factory.InformerFor(new apiextensionsv1beta1.DeploymentжObject(Ꮡ(new apiextensionsv1beta1.Deployment())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial extensionsv1beta1.DeploymentLister Lister⁔(/*this*/ ж<deploymentInformer> Ꮡf) {
    return extensionsv1beta1.NewDeploymentLister(Ꮡf.Informer().GetIndexer());
}

public static TypedDeploymentInformer ToTypedDeploymentInformer(DeploymentInformer informer) {
    var (informerΔ1, ok) = informer._<TypedDeploymentInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new deploymentTypedInformerAdapterжTypedDeploymentInformer(Ꮡ(new deploymentTypedInformerAdapter(informer)));
}

partial struct deploymentTypedInformerAdapter {
    /*embed*/ public DeploymentInformer DeploymentInformer;
}

internal static DeploymentIndexInformer TypedInformer⁔(/*this*/ ref deploymentTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.Deployment>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.Deployment>>>(a.DeploymentInformer.Informer());
}

public static DeploymentIndexInformer ToDeploymentIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<DeploymentIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiextensionsv1beta1.Deployment>, cache.ObjectΔshapeDyn<ж<apiextensionsv1beta1.Deployment>>>(informer);
}

} // end v1beta1_package
