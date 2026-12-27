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

global using MutatingAdmissionPolicyBindingIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>;
global using MutatingAdmissionPolicyBindingHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>;
global using MutatingAdmissionPolicyBindingDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>;
global using MutatingAdmissionPolicyBindingFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>;
global using MutatingAdmissionPolicyBindingIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>;
global using DeletedMutatingAdmissionPolicyBinding = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicyBinding>>>;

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

partial interface MutatingAdmissionPolicyBindingInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingLister Lister();
}

partial interface TypedMutatingAdmissionPolicyBindingInformer {
    cache.SharedIndexInformer Informer();
    MutatingAdmissionPolicyBindingIndexInformer TypedInformer();
    admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingLister Lister();
}

partial struct mutatingAdmissionPolicyBindingInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewMutatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewMutatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static MutatingAdmissionPolicyBindingIndexInformer NewTypedMutatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingAdmissionPolicyBindingIndexers indexers) {
    return NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredMutatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static MutatingAdmissionPolicyBindingIndexInformer NewTypedFilteredMutatingAdmissionPolicyBindingInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingAdmissionPolicyBindingIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewMutatingAdmissionPolicyBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(client, options);
}

public static MutatingAdmissionPolicyBindingIndexInformer NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1alpha1", Resource: "mutatingadmissionpolicybindings");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedMutatingAdmissionPolicyBindingInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicyBindings().List(context.Background(), opts);
                return (new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBindingListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedMutatingAdmissionPolicyBindingInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicyBindings().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedMutatingAdmissionPolicyBindingInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicyBindings().List(ctx, opts);
                return (new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBindingListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedMutatingAdmissionPolicyBindingInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicyBindings().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBindingжObject(Ꮡ(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref mutatingAdmissionPolicyBindingInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedMutatingAdmissionPolicyBindingInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial MutatingAdmissionPolicyBindingIndexInformer TypedInformer⁔(/*this*/ ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>>>(f.factory.InformerFor(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBindingжObject(Ꮡ(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingLister Lister⁔(/*this*/ ж<mutatingAdmissionPolicyBindingInformer> Ꮡf) {
    return admissionregistrationv1alpha1.NewMutatingAdmissionPolicyBindingLister(Ꮡf.Informer().GetIndexer());
}

public static TypedMutatingAdmissionPolicyBindingInformer ToTypedMutatingAdmissionPolicyBindingInformer(MutatingAdmissionPolicyBindingInformer informer) {
    var (informerΔ1, ok) = informer._<TypedMutatingAdmissionPolicyBindingInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new mutatingAdmissionPolicyBindingTypedInformerAdapterжTypedMutatingAdmissionPolicyBindingInformer(Ꮡ(new mutatingAdmissionPolicyBindingTypedInformerAdapter(informer)));
}

partial struct mutatingAdmissionPolicyBindingTypedInformerAdapter {
    /*embed*/ public MutatingAdmissionPolicyBindingInformer MutatingAdmissionPolicyBindingInformer;
}

internal static MutatingAdmissionPolicyBindingIndexInformer TypedInformer⁔(/*this*/ ref mutatingAdmissionPolicyBindingTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>>>(a.MutatingAdmissionPolicyBindingInformer.Informer());
}

public static MutatingAdmissionPolicyBindingIndexInformer ToMutatingAdmissionPolicyBindingIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<MutatingAdmissionPolicyBindingIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyBinding>>>(informer);
}

} // end v1alpha1_package
