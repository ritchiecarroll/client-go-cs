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

global using MutatingWebhookConfigurationIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>>;
global using MutatingWebhookConfigurationHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>>;
global using MutatingWebhookConfigurationDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>>;
global using MutatingWebhookConfigurationFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>>;
global using MutatingWebhookConfigurationIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>;
global using DeletedMutatingWebhookConfiguration = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>>;

namespace go.k8s.io.client_go.informers.admissionregistration;

using context = context_package;
using time = time_package;
using apiadmissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.listers.admissionregistration.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.admissionregistration;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1beta1_package;

partial class v1beta1_package {

partial interface MutatingWebhookConfigurationInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1beta1.MutatingWebhookConfigurationLister Lister();
}

partial interface TypedMutatingWebhookConfigurationInformer {
    cache.SharedIndexInformer Informer();
    MutatingWebhookConfigurationIndexInformer TypedInformer();
    admissionregistrationv1beta1.MutatingWebhookConfigurationLister Lister();
}

partial struct mutatingWebhookConfigurationInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewMutatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewMutatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static MutatingWebhookConfigurationIndexInformer NewTypedMutatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingWebhookConfigurationIndexers indexers) {
    return NewTypedMutatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredMutatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static MutatingWebhookConfigurationIndexInformer NewTypedFilteredMutatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingWebhookConfigurationIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewMutatingWebhookConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedMutatingWebhookConfigurationInformerWithOptions(client, options);
}

public static MutatingWebhookConfigurationIndexInformer NewTypedMutatingWebhookConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1beta1", Resource: "mutatingwebhookconfigurations");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedMutatingWebhookConfigurationInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1beta1().MutatingWebhookConfigurations().List(context.Background(), opts);
                return (new apiadmissionregistrationv1beta1.MutatingWebhookConfigurationListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedMutatingWebhookConfigurationInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1beta1().MutatingWebhookConfigurations().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedMutatingWebhookConfigurationInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1beta1().MutatingWebhookConfigurations().List(ctx, opts);
                return (new apiadmissionregistrationv1beta1.MutatingWebhookConfigurationListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedMutatingWebhookConfigurationInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1beta1().MutatingWebhookConfigurations().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1beta1.MutatingWebhookConfigurationжObject(Ꮡ(new apiadmissionregistrationv1beta1.MutatingWebhookConfiguration())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref mutatingWebhookConfigurationInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedMutatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<mutatingWebhookConfigurationInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial MutatingWebhookConfigurationIndexInformer TypedInformer⁔(/*this*/ ж<mutatingWebhookConfigurationInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>>>(f.factory.InformerFor(new apiadmissionregistrationv1beta1.MutatingWebhookConfigurationжObject(Ꮡ(new apiadmissionregistrationv1beta1.MutatingWebhookConfiguration())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1beta1.MutatingWebhookConfigurationLister Lister⁔(/*this*/ ж<mutatingWebhookConfigurationInformer> Ꮡf) {
    return admissionregistrationv1beta1.NewMutatingWebhookConfigurationLister(Ꮡf.Informer().GetIndexer());
}

public static TypedMutatingWebhookConfigurationInformer ToTypedMutatingWebhookConfigurationInformer(MutatingWebhookConfigurationInformer informer) {
    var (informerΔ1, ok) = informer._<TypedMutatingWebhookConfigurationInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new mutatingWebhookConfigurationTypedInformerAdapterжTypedMutatingWebhookConfigurationInformer(Ꮡ(new mutatingWebhookConfigurationTypedInformerAdapter(informer)));
}

partial struct mutatingWebhookConfigurationTypedInformerAdapter {
    /*embed*/ public MutatingWebhookConfigurationInformer MutatingWebhookConfigurationInformer;
}

internal static MutatingWebhookConfigurationIndexInformer TypedInformer⁔(/*this*/ ref mutatingWebhookConfigurationTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>>>(a.MutatingWebhookConfigurationInformer.Informer());
}

public static MutatingWebhookConfigurationIndexInformer ToMutatingWebhookConfigurationIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<MutatingWebhookConfigurationIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.MutatingWebhookConfiguration>>>(informer);
}

} // end v1beta1_package
