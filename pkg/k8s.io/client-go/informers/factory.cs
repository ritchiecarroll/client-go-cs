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

namespace go.k8s.io.client_go;

using context = context_package;
using reflect = reflect_package;
using sync = sync_package;
using time = time_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using admissionregistration = global::go.k8s.io.client_go.informers.admissionregistration_package;
using apiserverinternal = global::go.k8s.io.client_go.informers.apiserverinternal_package;
using apps = global::go.k8s.io.client_go.informers.apps_package;
using autoscaling = global::go.k8s.io.client_go.informers.autoscaling_package;
using batch = global::go.k8s.io.client_go.informers.batch_package;
using certificates = global::go.k8s.io.client_go.informers.certificates_package;
using coordination = global::go.k8s.io.client_go.informers.coordination_package;
using core = global::go.k8s.io.client_go.informers.core_package;
using discovery = global::go.k8s.io.client_go.informers.discovery_package;
using events = global::go.k8s.io.client_go.informers.events_package;
using extensions = global::go.k8s.io.client_go.informers.extensions_package;
using flowcontrol = global::go.k8s.io.client_go.informers.flowcontrol_package;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using lifecycle = global::go.k8s.io.client_go.informers.lifecycle_package;
using networking = global::go.k8s.io.client_go.informers.networking_package;
using node = global::go.k8s.io.client_go.informers.node_package;
using policy = global::go.k8s.io.client_go.informers.policy_package;
using rbac = global::go.k8s.io.client_go.informers.rbac_package;
using resource = global::go.k8s.io.client_go.informers.resource_package;
using scheduling = global::go.k8s.io.client_go.informers.scheduling_package;
using storage = global::go.k8s.io.client_go.informers.storage_package;
using storagemigration = global::go.k8s.io.client_go.informers.storagemigration_package;
using Δkubernetes = global::go.k8s.io.client_go.kubernetes_package;
using cache = global::go.k8s.io.client_go.tools.cache_package;
using global::go.k8s.io.client_go.tools;
using ꓸꓸꓸSharedInformerOption = variadic<informers_package.SharedInformerOption>;

