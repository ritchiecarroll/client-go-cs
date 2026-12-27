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

global using JobIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>;
global using JobHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>;
global using JobDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>;
global using JobFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>;
global using JobIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.batch.v1_package.Job>>;
global using DeletedJob = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.batch.v1_package.Job>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.batch.v1_package.Job>>>;

namespace go.k8s.io.client_go.informers.batch;

using context = context_package;
using time = time_package;
using apibatchv1 = global::go.k8s.io.api.batch.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using batchv1 = global::go.k8s.io.client_go.listers.batch.v1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.batch;
using global::go.k8s.io.client_go.tools;
using v1 = global::go.k8s.io.client_go.kubernetes.typed.batch.v1_package;

partial class v1_package {

partial interface JobInformer {
    cache.SharedIndexInformer Informer();
    batchv1.JobLister Lister();
}

partial interface TypedJobInformer {
    cache.SharedIndexInformer Informer();
    JobIndexInformer TypedInformer();
    batchv1.JobLister Lister();
}

partial struct jobInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static JobIndexInformer NewTypedJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, JobIndexers indexers) {
    return NewTypedJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static JobIndexInformer NewTypedFilteredJobInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, JobIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedJobInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewJobInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedJobInformerWithOptions(client, @namespace, options);
}

public static JobIndexInformer NewTypedJobInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "batch", Version: "v1", Resource: "jobs");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1.Job>, cache.ObjectΔshapeDyn<ж<apibatchv1.Job>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedJobInformerWithOptions.func1")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.BatchV1().Jobs(@namespace).List(context.Background(), opts);
                return (new apibatchv1.JobListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedJobInformerWithOptions.func2")] (metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.BatchV1().Jobs(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedJobInformerWithOptions.func3")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.BatchV1().Jobs(@namespace).List(ctx, opts);
                return (new apibatchv1.JobListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedJobInformerWithOptions.func4")] (context.Context ctx, metav1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.BatchV1().Jobs(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apibatchv1.JobжObject(Ꮡ(new apibatchv1.Job())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref jobInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedJobInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<jobInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial JobIndexInformer TypedInformer⁔(/*this*/ ж<jobInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apibatchv1.Job>, cache.ObjectΔshapeDyn<ж<apibatchv1.Job>>>(f.factory.InformerFor(new apibatchv1.JobжObject(Ꮡ(new apibatchv1.Job())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial batchv1.JobLister Lister⁔(/*this*/ ж<jobInformer> Ꮡf) {
    return batchv1.NewJobLister(Ꮡf.Informer().GetIndexer());
}

public static TypedJobInformer ToTypedJobInformer(JobInformer informer) {
    var (informerΔ1, ok) = informer._<TypedJobInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new jobTypedInformerAdapterжTypedJobInformer(Ꮡ(new jobTypedInformerAdapter(informer)));
}

partial struct jobTypedInformerAdapter {
    /*embed*/ public JobInformer JobInformer;
}

internal static JobIndexInformer TypedInformer⁔(/*this*/ ref jobTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1.Job>, cache.ObjectΔshapeDyn<ж<apibatchv1.Job>>>(a.JobInformer.Informer());
}

public static JobIndexInformer ToJobIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<JobIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apibatchv1.Job>, cache.ObjectΔshapeDyn<ж<apibatchv1.Job>>>(informer);
}

} // end v1_package
