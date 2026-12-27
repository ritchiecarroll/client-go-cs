/*
Copyright 2016 The Kubernetes Authors.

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
using fmt = fmt_package;
using time = time_package;
using v1 = global::go.k8s.io.api.coordination.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using clientset = global::go.k8s.io.client_go.kubernetes_package;
using coordinationv1 = global::go.k8s.io.client_go.kubernetes.typed.coordination.v1_package;
using corev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using kubernetes = global::go.k8s.io.client_go.kubernetes_package;
using rest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸany = variadic<any>;

partial class resourcelock_package {

public static readonly @string LeaderElectionRecordAnnotationKey = "control-plane.alpha.kubernetes.io/leader"u8;
internal static readonly @string endpointsResourceLock = "endpoints"u8;
internal static readonly @string configMapsResourceLock = "configmaps"u8;
public static readonly @string LeasesResourceLock = "leases"u8;
internal static readonly @string endpointsLeasesResourceLock = "endpointsleases"u8;
internal static readonly @string configMapsLeasesResourceLock = "configmapsleases"u8;

partial struct LeaderElectionRecord {
    public @string HolderIdentity; /*`json:"holderIdentity"`*/
    public nint LeaseDurationSeconds; /*`json:"leaseDurationSeconds"`*/
    public metav1.Time AcquireTime; /*`json:"acquireTime"`*/
    public metav1.Time RenewTime; /*`json:"renewTime"`*/
    public nint LeaderTransitions; /*`json:"leaderTransitions"`*/
    public v1.CoordinatedLeaseStrategy Strategy; /*`json:"strategy"`*/
    public @string PreferredHolder; /*`json:"preferredHolder"`*/
}

partial interface EventRecorder {
    void Eventf(runtime.Object obj, @string eventType, @string reason, @string message, params ꓸꓸꓸany argsʗp);
}

partial struct ResourceLockConfig {
    public @string Identity;
    public EventRecorder EventRecorder;
}

partial interface Interface {
    (ж<LeaderElectionRecord>, slice<byte>, error) Get(context.Context ctx);
    error Create(context.Context ctx, LeaderElectionRecord ler);
    error Update(context.Context ctx, LeaderElectionRecord ler);
    void RecordEvent(@string _);
    @string Identity();
    @string Describe();
}

internal static (Interface, error) @new(@string lockType, @string ns, @string name, corev1.CoreV1Interface coreClient, coordinationv1.CoordinationV1Interface coordinationClient, ResourceLockConfig rlc, map<@string, @string> labels) {
    var leaseLock = Ꮡ(new LeaseLock(
        LeaseMeta: new metav1.ObjectMeta(
            Namespace: ns,
            Name: name
        ),
        Client: coordinationClient,
        LockConfig: rlc,
        Labels: labels
    ));
    switch (ᐧ) {
    case {} when lockType == endpointsResourceLock: {
        return (default, fmt.Errorf("endpoints lock is removed, migrate to %s"u8, LeasesResourceLock));
    }
    case {} when lockType == configMapsResourceLock: {
        return (default, fmt.Errorf("configmaps lock is removed, migrate to %s"u8, LeasesResourceLock));
    }
    case {} when lockType == LeasesResourceLock: {
        return (new LeaseLockжInterface(leaseLock), default);
    }
    case {} when lockType == endpointsLeasesResourceLock: {
        return (default, fmt.Errorf("endpointsleases lock is removed, migrate to %s"u8, LeasesResourceLock));
    }
    case {} when lockType == configMapsLeasesResourceLock: {
        return (default, fmt.Errorf("configmapsleases lock is removed, migrated to %s"u8, LeasesResourceLock));
    }
    default: {
        return (default, fmt.Errorf("Invalid lock-type %s"u8, lockType));
    }}

}

public static (Interface, error) New(@string lockType, @string ns, @string name, corev1.CoreV1Interface coreClient, coordinationv1.CoordinationV1Interface coordinationClient, ResourceLockConfig rlc) {
    return @new(lockType, ns, name, coreClient, coordinationClient, rlc, default);
}

public static (Interface, error) NewWithLabels(@string lockType, @string ns, @string name, corev1.CoreV1Interface coreClient, coordinationv1.CoordinationV1Interface coordinationClient, ResourceLockConfig rlc, map<@string, @string> labels) {
    return @new(lockType, ns, name, coreClient, coordinationClient, rlc, labels);
}

public static (Interface, error) NewFromKubeconfig(@string lockType, @string ns, @string name, ResourceLockConfig rlc, ж<restclient.Config> Ꮡkubeconfig, time.Duration renewDeadline) {
    ref var kubeconfig = ref Ꮡkubeconfig.DerefOrNull();

    ref var config = ref heap<restclient.Config>(kubeconfig, out var Ꮡconfig);
    var timeout = renewDeadline / 2;
    if (timeout < time.Second) {
        timeout = time.Second;
    }
    config.Timeout = timeout;
    var leaderElectionClient = clientset.NewForConfigOrDie(restclient.AddUserAgent(Ꮡconfig, "leader-election"));
    return New(lockType, ns, name, leaderElectionClient.CoreV1(), leaderElectionClient.CoordinationV1(), rlc);
}

} // end resourcelock_package