partial class informers_package {

public delegate ж<sharedInformerFactory> SharedInformerOption(ж<sharedInformerFactory> _);

public partial struct sharedInformerFactory {
    internal Δkubernetes.Interface client;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
    internal sync.Mutex @lock;
    internal time.Duration defaultResync;
    internal map<reflect.Type, time.Duration> customResync;
    internal cache.TransformFunc transform;
    internal ж<cache.InformerName> informerName;
    internal map<reflect.Type, cache.SharedIndexInformer> informers;
    internal map<reflect.Type, bool> startedInformers;
    internal sync.WaitGroup wg;
    internal bool shuttingDown;
}

public static SharedInformerOption WithCustomResyncConfig(map<v1.Object, time.Duration> resyncConfig) {
    var resyncConfigʗ1 = resyncConfig;
    return [GoFunc("WithCustomResyncConfig.func1")] (ж<sharedInformerFactory> factory) => {
        foreach (var (k, v) in resyncConfigʗ1) {
            var evalᴛ1 = reflect.TypeOf(k);
            factory.customResync[evalᴛ1] = v;
        }
        return factory;
    };
}

public static SharedInformerOption WithTweakListOptions(internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return [GoFunc("WithTweakListOptions.func1")] (ж<sharedInformerFactory> factory) => {
        factory.tweakListOptions = tweakListOptions;
        return factory;
    };
}

public static SharedInformerOption WithNamespace(@string @namespace) {
    return [GoFunc("WithNamespace.func1")] (ж<sharedInformerFactory> factory) => {
        factory.@namespace = @namespace;
        return factory;
    };
}

public static SharedInformerOption WithTransform(cache.TransformFunc transform) {
    return [GoFunc("WithTransform.func1")] (ж<sharedInformerFactory> factory) => {
        factory.transform = transform;
        return factory;
    };
}

public static SharedInformerOption WithInformerName(ж<cache.InformerName> ᏑinformerName) {
    ref var informerName = ref ᏑinformerName.DerefOrNull();

    return [GoFunc("WithInformerName.func1")] (ж<sharedInformerFactory> factory) => {
        factory.informerName = ᏑinformerName;
        return factory;
    };
}

internal static ж<cache.InformerName> InformerName⁔(/*this*/ ref sharedInformerFactory f) {
    return f.informerName;
}

public static SharedInformerFactory NewSharedInformerFactory(Δkubernetes.Interface client, time.Duration defaultResync) {
    return NewSharedInformerFactoryWithOptions(client, defaultResync);
}

public static SharedInformerFactory NewFilteredSharedInformerFactory(Δkubernetes.Interface client, time.Duration defaultResync, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return NewSharedInformerFactoryWithOptions(client, defaultResync, WithNamespace(@namespace), WithTweakListOptions(tweakListOptions));
}

public static SharedInformerFactory NewSharedInformerFactoryWithOptions(Δkubernetes.Interface client, time.Duration defaultResync, params ꓸꓸꓸSharedInformerOption optionsʗp) {
    var options = optionsʗp.sslice();

    var factory = Ꮡ(new sharedInformerFactory(
        client: client,
        @namespace: v1.NamespaceAll,
        defaultResync: defaultResync,
        informers: new map<reflect.Type, cache.SharedIndexInformer>(),
        startedInformers: new map<reflect.Type, bool>(),
        customResync: new map<reflect.Type, time.Duration>()
    ));

    foreach (var (_, opt) in range(options)) {
        factory = opt(factory);
    }

    return new sharedInformerFactoryжSharedInformerFactory(factory);
}

internal static void Start⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) {
    Ꮡf.StartWithContext(wait.ContextForChannel(stopCh));
}

internal static void StartWithContext⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    if (f.shuttingDown) {
        return;
    }

    foreach (var (informerType, informer) in f.informers) {
        if (!f.startedInformers[informerType]) {
            var informerʗ1 = informer;
            Ꮡf.Ꮡwg.Go([GoFunc("(*sharedInformerFactory).StartWithContext.func1")] () => {
                informerʗ1.RunWithContext(ctx);
            });
            f.startedInformers[informerType] = true;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void Shutdown⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    f.shuttingDown = true;
    f.@lock.Unlock();

    Ꮡf.Ꮡwg.Wait();
    f.informerName.Release();
}

internal static map<reflect.Type, bool> WaitForCacheSync⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, /*<-*/channel<EmptyStruct> stopCh) {
    var result = Ꮡf.WaitForCacheSyncWithContext(wait.ContextForChannel(stopCh));
    return result.Synced;
}

