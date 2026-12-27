/*
Copyright 2020 The Kubernetes Authors.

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

using bytes = bytes_package;
using tls = crypto.tls_package;
using reflect = reflect_package;
using sync = sync_package;
using time = time_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using utilruntime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using wait = go.k8s.io.apimachinery.pkg.util.wait_package;
using connrotation = go.k8s.io.client_go.util.connrotation_package;
using workqueue = go.k8s.io.client_go.util.workqueue_package;
using klog = go.k8s.io.klog.v2.klog_package;
using context = context_package;
using crypto;
using github.com.go_logr;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.client_go.util;
using go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using net = net_package;

partial class transport_package {

internal static readonly @string workItemKey = "key"u8;

public static readonly ж<time.Duration> ᏑCertCallbackRefreshDuration = new StaticBox<time.Duration>((time.Duration)(300000000000L));
public static ref time.Duration CertCallbackRefreshDuration => ref ((StaticBox<time.Duration>)ᏑCertCallbackRefreshDuration).ValueSlot;

internal delegate (ж<tls.Certificate>, error) reloadFunc(ж<tls.CertificateRequestInfo> _);

partial struct dynamicClientCert {
    internal logr.Logger logger;
    internal ж<tls.Certificate> clientCert;
    internal sync.RWMutex certMtx;
    internal reloadFunc reload;
    internal ж<connrotation.Dialer> connDialer;
    internal workqueue.TypedRateLimitingInterface<@string> queue;
}

internal static ж<dynamicClientCert> certRotatingDialer(logr.Logger logger, reloadFunc reload, utilnet.DialFunc dial) {
    var d = Ꮡ(new dynamicClientCert(
        logger: logger,
        reload: reload,
        connDialer: connrotation.NewDialer(dial is {} fnᴛ1 ? new connrotation.DialFunc(fnᴛ1) : null),
        queue: workqueue.NewTypedRateLimitingQueueWithConfig<@string>(
            workqueue.DefaultTypedControllerRateLimiter<@string>(),
            new workqueue.TypedRateLimitingQueueConfig<@string>(Name: "DynamicClientCertificate"))
    ));

    return d;
}

internal static partial (ж<tls.Certificate>, error) loadClientCert⁔(/*this*/ ж<dynamicClientCert> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (cert, err) = c.reload(nil);
    if (err != nil) {
        return (default, err);
    }

    Ꮡc.ᏑcertMtx.RLock();
    var haveCert = c.clientCert != nil;
    if (certsEqual(c.clientCert, cert)) {
        Ꮡc.ᏑcertMtx.RUnlock();
        return (c.clientCert, default);
    }
    Ꮡc.ᏑcertMtx.RUnlock();

    Ꮡc.ᏑcertMtx.Lock();
    c.clientCert = cert;
    Ꮡc.ᏑcertMtx.Unlock();

    if (!haveCert) {
        return (cert, default);
    }

    c.logger.V(1).Info("Certificate rotation detected, shutting down client connections to start using new credentials");
    c.connDialer.Value.ConnectionTracker.CloseAll();

    return (cert, default);
}

internal static bool certsEqual(ж<tls.Certificate> Ꮡleft, ж<tls.Certificate> Ꮡright) {
    ref var left = ref Ꮡleft.DerefOrNull();
    ref var right = ref Ꮡright.DerefOrNull();

    if (Ꮡleft == nil || Ꮡright == nil) {
        return Ꮡleft == Ꮡright;
    }

    if (!byteMatrixEqual(left.ΔCertificate, right.ΔCertificate)) {
        return false;
    }

    if (!reflect.DeepEqual(left.PrivateKey, right.PrivateKey)) {
        return false;
    }

    if (!byteMatrixEqual(left.SignedCertificateTimestamps, right.SignedCertificateTimestamps)) {
        return false;
    }

    if (!bytes.Equal(left.OCSPStaple, right.OCSPStaple)) {
        return false;
    }

    return true;
}

internal static bool byteMatrixEqual(slice<slice<byte>> left, slice<slice<byte>> right) {
    if (len(left) != len(right)) {
        return false;
    }

    foreach (var i in range(len(left))) {
        if (!bytes.Equal(left[i], right[i])) {
            return false;
        }
    }
    return true;
}

internal static partial void run⁔(/*this*/ ж<dynamicClientCert> Ꮡc, /*<-*/channel<EmptyStruct> stopCh) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    defer(ᴛ1 => utilruntime.HandleCrashWithLogger(ᴛ1), Ꮡc.Value.logger, ref ᒐ);
    defer(Ꮡc.Value.queue.ShutDown, ref ᒐ);

    c.logger.V(3).Info("Starting client certificate rotation controller");
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), Ꮡc.Value.logger.V(3), (@string)"Shutting down client certificate rotation controller", ref ᒐ);

    goǃ((ᴛ1, ᴛ2) => wait.Until(ᴛ1, time.Second, ᴛ2), Ꮡc.runWorker, stopCh);

    goǃ((ᴛ1, ᴛ2, ᴛ3) => wait.PollImmediateUntil(ᴛ1, ᴛ2, ᴛ3), CertCallbackRefreshDuration, (wait.ConditionFunc)([GoFunc("(*dynamicClientCert).run.func1")] () => {
        Ꮡc.Value.queue.Add(workItemKey);
        return (false, default);
    }), stopCh);

    ᐸꟷ(stopCh);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void runWorker⁔(/*this*/ ж<dynamicClientCert> Ꮡc) {
    while (Ꮡc.processNextWorkItem()) {
    }
}

internal static bool processNextWorkItem⁔(/*this*/ ж<dynamicClientCert> Ꮡc) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var (dsKey, quit) = c.queue.Get();
    if (quit) {
        return false;
    }
    defer(Ꮡc.Value.queue.Done, dsKey, ref ᒐ);

    var (_, err) = Ꮡc.loadClientCert();
    if (err == nil) {
        c.queue.Forget(dsKey);
        return true;
    }

    utilruntime.HandleErrorWithLogger(c.logger, err, "Loading client cert failed", "key", dsKey);
    c.queue.AddRateLimited(dsKey);

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial (ж<tls.Certificate>, error) GetClientCertificate⁔(/*this*/ ж<dynamicClientCert> Ꮡc, ж<tls.CertificateRequestInfo> _) {
    return Ꮡc.loadClientCert();
}

} // end transport_package
