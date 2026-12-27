/*
Copyright 2015 The Kubernetes Authors.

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

using bytes = bytes_package;
using context = context_package;
using fmt = fmt_package;
using sync = sync_package;
using time = time_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using rl = global::go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.tools.leaderelection;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;
using resourcelock = global::go.k8s.io.client_go.tools.leaderelection.resourcelock_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class leaderelection_package {

public static UntypedFloat JitterFactor => 1.2;

public static partial (ж<LeaderElector>, error) NewLeaderElector(LeaderElectionConfig lec) {
    if (lec.LeaseDuration <= lec.RenewDeadline) {
        return (default, fmt.Errorf("leaseDuration must be greater than renewDeadline"u8));
    }
    if (lec.RenewDeadline <= ((time.Duration)(int64)((float64)JitterFactor * (float64)lec.RetryPeriod))) {
        return (default, fmt.Errorf("renewDeadline must be greater than retryPeriod*JitterFactor"u8));
    }
    if (lec.LeaseDuration < 1) {
        return (default, fmt.Errorf("leaseDuration must be greater than zero"u8));
    }
    if (lec.RenewDeadline < 1) {
        return (default, fmt.Errorf("renewDeadline must be greater than zero"u8));
    }
    if (lec.RetryPeriod < 1) {
        return (default, fmt.Errorf("retryPeriod must be greater than zero"u8));
    }
    if (lec.Callbacks.OnStartedLeading == nil) {
        return (default, fmt.Errorf("OnStartedLeading callback must not be nil"u8));
    }
    if (lec.Callbacks.OnStoppedLeading == nil) {
        return (default, fmt.Errorf("OnStoppedLeading callback must not be nil"u8));
    }

    if (lec.Lock == nil) {
        return (default, fmt.Errorf("Lock must not be nil."u8));
    }
    @string id = lec.Lock.Identity();
    if (id == ""u8) {
        return (default, fmt.Errorf("Lock identity is empty"u8));
    }

    ref var le = ref heap<LeaderElector>(new LeaderElector(
        config: lec,
        clock: new clock_RealClockᴠClock(new clock.RealClock()),
        metrics: globalMetricsFactory.newLeaderMetrics()
    ), out var Ꮡle);
    le.metrics.leaderOff(le.config.Name);
    return (Ꮡle, default);
}

partial struct LeaderElectionConfig {
    public rl.Interface Lock;
    public time.Duration LeaseDuration;
    public time.Duration RenewDeadline;
    public time.Duration RetryPeriod;
    public LeaderCallbacks Callbacks;
    public ж<HealthzAdaptor> WatchDog;
    public bool ReleaseOnCancel;
    public @string Name;
    public bool Coordinated;
}

partial struct LeaderCallbacks {
    public Action<context.Context> OnStartedLeading;
    public Action OnStoppedLeading;
    public Action<@string> OnNewLeader;
}

partial struct LeaderElector {
    internal LeaderElectionConfig config;
    internal rl.LeaderElectionRecord observedRecord;
    internal slice<byte> observedRawRecord;
    internal time.Time observedTime;
    internal @string reportedLeader;
    internal clock.Clock clock;
    internal sync.RWMutex observedRecordLock;
    internal leaderMetricsAdapter metrics;
}

internal static partial void Run⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) { GoFrame ᒐ = default; try {
    defer(ᴛ1 => runtime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
    defer(Ꮡle.Value.config.Callbacks.OnStoppedLeading, ref ᒐ);

    if (!Ꮡle.acquire(ctx)) {
        return;
    }
    (ctx, var cancel) = context.WithCancel(ctx);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);
    goǃ(Ꮡle.Value.config.Callbacks.OnStartedLeading, ctx);
    Ꮡle.renew(ctx);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void RunOrDie(context.Context ctx, LeaderElectionConfig lec) {
    var (le, err) = NewLeaderElector(lec);
    if (err != nil) {
        throw panic(err);
    }
    if (lec.WatchDog != nil) {
        lec.WatchDog.SetLeaderElection(le);
    }
    le.Run(ctx);
}

internal static @string GetLeader⁔(/*this*/ ж<LeaderElector> Ꮡle) {
    return Ꮡle.getObservedRecord().HolderIdentity;
}

