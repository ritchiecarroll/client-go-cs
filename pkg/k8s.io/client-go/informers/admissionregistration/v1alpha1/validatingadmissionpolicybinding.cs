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

global using ValidatingAdmissionPolicyBindingIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>;
global using ValidatingAdmissionPolicyBindingHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>;
global using ValidatingAdmissionPolicyBindingDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>;
global using ValidatingAdmissionPolicyBindingFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>;
global using ValidatingAdmissionPolicyBindingIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>;
global using DeletedValidatingAdmissionPolicyBinding = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>>;

namespace go.k8s.io.client_go.informers.admissionregistration;

using context = context_package;
using time = time_package;
using apiadmissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.listers.admissionregistration.v1alpha1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.admissionregistration;
using global::go.k8s.io.client_go.tools;
using v1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.admissionregistration.v1alpha1_package;

partial class v1alpha1_package {

partial interface ValidatingAdmissionPolicyBindingInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingLister Lister();
}

partial interface TypedValidatingAdmissionPolicyBindingInformer {
    cache.SharedIndexInformer Informer();
    ValidatingAdmissionPolicyBindingIndexInformer TypedInformer();
    admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingLister Lister();
}

partial struct validatingAdmissionPolicyBindingInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewValidatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewValidatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ValidatingAdmissionPolicyBindingIndexInformer NewTypedValidatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingAdmissionPolicyBindingIndexers indexers) {
    return NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredValidatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ValidatingAdmissionPolicyBindingIndexInformer NewTypedFilteredValidatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingAdmissionPolicyBindingIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewValidatingAdmissionPolicyBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(client, options);
}

public static ValidatingAdmissionPolicyBindingIndexInformer NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1alpha1", Resource: "validatingadmissionpolicybindings");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedValidatingAdmissionPolicyBindingInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicyBindings().List(context.Background(), opts);
                return (new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedValidatingAdmissionPolicyBindingInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicyBindings().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedValidatingAdmissionPolicyBindingInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicyBindings().List(ctx, opts);
                return (new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedValidatingAdmissionPolicyBindingInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicyBindings().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingжObject(Ꮡ(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref validatingAdmissionPolicyBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedValidatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<validatingAdmissionPolicyBindingInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ValidatingAdmissionPolicyBindingIndexInformer TypedInformer⁔(/*this*/ ж<validatingAdmissionPolicyBindingInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>>(f.factory.InformerFor(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingжObject(Ꮡ(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingLister Lister⁔(/*this*/ ж<validatingAdmissionPolicyBindingInformer> Ꮡf) {
    return admissionregistrationv1alpha1.NewValidatingAdmissionPolicyBindingLister(Ꮡf.Informer().GetIndexer());
}

public static TypedValidatingAdmissionPolicyBindingInformer ToTypedValidatingAdmissionPolicyBindingInformer(ValidatingAdmissionPolicyBindingInformer informer) {
    var (informerΔ1, ok) = informer._<TypedValidatingAdmissionPolicyBindingInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new validatingAdmissionPolicyBindingTypedInformerAdapterжTypedValidatingAdmissionPolicyBindingInformer(Ꮡ(new validatingAdmissionPolicyBindingTypedInformerAdapter(informer)));
}

partial struct validatingAdmissionPolicyBindingTypedInformerAdapter {
    /*embed*/ public ValidatingAdmissionPolicyBindingInformer ValidatingAdmissionPolicyBindingInformer;
}

internal static ValidatingAdmissionPolicyBindingIndexInformer TypedInformer⁔(/*this*/ ref validatingAdmissionPolicyBindingTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>>(a.ValidatingAdmissionPolicyBindingInformer.Informer());
}

public static ValidatingAdmissionPolicyBindingIndexInformer ToValidatingAdmissionPolicyBindingIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ValidatingAdmissionPolicyBindingIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>>(informer);
}

} // end v1alpha1_package
