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

global using ValidatingWebhookConfigurationIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>>;
global using ValidatingWebhookConfigurationHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>>;
global using ValidatingWebhookConfigurationDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>>;
global using ValidatingWebhookConfigurationFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>>;
global using ValidatingWebhookConfigurationIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>;
global using DeletedValidatingWebhookConfiguration = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1beta1_package.ValidatingWebhookConfiguration>>>;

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

partial interface ValidatingWebhookConfigurationInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1beta1.ValidatingWebhookConfigurationLister Lister();
}

partial interface TypedValidatingWebhookConfigurationInformer {
    cache.SharedIndexInformer Informer();
    ValidatingWebhookConfigurationIndexInformer TypedInformer();
    admissionregistrationv1beta1.ValidatingWebhookConfigurationLister Lister();
}

partial struct validatingWebhookConfigurationInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewValidatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewValidatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ValidatingWebhookConfigurationIndexInformer NewTypedValidatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingWebhookConfigurationIndexers indexers) {
    return NewTypedValidatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredValidatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ValidatingWebhookConfigurationIndexInformer NewTypedFilteredValidatingWebhookConfigurationInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingWebhookConfigurationIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewValidatingWebhookConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedValidatingWebhookConfigurationInformerWithOptions(client, options);
}

public static ValidatingWebhookConfigurationIndexInformer NewTypedValidatingWebhookConfigurationInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1beta1", Resource: "validatingwebhookconfigurations");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedValidatingWebhookConfigurationInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1beta1().ValidatingWebhookConfigurations().List(context.Background(), opts);
                return (new apiadmissionregistrationv1beta1.ValidatingWebhookConfigurationListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedValidatingWebhookConfigurationInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1beta1().ValidatingWebhookConfigurations().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedValidatingWebhookConfigurationInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1beta1().ValidatingWebhookConfigurations().List(ctx, opts);
                return (new apiadmissionregistrationv1beta1.ValidatingWebhookConfigurationListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedValidatingWebhookConfigurationInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1beta1().ValidatingWebhookConfigurations().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1beta1.ValidatingWebhookConfigurationжObject(Ꮡ(new apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref validatingWebhookConfigurationInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedValidatingWebhookConfigurationInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<validatingWebhookConfigurationInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ValidatingWebhookConfigurationIndexInformer TypedInformer⁔(/*this*/ ж<validatingWebhookConfigurationInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>>>(f.factory.InformerFor(new apiadmissionregistrationv1beta1.ValidatingWebhookConfigurationжObject(Ꮡ(new apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1beta1.ValidatingWebhookConfigurationLister Lister⁔(/*this*/ ж<validatingWebhookConfigurationInformer> Ꮡf) {
    return admissionregistrationv1beta1.NewValidatingWebhookConfigurationLister(Ꮡf.Informer().GetIndexer());
}

public static TypedValidatingWebhookConfigurationInformer ToTypedValidatingWebhookConfigurationInformer(ValidatingWebhookConfigurationInformer informer) {
    var (informerΔ1, ok) = informer._<TypedValidatingWebhookConfigurationInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new validatingWebhookConfigurationTypedInformerAdapterжTypedValidatingWebhookConfigurationInformer(Ꮡ(new validatingWebhookConfigurationTypedInformerAdapter(informer)));
}

partial struct validatingWebhookConfigurationTypedInformerAdapter {
    /*embed*/ public ValidatingWebhookConfigurationInformer ValidatingWebhookConfigurationInformer;
}

internal static ValidatingWebhookConfigurationIndexInformer TypedInformer⁔(/*this*/ ref validatingWebhookConfigurationTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>>>(a.ValidatingWebhookConfigurationInformer.Informer());
}

public static ValidatingWebhookConfigurationIndexInformer ToValidatingWebhookConfigurationIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ValidatingWebhookConfigurationIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1beta1.ValidatingWebhookConfiguration>>>(informer);
}

} // end v1beta1_package
