/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.leaderelection;

using context = context_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using coordinationv1client = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go.kubernetes.typed.coordination;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class resourcelock_package {

partial struct LeaseLock {
    public metav1.ObjectMeta LeaseMeta;
    public coordinationv1client.LeasesGetter Client;
    public ResourceLockConfig LockConfig;
    internal ж<coordinationv1.Lease> lease;
    public map<@string, @string> Labels;
}

internal static partial (ж<LeaderElectionRecord>, slice<byte>, error) Get⁔(/*this*/ ref LeaseLock ll, context.Context ctx) {
    var (lease, err) = ll.Client.Leases(ll.LeaseMeta.Namespace).Get(ctx, ll.LeaseMeta.Name, new metav1.GetOptions());
    if (err != nil) {
        return (default, default, err);
    }
    ll.lease = lease;
    var record = LeaseSpecToLeaderElectionRecord(ll.lease.ᏑSpec);
    (var recordByte, err) = json.Marshal(record.Value);
    if (err != nil) {
        return (default, default, err);
    }
    return (record, recordByte, default);
}

internal static partial error Create⁔(/*this*/ ref LeaseLock ll, context.Context ctx, LeaderElectionRecord lerʗp) {
    ref var ler = ref heap(lerʗp, out var Ꮡler);

    error err = default;
    var evalᴛ1 = LeaderElectionRecordToLeaseSpec(Ꮡler);
    var lease = Ꮡ(new coordinationv1.Lease(
        ObjectMeta: new metav1.ObjectMeta(
            Name: ll.LeaseMeta.Name,
            Namespace: ll.LeaseMeta.Namespace,
            Labels: ll.Labels
        ),
        Spec: evalᴛ1
    ));

    (ll.lease, err) = ll.Client.Leases(ll.LeaseMeta.Namespace).Create(ctx, lease, new metav1.CreateOptions());
    return err;
}

internal static error Update⁔(/*this*/ ref LeaseLock ll, context.Context ctx, LeaderElectionRecord lerʗp) {
    ref var ler = ref heap(lerʗp, out var Ꮡler);

    if (ll.lease == nil) {
        return errors.New("lease not initialized, call get or create first");
    }
    var evalᴛ1 = LeaderElectionRecordToLeaseSpec(Ꮡler);
    ll.lease.Spec = evalᴛ1;

    if (ll.Labels != nil) {
        if (ll.lease.Labels == nil) {
            ll.lease.Labels = new map<@string, @string>{};
        }
        foreach (var (k, v) in ll.Labels) {
            ll.lease.Labels[k] = v;
        }
    }

    var (lease, err) = ll.Client.Leases(ll.LeaseMeta.Namespace).Update(ctx, ll.lease, new metav1.UpdateOptions());
    if (err != nil) {
        return err;
    }

    ll.lease = lease;
    return default;
}

internal static partial void RecordEvent⁔(/*this*/ ref LeaseLock ll, @string s) {
    if (ll.LockConfig.EventRecorder == nil) {
        return;
    }
    @string events = fmt.Sprintf("%v %v"u8, ll.LockConfig.Identity, s);
    var subject = Ꮡ(new coordinationv1.Lease(ObjectMeta: ll.lease.ObjectMeta));
    subject.Kind = "Lease";
    subject.APIVersion = coordinationv1.SchemeGroupVersion.String();
    ll.LockConfig.EventRecorder.Eventf(new coordinationv1.LeaseжObject(subject), corev1.EventTypeNormal, "LeaderElection", "%s", events);
}

internal static @string Describe⁔(/*this*/ ref LeaseLock ll) {
    return fmt.Sprintf("%v/%v"u8, ll.LeaseMeta.Namespace, ll.LeaseMeta.Name);
}

internal static @string Identity⁔(/*this*/ ref LeaseLock ll) {
    return ll.LockConfig.Identity;
}

public static ж<LeaderElectionRecord> LeaseSpecToLeaderElectionRecord(ж<coordinationv1.LeaseSpec> Ꮡspec) {
    ref var spec = ref Ꮡspec.DerefOrNull();

    ref var r = ref heap(new LeaderElectionRecord(), out var Ꮡr);
    if (spec.HolderIdentity != nil) {
        r.HolderIdentity = spec.HolderIdentity.Value;
    }
    if (spec.LeaseDurationSeconds != nil) {
        r.LeaseDurationSeconds = (nint)(spec.LeaseDurationSeconds.Value);
    }
    if (spec.LeaseTransitions != nil) {
        r.LeaderTransitions = (nint)(spec.LeaseTransitions.Value);
    }
    if (spec.AcquireTime != nil) {
        r.AcquireTime = new metav1.Time(ΔTime: spec.AcquireTime.Time);
    }
    if (spec.RenewTime != nil) {
        r.RenewTime = new metav1.Time(ΔTime: spec.RenewTime.Time);
    }
    if (spec.PreferredHolder != nil) {
        r.PreferredHolder = spec.PreferredHolder.Value;
    }
    if (spec.Strategy != nil) {
        r.Strategy = spec.Strategy.Value;
    }
    return Ꮡr;
}

public static coordinationv1.LeaseSpec LeaderElectionRecordToLeaseSpec(ж<LeaderElectionRecord> Ꮡler) {
    ref var ler = ref Ꮡler.DerefOrNull();

    ref var leaseDurationSeconds = ref heap<int32>((int32)ler.LeaseDurationSeconds, out var ᏑleaseDurationSeconds);
    ref var leaseTransitions = ref heap<int32>((int32)ler.LeaderTransitions, out var ᏑleaseTransitions);
    var spec = new coordinationv1.LeaseSpec(
        HolderIdentity: Ꮡler.ᏑHolderIdentity,
        LeaseDurationSeconds: ᏑleaseDurationSeconds,
        AcquireTime: Ꮡ(new metav1.MicroTime(Time: ler.AcquireTime.ΔTime)),
        RenewTime: Ꮡ(new metav1.MicroTime(Time: ler.RenewTime.ΔTime)),
        LeaseTransitions: ᏑleaseTransitions
    );
    if (ler.PreferredHolder != ""u8) {
        spec.PreferredHolder = Ꮡler.ᏑPreferredHolder;
    }
    if (ler.Strategy != ""u8) {
        spec.Strategy = Ꮡler.ᏑStrategy;
    }
    return spec;
}

} // end resourcelock_package
