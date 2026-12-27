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

global using DeviceTaintRuleIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>;
global using DeviceTaintRuleHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>;
global using DeviceTaintRuleDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>;
global using DeviceTaintRuleFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>;
global using DeviceTaintRuleIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>;
global using DeletedDeviceTaintRule = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1alpha3_package.DeviceTaintRule>>>;

namespace go.k8s.io.client_go.informers.resource;

using context = context_package;
using time = time_package;
using apiresourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.listers.resource.v1alpha3_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.resource;
using global::go.k8s.io.client_go.tools;
using v1alpha3 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1alpha3_package;

partial class v1alpha3_package {

partial interface DeviceTaintRuleInformer {
    cache.SharedIndexInformer Informer();
    resourcev1alpha3.DeviceTaintRuleLister Lister();
}

partial interface TypedDeviceTaintRuleInformer {
    cache.SharedIndexInformer Informer();
    DeviceTaintRuleIndexInformer TypedInformer();
    resourcev1alpha3.DeviceTaintRuleLister Lister();
}

partial struct deviceTaintRuleInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewDeviceTaintRuleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewDeviceTaintRuleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static DeviceTaintRuleIndexInformer NewTypedDeviceTaintRuleInformer(kubernetes.Interface client, time.Duration resyncPeriod, DeviceTaintRuleIndexers indexers) {
    return NewTypedDeviceTaintRuleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredDeviceTaintRuleInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeviceTaintRuleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static DeviceTaintRuleIndexInformer NewTypedFilteredDeviceTaintRuleInformer(kubernetes.Interface client, time.Duration resyncPeriod, DeviceTaintRuleIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeviceTaintRuleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewDeviceTaintRuleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedDeviceTaintRuleInformerWithOptions(client, options);
}

public static DeviceTaintRuleIndexInformer NewTypedDeviceTaintRuleInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1alpha3", Resource: "devicetaintrules");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.DeviceTaintRule>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.DeviceTaintRule>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedDeviceTaintRuleInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1alpha3().DeviceTaintRules().List(context.Background(), opts);
                return (new apiresourcev1alpha3.DeviceTaintRuleListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedDeviceTaintRuleInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1alpha3().DeviceTaintRules().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedDeviceTaintRuleInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1alpha3().DeviceTaintRules().List(ctx, opts);
                return (new apiresourcev1alpha3.DeviceTaintRuleListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedDeviceTaintRuleInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1alpha3().DeviceTaintRules().Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1alpha3.DeviceTaintRuleжObject(Ꮡ(new apiresourcev1alpha3.DeviceTaintRule())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref deviceTaintRuleInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedDeviceTaintRuleInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<deviceTaintRuleInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial DeviceTaintRuleIndexInformer TypedInformer⁔(/*this*/ ж<deviceTaintRuleInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.DeviceTaintRule>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.DeviceTaintRule>>>(f.factory.InformerFor(new apiresourcev1alpha3.DeviceTaintRuleжObject(Ꮡ(new apiresourcev1alpha3.DeviceTaintRule())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1alpha3.DeviceTaintRuleLister Lister⁔(/*this*/ ж<deviceTaintRuleInformer> Ꮡf) {
    return resourcev1alpha3.NewDeviceTaintRuleLister(Ꮡf.Informer().GetIndexer());
}

public static TypedDeviceTaintRuleInformer ToTypedDeviceTaintRuleInformer(DeviceTaintRuleInformer informer) {
    var (informerΔ1, ok) = informer._<TypedDeviceTaintRuleInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new deviceTaintRuleTypedInformerAdapterжTypedDeviceTaintRuleInformer(Ꮡ(new deviceTaintRuleTypedInformerAdapter(informer)));
}

partial struct deviceTaintRuleTypedInformerAdapter {
    /*embed*/ public DeviceTaintRuleInformer DeviceTaintRuleInformer;
}

internal static DeviceTaintRuleIndexInformer TypedInformer⁔(/*this*/ ref deviceTaintRuleTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.DeviceTaintRule>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.DeviceTaintRule>>>(a.DeviceTaintRuleInformer.Informer());
}

public static DeviceTaintRuleIndexInformer ToDeviceTaintRuleIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<DeviceTaintRuleIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1alpha3.DeviceTaintRule>, cache.ObjectΔshapeDyn<ж<apiresourcev1alpha3.DeviceTaintRule>>>(informer);
}

} // end v1alpha3_package
