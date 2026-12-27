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

namespace go.k8s.io.client_go;

using context = context_package;
using fmt = fmt_package;
using url = global::go.net.url_package;
using time = time_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class rest_package {

internal static sets.Int serverIsOverloadedSet = sets.NewInt(429);
internal static nint maxResponseCode = 499;

partial interface BackoffManager {
    void UpdateBackoff(ж<url.URL> actualURL, error err, nint responseCode);
    time.Duration CalculateBackoff(ж<url.URL> actualURL);
    void Sleep(time.Duration d);
}

partial interface BackoffManagerWithContext {
    void UpdateBackoffWithContext(context.Context ctx, ж<url.URL> actualURL, error err, nint responseCode);
    time.Duration CalculateBackoffWithContext(context.Context ctx, ж<url.URL> actualURL);
    void SleepWithContext(context.Context ctx, time.Duration d);
}

internal static BackoffManager _ᴛ5ʗ = new URLBackoffжBackoffManager(Ꮡ(new URLBackoff()));
internal static BackoffManagerWithContext _ᴛ6ʗ = new URLBackoffжBackoffManagerWithContext(Ꮡ(new URLBackoff()));

partial struct URLBackoff {
    public ж<flowcontrol.Backoff> Backoff;
}

partial struct NoBackoff {
}

internal static void UpdateBackoff⁔(/*this*/ ref NoBackoff n, ж<url.URL> actualURL, error err, nint responseCode) {
}

internal static void UpdateBackoffWithContext⁔(/*this*/ ref NoBackoff n, context.Context ctx, ж<url.URL> actualURL, error err, nint responseCode) {
}

internal static time.Duration CalculateBackoff⁔(/*this*/ ref NoBackoff n, ж<url.URL> actualURL) {
    return 0 * time.Second;
}

internal static time.Duration CalculateBackoffWithContext⁔(/*this*/ ref NoBackoff n, context.Context ctx, ж<url.URL> actualURL) {
    return 0 * time.Second;
}

internal static void Sleep⁔(/*this*/ ref NoBackoff n, time.Duration d) {
    time.Sleep(d);
}

internal static void SleepWithContext⁔(/*this*/ ref NoBackoff n, context.Context ctx, time.Duration d) { GoFrame ᒐ = default; try {
    if (d == 0) {
        return;
    }
    var t = time.NewTimer(d);
    var tʗ1 = t;
    defer(() => tʗ1.Stop(), ref ᒐ);
    var selᴛ1 = ctx.Done();
    var selᴛ2 = t.C;
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1 when selᴛ2.ꟷᐳ(out _): {
        break;
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void Disable⁔(/*this*/ ref URLBackoff b) {
    b.Backoff = flowcontrol.NewBackOff(0 * time.Second, 0 * time.Second);
}

internal static @string baseUrlKey⁔(/*this*/ ref URLBackoff b, ж<url.URL> Ꮡrawurl) {
    ref var rawurl = ref Ꮡrawurl.DerefOrNull();

    var (host, err) = url.Parse(rawurl.String());
    if (err != nil) {
        throw panic(fmt.Sprintf("Error parsing bad URL %q: %v"u8, Ꮡrawurl.OrTypedNil(), err));
    }
    return host.Host;
}

internal static partial void UpdateBackoff⁔(/*this*/ ref URLBackoff b, ж<url.URL> actualURL, error err, nint responseCode) {
    b.UpdateBackoffWithContext(context.Background(), actualURL, err, responseCode);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object codeˢ = (@string)"code"u8;

internal static partial void UpdateBackoffWithContext⁔(/*this*/ ref URLBackoff b, context.Context ctx, ж<url.URL> actualURL, error err, nint responseCode) {
    if (responseCode > maxResponseCode || serverIsOverloadedSet.Has(responseCode)) {
        var evalᴛ1 = b.baseUrlKey(actualURL);
        var evalᴛ2 = b.Backoff.Clock.Now();
        b.Backoff.Next(evalᴛ1, evalᴛ2);
        return;
    } else if (responseCode >= 300 || err != nil) {
        klog.FromContext(ctx).V(4).Info("Client is returning errors", codeˢ, responseCode, errˢ, err);
    }

    var evalᴛ3 = b.baseUrlKey(actualURL);
    b.Backoff.Reset(evalᴛ3);
}

internal static time.Duration CalculateBackoff⁔(/*this*/ ref URLBackoff b, ж<url.URL> actualURL) {
    var evalᴛ1 = b.baseUrlKey(actualURL);
    return b.Backoff.Get(evalᴛ1);
}

internal static time.Duration CalculateBackoffWithContext⁔(/*this*/ ref URLBackoff b, context.Context _, ж<url.URL> actualURL) {
    return b.CalculateBackoff(actualURL);
}

internal static partial void Sleep⁔(/*this*/ ref URLBackoff b, time.Duration d) {
    b.Backoff.Clock.Sleep(d);
}

internal static void SleepWithContext⁔(/*this*/ ж<URLBackoff> Ꮡb, context.Context ctx, time.Duration d) { GoFrame ᒐ = default; try {
    ref var b = ref Ꮡb.DerefOrNull();

    if (d == 0) {
        return;
    }
    var t = b.Backoff.Clock.NewTimer(d);
    deferᶠ(t.Stop, ref ᒐ);
    var selᴛ3 = ctx.Done();
    var selᴛ4 = t.C();
    switch (select(ᐸꟷ(selᴛ3, ꓸꓸꓸ), ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
    case 0 when selᴛ3.ꟷᐳ(out _): {
        break;
    }
    case 1 when selᴛ4.ꟷᐳ(out _): {
        break;
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct backoffManagerNopContext {
    /*embed*/ public BackoffManager BackoffManager;
}

internal static BackoffManager _ᴛ7ʗ = new backoffManagerNopContextжBackoffManager(Ꮡ(new backoffManagerNopContext()));
internal static BackoffManagerWithContext _ᴛ8ʗ = new backoffManagerNopContextжBackoffManagerWithContext(Ꮡ(new backoffManagerNopContext()));

internal static void UpdateBackoffWithContext⁔(/*this*/ ref backoffManagerNopContext b, context.Context ctx, ж<url.URL> actualURL, error err, nint responseCode) {
    b.BackoffManager.UpdateBackoff(actualURL, err, responseCode);
}

internal static time.Duration CalculateBackoffWithContext⁔(/*this*/ ref backoffManagerNopContext b, context.Context ctx, ж<url.URL> actualURL) {
    return b.BackoffManager.CalculateBackoff(actualURL);
}

internal static void SleepWithContext⁔(/*this*/ ref backoffManagerNopContext b, context.Context ctx, time.Duration d) {
    b.BackoffManager.Sleep(d);
}

} // end rest_package
