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

global using CertificateSigningRequestIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>;
global using CertificateSigningRequestHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>;
global using CertificateSigningRequestDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>;
global using CertificateSigningRequestFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>;
global using CertificateSigningRequestIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>;
global using DeletedCertificateSigningRequest = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>>;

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

partial interface CertificateSigningRequestInformer {
    cache.SharedIndexInformer Informer();
    certificatesv1beta1.CertificateSigningRequestLister Lister();
}

partial interface TypedCertificateSigningRequestInformer {
    cache.SharedIndexInformer Informer();
    CertificateSigningRequestIndexInformer TypedInformer();
    certificatesv1beta1.CertificateSigningRequestLister Lister();
}

partial struct certificateSigningRequestInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewCertificateSigningRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCertificateSigningRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CertificateSigningRequestIndexInformer NewTypedCertificateSigningRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, CertificateSigningRequestIndexers indexers) {
    return NewTypedCertificateSigningRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCertificateSigningRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCertificateSigningRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CertificateSigningRequestIndexInformer NewTypedFilteredCertificateSigningRequestInformer(kubernetes.Interface client, time.Duration resyncPeriod, CertificateSigningRequestIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCertificateSigningRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCertificateSigningRequestInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedCertificateSigningRequestInformerWithOptions(client, options);
}

public static CertificateSigningRequestIndexInformer NewTypedCertificateSigningRequestInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "certificates.k8s.io", Version: "v1beta1", Resource: "certificatesigningrequests");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.CertificateSigningRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.CertificateSigningRequest>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCertificateSigningRequestInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.CertificatesV1beta1().CertificateSigningRequests().List(context.Background(), opts);
                return (new apicertificatesv1beta1.CertificateSigningRequestListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCertificateSigningRequestInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.CertificatesV1beta1().CertificateSigningRequests().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCertificateSigningRequestInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.CertificatesV1beta1().CertificateSigningRequests().List(ctx, opts);
                return (new apicertificatesv1beta1.CertificateSigningRequestListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCertificateSigningRequestInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.CertificatesV1beta1().CertificateSigningRequests().Watch(ctx, opts);
            }
        )), client),
        new apicertificatesv1beta1.CertificateSigningRequestжObject(Ꮡ(new apicertificatesv1beta1.CertificateSigningRequest())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref certificateSigningRequestInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedCertificateSigningRequestInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<certificateSigningRequestInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CertificateSigningRequestIndexInformer TypedInformer⁔(/*this*/ ж<certificateSigningRequestInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.CertificateSigningRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.CertificateSigningRequest>>>(f.factory.InformerFor(new apicertificatesv1beta1.CertificateSigningRequestжObject(Ꮡ(new apicertificatesv1beta1.CertificateSigningRequest())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial certificatesv1beta1.CertificateSigningRequestLister Lister⁔(/*this*/ ж<certificateSigningRequestInformer> Ꮡf) {
    return certificatesv1beta1.NewCertificateSigningRequestLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCertificateSigningRequestInformer ToTypedCertificateSigningRequestInformer(CertificateSigningRequestInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCertificateSigningRequestInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new certificateSigningRequestTypedInformerAdapterжTypedCertificateSigningRequestInformer(Ꮡ(new certificateSigningRequestTypedInformerAdapter(informer)));
}

partial struct certificateSigningRequestTypedInformerAdapter {
    /*embed*/ public CertificateSigningRequestInformer CertificateSigningRequestInformer;
}

internal static CertificateSigningRequestIndexInformer TypedInformer⁔(/*this*/ ref certificateSigningRequestTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.CertificateSigningRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.CertificateSigningRequest>>>(a.CertificateSigningRequestInformer.Informer());
}

public static CertificateSigningRequestIndexInformer ToCertificateSigningRequestIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CertificateSigningRequestIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apicertificatesv1beta1.CertificateSigningRequest>, cache.ObjectΔshapeDyn<ж<apicertificatesv1beta1.CertificateSigningRequest>>>(informer);
}

} // end v1beta1_package
