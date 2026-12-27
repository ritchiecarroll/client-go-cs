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

using bytes = bytes_package;
using context = context_package;
using http = go.net.http_package;
using os = os_package;
using sync = sync_package;
using time = time_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using metrics = go.k8s.io.client_go.tools.metrics_package;
using klog = go.k8s.io.klog.v2.klog_package;
using clock = go.k8s.io.utils.clock_package;
using github.com.go_logr;
using go.k8s.io.client_go.tools;
using go.k8s.io.klog.v2;
using go.k8s.io.utils;
using go.net;
using logr = github.com.go_logr.logr_package;
using net = go.k8s.io.apimachinery.pkg.util.net_package;
using x509 = crypto.x509_package;

partial class transport_package {

internal static utilnet.RoundTripperWrapper _ᴛ1ʗ = new atomicTransportHolderжRoundTripperWrapper(Ꮡ(new atomicTransportHolder()));

partial struct atomicTransportHolder {
    internal @string caFile;
    internal slice<byte> currentCAData;
    internal clock.Clock clock;
    internal time.Duration caRefreshDuration;
    internal sync.RWMutex mu;
    internal ж<http.Transport> transport;
    internal time.Time transportLastChecked;
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ж<atomicTransportHolder> Ꮡh, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    return Ꮡh.getTransport(req.Context()).RoundTrip(Ꮡreq);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ж<atomicTransportHolder> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡmu.RLock();
    /* defer h.mu.RUnlock() */ ᒐd1 = true;

    return new http.TransportжRoundTripper(h.transport);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡmu.RUnlock(); ᒐ.Run(); } }

internal static ж<http.Transport> getTransport⁔(/*this*/ ж<atomicTransportHolder> Ꮡh, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    var rt = Ꮡh.getTransportIfFresh(); if (rt != nil) {
        return rt;
    }

    Ꮡh.Ꮡmu.Lock();
    /* defer h.mu.Unlock() */ ᒐd1 = true;

    h.tryRefreshTransportLocked(ctx);
    return h.transport;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static ж<http.Transport> getTransportIfFresh⁔(/*this*/ ж<atomicTransportHolder> Ꮡh) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var h = ref Ꮡh.DerefOrNull();

    Ꮡh.Ꮡmu.RLock();
    /* defer h.mu.RUnlock() */ ᒐd1 = true;

    if (h.clock.Since(h.transportLastChecked) < h.caRefreshDuration) {
        return h.transport;
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡh.Ꮡmu.RUnlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object caFileˢ = (@string)"caFile"u8;

internal static partial void tryRefreshTransportLocked⁔(/*this*/ ref atomicTransportHolder h, context.Context ctx) {
    if (h.clock.Since(h.transportLastChecked) < h.caRefreshDuration) {
        return;
    }

    h.transportLastChecked = h.clock.Now();

    var logger = klog.FromContext(ctx).WithValues(caFileˢ, h.caFile);

    logger.V(4).Info("Checking CA file content");

    var (newCAData, err) = os.ReadFile(h.caFile);
    if (err != nil) {
        logger.Error(err, "Failed to read CA data from file");
        metrics.TransportCAReloads.Increment("failure", "read_error");
        return;
    }

    if (len(newCAData) == 0) {
        logger.Info("CA file empty, skipping transport rotation");
        metrics.TransportCAReloads.Increment("failure", "empty");
        return;
    }

    if (bytes.Equal(h.currentCAData, newCAData)) {
        logger.V(4).Info("CA file unchanged, skipping transport rotation");
        metrics.TransportCAReloads.Increment("success", "unchanged");
        return;
    }

    logger.V(4).Info("CA content changed, updating transport");

    (var newCAs, err) = rootCertPool(newCAData);
    if (err != nil) {
        logger.Error(err, "Failed to parse CA data from file");
        metrics.TransportCAReloads.Increment("failure", "ca_parse_error");
        return;
    }
    var newTransport = h.transport.Clone();
    newTransport.TLSClientConfig.RootCAs = newCAs;
    var oldTransport = h.transport;
    h.transport = newTransport;
    h.currentCAData = newCAData;

    oldTransport.CloseIdleConnections();

    logger.V(4).Info("Transport updated for CA rotation");
    metrics.TransportCAReloads.Increment("success", "updated");
}

internal static ж<atomicTransportHolder> newAtomicTransportHolder(@string caFile, slice<byte> caData, ж<http.Transport> transport) {
    ref var c = ref heap<clock.RealClock>(new clock.RealClock(), out var Ꮡc);
    return Ꮡ(new atomicTransportHolder(
        caFile: caFile,
        currentCAData: caData,
        clock: new clock_RealClockᴠClock(c),
        caRefreshDuration: (time.Duration)(300000000000L),
        transport: transport,
        transportLastChecked: c.Now()
    ));
}

} // end transport_package
