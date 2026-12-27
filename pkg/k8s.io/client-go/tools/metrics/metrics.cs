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

using context = context_package;
using url = net.url_package;
using sync = sync_package;
using time = time_package;
using net;

partial class metrics_package {

internal static readonly ж<sync.Once> ᏑregisterMetrics = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once registerMetrics => ref ((StaticBox<sync.Once>)ᏑregisterMetrics).ValueSlot;
internal static readonly ж<sync.Once> ᏑensureRegisteredOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once ensureRegisteredOnce => ref ((StaticBox<sync.Once>)ᏑensureRegisteredOnce).ValueSlot;
internal static Action ensureRegisteredFn;

public static void EnsureRegistered() {
    if (ensureRegisteredFn != nil) {
        ᏑensureRegisteredOnce.Do(ensureRegisteredFn);
    }
}

partial interface DurationMetric {
    void Observe(time.Duration duration);
}

partial interface ExpiryMetric {
    void Set(ж<time.Time> expiry);
}

partial interface LatencyMetric {
    void Observe(context.Context ctx, @string verb, url.URL u, time.Duration latency);
}

partial interface ResolverLatencyMetric {
    void Observe(context.Context ctx, @string host, time.Duration latency);
}

partial interface SizeMetric {
    void Observe(context.Context ctx, @string verb, @string host, float64 size);
}

partial interface ResultMetric {
    void Increment(context.Context ctx, @string code, @string method, @string host);
}

partial interface CallsMetric {
    void Increment(nint exitCode, @string callStatus);
}

partial interface PolicyCallsMetric {
    void Increment(@string status);
}

partial interface RetryMetric {
    void IncrementRetry(context.Context ctx, @string code, @string method, @string host);
}

partial interface TransportCacheMetric {
    void Observe(nint value);
}

partial interface TransportCreateCallsMetric {
    void Increment(@string result);
}

partial interface TransportCAReloadsMetric {
    void Increment(@string result, @string reason);
}

partial interface TransportCertRotationGCCallsMetric {
    void Increment();
}

partial interface TransportCacheGCCallsMetric {
    void Increment(@string result);
}

public static ExpiryMetric ClientCertExpiry = new noopExpiry();
public static DurationMetric ClientCertRotationAge = new noopDuration();
public static LatencyMetric RequestLatency = new noopLatency();
public static ResolverLatencyMetric ResolverLatency = new noopResolverLatency();
public static SizeMetric RequestSize = new noopSize();
public static SizeMetric ResponseSize = new noopSize();
public static LatencyMetric RateLimiterLatency = new noopLatency();
public static ResultMetric RequestResult = new noopResult();
public static CallsMetric ExecPluginCalls = new noopCalls();
public static PolicyCallsMetric ExecPluginPolicyCalls = new noopPolicy();
public static RetryMetric RequestRetry = new noopRetry();
public static TransportCacheMetric TransportCacheEntries = new noopTransportCache();
public static TransportCreateCallsMetric TransportCreateCalls = new noopTransportCreateCalls();
public static TransportCAReloadsMetric TransportCAReloads = new noopTransportCAReloads();
public static TransportCertRotationGCCallsMetric TransportCertRotationGCCalls = new noopTransportCertRotationGCCalls();
public static TransportCacheGCCallsMetric TransportCacheGCCalls = new noopTransportCacheGCCalls();

partial struct RegisterOpts {
    public ExpiryMetric ClientCertExpiry;
    public DurationMetric ClientCertRotationAge;
    public LatencyMetric RequestLatency;
    public ResolverLatencyMetric ResolverLatency;
    public SizeMetric RequestSize;
    public SizeMetric ResponseSize;
    public LatencyMetric RateLimiterLatency;
    public ResultMetric RequestResult;
    public CallsMetric ExecPluginCalls;
    public PolicyCallsMetric ExecPluginPolicyCalls;
    public RetryMetric RequestRetry;
    public TransportCacheMetric TransportCacheEntries;
    public TransportCreateCallsMetric TransportCreateCalls;
    public TransportCAReloadsMetric TransportCAReloads;
    public TransportCertRotationGCCallsMetric TransportCertRotationGCCalls;
    public TransportCacheGCCallsMetric TransportCacheGCCalls;
    public Action RegisterFn;
}

public static void Register(RegisterOpts opts) {
    var optsʗ1 = opts;
    ᏑregisterMetrics.Do([GoFunc("Register.func1")] () => {
        if (optsʗ1.ClientCertExpiry != nil) {
            ClientCertExpiry = optsʗ1.ClientCertExpiry;
        }
        if (optsʗ1.ClientCertRotationAge != nil) {
            ClientCertRotationAge = optsʗ1.ClientCertRotationAge;
        }
        if (optsʗ1.RequestLatency != nil) {
            RequestLatency = optsʗ1.RequestLatency;
        }
        if (optsʗ1.ResolverLatency != nil) {
            ResolverLatency = optsʗ1.ResolverLatency;
        }
        if (optsʗ1.RequestSize != nil) {
            RequestSize = optsʗ1.RequestSize;
        }
        if (optsʗ1.ResponseSize != nil) {
            ResponseSize = optsʗ1.ResponseSize;
        }
        if (optsʗ1.RateLimiterLatency != nil) {
            RateLimiterLatency = optsʗ1.RateLimiterLatency;
        }
        if (optsʗ1.RequestResult != nil) {
            RequestResult = optsʗ1.RequestResult;
        }
        if (optsʗ1.ExecPluginCalls != nil) {
            ExecPluginCalls = optsʗ1.ExecPluginCalls;
        }
        if (optsʗ1.ExecPluginPolicyCalls != nil) {
            ExecPluginPolicyCalls = optsʗ1.ExecPluginPolicyCalls;
        }
        if (optsʗ1.RequestRetry != nil) {
            RequestRetry = optsʗ1.RequestRetry;
        }
        if (optsʗ1.TransportCacheEntries != nil) {
            TransportCacheEntries = optsʗ1.TransportCacheEntries;
        }
        if (optsʗ1.TransportCreateCalls != nil) {
            TransportCreateCalls = optsʗ1.TransportCreateCalls;
        }
        if (optsʗ1.TransportCAReloads != nil) {
            TransportCAReloads = optsʗ1.TransportCAReloads;
        }
        if (optsʗ1.TransportCertRotationGCCalls != nil) {
            TransportCertRotationGCCalls = optsʗ1.TransportCertRotationGCCalls;
        }
        if (optsʗ1.TransportCacheGCCalls != nil) {
            TransportCacheGCCalls = optsʗ1.TransportCacheGCCalls;
        }
        if (optsʗ1.RegisterFn != nil) {
            ensureRegisteredFn = optsʗ1.RegisterFn;
        }
    });
}

partial struct noopDuration {
}

internal static void Observe⁔(/*this*/ noopDuration _Δp0, time.Duration _Δp1) { }

partial struct noopExpiry {
}

internal static void Set⁔(/*this*/ noopExpiry _Δp0, ж<time.Time> _Δp1) { }

partial struct noopLatency {
}

internal static void Observe⁔(/*this*/ noopLatency _Δp0, context.Context _Δp1, @string _Δp2, url.URL _Δp3, time.Duration _Δp4) { }

partial struct noopResolverLatency {
}

internal static void Observe⁔(/*this*/ noopResolverLatency n, context.Context ctx, @string host, time.Duration latency) {
}

partial struct noopSize {
}

internal static void Observe⁔(/*this*/ noopSize _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, float64 _Δp4) { }

partial struct noopResult {
}

internal static void Increment⁔(/*this*/ noopResult _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, @string _Δp4) { }

partial struct noopCalls {
}

internal static void Increment⁔(/*this*/ noopCalls _Δp0, nint _Δp1, @string _Δp2) { }

partial struct noopPolicy {
}

internal static void Increment⁔(/*this*/ noopPolicy _Δp0, @string _Δp1) { }

partial struct noopRetry {
}

internal static void IncrementRetry⁔(/*this*/ noopRetry _Δp0, context.Context _Δp1, @string _Δp2, @string _Δp3, @string _Δp4) { }

partial struct noopTransportCache {
}

internal static void Observe⁔(/*this*/ noopTransportCache _Δp0, nint _Δp1) { }

partial struct noopTransportCreateCalls {
}

internal static void Increment⁔(/*this*/ noopTransportCreateCalls _Δp0, @string _Δp1) { }

partial struct noopTransportCAReloads {
}

internal static void Increment⁔(/*this*/ noopTransportCAReloads _, @string result, @string reason) { }

partial struct noopTransportCertRotationGCCalls {
}

internal static void Increment⁔(/*this*/ noopTransportCertRotationGCCalls _) { }

partial struct noopTransportCacheGCCalls {
}

internal static void Increment⁔(/*this*/ noopTransportCacheGCCalls _Δp0, @string _Δp1) { }

} // end metrics_package
