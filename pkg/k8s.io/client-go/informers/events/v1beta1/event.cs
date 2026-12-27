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

global using EventIndexInformer = go.k8s.io.client_go.tools.cache_package.TypedSharedIndexInformer<go.ж<go.k8s.io.api.events.v1beta1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>>;
global using EventHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerFuncs<go.ж<go.k8s.io.api.events.v1beta1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>>;
global using EventDetailedHandlerFuncs = go.k8s.io.client_go.tools.cache_package.TypedResourceEventHandlerDetailedFuncs<go.ж<go.k8s.io.api.events.v1beta1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>>;
global using EventFilteringHandler = go.k8s.io.client_go.tools.cache_package.TypedFilteringResourceEventHandler<go.ж<go.k8s.io.api.events.v1beta1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>>;
global using EventIndexers = go.k8s.io.client_go.tools.cache_package.TypedIndexers<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>;
global using DeletedEvent = go.k8s.io.client_go.tools.cache_package.DeletedObject<go.ж<go.k8s.io.api.events.v1beta1_package.Event>, go.k8s.io.client_go.tools.cache_package.ObjectΔshapeDyn<go.ж<go.k8s.io.api.events.v1beta1_package.Event>>>;

namespace go.k8s.io.client_go.informers.events;

using context = context_package;
using time = time_package;
using apieventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using eventsv1beta1 = global::go.k8s.io.client_go.listers.events.v1beta1_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.kubernetes.typed.events;
using global::go.k8s.io.client_go.tools;
using v1beta1 = global::go.k8s.io.client_go.kubernetes.typed.events.v1beta1_package;

partial class v1beta1_package {

partial interface EventInformer {
    cache.SharedIndexInformer Informer();
    eventsv1beta1.EventLister Lister();
}

partial interface TypedEventInformer {
    cache.SharedIndexInformer Informer();
    EventIndexInformer TypedInformer();
    eventsv1beta1.EventLister Lister();
}

partial struct eventInformer {
    internal internalinterfaces.SharedInformerFactory factory;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal @string @namespace;
}

public static cache.SharedIndexInformer NewEventInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers) {
    return NewEventInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers));
}

public static EventIndexInformer NewTypedEventInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EventIndexers indexers) {
    return NewTypedEventInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers)));
}

public static cache.SharedIndexInformer NewFilteredEventInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, cache.Indexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEventInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: indexers, TweakListOptions: tweakListOptions));
}

public static EventIndexInformer NewTypedFilteredEventInformer(kubernetes.Interface client, @string @namespace, time.Duration resyncPeriod, EventIndexers indexers, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewTypedEventInformerWithOptions(client, @namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: cache.TypedIndexersToIndexers(indexers), TweakListOptions: tweakListOptions));
}

public static cache.SharedIndexInformer NewEventInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    return NewTypedEventInformerWithOptions(client, @namespace, options);
}

