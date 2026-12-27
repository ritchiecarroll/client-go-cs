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

global using DeviceClassIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>;
global using DeviceClassHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>;
global using DeviceClassDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>;
global using DeviceClassFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>;
global using DeviceClassIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>;
global using DeletedDeviceClass = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.resource.v1beta2_package.DeviceClass>>>;

namespace go.k8s.io.client_go.informers.resource;

using context = context_package;
using time = time_package;
using apiresourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using resourcev1beta2 = global::go.k8s.io.client_go.listers.resource.v1beta2_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.resource;
using global::go.k8s.io.client_go.tools;
using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;

partial class v1beta2_package {

partial interface DeviceClassInformer {
    cache.SharedIndexInformer Informer();
    resourcev1beta2.DeviceClassLister Lister();
}

partial interface TypedDeviceClassInformer {
    cache.SharedIndexInformer Informer();
    DeviceClassIndexInformer TypedInformer();
    resourcev1beta2.DeviceClassLister Lister();
}

partial struct deviceClassInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static cache.SharedIndexInformer NewDeviceClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewDeviceClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static DeviceClassIndexInformer NewTypedDeviceClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, DeviceClassIndexers indexers) {
    return NewTypedDeviceClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredDeviceClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeviceClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static DeviceClassIndexInformer NewTypedFilteredDeviceClassInformer(kubernetes.Interface client, time.Duration resyncPeriod, DeviceClassIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedDeviceClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewDeviceClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    return NewTypedDeviceClassInformerWithOptions(client, options);
}

public static DeviceClassIndexInformer NewTypedDeviceClassInformerWithOptions(kubernetes.Interface client, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "resource.k8s.io", Version: "v1beta2", Resource: "deviceclasss");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.DeviceClass>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.DeviceClass>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedDeviceClassInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.ResourceV1beta2().DeviceClasses().List(context.Background(), opts);
                return (new apiresourcev1beta2.DeviceClassListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedDeviceClassInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.ResourceV1beta2().DeviceClasses().Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedDeviceClassInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.ResourceV1beta2().DeviceClasses().List(ctx, opts);
                return (new apiresourcev1beta2.DeviceClassListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedDeviceClassInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.ResourceV1beta2().DeviceClasses().Watch(ctx, opts);
            }
        )), client),
        new apiresourcev1beta2.DeviceClassжObject(Ꮡ(new apiresourcev1beta2.DeviceClass())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref deviceClassInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    return NewTypedDeviceClassInformerWithOptions(client, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: f.factory.InformerName(), TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<deviceClassInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial DeviceClassIndexInformer TypedInformer⁔(/*this*/ ж<deviceClassInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.DeviceClass>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.DeviceClass>>>(f.factory.InformerFor(new apiresourcev1beta2.DeviceClassжObject(Ꮡ(new apiresourcev1beta2.DeviceClass())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial resourcev1beta2.DeviceClassLister Lister⁔(/*this*/ ж<deviceClassInformer> Ꮡf) {
    return resourcev1beta2.NewDeviceClassLister(Ꮡf.Informer().GetIndexer());
}

public static TypedDeviceClassInformer ToTypedDeviceClassInformer(DeviceClassInformer informer) {
    var (informerΔ1, ok) = informer._<TypedDeviceClassInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new deviceClassTypedInformerAdapterжTypedDeviceClassInformer(Ꮡ(new deviceClassTypedInformerAdapter(informer)));
}

partial struct deviceClassTypedInformerAdapter {
    /*embed*/ public DeviceClassInformer DeviceClassInformer;
}

internal static DeviceClassIndexInformer TypedInformer⁔(/*this*/ ref deviceClassTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.DeviceClass>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.DeviceClass>>>(a.DeviceClassInformer.Informer());
}

public static DeviceClassIndexInformer ToDeviceClassIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<DeviceClassIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apiresourcev1beta2.DeviceClass>, cache.ObjectΔshapeDyn<ж<apiresourcev1beta2.DeviceClass>>>(informer);
}

} // end v1beta2_package
