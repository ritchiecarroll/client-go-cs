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

global using MutatingAdmissionPolicyIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>;
global using MutatingAdmissionPolicyHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>;
global using MutatingAdmissionPolicyDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>;
global using MutatingAdmissionPolicyFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>;
global using MutatingAdmissionPolicyIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>;
global using DeletedMutatingAdmissionPolicy = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.MutatingAdmissionPolicy>>>;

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

partial interface MutatingAdmissionPolicyInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1alpha1.MutatingAdmissionPolicyLister Lister();
}

partial interface TypedMutatingAdmissionPolicyInformer {
    cache.SharedIndexInformer Informer();
    MutatingAdmissionPolicyIndexInformer TypedInformer();
    admissionregistrationv1alpha1.MutatingAdmissionPolicyLister Lister();
}

partial struct mutatingAdmissionPolicyInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewMutatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewMutatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static MutatingAdmissionPolicyIndexInformer NewTypedMutatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingAdmissionPolicyIndexers indexers) {
    return NewTypedMutatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredMutatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static MutatingAdmissionPolicyIndexInformer NewTypedFilteredMutatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, MutatingAdmissionPolicyIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedMutatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewMutatingAdmissionPolicyInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedMutatingAdmissionPolicyInformerWithOptions(client, options);
}

public static MutatingAdmissionPolicyIndexInformer NewTypedMutatingAdmissionPolicyInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1alpha1", Resource: "mutatingadmissionpolicys");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedMutatingAdmissionPolicyInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicies().List(context.Background(), opts);
                return (new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedMutatingAdmissionPolicyInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicies().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedMutatingAdmissionPolicyInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicies().List(ctx, opts);
                return (new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedMutatingAdmissionPolicyInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().MutatingAdmissionPolicies().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyжObject(Ꮡ(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref mutatingAdmissionPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedMutatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<mutatingAdmissionPolicyInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial MutatingAdmissionPolicyIndexInformer TypedInformer⁔(/*this*/ ж<mutatingAdmissionPolicyInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>>>(f.factory.InformerFor(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicyжObject(Ꮡ(new apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1alpha1.MutatingAdmissionPolicyLister Lister⁔(/*this*/ ж<mutatingAdmissionPolicyInformer> Ꮡf) {
    return admissionregistrationv1alpha1.NewMutatingAdmissionPolicyLister(Ꮡf.Informer().GetIndexer());
}

public static TypedMutatingAdmissionPolicyInformer ToTypedMutatingAdmissionPolicyInformer(MutatingAdmissionPolicyInformer informer) {
    var (informerΔ1, ok) = informer._<TypedMutatingAdmissionPolicyInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new mutatingAdmissionPolicyTypedInformerAdapterжTypedMutatingAdmissionPolicyInformer(Ꮡ(new mutatingAdmissionPolicyTypedInformerAdapter(informer)));
}

partial struct mutatingAdmissionPolicyTypedInformerAdapter {
    /*embed*/ public MutatingAdmissionPolicyInformer MutatingAdmissionPolicyInformer;
}

internal static MutatingAdmissionPolicyIndexInformer TypedInformer⁔(/*this*/ ref mutatingAdmissionPolicyTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>>>(a.MutatingAdmissionPolicyInformer.Informer());
}

public static MutatingAdmissionPolicyIndexInformer ToMutatingAdmissionPolicyIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<MutatingAdmissionPolicyIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.MutatingAdmissionPolicy>>>(informer);
}

} // end v1alpha1_package