public static EventIndexInformer NewTypedEventInformerWithOptions(kubernetes.Interface client, @string @namespace, internalinterfaces.InformerOptions options) {
    var gvr = new schema.GroupVersionResource(Group: "events.k8s.io", Version: "v1beta1", Resource: "events");
    var identifier = options.InformerName.WithResource(gvr);
    var tweakListOptions = options.TweakListOptions;
            var tweakListOptionsʗ1 = tweakListOptions;

            var tweakListOptionsʗ2 = tweakListOptions;

            var tweakListOptionsʗ3 = tweakListOptions;

            var tweakListOptionsʗ4 = tweakListOptions;
    return cache.NewTypedSharedIndexInformer<ж<apieventsv1beta1.Event>, cache.ObjectΔshapeDyn<ж<apieventsv1beta1.Event>>>(cache.NewSharedIndexInformerWithOptions(
        cache.ToListWatcherWithWatchListSemantics(Ꮡ(new cache.ListWatch(
            ListFunc: [GoFunc("NewTypedEventInformerWithOptions.func1")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ1 != nil) {
                    tweakListOptionsʗ1(Ꮡopts);
                }
                var (ᴛ1, ᴛ2) = client.EventsV1beta1().Events(@namespace).List(context.Background(), opts);
                return (new apieventsv1beta1.EventListжObject(ᴛ1), ᴛ2);
            },
            WatchFunc: [GoFunc("NewTypedEventInformerWithOptions.func2")] (v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ2 != nil) {
                    tweakListOptionsʗ2(Ꮡopts);
                }
                return client.EventsV1beta1().Events(@namespace).Watch(context.Background(), opts);
            },
            ListWithContextFunc: [GoFunc("NewTypedEventInformerWithOptions.func3")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ3 != nil) {
                    tweakListOptionsʗ3(Ꮡopts);
                }
                var (ᴛ3, ᴛ4) = client.EventsV1beta1().Events(@namespace).List(ctx, opts);
                return (new apieventsv1beta1.EventListжObject(ᴛ3), ᴛ4);
            },
            WatchFuncWithContext: [GoFunc("NewTypedEventInformerWithOptions.func4")] (context.Context ctx, v1.ListOptions optsʗp) => {
                ref var opts = ref heap(optsʗp, out var Ꮡopts);
                if (tweakListOptionsʗ4 != nil) {
                    tweakListOptionsʗ4(Ꮡopts);
                }
                return client.EventsV1beta1().Events(@namespace).Watch(ctx, opts);
            }
        )), client),
        new apieventsv1beta1.EventжObject(Ꮡ(new apieventsv1beta1.Event())),
        new cache.SharedIndexInformerOptions(
            ResyncPeriod: options.ResyncPeriod,
            Indexers: options.Indexers,
            Identifier: identifier
        )));
}

internal static partial cache.SharedIndexInformer defaultInformer⁔(/*this*/ ref eventInformer f, kubernetes.Interface client, time.Duration resyncPeriod) {
    var evalᴛ1 = f.factory.InformerName();
    return NewTypedEventInformerWithOptions(client, f.@namespace, new internalinterfaces.InformerOptions(ResyncPeriod: resyncPeriod, Indexers: new cache.Indexers(new map<@string, cache.IndexFunc>{[cache.NamespaceIndex] = cache.MetaNamespaceIndexFunc}), InformerName: evalᴛ1, TweakListOptions: f.tweakListOptions));
}

internal static partial cache.SharedIndexInformer Informer⁔(/*this*/ ж<eventInformer> Ꮡf) {
    return Ꮡf.TypedInformer();
}

internal static partial EventIndexInformer TypedInformer⁔(/*this*/ ж<eventInformer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return cache.NewTypedSharedIndexInformer<ж<apieventsv1beta1.Event>, cache.ObjectΔshapeDyn<ж<apieventsv1beta1.Event>>>(f.factory.InformerFor(new apieventsv1beta1.EventжObject(Ꮡ(new apieventsv1beta1.Event())), new internalinterfaces.NewInformerFunc(Ꮡf.defaultInformer)));
}

internal static partial eventsv1beta1.EventLister Lister⁔(/*this*/ ж<eventInformer> Ꮡf) {
    return eventsv1beta1.NewEventLister(Ꮡf.Informer().GetIndexer());
}

public static TypedEventInformer ToTypedEventInformer(EventInformer informer) {
    var (informerΔ1, ok) = informer._<TypedEventInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return new eventTypedInformerAdapterжTypedEventInformer(Ꮡ(new eventTypedInformerAdapter(informer)));
}

partial struct eventTypedInformerAdapter {
    /*embed*/ public EventInformer EventInformer;
}

internal static EventIndexInformer TypedInformer⁔(/*this*/ ref eventTypedInformerAdapter a) {
    return cache.NewTypedSharedIndexInformer<ж<apieventsv1beta1.Event>, cache.ObjectΔshapeDyn<ж<apieventsv1beta1.Event>>>(a.EventInformer.Informer());
}

public static EventIndexInformer ToEventIndexInformer(cache.SharedIndexInformer informer) {
    var (informerΔ1, ok) = informer._<EventIndexInformer>(ᐧ); if (ok) {
        return informerΔ1;
    }
    return cache.NewTypedSharedIndexInformer<ж<apieventsv1beta1.Event>, cache.ObjectΔshapeDyn<ж<apieventsv1beta1.Event>>>(informer);
}

} // end v1beta1_package
