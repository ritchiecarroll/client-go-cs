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

namespace go.k8s.io.client_go.plugin.pkg.client.auth;

using errors = errors_package;
using fs = global::go.io.fs_package;
using exec = global::go.os.exec_package;
using reflect = reflect_package;
using sync = sync_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using global::go.io;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using global::go.os;

partial class exec_package {

internal static readonly @string noError = "no_error"u8;
internal static readonly @string pluginExecutionError = "plugin_execution_error"u8;
internal static readonly @string pluginNotFoundError = "plugin_not_found_error"u8;
internal static readonly @string clientInternalError = "client_internal_error"u8;
internal static UntypedInt successExitCode => 0;
internal static UntypedInt failureExitCode => 1;
internal static readonly @string pluginAllowed = "allowed"u8;
internal static readonly @string pluginDenied = "denied"u8;

partial struct certificateExpirationTracker {
    internal sync.RWMutex mu;
    internal map<ж<Authenticator>, time.Time> m;
    internal Action<ж<time.Time>> metricSet;
}

[GoLazy] partial class lazyᴛexpirationMetrics { internal static ж<certificateExpirationTracker> expirationMetrics = Ꮡ(new certificateExpirationTracker(
    m: new map<ж<Authenticator>, time.Time>{},
    metricSet: [GoFunc("init.func1")] (ж<time.Time> e) => {
        metrics.ClientCertExpiry.Set(e);
    }
)); }

internal static void set⁔(/*this*/ ж<certificateExpirationTracker> Ꮡc, ж<Authenticator> a, time.Time t) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    c.m[a] = t;

    ref var earliest = ref heap<time.Time>(new time.Time(), out var Ꮡearliest);
    foreach (var (_, tΔ1) in c.m) {
        if (tΔ1.IsZero()) {
            continue;
        }
        if (earliest.IsZero() || earliest.After(tΔ1)) {
            earliest = tΔ1;
        }
    }
    if (earliest.IsZero()) {
        c.metricSet(nil);
    } else {
        c.metricSet(Ꮡearliest);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.Ꮡmu.Unlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object typeˢ = (@string)"type"u8;
internal static readonly object errˢ = (@string)"err"u8;

internal static void incrementCallsMetric(error err) {
    ref var execExitError = ref heap<ж<exec.ExitError>>(Ꮡ(new exec.ExitError()), out var ᏑexecExitError);
    ref var execError = ref heap<ж<exec.Error>>(Ꮡ(new exec.Error()), out var ᏑexecError);
    ref var pathError = ref heap<ж<fs.PathError>>(Ꮡ(new fs.PathError()), out var ᏑpathError);
    switch (ᐧ) {
    case {} when err == nil: {
        metrics.ExecPluginCalls.Increment(successExitCode, noError);
        break;
    }
    case {} when errors.As(err, ᏑexecExitError): {
        var evalᴛ1 = execExitError.Value.ProcessState.ExitCode();
        metrics.ExecPluginCalls.Increment(evalᴛ1, pluginExecutionError);
        break;
    }
    case {} when (errors.As(err, ᏑexecError)) || (errors.As(err, ᏑpathError)): {
        metrics.ExecPluginCalls.Increment(failureExitCode, pluginNotFoundError);
        break;
    }
    default: {
        klog.V(2).InfoS("unexpected exec plugin return error type", typeˢ, reflect.TypeOf(err).String(), errˢ, err);
        metrics.ExecPluginCalls.Increment(failureExitCode, clientInternalError);
        break;
    }}

}

internal static partial void incrementPolicyMetric(error err) {
    if (err != nil) {
        metrics.ExecPluginPolicyCalls.Increment(pluginDenied);
        return;
    }

    metrics.ExecPluginPolicyCalls.Increment(pluginAllowed);
}

} // end exec_package