internal static partial bool IsLeader⁔(/*this*/ ж<LeaderElector> Ꮡle) {
    ref var le = ref Ꮡle.DerefOrNull();

    return Ꮡle.getObservedRecord().HolderIdentity == le.config.Lock.Identity();
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object lockˢ = (@string)"lock"u8;

internal static bool acquire⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var le = ref Ꮡle.DerefOrNull();

    (ctx, var cancel) = context.WithCancel(ctx);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);
    var succeeded = false;
    @string desc = le.config.Lock.Describe();
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    logger.Info("Attempting to acquire leader lease...", "lock", desc);
    var cancelʗ2 = cancel;
    var loggerʗ1 = logger;
    wait.JitterUntilWithContext(ctx, [GoFunc("(*LeaderElector).acquire.func1")] (context.Context ctxΔ1) => {
        if (!Ꮡle.Value.config.Coordinated) {
            succeeded = Ꮡle.tryAcquireOrRenew(ctxΔ1);
        } else {
            succeeded = Ꮡle.tryCoordinatedRenew(ctxΔ1);
        }
        Ꮡle.Value.maybeReportTransition();
        if (!succeeded) {
            loggerʗ1.V(4).Info("Failed to acquire lease", lockˢ, desc);
            return;
        }
        Ꮡle.Value.config.Lock.RecordEvent("became leader");
        Ꮡle.Value.metrics.leaderOn(Ꮡle.Value.config.Name);
        loggerʗ1.Info("Successfully acquired lease", "lock", desc);
        cancelʗ2();
    }, le.config.RetryPeriod, JitterFactor, true);
    return succeeded;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void renew⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var le = ref Ꮡle.DerefOrNull();

    defer(Ꮡle.Value.config.Lock.RecordEvent, (@string)"stopped leading", ref ᒐ);
    (ctx, var cancel) = context.WithCancel(ctx);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    var cancelʗ2 = cancel;
    var loggerʗ1 = logger;
    wait.UntilWithContext(ctx, [GoFunc("(*LeaderElector).renew.func1")] (context.Context ctxΔ1) => {
        var err = wait.PollUntilContextTimeout(ctxΔ1, Ꮡle.Value.config.RetryPeriod, Ꮡle.Value.config.RenewDeadline, true, [GoFunc("(*LeaderElector).renew.func1.1")] (context.Context ctxΔ2) => {
            var errΔ2 = ctxΔ2.Err(); if (errΔ2 != nil) {
                return (false, errΔ2);
            }
            if (!Ꮡle.Value.config.Coordinated) {
                return (Ꮡle.tryAcquireOrRenew(ctxΔ2), default);
            } else {
                return (Ꮡle.tryCoordinatedRenew(ctxΔ2), default);
            }
        });
        Ꮡle.Value.maybeReportTransition();
        @string desc = Ꮡle.Value.config.Lock.Describe();
        if (err == nil) {
            loggerʗ1.V(5).Info("Successfully renewed lease", lockˢ, desc);
            return;
        }
        Ꮡle.Value.metrics.leaderOff(Ꮡle.Value.config.Name);
        loggerʗ1.Info("Failed to renew lease", "lock", desc, "err", err);
        cancelʗ2();
    }, le.config.RetryPeriod);

    if (le.config.ReleaseOnCancel) {
        Ꮡle.release(logger);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool release⁔(/*this*/ ж<LeaderElector> Ꮡle, logr.Logger logger) { GoFrame ᒐ = default; try {
    ref var le = ref Ꮡle.DerefOrNull();

    var ctx = klog.NewContext(context.Background(), logger);
    var (timeoutCtx, timeoutCancel) = context.WithTimeout(ctx, le.config.RenewDeadline);
    var timeoutCancelʗ1 = timeoutCancel;
    defer(() => timeoutCancelʗ1(), ref ᒐ);
    return Ꮡle.tryRelease(timeoutCtx);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial bool tryRelease⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) {
    ref var le = ref Ꮡle.DerefOrNull();

    var logger = klog.FromContext(ctx);
    var (oldLeaderElectionRecord, _, err) = le.config.Lock.Get(ctx);
    if (err != nil) {
        if (!errors.IsNotFound(err)) {
            logger.Error(err, "error retrieving resource lock", "lock", le.config.Lock.Describe());
            return false;
        }
        logger.Info("lease lock not found", "lock", le.config.Lock.Describe());
        return false;
    }

    if (!Ꮡle.IsLeader()) {
        return true;
    }
    var now = metav1.NewTime(le.clock.Now());
    ref var leaderElectionRecord = ref heap<rl.LeaderElectionRecord>(new rl.LeaderElectionRecord(
        LeaderTransitions: oldLeaderElectionRecord.LeaderTransitions,
        LeaseDurationSeconds: 1,
        RenewTime: now,
        AcquireTime: now
    ), out var ᏑleaderElectionRecord);
    var errΔ1 = le.config.Lock.Update(ctx, leaderElectionRecord); if (errΔ1 != nil) {
        if (errors.IsConflict(errΔ1)) {
            logger.V(4).Info("Conflict when releasing lease, retrying", lockˢ, le.config.Lock.Describe());
            return Ꮡle.tryRelease(ctx);
        }
        logger.Error(errΔ1, "Failed to release lease", "lock", le.config.Lock.Describe());
        return false;
    }

    Ꮡle.setObservedRecord(ᏑleaderElectionRecord);
    return true;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object holderˢ = (@string)"holder"u8;

internal static partial bool tryCoordinatedRenew⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) {
    ref var le = ref Ꮡle.DerefOrNull();

    var logger = klog.FromContext(ctx);
    var now = metav1.NewTime(le.clock.Now());
    ref var leaderElectionRecord = ref heap<rl.LeaderElectionRecord>(new rl.LeaderElectionRecord(
        HolderIdentity: le.config.Lock.Identity(),
        LeaseDurationSeconds: (nint)(le.config.LeaseDuration / time.Second),
        RenewTime: now,
        AcquireTime: now
    ), out var ᏑleaderElectionRecord);

    var (oldLeaderElectionRecord, oldLeaderElectionRawRecord, err) = le.config.Lock.Get(ctx);
    if (err != nil) {
        if (!errors.IsNotFound(err)) {
            logger.Error(err, "Error retrieving lease lock", "lock", le.config.Lock.Describe());
            return false;
        }
        logger.Info("Lease lock not found", "lock", le.config.Lock.Describe(), "err", err);
        return false;
    }

    if (!bytes.Equal(le.observedRawRecord, oldLeaderElectionRawRecord)) {
        Ꮡle.setObservedRecord(oldLeaderElectionRecord);

        le.observedRawRecord = oldLeaderElectionRawRecord;
    }

    Ꮡle.ᏑobservedRecordLock.RLock();
    var obsTime = le.observedTime;
    Ꮡle.ᏑobservedRecordLock.RUnlock();

    var hasExpired = obsTime.Add(time.Second * ((time.Duration)(int64)oldLeaderElectionRecord.LeaseDurationSeconds)).Before(now.ΔTime);
    if (hasExpired) {
        logger.Info("Lease has expired", "lock", le.config.Lock.Describe());
        return false;
    }

    if (!Ꮡle.IsLeader()) {
        logger.V(6).Info("Lease is held and has not yet expired", lockˢ, le.config.Lock.Describe(), holderˢ, oldLeaderElectionRecord.HolderIdentity);
        return false;
    }

    if (Ꮡle.IsLeader() && oldLeaderElectionRecord.PreferredHolder != ""u8) {
        logger.V(4).Info("Lease is marked as 'end of term'", lockˢ, le.config.Lock.Describe());
        return false;
    }

    if (Ꮡle.IsLeader()) {
        leaderElectionRecord.AcquireTime = oldLeaderElectionRecord.AcquireTime;
        leaderElectionRecord.LeaderTransitions = oldLeaderElectionRecord.LeaderTransitions;
        leaderElectionRecord.Strategy = oldLeaderElectionRecord.Strategy;
        le.metrics.slowpathExercised(le.config.Name);
    } else {
        leaderElectionRecord.LeaderTransitions = oldLeaderElectionRecord.LeaderTransitions + 1;
    }

    err = le.config.Lock.Update(ctx, leaderElectionRecord); if (err != nil) {
        logger.Error(err, "Failed to update lock", "lock", le.config.Lock.Describe());
        return false;
    }

    Ꮡle.setObservedRecord(ᏑleaderElectionRecord);
    return true;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static partial bool tryAcquireOrRenew⁔(/*this*/ ж<LeaderElector> Ꮡle, context.Context ctx) {
    ref var le = ref Ꮡle.DerefOrNull();

    var logger = klog.FromContext(ctx);
    var now = metav1.NewTime(le.clock.Now());
    ref var leaderElectionRecord = ref heap<rl.LeaderElectionRecord>(new rl.LeaderElectionRecord(
        HolderIdentity: le.config.Lock.Identity(),
        LeaseDurationSeconds: (nint)(le.config.LeaseDuration / time.Second),
        RenewTime: now,
        AcquireTime: now
    ), out var ᏑleaderElectionRecord);

    if (Ꮡle.IsLeader() && Ꮡle.isLeaseValid(now.ΔTime)) {
        var oldObservedRecord = Ꮡle.getObservedRecord();
        leaderElectionRecord.AcquireTime = oldObservedRecord.AcquireTime;
        leaderElectionRecord.LeaderTransitions = oldObservedRecord.LeaderTransitions;

        var errΔ1 = le.config.Lock.Update(ctx, leaderElectionRecord);
        if (errΔ1 == nil) {
            Ꮡle.setObservedRecord(ᏑleaderElectionRecord);
            return true;
        }
        logger.V(2).Info("Failed to update lease optimistically, falling back to slow path", lockˢ, le.config.Lock.Describe(), errˢ, errΔ1);
    }

    var (oldLeaderElectionRecord, oldLeaderElectionRawRecord, err) = le.config.Lock.Get(ctx);
    if (err != nil) {
        if (!errors.IsNotFound(err)) {
            logger.Error(err, "Error retrieving lease lock", "lock", le.config.Lock.Describe());
            return false;
        }
        err = le.config.Lock.Create(ctx, leaderElectionRecord); if (err != nil) {
            logger.Error(err, "Error initially creating lease lock", "lock", le.config.Lock.Describe());
            return false;
        }

        Ꮡle.setObservedRecord(ᏑleaderElectionRecord);

        return true;
    }

    if (!bytes.Equal(le.observedRawRecord, oldLeaderElectionRawRecord)) {
        Ꮡle.setObservedRecord(oldLeaderElectionRecord);

        le.observedRawRecord = oldLeaderElectionRawRecord;
    }
    if (len(oldLeaderElectionRecord.HolderIdentity) > 0 && Ꮡle.isLeaseValid(now.ΔTime) && !Ꮡle.IsLeader()) {
        logger.V(4).Info("Lease is held by and has not yet expired", lockˢ, le.config.Lock.Describe(), holderˢ, oldLeaderElectionRecord.HolderIdentity);
        return false;
    }

    if (Ꮡle.IsLeader()) {
        leaderElectionRecord.AcquireTime = oldLeaderElectionRecord.AcquireTime;
        leaderElectionRecord.LeaderTransitions = oldLeaderElectionRecord.LeaderTransitions;
        le.metrics.slowpathExercised(le.config.Name);
    } else {
        leaderElectionRecord.LeaderTransitions = oldLeaderElectionRecord.LeaderTransitions + 1;
    }

    err = le.config.Lock.Update(ctx, leaderElectionRecord); if (err != nil) {
        logger.Error(err, "Failed to update lease", "lock", le.config.Lock.Describe());
        return false;
    }

    Ꮡle.setObservedRecord(ᏑleaderElectionRecord);
    return true;
}

internal static partial void maybeReportTransition⁔(/*this*/ ref LeaderElector le) {
    if (le.observedRecord.HolderIdentity == le.reportedLeader) {
        return;
    }
    le.reportedLeader = le.observedRecord.HolderIdentity;
    if (le.config.Callbacks.OnNewLeader != nil) {
        goǃ(le.config.Callbacks.OnNewLeader, le.reportedLeader);
    }
}

internal static partial error Check⁔(/*this*/ ж<LeaderElector> Ꮡle, time.Duration maxTolerableExpiredLease) {
    ref var le = ref Ꮡle.DerefOrNull();

    if (!Ꮡle.IsLeader()) {
        return default;
    }
    Ꮡle.ᏑobservedRecordLock.RLock();
    var lastObservation = le.observedTime;
    var leaseDuration = le.config.LeaseDuration;
    Ꮡle.ᏑobservedRecordLock.RUnlock();

    if (le.clock.Since(lastObservation) > leaseDuration + maxTolerableExpiredLease) {
        return fmt.Errorf("failed election to renew leadership on lease %s"u8, le.config.Name);
    }

    return default;
}

internal static bool isLeaseValid⁔(/*this*/ ж<LeaderElector> Ꮡle, time.Time now) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var le = ref Ꮡle.DerefOrNull();

    Ꮡle.ᏑobservedRecordLock.RLock();
    /* defer le.observedRecordLock.RUnlock() */ ᒐd1 = true;

    return le.observedTime.Add(time.Second * ((time.Duration)(int64)le.observedRecord.LeaseDurationSeconds)).After(now);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡle.ᏑobservedRecordLock.RUnlock(); ᒐ.Run(); } }

internal static void setObservedRecord⁔(/*this*/ ж<LeaderElector> Ꮡle, ж<rl.LeaderElectionRecord> ᏑobservedRecord) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var le = ref Ꮡle.DerefOrNull();
    ref var observedRecord = ref ᏑobservedRecord.DerefOrNull();

    Ꮡle.ᏑobservedRecordLock.Lock();
    /* defer le.observedRecordLock.Unlock() */ ᒐd1 = true;

    le.observedRecord = observedRecord;
    le.observedTime = le.clock.Now();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡle.ᏑobservedRecordLock.Unlock(); ᒐ.Run(); } }

internal static rl.LeaderElectionRecord getObservedRecord⁔(/*this*/ ж<LeaderElector> Ꮡle) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var le = ref Ꮡle.DerefOrNull();

    Ꮡle.ᏑobservedRecordLock.RLock();
    /* defer le.observedRecordLock.RUnlock() */ ᒐd1 = true;

    return le.observedRecord;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡle.ᏑobservedRecordLock.RUnlock(); ᒐ.Run(); } }

} // end leaderelection_package
