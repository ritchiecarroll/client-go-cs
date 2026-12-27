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

global using ValidatingAdmissionPolicyIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>;
global using ValidatingAdmissionPolicyHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>;
global using ValidatingAdmissionPolicyDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>;
global using ValidatingAdmissionPolicyFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>;
global using ValidatingAdmissionPolicyIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>;
global using DeletedValidatingAdmissionPolicy = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>>;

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

partial interface ValidatingAdmissionPolicyInformer {
    cache.SharedIndexInformer Informer();
    admissionregistrationv1alpha1.ValidatingAdmissionPolicyLister Lister();
}

partial interface TypedValidatingAdmissionPolicyInformer {
    cache.SharedIndexInformer Informer();
    ValidatingAdmissionPolicyIndexInformer TypedInformer();
    admissionregistrationv1alpha1.ValidatingAdmissionPolicyLister Lister();
}

partial struct validatingAdmissionPolicyInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewValidatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewValidatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static ValidatingAdmissionPolicyIndexInformer NewTypedValidatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingAdmissionPolicyIndexers indexers) {
    return NewTypedValidatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredValidatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static ValidatingAdmissionPolicyIndexInformer NewTypedFilteredValidatingAdmissionPolicyInformer(kubernetes.Interface client, time.Duration resyncPeriod, ValidatingAdmissionPolicyIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedValidatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewValidatingAdmissionPolicyInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedValidatingAdmissionPolicyInformerWithOptions(client, options);
}

public static ValidatingAdmissionPolicyIndexInformer NewTypedValidatingAdmissionPolicyInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "admissionregistration.k8s.io", Version: "v1alpha1", Resource: "validatingadmissionpolicys");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedValidatingAdmissionPolicyInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicies().List(context.Background(), opts);
                return (new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedValidatingAdmissionPolicyInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicies().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedValidatingAdmissionPolicyInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicies().List(ctx, opts);
                return (new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedValidatingAdmissionPolicyInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.AdmissionregistrationV1alpha1().ValidatingAdmissionPolicies().Watch(ctx, opts);
            }
        )), client),
        new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyжObject(Ꮡ(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref validatingAdmissionPolicyInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedValidatingAdmissionPolicyInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<validatingAdmissionPolicyInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial ValidatingAdmissionPolicyIndexInformer TypedInformer⁔(/*this*/ ж<validatingAdmissionPolicyInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>>>(f.factory.InformerFor(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicyжObject(Ꮡ(new apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial admissionregistrationv1alpha1.ValidatingAdmissionPolicyLister Lister⁔(/*this*/ ж<validatingAdmissionPolicyInformer> Ꮡf) {
    return admissionregistrationv1alpha1.NewValidatingAdmissionPolicyLister(Ꮡf.Informer().GetIndexer());
}

public static TypedValidatingAdmissionPolicyInformer ToTypedValidatingAdmissionPolicyInformer(ValidatingAdmissionPolicyInformer informer) {
    var (informerΔ1, ok) = informer._<TypedValidatingAdmissionPolicyInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new validatingAdmissionPolicyTypedInformerAdapterжTypedValidatingAdmissionPolicyInformer(Ꮡ(new validatingAdmissionPolicyTypedInformerAdapter(informer)));
}

partial struct validatingAdmissionPolicyTypedInformerAdapter {
    /*embed*/ public ValidatingAdmissionPolicyInformer ValidatingAdmissionPolicyInformer;
}

internal static ValidatingAdmissionPolicyIndexInformer TypedInformer⁔(/*this*/ ref validatingAdmissionPolicyTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>>>(a.ValidatingAdmissionPolicyInformer.Informer());
}

public static ValidatingAdmissionPolicyIndexInformer ToValidatingAdmissionPolicyIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<ValidatingAdmissionPolicyIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>, cache.ObjectΔshapeDyn<ж<apiadmissionregistrationv1alpha1.ValidatingAdmissionPolicy>>>(informer);
}

} // end v1alpha1_package
