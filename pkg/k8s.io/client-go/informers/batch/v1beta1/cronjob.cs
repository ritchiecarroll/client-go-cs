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

global using CronJobIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>>;
global using CronJobHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>>;
global using CronJobDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>>;
global using CronJobFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>>;
global using CronJobIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>;
global using DeletedCronJob = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1beta1_package.CronJob>>>;

namespace go.k8s.io.client_go.informers.batch;

using context = context_package;
using time = time_package;
using apibatchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using batchv1beta1 = global::go.k8s.io.client_go.listers.batch.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.batch;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1beta1_package;

partial class v1beta1_package {

partial interface CronJobInformer {
    cache.SharedIndexInformer Informer();
    batchv1beta1.CronJobLister Lister();
}

partial interface TypedCronJobInformer {
    cache.SharedIndexInformer Informer();
    CronJobIndexInformer TypedInformer();
    batchv1beta1.CronJobLister Lister();
}

partial struct cronJobInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewCronJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewCronJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static CronJobIndexInformer NewTypedCronJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CronJobIndexers indexers) {
    return NewTypedCronJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredCronJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCronJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static CronJobIndexInformer NewTypedFilteredCronJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, CronJobIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedCronJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewCronJobInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedCronJobInformerWithOptions(client, @namespace, options);
}

public static CronJobIndexInformer NewTypedCronJobInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "batch", Version: "v1beta1", Resource: "cronjobs");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1beta1.CronJob>, cache.ObjectΔshapeDyn<ж<apibatchv1beta1.CronJob>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedCronJobInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.BatchV1beta1().CronJobs(@namespace).List(context.Background(), opts);
                return (new apibatchv1beta1.CronJobListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedCronJobInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.BatchV1beta1().CronJobs(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedCronJobInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.BatchV1beta1().CronJobs(@namespace).List(ctx, opts);
                return (new apibatchv1beta1.CronJobListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedCronJobInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.BatchV1beta1().CronJobs(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apibatchv1beta1.CronJobжObject(Ꮡ(new apibatchv1beta1.CronJob())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref cronJobInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedCronJobInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<cronJobInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial CronJobIndexInformer TypedInformer⁔(/*this*/ ж<cronJobInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apibatchv1beta1.CronJob>, cache.ObjectΔshapeDyn<ж<apibatchv1beta1.CronJob>>>(f.factory.InformerFor(new apibatchv1beta1.CronJobжObject(Ꮡ(new apibatchv1beta1.CronJob())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial batchv1beta1.CronJobLister Lister⁔(/*this*/ ж<cronJobInformer> Ꮡf) {
    return batchv1beta1.NewCronJobLister(Ꮡf.Informer().GetIndexer());
}

public static TypedCronJobInformer ToTypedCronJobInformer(CronJobInformer informer) {
    var (informerΔ1, ok) = informer._<TypedCronJobInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new cronJobTypedInformerAdapterжTypedCronJobInformer(Ꮡ(new cronJobTypedInformerAdapter(informer)));
}

partial struct cronJobTypedInformerAdapter {
    /*embed*/ public CronJobInformer CronJobInformer;
}

internal static CronJobIndexInformer TypedInformer⁔(/*this*/ ref cronJobTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1beta1.CronJob>, cache.ObjectΔshapeDyn<ж<apibatchv1beta1.CronJob>>>(a.CronJobInformer.Informer());
}

public static CronJobIndexInformer ToCronJobIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<CronJobIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1beta1.CronJob>, cache.ObjectΔshapeDyn<ж<apibatchv1beta1.CronJob>>>(informer);
}

} // end v1beta1_package