internal static cache.SyncResult WaitForCacheSyncWithContext⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, context.Context ctx) {
    var informers = func([GoFunc("(*sharedInformerFactory).WaitForCacheSyncWithContext.func1")] map<reflect.Type, cache.SharedIndexInformer> () => { GoFrame ᒐ = default; try {
        Ꮡf.Value.@lock.Lock();
        defer(Ꮡf.Ꮡlock.Unlock, ref ᒐ);

        var informersΔ1 = new map<reflect.Type, cache.SharedIndexInformer>{};
        foreach (var (informerType, informer) in Ꮡf.Value.informers) {
            if (Ꮡf.Value.startedInformers[informerType]) {
                informersΔ1[informerType] = informer;
            }
        }
        return informersΔ1;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();

    var cacheSyncs = new slice<cache.DoneChecker>(0, len(informers));
    foreach (var (_, informer) in informers) {
        cacheSyncs = append(cacheSyncs, informer.HasSyncedChecker());
    }
    cache.WaitFor(ctx, ""u8, cacheSyncs.ꓸꓸꓸ);

    var res = new cache.SyncResult(
        Synced: new map<reflect.Type, bool>(len(informers))
    );
    var failed = false;
    foreach (var (informType, informer) in informers) {
        var hasSynced = informer.HasSynced();
        if (!hasSynced) {
            failed = true;
        }
        res.Synced[informType] = hasSynced;
    }
    if (failed) {
        res.Err = context.Cause(ctx);
    }

    return res;
}

internal static cache.SharedIndexInformer InformerFor⁔(/*this*/ ж<sharedInformerFactory> Ꮡf, runtime.Object obj, internalinterfaces.NewInformerFunc newFunc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    f.@lock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var informerType = reflect.TypeOf(obj);
    var (informer, exists) = f.informers[informerType, ꟷ];
    if (exists) {
        return informer;
    }

    (var resyncPeriod, exists) = f.customResync[informerType, ꟷ];
    if (!exists) {
        resyncPeriod = f.defaultResync;
    }

    informer = newFunc(f.client, resyncPeriod);
    if (f.transform != nil) {
        informer.SetTransform(f.transform);
    }
    f.informers[informerType] = informer;

    return informer;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

partial interface SharedInformerFactory :
    internalinterfaces.SharedInformerFactory
{
    new void Start(/*<-*/channel<EmptyStruct> stopCh);
    void StartWithContext(context.Context ctx);
    void Shutdown();
    map<reflect.Type, bool> WaitForCacheSync(/*<-*/channel<EmptyStruct> stopCh);
    cache.SyncResult WaitForCacheSyncWithContext(context.Context ctx);
    (GenericInformer, error) ForResource(schema.GroupVersionResource resource);
    new cache.SharedIndexInformer InformerFor(runtime.Object obj, internalinterfaces.NewInformerFunc newFunc);
    admissionregistration.Interface Admissionregistration();
    apiserverinternal.Interface Internal();
    apps.Interface Apps();
    autoscaling.Interface Autoscaling();
    batch.Interface Batch();
    certificates.Interface Certificates();
    coordination.Interface Coordination();
    core.Interface Core();
    discovery.Interface Discovery();
    events.Interface Events();
    extensions.Interface Extensions();
    flowcontrol.Interface Flowcontrol();
    lifecycle.Interface Lifecycle();
    networking.Interface Networking();
    node.Interface Node();
    policy.Interface Policy();
    rbac.Interface Rbac();
    resource.Interface Resource();
    scheduling.Interface Scheduling();
    storage.Interface Storage();
    storagemigration.Interface Storagemigration();
}

internal static admissionregistration.Interface Admissionregistration⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return admissionregistration.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static apiserverinternal.Interface Internal⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return apiserverinternal.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static apps.Interface Apps⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return apps.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static autoscaling.Interface Autoscaling⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return autoscaling.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static batch.Interface Batch⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return batch.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static certificates.Interface Certificates⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return certificates.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static coordination.Interface Coordination⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return coordination.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static core.Interface Core⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return core.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static discovery.Interface Discovery⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return discovery.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static events.Interface Events⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return events.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static extensions.Interface Extensions⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return extensions.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static flowcontrol.Interface Flowcontrol⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return flowcontrol.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static lifecycle.Interface Lifecycle⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return lifecycle.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static networking.Interface Networking⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return networking.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static node.Interface Node⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return node.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static policy.Interface Policy⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return policy.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static rbac.Interface Rbac⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return rbac.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static resource.Interface Resource⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return resource.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static scheduling.Interface Scheduling⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return scheduling.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static storage.Interface Storage⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return storage.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

internal static storagemigration.Interface Storagemigration⁔(/*this*/ ж<sharedInformerFactory> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return storagemigration.New(new sharedInformerFactoryжinternalinterfaces_SharedInformerFactory(Ꮡf), f.@namespace, f.tweakListOptions);
}

} // end informers_package
