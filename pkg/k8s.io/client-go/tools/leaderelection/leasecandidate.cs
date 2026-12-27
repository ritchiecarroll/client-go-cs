/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using reflect = reflect_package;
using sync = sync_package;
using time = time_package;
using v1 = global::go.k8s.io.api.coordination.v1_package;
using v1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using informers = global::go.k8s.io.client_go.informers_package;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using coordinationv1beta1client = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1beta1_package;
using Δcache = global::go.k8s.io.client_go.tools.cache_package;
using workqueue = global::go.k8s.io.client_go.util.workqueue_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using coordinationv1beta1listers = global::go.k8s.io.client_go.listers.coordination.v1beta1_package;
using coordination = global::go.k8s.io.client_go.informers.coordination_package;
using github.com.go_logr;
using global::go.k8s.io.api.coordination;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.informers;
using global::go.k8s.io.client_go.informers.coordination;
using global::go.k8s.io.client_go.kubernetes.typed.coordination;
using global::go.k8s.io.client_go.listers.coordination;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;
using logr = github.com.go_logr.logr_package;

partial class leaderelection_package {

internal static time.Duration requeueInterval => /* 5 * time.Minute */ 300000000000;

partial interface CacheSyncWaiter {
    map<reflect.Type, bool> WaitForCacheSync(/*<-*/channel<EmptyStruct> stopCh);
}

partial struct LeaseCandidate {
    internal coordinationv1beta1client.LeaseCandidateInterface leaseClient;
    internal Δcache.SharedIndexInformer leaseCandidateInformer;
    internal coordinationv1beta1listers.LeaseCandidateLister leaseCandidateLister;
    internal informers.SharedInformerFactory informerFactory;
    internal Δcache.InformerSynced hasSynced;
    internal workqueue.TypedRateLimitingInterface<nint> queue;
    internal @string name;
    internal @string @namespace;
    internal @string leaseName;
    internal clock.Clock clock;
    internal @string binaryVersion, emulationVersion;
    internal v1.CoordinatedLeaseStrategy strategy;
}

public static (ж<LeaseCandidate>, CacheSyncWaiter, error) NewCandidate(kubernetes.Interface clientset, @string candidateNamespace, @string candidateName, @string targetLease, @string binaryVersion, @string emulationVersion, v1.CoordinatedLeaseStrategy strategy) {
    @string fieldSelector = fields.OneTermEqualSelector("metadata.name", candidateName).String();
    var informerFactory = informers.NewSharedInformerFactoryWithOptions(
        clientset, (time.Duration)(300000000000L),
        informers.WithNamespace(candidateNamespace),
        informers.WithTweakListOptions([GoFunc("NewCandidate.func1")] (ж<metav1.ListOptions> options) => {
            options.FieldSelector = fieldSelector;
        }));
    var leaseCandidateInformer = informerFactory.Coordination().V1beta1().LeaseCandidates().Informer();
    var leaseCandidateLister = informerFactory.Coordination().V1beta1().LeaseCandidates().Lister();

    var lc = Ꮡ(new LeaseCandidate(
        leaseClient: clientset.CoordinationV1beta1().LeaseCandidates(candidateNamespace),
        leaseCandidateInformer: leaseCandidateInformer,
        leaseCandidateLister: leaseCandidateLister,
        informerFactory: informerFactory,
        name: candidateName,
        @namespace: candidateNamespace,
        leaseName: targetLease,
        clock: new clock_RealClockᴠClock(new clock.RealClock()),
        binaryVersion: binaryVersion,
        emulationVersion: emulationVersion,
        strategy: strategy
    ));
    lc.queue = workqueue.NewTypedRateLimitingQueueWithConfig<nint>(workqueue.DefaultTypedControllerRateLimiter<nint>(), new workqueue.TypedRateLimitingQueueConfig<nint>(Name: "leasecandidate"));

        var lcʗ1 = lc;
    var (h, err) = leaseCandidateInformer.AddEventHandler(new Δcache.ResourceEventHandlerFuncs(
        UpdateFunc: [GoFunc("NewCandidate.func2")] (any oldObj, any newObj) => {
            var (leasecandidate, ok) = newObj._<ж<v1beta1.LeaseCandidate>>(ᐧ); if (ok) {
                if (leasecandidate.Spec.PingTime != nil && leasecandidate.Spec.PingTime.Value.Time.After(leasecandidate.Spec.RenewTime.Time)) {
                    lcʗ1.enqueueLease();
                }
            }
        }
    ));
    if (err != nil) {
        return (default, default, err);
    }
    var hʗ1 = h;
        lc.hasSynced = hʗ1.HasSynced;

    return (lc, informers_SharedInformerFactoryᴠCacheSyncWaiter.ᐧFrom(informerFactory), default);
}

internal static void Run⁔(/*this*/ ж<LeaseCandidate> Ꮡc, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var logger = klog.FromContext(ctx);
    logger = klog.LoggerWithName(logger, "leasecandidate");
    ctx = klog.NewContext(ctx, logger);

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    defer([GoFunc("(*LeaseCandidate).Run.func1")] () => {
        Ꮡc.Value.queue.ShutDown();
        Ꮡwg.Wait();
    }, ref ᒐ);

    var evalᴛ1 = ctx.Done();
    c.informerFactory.Start(evalᴛ1);
    if (!Δcache.WaitForNamedCacheSyncWithContext(ctx, c.hasSynced)) {
        return;
    }

    c.enqueueLease();
    Ꮡwg.Go([GoFunc("(*LeaseCandidate).Run.func2")] () => {
        Ꮡc.runWorker(ctx);
    });
    ᐸꟷ(ctx.Done());
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void runWorker⁔(/*this*/ ж<LeaseCandidate> Ꮡc, context.Context ctx) {
    while (Ꮡc.processNextWorkItem(ctx)) {
    }
}

internal static bool processNextWorkItem⁔(/*this*/ ж<LeaseCandidate> Ꮡc, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (key, shutdown) = c.queue.Get();
    if (shutdown) {
        return false;
    }
    defer(Ꮡc.Value.queue.Done, key, ref ᒐ);

    var err = c.ensureLease(ctx);
    if (err == nil) {
        c.queue.AddAfter(key, requeueInterval);
        return true;
    }

    utilruntime.HandleErrorWithContext(ctx, err, "Ensuring lease failed");
    c.queue.AddRateLimited(key);

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial void enqueueLease⁔(/*this*/ ref LeaseCandidate c) {
    c.queue.Add(0);
}

internal static partial error ensureLease⁔(/*this*/ ref LeaseCandidate c, context.Context ctx) {
    var logger = klog.FromContext(ctx);
    var (lease, err) = c.leaseCandidateLister.LeaseCandidates(c.@namespace).Get(c.name);
    if (apierrors.IsNotFound(err)) {
        logger.V(2).Info("Creating lease candidate");
        var leaseToCreate = c.newLeaseCandidate();
        var (_, errΔ1) = c.leaseClient.Create(ctx, leaseToCreate, new metav1.CreateOptions()); if (errΔ1 != nil) {
            return errΔ1;
        }
        logger.V(2).Info("Created lease candidate");
        return default;
    } else if (err != nil) {
        return err;
    }
    logger.V(2).Info("Lease candidate exists. Renewing.");
    var clone = lease.DeepCopy();
    clone.Spec.RenewTime = Ꮡ(new metav1.MicroTime(Time: c.clock.Now()));
    (_, err) = c.leaseClient.Update(ctx, clone, new metav1.UpdateOptions());
    if (err != nil) {
        return err;
    }
    return default;
}

internal static partial ж<v1beta1.LeaseCandidate> newLeaseCandidate⁔(/*this*/ ref LeaseCandidate c) {
    var lc = Ꮡ(new v1beta1.LeaseCandidate(
        ObjectMeta: new metav1.ObjectMeta(
            Name: c.name,
            Namespace: c.@namespace
        ),
        Spec: new v1beta1.LeaseCandidateSpec(
            LeaseName: c.leaseName,
            BinaryVersion: c.binaryVersion,
            EmulationVersion: c.emulationVersion,
            Strategy: c.strategy
        )
    ));
    lc.Spec.RenewTime = Ꮡ(new metav1.MicroTime(Time: c.clock.Now()));
    return lc;
}

} // end leaderelection_package
