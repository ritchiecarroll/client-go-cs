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

global using PodCertificateRequestIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>;
global using PodCertificateRequestHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>;
global using PodCertificateRequestDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>;
global using PodCertificateRequestFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>;
global using PodCertificateRequestIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>;
global using DeletedPodCertificateRequest = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>>;

namespace go.k8s.io.client_go.informers.certificates;

using context = context_package;
using time = time_package;
using apicertificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.listers.certificates.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.certificates;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;

partial class v1beta1_package {

partial interface PodCertificateRequestInformer {
    cache.SharedIndexInformer Informer();
    certificatesv1beta1.PodCertificateRequestLister Lister();
}

partial interface TypedPodCertificateRequestInformer {
    cache.SharedIndexInformer Informer();
    PodCertificateRequestIndexInformer TypedInformer();
    certificatesv1beta1.PodCertificateRequestLister Lister();
}

partial struct podCertificateRequestInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewPodCertificateRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewPodCertificateRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static PodCertificateRequestIndexInformer NewTypedPodCertificateRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodCertificateRequestIndexers indexers) {
    return NewTypedPodCertificateRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredPodCertificateRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodCertificateRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static PodCertificateRequestIndexInformer NewTypedFilteredPodCertificateRequestInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, PodCertificateRequestIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedPodCertificateRequestInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewPodCertificateRequestInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedPodCertificateRequestInformerWithOptions(client, @namespace, options);
}

public static PodCertificateRequestIndexInformer NewTypedPodCertificateRequestInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "certificates.k8s.io", Version: "v1beta1", Resource: "podcertificaterequests");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.PodCertificateRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.PodCertificateRequest>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedPodCertificateRequestInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CertificatesV1beta1().PodCertificateRequests(@namespace).List(context.Background(), opts);
                return (new apicertificatesv1beta1.PodCertificateRequestListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedPodCertificateRequestInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CertificatesV1beta1().PodCertificateRequests(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedPodCertificateRequestInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CertificatesV1beta1().PodCertificateRequests(@namespace).List(ctx, opts);
                return (new apicertificatesv1beta1.PodCertificateRequestListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedPodCertificateRequestInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CertificatesV1beta1().PodCertificateRequests(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apicertificatesv1beta1.PodCertificateRequestжObject(Ꮡ(new apicertificatesv1beta1.PodCertificateRequest())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref podCertificateRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedPodCertificateRequestInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<podCertificateRequestInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial PodCertificateRequestIndexInformer TypedInformer⁔(/*this*/ ж<podCertificateRequestInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.PodCertificateRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.PodCertificateRequest>>>(f.factory.InformerFor(new apicertificatesv1beta1.PodCertificateRequestжObject(Ꮡ(new apicertificatesv1beta1.PodCertificateRequest())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial certificatesv1beta1.PodCertificateRequestLister Lister⁔(/*this*/ ж<podCertificateRequestInformer> Ꮡf) {
    return certificatesv1beta1.NewPodCertificateRequestLister(Ꮡf.Informer().GetIndexer());
}

public static TypedPodCertificateRequestInformer ToTypedPodCertificateRequestInformer(PodCertificateRequestInformer informer) {
    var (informerΔ1, ok) = informer._<TypedPodCertificateRequestInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new podCertificateRequestTypedInformerAdapterжTypedPodCertificateRequestInformer(Ꮡ(new podCertificateRequestTypedInformerAdapter(informer)));
}

partial struct podCertificateRequestTypedInformerAdapter {
    /*embed*/ public PodCertificateRequestInformer PodCertificateRequestInformer;
}

internal static PodCertificateRequestIndexInformer TypedInformer⁔(/*this*/ ref podCertificateRequestTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.PodCertificateRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.PodCertificateRequest>>>(a.PodCertificateRequestInformer.Informer());
}

public static PodCertificateRequestIndexInformer ToPodCertificateRequestIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<PodCertificateRequestIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.PodCertificateRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.PodCertificateRequest>>>(informer);
}

} // end v1beta1_package
