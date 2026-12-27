/*
Copyright 2014 The Kubernetes Authors.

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
using hex = encoding.hex_package;
using stderrors = errors_package;
using fmt = fmt_package;
using io = io_package;
using mime = mime_package;
using http = global::go.net.http_package;
using httptrace = global::go.net.http.httptrace_package;
using url = global::go.net.url_package;
using os = os_package;
using path = path_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using http2 = golang.org.x.net.http2_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using streaming = global::go.k8s.io.apimachinery.pkg.runtime.serializer.streaming_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclientwatch = global::go.k8s.io.client_go.rest.watch_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using encoding;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.net;
using global::go.net.http;
using golang.org.x.net;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

partial class rest_package {

internal static time.Duration longThrottleLatency => /* 50 * time.Millisecond */ 50000000;
internal static time.Duration extraLongThrottleLatency => /* 1 * time.Second */ 1000000000;

partial interface HTTPClient {
    (ж<http.Response>, error) Do(ж<http.Request> req);
}

partial interface ResponseWrapper {
    (slice<byte>, error) DoRaw(context.Context _);
    (io.ReadCloser, error) Stream(context.Context _);
}

partial struct RequestConstructionError {
    public error Err;
}

internal static @string Error⁔(/*this*/ ref RequestConstructionError r) {
    return fmt.Sprintf("request construction error: '%v'"u8, r.Err);
}

internal static ж<NoBackoff> noBackoff = Ꮡ(new NoBackoff());

internal delegate WithRetry requestRetryFunc(nint maxRetries);

internal static WithRetry defaultRequestRetryFn(nint maxRetries) {
    return new withRetryжWithRetry(Ꮡ(new withRetry(maxRetries: maxRetries)));
}

partial struct Request {
    internal ж<RESTClient> c;
    internal ClientContentConfig contentConfig;
    internal bool contentTypeNotSet;
    internal WarningHandlerWithContext warningHandler;
    internal flowcontrol.RateLimiter rateLimiter;
    internal BackoffManagerWithContext backoff;
    internal time.Duration timeout;
    internal nint maxRetries;
    internal @string verb;
    internal @string pathPrefix;
    internal @string subpath;
    internal url.Values @params;
    internal http.Header headers;
    internal @string @namespace;
    internal bool namespaceSet;
    internal @string resource;
    internal @string resourceName;
    internal @string subresource;
    internal error err;
    internal io.Reader body;
    internal slice<byte> bodyBytes;
    internal requestRetryFunc retryFn;
}

public static partial ж<Request> NewRequest(ж<RESTClient> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    BackoffManagerWithContext backoff = default;
    if (c.createBackoffMgr != nil) {
        backoff = c.createBackoffMgr();
    }
    if (backoff == nil) {
        backoff = new NoBackoffжBackoffManagerWithContext(noBackoff);
    }

    ref var pathPrefix = ref heap(new @string(), out var ᏑpathPrefix);
    if (c.@base != nil) {
        pathPrefix = path.Join("/", c.@base.Path, c.versionedAPIPath);
    } else {
        pathPrefix = path.Join("/", c.versionedAPIPath);
    }

    ref var timeout = ref heap(new time.Duration(), out var Ꮡtimeout);
    if (c.Client != nil) {
        timeout = c.Client.Timeout;
    }

    ref var contentConfig = ref heap<ClientContentConfig>(out var ᏑcontentConfig);
    ref var contentTypeDefaulted = ref heap<bool>(out var ᏑcontentTypeDefaulted);
    (contentConfig, contentTypeDefaulted) = Ꮡc.Ꮡcontent.GetClientContentConfig();

    var r = Ꮡ(new Request(
        c: Ꮡc,
        rateLimiter: c.rateLimiter,
        backoff: backoff,
        timeout: timeout,
        pathPrefix: pathPrefix,
        maxRetries: 10,
        retryFn: new requestRetryFunc(defaultRequestRetryFn),
        warningHandler: c.warningHandler,

        contentConfig: contentConfig,
        contentTypeNotSet: contentTypeDefaulted
    ));

    r.setAcceptHeader();
    return r;
}

public static partial ж<Request> NewRequestWithClient(ж<url.URL> @base, @string versionedAPIPath, ClientContentConfig content, ж<http.Client> client) {
    return NewRequest(Ꮡ(new RESTClient(
        @base: @base,
        versionedAPIPath: versionedAPIPath,
        content: new requestClientContentConfigProvider(@base: content),
        Client: client
    )));
}

internal static ж<Request> UseProtobufAsDefaultIfPreferred⁔(/*this*/ ж<Request> Ꮡr, bool prefersProtobuf) {
    if (prefersProtobuf) {
        return Ꮡr.UseProtobufAsDefault();
    }
    return Ꮡr;
}

internal static ж<Request> UseProtobufAsDefault⁔(/*this*/ ж<Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.contentTypeNotSet && len(r.contentConfig.AcceptContentTypes) == 0) {
        r.contentConfig.AcceptContentTypes = "application/vnd.kubernetes.protobuf,application/json";
        r.contentConfig.ContentType = "application/vnd.kubernetes.protobuf";
        Ꮡr.setAcceptHeader();
    }
    return Ꮡr;
}

internal static void setAcceptHeader⁔(/*this*/ ж<Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    switch (ᐧ) {
    case {} when len(r.contentConfig.AcceptContentTypes) is > 0: {
        Ꮡr.SetHeader("Accept", r.contentConfig.AcceptContentTypes);
        break;
    }
    case {} when len(r.contentConfig.ContentType) is > 0: {
        Ꮡr.SetHeader("Accept", r.contentConfig.ContentType + ", */*"u8);
        break;
    }}

}

internal static ж<Request> Verb⁔(/*this*/ ж<Request> Ꮡr, @string verb) {
    ref var r = ref Ꮡr.DerefOrNull();

    r.verb = verb;
    return Ꮡr;
}

internal static ж<Request> Prefix⁔(/*this*/ ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) {
    var segments = segmentsʗp;
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    var evalᴛ1 = path.Join(segments.ꓸꓸꓸ);
    r.pathPrefix = path.Join(r.pathPrefix, evalᴛ1);
    return Ꮡr;
}

internal static ж<Request> Suffix⁔(/*this*/ ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) {
    var segments = segmentsʗp;
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    var evalᴛ1 = path.Join(segments.ꓸꓸꓸ);
    r.subpath = path.Join(r.subpath, evalᴛ1);
    return Ꮡr;
}

internal static ж<Request> Resource⁔(/*this*/ ж<Request> Ꮡr, @string resource) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    if (len(r.resource) != 0) {
        r.err = fmt.Errorf("resource already set to %q, cannot change to %q"u8, r.resource, resource);
        return Ꮡr;
    }
    var msgs = IsValidPathSegmentName(resource); if (len(msgs) != 0) {
        r.err = fmt.Errorf("invalid resource %q: %v"u8, resource, msgs);
        return Ꮡr;
    }
    r.resource = resource;
    return Ꮡr;
}

internal static ж<Request> BackOff⁔(/*this*/ ж<Request> Ꮡr, BackoffManager manager) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (manager == nil) {
        r.backoff = new NoBackoffжBackoffManagerWithContext(Ꮡ(new NoBackoff()));
        return Ꮡr;
    }

    r.backoff = new backoffManagerNopContextжBackoffManagerWithContext(Ꮡ(new backoffManagerNopContext(BackoffManager: manager)));
    return Ꮡr;
}

internal static ж<Request> BackOffWithContext⁔(/*this*/ ж<Request> Ꮡr, BackoffManagerWithContext manager) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (manager == nil) {
        r.backoff = new NoBackoffжBackoffManagerWithContext(Ꮡ(new NoBackoff()));
        return Ꮡr;
    }

    r.backoff = manager;
    return Ꮡr;
}

internal static ж<Request> WarningHandler⁔(/*this*/ ж<Request> Ꮡr, WarningHandler handler) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (handler == nil) {
        r.warningHandler = default;
        return Ꮡr;
    }
    r.warningHandler = new warningLoggerNopContext(l: handler);
    return Ꮡr;
}

internal static ж<Request> WarningHandlerWithContext⁔(/*this*/ ж<Request> Ꮡr, WarningHandlerWithContext handler) {
    ref var r = ref Ꮡr.DerefOrNull();

    r.warningHandler = handler;
    return Ꮡr;
}

internal static ж<Request> Throttle⁔(/*this*/ ж<Request> Ꮡr, flowcontrol.RateLimiter limiter) {
    ref var r = ref Ꮡr.DerefOrNull();

    r.rateLimiter = limiter;
    return Ꮡr;
}

internal static ж<Request> SubResource⁔(/*this*/ ж<Request> Ꮡr, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    @string subresource = path.Join(subresources.ꓸꓸꓸ);
    if (len(r.subresource) != 0) {
        r.err = fmt.Errorf("subresource already set to %q, cannot change to %q"u8, r.subresource, subresource);
        return Ꮡr;
    }
    foreach (var (_, s) in range(subresources)) {
        var msgs = IsValidPathSegmentName(s); if (len(msgs) != 0) {
            r.err = fmt.Errorf("invalid subresource %q: %v"u8, s, msgs);
            return Ꮡr;
        }
    }
    r.subresource = subresource;
    return Ꮡr;
}

internal static ж<Request> Name⁔(/*this*/ ж<Request> Ꮡr, @string resourceName) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    if (len(resourceName) == 0) {
        r.err = fmt.Errorf("resource name may not be empty"u8);
        return Ꮡr;
    }
    if (len(r.resourceName) != 0) {
        r.err = fmt.Errorf("resource name already set to %q, cannot change to %q"u8, r.resourceName, resourceName);
        return Ꮡr;
    }
    var msgs = IsValidPathSegmentName(resourceName); if (len(msgs) != 0) {
        r.err = fmt.Errorf("invalid resource name %q: %v"u8, resourceName, msgs);
        return Ꮡr;
    }
    r.resourceName = resourceName;
    return Ꮡr;
}

internal static ж<Request> Namespace⁔(/*this*/ ж<Request> Ꮡr, @string @namespace) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    if (r.namespaceSet) {
        r.err = fmt.Errorf("namespace already set to %q, cannot change to %q"u8, r.@namespace, @namespace);
        return Ꮡr;
    }
    var msgs = IsValidPathSegmentName(@namespace); if (len(msgs) != 0) {
        r.err = fmt.Errorf("invalid namespace %q: %v"u8, @namespace, msgs);
        return Ꮡr;
    }
    r.namespaceSet = true;
    r.@namespace = @namespace;
    return Ꮡr;
}

internal static ж<Request> NamespaceIfScoped⁔(/*this*/ ж<Request> Ꮡr, @string @namespace, bool @scoped) {
    if (@scoped) {
        return Ꮡr.Namespace(@namespace);
    }
    return Ꮡr;
}

internal static ж<Request> AbsPath⁔(/*this*/ ж<Request> Ꮡr, params ꓸꓸꓸstring segmentsʗp) {
    var segments = segmentsʗp.slice();
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    var evalᴛ1 = path.Join(segments.ꓸꓸꓸ);
    r.pathPrefix = path.Join(r.c.@base.Path, evalᴛ1);
    if (len(segments) == 1 && (len(r.c.@base.Path) > 1 || len(segments[0]) > 1) && strings.HasSuffix(segments[0], "/")) {
        r.pathPrefix += "/"u8;
    }
    return Ꮡr;
}

internal static ж<Request> RequestURI⁔(/*this*/ ж<Request> Ꮡr, @string uri) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    var (locator, err) = url.Parse(uri);
    if (err != nil) {
        r.err = err;
        return Ꮡr;
    }
    Ꮡr.AbsPath(locator.Path);
    if (len(locator.Query()) > 0) {
        r.@params = new url.Values(0);
        foreach (var (k, v) in locator.Query()) {
            r.@params[k] = v;
        }
    } else {
        r.@params = default;
    }
    return Ꮡr;
}

internal static ж<Request> Param⁔(/*this*/ ж<Request> Ꮡr, @string paramName, @string s) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    return Ꮡr.setParam(paramName, s);
}

internal static ж<Request> VersionedParams⁔(/*this*/ ж<Request> Ꮡr, runtime.Object obj, runtime.ParameterCodec codec) {
    ref var r = ref Ꮡr.DerefOrNull();

    return Ꮡr.SpecificallyVersionedParams(obj, codec, r.contentConfig.GroupVersion);
}

internal static ж<Request> SpecificallyVersionedParams⁔(/*this*/ ж<Request> Ꮡr, runtime.Object obj, runtime.ParameterCodec codec, schema.GroupVersion version) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    var (@params, err) = codec.EncodeParameters(obj, version);
    if (err != nil) {
        r.err = err;
        return Ꮡr;
    }
    foreach (var (k, v) in @params) {
        if (r.@params == nil) {
            r.@params = new url.Values(0);
        }
        r.@params[k] = appendꓸꓸꓸ(r.@params[k], v);
    }
    return Ꮡr;
}

internal static ж<Request> setParam⁔(/*this*/ ж<Request> Ꮡr, @string paramName, @string value) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.@params == nil) {
        r.@params = new url.Values(0);
    }
    r.@params[paramName] = append(r.@params[paramName], value);
    return Ꮡr;
}

internal static ж<Request> SetHeader⁔(/*this*/ ж<Request> Ꮡr, @string key, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.headers == nil) {
        r.headers = new http.Header(new map<@string, slice<@string>>{});
    }
    r.headers.Del(key);
    foreach (var (_, value) in range(values)) {
        r.headers.Add(key, value);
    }
    return Ꮡr;
}

internal static ж<Request> Timeout⁔(/*this*/ ж<Request> Ꮡr, time.Duration d) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    r.timeout = d;
    return Ꮡr;
}

internal static ж<Request> MaxRetries⁔(/*this*/ ж<Request> Ꮡr, nint maxRetries) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (maxRetries < 0) {
        maxRetries = 0;
    }
    r.maxRetries = maxRetries;
    return Ꮡr;
}

internal static ж<Request> Body⁔(/*this*/ ж<Request> Ꮡr, any obj) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.err != nil) {
        return Ꮡr;
    }
    switch (obj.type()) {
    case @string t: {
        var (data, err) = os.ReadFile(t);
        if (err != nil) {
            r.err = err;
            return Ꮡr;
        }
        r.body = default;
        r.bodyBytes = data;
        break;
    }
    case slice<byte> t: {
        r.body = default;
        r.bodyBytes = t;
        break;
    }
    case {} Δt when Δt._<io.Reader>(out var t): {
        r.body = t;
        r.bodyBytes = default;
        break;
    }
    case {} Δt when Δt._<runtime.Object>(out var t): {
        if (reflect.ValueOf(t).IsNil()) {
            return Ꮡr;
        }
        var (encoder, err) = r.contentConfig.Negotiator.Encoder(r.contentConfig.ContentType, default);
        if (err != nil) {
            r.err = err;
            return Ꮡr;
        }
        (var data, err) = runtime.Encode(encoder, t);
        if (err != nil) {
            r.err = err;
            return Ꮡr;
        }
        r.body = default;
        r.bodyBytes = data;
        Ꮡr.SetHeader("Content-Type", r.contentConfig.ContentType);
        break;
    }
    default: {
        var t = obj;
        r.err = fmt.Errorf("unknown type used for body: %+v"u8, obj);
        break;
    }}
    return Ꮡr;
}

internal static error Error⁔(/*this*/ ref Request r) {
    return r.err;
}

internal static ж<url.URL> URL⁔(/*this*/ ref Request r) {
    @string p = r.pathPrefix;
    if (r.namespaceSet && len(r.@namespace) > 0) {
        p = path.Join(p, "namespaces", r.@namespace);
    }
    if (len(r.resource) != 0) {
        p = path.Join(p, strings.ToLower(r.resource));
    }
    if (len(r.resourceName) != 0 || len(r.subpath) != 0 || len(r.subresource) != 0) {
        p = path.Join(p, r.resourceName, r.subresource, r.subpath);
    }

    var finalURL = Ꮡ(new url.URL());
    if (r.c.@base != nil) {
        finalURL.Value = r.c.@base.Value;
    }
    finalURL.Path = p;

    var query = new url.Values(new map<@string, slice<@string>>{});
    foreach (var (key, values) in r.@params) {
        foreach (var (_, value) in range(values)) {
            query.Add(key, value);
        }
    }

    if (r.timeout != 0) {
        query.Set("timeout", r.timeout.String());
    }
    finalURL.RawQuery = query.Encode();
    return finalURL;
}

internal static url.URL finalURLTemplate⁔(/*this*/ Request r) {
    var newParams = new url.Values(new map<@string, slice<@string>>{});
    var v = slice<@string>(["{value}"]);
    foreach (var (k, _) in r.@params) {
        newParams[k] = v;
    }
    r.@params = newParams;
    var u = r.URL();
    if (u == nil) {
        return new url.URL();
    }

    var segments = strings.Split(u.Path, "/");
    nint groupIndex = 0;
    nint index = 0;
    @string trimmedBasePath = "";
    if (r.c.@base != nil && strings.Contains(u.Path, r.c.@base.Path)) {
        @string p = strings.TrimPrefix(u.Path, r.c.@base.Path);
        if (!strings.HasPrefix(p, "/")) {
            p = "/"u8 + p;
        }
        trimmedBasePath = r.c.@base.Path;
        segments = strings.Split(p, "/");
        groupIndex = 1;
    }
    if (len(segments) <= 2) {
        return u.Value;
    }

    @string CoreGroupPrefix = "api";
    @string NamedGroupPrefix = "apis";
    var isCoreGroup = segments[groupIndex] == CoreGroupPrefix;
    var isNamedGroup = segments[groupIndex] == NamedGroupPrefix;
    if (isCoreGroup) {
        index = groupIndex + 2;
    } else if (isNamedGroup) {
        index = groupIndex + 3;
    } else {
        u.Path = "/{prefix}";
        u.RawQuery = "";
        return u.Value;
    }
    switch (ᐧ) {
    case {} when len(segments) - index is 2: {
        segments[index + 1] = "{name}";
        break;
    }
    case {} when len(segments) - index is 3: {
        if (segments[index + 2] == "finalize" || segments[index + 2] == "status") {
            segments[index + 1] = "{name}";
        } else {
            segments[index + 1] = "{namespace}";
        }
        break;
    }
    case {} when len(segments) - index is >= 4: {
        segments[index + 1] = "{namespace}";
        if (segments[index + 3] != "finalize" && segments[index + 3] != "status") {
            segments[index + 3] = "{name}";
        }
        break;
    }}

    u.Path = path.Join(trimmedBasePath, path.Join(segments.ꓸꓸꓸ));
    return u.Value;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object delayˢ = (@string)"delay"u8;
internal static readonly object reasonˢ = (@string)"reason"u8;
internal static readonly object verbˢ = (@string)"verb"u8;
internal static readonly object urlˢ = (@string)"URL"u8;

internal static partial error tryThrottleWithInfo⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx, @string retryInfo) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.rateLimiter == nil) {
        return default;
    }

    var now = time.Now();

    var err = r.rateLimiter.Wait(ctx);
    if (err != nil && !stderrors.Is(err, context.Canceled) && !stderrors.Is(err, context.DeadlineExceeded)) {
        err = fmt.Errorf("client rate limiter Wait returned an error: %w"u8, err);
    }
    var latency = time.Since(now);

    if (latency > longThrottleLatency) {
        if (retryInfo == ""u8) {
            retryInfo = "client-side throttling, not priority and fairness";
        }
        var evalᴛ1 = klog.FromContext(ctx);
        var evalᴛ2 = evalᴛ1.V(3);
        var evalᴛ3 = r.URL();
        evalᴛ2.Info("Waited before sending request", delayˢ, latency, reasonˢ, retryInfo, verbˢ, r.verb, urlˢ, evalᴛ3.OrTypedNil());

        if (latency > extraLongThrottleLatency) {
            var evalᴛ4 = klog.FromContext(ctx);
            var evalᴛ5 = r.URL();
            globalThrottledLogger.info(evalᴛ4, "Waited before sending request", delayˢ, latency, reasonˢ, retryInfo, verbˢ, r.verb, urlˢ, evalᴛ5.OrTypedNil());
        }
    }
    var evalᴛ6 = Ꮡr.finalURLTemplate();
    metrics.RateLimiterLatency.Observe(ctx, r.verb, evalᴛ6, latency);

    return err;
}

internal static partial error tryThrottle⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx) {
    return Ꮡr.tryThrottleWithInfo(ctx, "");
}

partial struct throttleSettings {
    internal nint logLevel;
    internal time.Duration minLogInterval;
    internal time.Time lastLogTime;
    internal sync.RWMutex @lock;
}

partial struct throttledLogger {
    internal clock.PassiveClock clock;
    internal slice<ж<throttleSettings>> settings;
}

[GoLazy] partial class lazyᴛglobalThrottledLogger { internal static ж<throttledLogger> globalThrottledLogger = Ꮡ(new throttledLogger(
    clock: new clock_RealClockᴠPassiveClock(new clock.RealClock()),
    settings: [
        Ꮡ(new throttleSettings(
            logLevel: 2,
            minLogInterval: 1 * time.Second)), Ꮡ(new throttleSettings(
        logLevel: 0,
        minLogInterval: (time.Duration)(10000000000L)))
    ]
)); }

internal static (nint, bool) attemptToLog⁔(/*this*/ ж<throttledLogger> Ꮡb, logr.Logger logger) { GoFrame ᒐ = default; try {
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var (_, setting) in range(b.settings)) {
        if ((bool)logger.V(setting.logLevel).Enabled()) {
            var settingʗ1 = setting;
            if (func([GoFunc("(*throttledLogger).attemptToLog.func1")] bool () => { GoFrame ᒐ = default; try {
                settingʗ1.Ꮡlock.RLock();
                var settingʗ2 = settingʗ1;
                defer(settingʗ2.Ꮡlock.RUnlock, ref ᒐ);
                return Ꮡb.Value.clock.Since(settingʗ1.lastLogTime) >= settingʗ1.minLogInterval;
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })()) {
                setting.Ꮡlock.Lock();
                var settingʗ3 = setting;
                defer(settingʗ3.Ꮡlock.Unlock, ref ᒐ);
                if (b.clock.Since(setting.lastLogTime) >= setting.minLogInterval) {
                    setting.lastLogTime = b.clock.Now();
                    return (setting.logLevel, true);
                }
            }
            return (-1, false);
        }
    }
    return (-1, false);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void info⁔(/*this*/ ж<throttledLogger> Ꮡb, logr.Logger logger, @string message, params ꓸꓸꓸany kvʗp) {
    var kv = kvʗp;

    var (logLevel, ok) = Ꮡb.attemptToLog(logger); if (ok) {
        logger.V(logLevel).Info(message, kv.ꓸꓸꓸ);
    }
}

internal static partial (watch.Interface, error) Watch⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.body == nil) {
        logBody(klog.FromContext(ctx), 2, "Request Body", r.bodyBytes);
    }

    if (r.err != nil) {
        return (default, r.err);
    }

    var client = r.c.Client;
    if (client == nil) {
        client = http.DefaultClient;
    }

    var isErrRetryableFunc = [GoFunc("(*Request).Watch.func1")] (ж<http.Request> request, error err) => {
        if (net.IsProbableEOF(err) || net.IsTimeout(err)) {
            return true;
        }
        return false;
    };
    var retry = r.retryFn(r.maxRetries);
    @string url = r.URL().String();
    for (;;) {
        {
            var errΔ1 = retry.Before(ctx, Ꮡr); if (errΔ1 != nil) {
                return (default, retry.WrapPreviousError(errΔ1));
            }
        }

        ref var err = ref heap<error>(out var Ꮡerr);
        (var req, err) = r.newHTTPRequest(ctx);
        if (err != nil) {
            return (default, err);
        }

        (var resp, err) = client.Do(req);
        retry.After(ctx, Ꮡr, resp, err);
        if (err == nil && resp.StatusCode == http.StatusOK) {
            return r.newStreamWatcher(ctx, resp);
        }

        var isErrRetryableFuncʗ1 = isErrRetryableFunc;
        var reqʗ1 = req;
        var respʗ1 = resp;
        var retryʗ1 = retry;
        var (done, transformErr) = func([GoFunc("(*Request).Watch.func2")] (bool, error) () => { GoFrame ᒐ = default; try {
            defer(readAndCloseResponseBody, respʗ1, ref ᒐ);

            if (retryʗ1.IsNextRetry(ctx, Ꮡr, reqʗ1, respʗ1, Ꮡerr.ValueSlot, (isErrRetryableFuncʗ1 is {} fnᴛ1 ? new IsRetryableErrorFunc(fnᴛ1) : null))) {
                return (false, default);
            }

            if (respʗ1 == nil) {
                return (true, default);
            }
            var result = Ꮡr.Value.transformResponse(ctx, respʗ1, reqʗ1);
            var errΔ1 = result.Error(); if (errΔ1 != nil) {
                return (true, errΔ1);
            }
            return (true, fmt.Errorf("for request %s, got status: %v"u8, url, respʗ1.StatusCode));
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
        if (done) {
            if (isErrRetryableFunc(req, err)) {
                return (watch.NewEmptyWatch(), default);
            }
            if (err == nil) {
                err = transformErr;
            }
            return (default, retry.WrapPreviousError(err));
        }
    }
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object contentTypeˢ = (@string)"contentType"u8;
internal static readonly object errˢ = (@string)"err"u8;

internal static partial (watch.Interface, error) newStreamWatcher⁔(/*this*/ ref Request r, context.Context ctx, ж<http.Response> Ꮡresp) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    @string contentType = resp.Header.Get("Content-Type");
    var (mediaType, @params, err) = mime.ParseMediaType(contentType);
    if (err != nil) {
        klog.FromContext(ctx).V(4).Info("Unexpected content type from the server", contentTypeˢ, contentType, errˢ, err);
    }
    (var objectDecoder, var streamingSerializer, var framer, err) = r.contentConfig.Negotiator.StreamDecoder(mediaType, @params);
    if (err != nil) {
        return (default, err);
    }

    handleWarnings(ctx, resp.Header, r.warningHandler);

    var frameReader = framer.NewFrameReader(resp.Body);
    var watchEventDecoder = streaming.NewDecoder(frameReader, streamingSerializer);

    return (new watch.StreamWatcherжInterface(watch.NewStreamWatcherWithLogger(
        klog.FromContext(ctx),
        new watch_DecoderжDecoder(restclientwatch.NewDecoder(watchEventDecoder, objectDecoder)),
        new errors_ErrorReporterжReporter(errors.NewClientErrorReporter(http.StatusInternalServerError, r.verb, "ClientWatchDecoding")))), default);
}

internal static partial void updateRequestResultMetric(context.Context ctx, ref Request req, ж<http.Response> resp, error err) {
    var (code, host) = sanitize(ref req, resp, err);
    metrics.RequestResult.Increment(ctx, code, req.verb, host);
}

internal static partial void updateRequestRetryMetric(context.Context ctx, ref Request req, ж<http.Response> resp, error err) {
    var (code, host) = sanitize(ref req, resp, err);
    metrics.RequestRetry.IncrementRetry(ctx, code, req.verb, host);
}

internal static (@string, @string) sanitize(ref Request req, ж<http.Response> Ꮡresp, error err) {
    ref var resp = ref Ꮡresp.DerefOrNull();

    @string host = "none";
    if (req.c.@base != nil) {
        host = req.c.@base.Host;
    }

    @string code = "<error>";
    if (Ꮡresp != nil) {
        code = strconv.Itoa(resp.StatusCode);
    }

    return (code, host);
}

internal static partial (io.ReadCloser, error) Stream⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx) {
    ref var r = ref Ꮡr.DerefOrNull();

    if (r.body == nil) {
        logBody(klog.FromContext(ctx), 2, "Request Body", r.bodyBytes);
    }

    if (r.err != nil) {
        return (default, r.err);
    }

    {
        var err = Ꮡr.tryThrottle(ctx); if (err != nil) {
            return (default, err);
        }
    }

    var client = r.c.Client;
    if (client == nil) {
        client = http.DefaultClient;
    }

    var retry = r.retryFn(r.maxRetries);
    @string url = r.URL().String();
    for (;;) {
        var errΔ1 = retry.Before(ctx, Ꮡr); if (errΔ1 != nil) {
            return (default, errΔ1);
        }

        ref var err = ref heap<error>(out var Ꮡerr);
        (var req, err) = r.newHTTPRequest(ctx);
        if (err != nil) {
            return (default, err);
        }
        (var resp, err) = client.Do(req);
        retry.After(ctx, Ꮡr, resp, err);
        if (err != nil) {
            return (default, err);
        }

        switch (ᐧ) {
        case {} when (resp.StatusCode >= 200) && (resp.StatusCode < 300): {
            handleWarnings(ctx, resp.Header, r.warningHandler);
            return (resp.Body, default);
        }
        default: {
            var reqʗ1 = req;
            var respʗ1 = resp;
            var retryʗ1 = retry;
            var (done, transformErr) = func([GoFunc("(*Request).Stream.func1")] (bool, error) () => { GoFrame ᒐ = default; try {
                deferᶠ(respʗ1.Body.Close, ref ᒐ);

                if (retryʗ1.IsNextRetry(ctx, Ꮡr, reqʗ1, respʗ1, Ꮡerr.ValueSlot, neverRetryError)) {
                    return (false, default);
                }
                var result = Ꮡr.Value.transformResponse(ctx, respʗ1, reqʗ1);
                var errΔ2 = result.Error(); if (errΔ2 != nil) {
                    return (true, errΔ2);
                }
                return (true, fmt.Errorf("%d while accessing %v: %s"u8, result.statusCode, url, (@string)result.body));
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
            if (done) {
                return (default, transformErr);
            }
            break;
        }}

    }
}

internal static error requestPreflightCheck⁔(/*this*/ ref Request r) {
    if (!r.namespaceSet) {
        return default;
    }
    if (len(r.@namespace) > 0) {
        return default;
    }

    var exprᴛ1 = r.verb;
    switch (ᐧ) {
    case {} when exprᴛ1 == "POST"u8: {
        return fmt.Errorf("an empty namespace may not be set during creation"u8);
    }
    case {} when exprᴛ1 == "GET"u8 || exprᴛ1 == "PUT"u8 || exprᴛ1 == "DELETE"u8: {
        if (len(r.resourceName) > 0) {
            return fmt.Errorf("an empty namespace may not be set when a resource name is provided"u8);
        }
        break;
    }}

    return default;
}

internal static (ж<http.Request>, error) newHTTPRequest⁔(/*this*/ ref Request r, context.Context ctx) {
    io.Reader body = default;
    switch (ᐧ) {
    case {} when r.body != nil && r.bodyBytes != nil: {
        return (default, fmt.Errorf("cannot set both body and bodyBytes"u8));
    }
    case {} when r.body != nil: {
        body = r.body;
        break;
    }
    case {} when r.bodyBytes != nil: {
        body = new bytes_ReaderжReader(bytes.NewReader(r.bodyBytes));
        break;
    }}

    @string url = r.URL().String();
    var (req, err) = http.NewRequestWithContext(httptrace.WithClientTrace(ctx, newDNSMetricsTrace(ctx)), r.verb, url, body);
    if (err != nil) {
        return (default, err);
    }
    req.Header = r.headers;
    return (req, default);
}

internal partial struct newDNSMetricsTrace_dnsMetric /*dyn*/ {
    internal time.Time start;
    internal @string host;
    /*embed*/ public sync_package.Mutex Mutex;
}

internal static ж<httptrace.ClientTrace> newDNSMetricsTrace(context.Context ctx) {
    var dns = Ꮡ(new newDNSMetricsTrace_dnsMetric());
        var dnsʗ1 = dns;

        var dnsʗ3 = dns;
    return Ꮡ(new httptrace.ClientTrace(
        DNSStart: [GoFunc("newDNSMetricsTrace.func1")] (httptrace.DNSStartInfo info) => { GoFrame ᒐ = default; try {
            dnsʗ1.of(newDNSMetricsTrace_dnsMetric.ᏑMutex).Lock();
            var dnsʗ2 = dnsʗ1;
            defer(dnsʗ2.of(newDNSMetricsTrace_dnsMetric.ᏑMutex).Unlock, ref ᒐ);
            dnsʗ1.start = time.Now();
            dnsʗ1.host = info.Host;
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
        DNSDone: [GoFunc("newDNSMetricsTrace.func2")] (httptrace.DNSDoneInfo info) => { GoFrame ᒐ = default; try {
            dnsʗ3.of(newDNSMetricsTrace_dnsMetric.ᏑMutex).Lock();
            var dnsʗ4 = dnsʗ3;
            defer(dnsʗ4.of(newDNSMetricsTrace_dnsMetric.ᏑMutex).Unlock, ref ᒐ);
            var evalᴛ1 = time.Since(dnsʗ3.start);
            metrics.ResolverLatency.Observe(ctx, dnsʗ3.host, evalᴛ1);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }
    ));
}

internal static error request⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx, Action<ж<http.Request>, ж<http.Response>> fn) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();

    ref var start = ref heap<time.Time>(time.Now(), out var Ꮡstart);
    var startʗ1 = start;
    defer([GoFunc("(*Request).request.func1")] () => {
        var evalᴛ1 = Ꮡr.finalURLTemplate();
        var evalᴛ2 = time.Since(startʗ1);
        metrics.RequestLatency.Observe(ctx, Ꮡr.Value.verb, evalᴛ1, evalᴛ2);
    }, ref ᒐ);

    if (r.err != nil) {
        klog.FromContext(ctx).V(4).Info("Error in request", errˢ, r.err);
        return r.err;
    }

    {
        var err = r.requestPreflightCheck(); if (err != nil) {
            return err;
        }
    }

    var client = r.c.Client;
    if (client == nil) {
        client = http.DefaultClient;
    }

    {
        var err = Ꮡr.tryThrottle(ctx); if (err != nil) {
            return err;
        }
    }

    if (r.timeout > 0) {
        context.CancelFunc cancel = default;
        (ctx, cancel) = context.WithTimeout(ctx, r.timeout);
        var cancelʗ1 = cancel;
        defer(() => cancelʗ1(), ref ᒐ);
    }

    var isErrRetryableFunc = [GoFunc("(*Request).request.func2")] (ж<http.Request> req, error err) => {
        if (req.Method != "GET"u8) {
            return false;
        }
        if (net.IsConnectionReset(err) || net.IsProbableEOF(err) || net.IsHTTP2ConnectionLost(err)) {
            return true;
        }
        return false;
    };

    var retry = r.retryFn(r.maxRetries);
    for (;;) {
        var errΔ1 = retry.Before(ctx, Ꮡr); if (errΔ1 != nil) {
            return retry.WrapPreviousError(errΔ1);
        }
        ref var err = ref heap<error>(out var Ꮡerr);
        (var req, err) = r.newHTTPRequest(ctx);
        if (err != nil) {
            return err;
        }
        (var resp, err) = client.Do(req);
        if (req.ContentLength >= 0 && !(req.Body != nil && req.ContentLength == 0)) {
            var evalᴛ3 = r.URL();
            metrics.RequestSize.Observe(ctx, r.verb, evalᴛ3.Host, (float64)req.ContentLength);
        }
        if (resp != nil && resp.StatusCode == http.StatusUnsupportedMediaType) {
            var evalᴛ4 = resp.Request.Header.Get("Content-Type");
            r.c.Ꮡcontent.UnsupportedMediaType(evalᴛ4);
        }
        retry.After(ctx, Ꮡr, resp, err);

        var isErrRetryableFuncʗ1 = isErrRetryableFunc;
        var reqʗ1 = req;
        var respʗ1 = resp;
        var retryʗ1 = retry;
        var done = func([GoFunc("(*Request).request.func3")] bool () => { GoFrame ᒐ = default; try {
            defer(readAndCloseResponseBody, respʗ1, ref ᒐ);

            [GoFunc("(*Request).request.func3.1")] void f(ж<http.Request> reqΔ1, ж<http.Response> respΔ1) {
                if (respΔ1 == nil) {
                    return;
                }
                fn(reqΔ1, respΔ1);
            }

            if (retryʗ1.IsNextRetry(ctx, Ꮡr, reqʗ1, respʗ1, Ꮡerr.ValueSlot, (isErrRetryableFuncʗ1 is {} fnᴛ1 ? new IsRetryableErrorFunc(fnᴛ1) : null))) {
                return false;
            }

            f(reqʗ1, respʗ1);
            return true;
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })();
        if (done) {
            return retry.WrapPreviousError(err);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial Result Do⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx) {
    ref var r = ref Ꮡr.DerefOrNull();

    var logger = klog.FromContext(ctx);
    if (r.body == nil) {
        logBody(logger, 2, "Request Body", r.bodyBytes);
    }

    ref var result = ref heap(new Result(), out var Ꮡresult);
    var err = Ꮡr.request(ctx, [GoFunc("(*Request).Do.func1")] (ж<http.Request> req, ж<http.Response> resp) => {
        Ꮡresult.Value = Ꮡr.Value.transformResponse(ctx, resp, req);
    });
    if (err != nil) {
        return new Result(err: err, logger: logger);
    }
    if (result.err == nil || len(result.body) > 0) {
        var evalᴛ1 = r.URL();
        metrics.ResponseSize.Observe(ctx, r.verb, evalᴛ1.Host, (float64)len(result.body));
    }
    return result;
}

internal static partial (slice<byte>, error) DoRaw⁔(/*this*/ ж<Request> Ꮡr, context.Context ctx) {
    ref var r = ref Ꮡr.DerefOrNull();

    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    if (r.body == nil) {
        logBody(logger, 2, "Request Body", r.bodyBytes);
    }

    ref var result = ref heap(new Result(), out var Ꮡresult);
    var loggerʗ1 = logger;
    var err = Ꮡr.request(ctx, [GoFunc("(*Request).DoRaw.func1")] (ж<http.Request> req, ж<http.Response> resp) => {
        (Ꮡresult.Value.body, Ꮡresult.Value.err) = io.ReadAll(resp.Body);
        logBody(loggerʗ1, 2, "Response Body", Ꮡresult.Value.body);
        if (resp.StatusCode < http.StatusOK || resp.StatusCode > http.StatusPartialContent) {
            Ꮡresult.Value.err = Ꮡr.Value.transformUnstructuredResponseError(resp, req, Ꮡresult.Value.body);
        }
    });
    if (err != nil) {
        return (default, err);
    }
    if (result.err == nil || len(result.body) > 0) {
        var evalᴛ1 = r.URL();
        metrics.ResponseSize.Observe(ctx, r.verb, evalᴛ1.Host, (float64)len(result.body));
    }
    return (result.body, result.err);
}

internal static partial Result transformResponse⁔(/*this*/ ref Request r, context.Context ctx, ж<http.Response> Ꮡresp, ж<http.Request> Ꮡreq) {
    ref var resp = ref Ꮡresp.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var logger = klog.FromContext(ctx);
    slice<byte> body = default;
    if (resp.Body != nil) {
        var (data, err) = io.ReadAll(resp.Body);
        switch (err.type()) {
        case null: {
            body = data;
            break;
        }
        case http2.StreamError: {
            logger.V(2).Info("Stream error when reading response body, may be caused by closed connection", errˢ, err);
            var streamErr = fmt.Errorf("stream error when reading response body, may be caused by closed connection. Please retry. Original error: %w"u8, err);
            return new Result(
                err: streamErr,
                logger: logger
            );
        }
        default: {
            logger.Error(err, "Unexpected error when reading response body");
            var unexpectedErr = fmt.Errorf("unexpected error when reading response body. Please retry. Original error: %w"u8, err);
            return new Result(
                err: unexpectedErr,
                logger: logger
            );
        }}

    }

    logBody(logger, 7, "Response Body", body);

    runtime.Decoder decoder = default;
    @string contentType = resp.Header.Get("Content-Type");
    if (len(contentType) == 0) {
        contentType = r.contentConfig.ContentType;
    }
    if (len(contentType) > 0) {
        error err = default;
        (var mediaType, var @params, err) = mime.ParseMediaType(contentType);
        if (err != nil) {
            return new Result(err: new errors.StatusErrorжerror(errors.NewInternalError(err)), logger: logger);
        }
        (decoder, err) = r.contentConfig.Negotiator.Decoder(mediaType, @params);
        if (err != nil) {
            switch (ᐧ) {
            case {} when resp.StatusCode == http.StatusSwitchingProtocols: {
                break;
            }
            case {} when resp.StatusCode < http.StatusOK || resp.StatusCode > http.StatusPartialContent: {
                return new Result(err: r.transformUnstructuredResponseError(Ꮡresp, Ꮡreq, body), logger: logger);
            }}

            var evalᴛ1 = handleWarnings(ctx, resp.Header, r.warningHandler);
            return new Result(
                body: body,
                contentType: contentType,
                statusCode: resp.StatusCode,
                warnings: evalᴛ1,
                logger: logger
            );
        }
    }

    switch (ᐧ) {
    case {} when resp.StatusCode == http.StatusSwitchingProtocols: {
        break;
    }
    case {} when resp.StatusCode < http.StatusOK || resp.StatusCode > http.StatusPartialContent: {
        var (retryAfter, _) = retryAfterSeconds(ref (Ꮡresp).DerefOrNull());
        var err = r.newUnstructuredResponseError(body, isTextResponse(ref (Ꮡresp).DerefOrNull()), resp.StatusCode, req.Method, retryAfter);
        var evalᴛ2 = handleWarnings(ctx, resp.Header, r.warningHandler);
        return new Result(
            body: body,
            contentType: contentType,
            statusCode: resp.StatusCode,
            decoder: decoder,
            err: err,
            warnings: evalᴛ2,
            logger: logger
        );
    }}

    var evalᴛ3 = handleWarnings(ctx, resp.Header, r.warningHandler);
    return new Result(
        body: body,
        contentType: contentType,
        statusCode: resp.StatusCode,
        decoder: decoder,
        warnings: evalᴛ3,
        logger: logger
    );
}

internal static @string truncateBody(logr.Logger logger, @string body) {
    nint max = 0;
    switch (ᐧ) {
    case {} when (bool)logger.V(10).Enabled(): {
        return body;
    }
    case {} when (bool)logger.V(9).Enabled(): {
        max = 10240;
        break;
    }
    case {} when (bool)logger.V(8).Enabled(): {
        max = 1024;
        break;
    }}

    if (len(body) <= max) {
        return body;
    }

    return body.slice(0, max) + fmt.Sprintf(" [truncated %d chars]"u8, len(body) - max);
}

internal static void logBody(logr.Logger logger, nint callDepth, @string prefix, slice<byte> body) {
    {
        var loggerV = logger.V(8); if (loggerV.Enabled()) {
            var loggerVΔ1 = loggerV.WithCallDepth(callDepth);
            if (bytes.IndexFunc(body, [GoFunc("logBody.func1")] (rune r) => r < 0x0a) != -1) {
                loggerVΔ1.Info(prefix, "body", truncateBody(logger, hex.Dump(body)));
            } else {
                loggerVΔ1.Info(prefix, "body", truncateBody(logger, (@string)body));
            }
        }
    }
}

internal static UntypedInt maxUnstructuredResponseTextBytes => 2048;

internal static error transformUnstructuredResponseError⁔(/*this*/ ref Request r, ж<http.Response> Ꮡresp, ж<http.Request> Ꮡreq, slice<byte> body) {
    ref var resp = ref Ꮡresp.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    if (body == nil && resp.Body != nil) {
        var (data, err) = io.ReadAll(new io.LimitedReaderжReader(Ꮡ(new io.LimitedReader(R: resp.Body, N: maxUnstructuredResponseTextBytes)))); if (err == nil) {
            body = data;
        }
    }
    var (retryAfter, _) = retryAfterSeconds(ref (Ꮡresp).DerefOrNull());
    return r.newUnstructuredResponseError(body, isTextResponse(ref (Ꮡresp).DerefOrNull()), resp.StatusCode, req.Method, retryAfter);
}

internal static error newUnstructuredResponseError⁔(/*this*/ ref Request r, slice<byte> body, bool isTextResponse, nint statusCode, @string method, nint retryAfter) {
    if (len(body) > maxUnstructuredResponseTextBytes) {
        body = body[..(int)(maxUnstructuredResponseTextBytes)];
    }

    @string message = "unknown";
    if (isTextResponse) {
        message = strings.TrimSpace((@string)body);
    }
    schema.GroupResource groupResource = default;
    if (len(r.resource) > 0) {
        groupResource.Group = r.contentConfig.GroupVersion.Group;
        groupResource.Resource = r.resource;
    }
    return new errors.StatusErrorжerror(errors.NewGenericServerResponse(
        statusCode,
        method,
        groupResource,
        r.resourceName,
        message,
        retryAfter,
        true));
}

internal static bool isTextResponse(ref http.Response resp) {
    @string contentType = resp.Header.Get("Content-Type");
    if (len(contentType) == 0) {
        return true;
    }
    var (media, _, err) = mime.ParseMediaType(contentType);
    if (err != nil) {
        return false;
    }
    return strings.HasPrefix(media, "text/");
}

internal static (nint, bool) retryAfterSeconds(ref http.Response resp) {
    @string h = resp.Header.Get("Retry-After"); if (len(h) > 0) {
        var (i, err) = strconv.Atoi(h); if (err == nil) {
            return (i, true);
        }
    }
    return (0, false);
}

partial struct Result {
    internal slice<byte> body;
    internal slice<net.WarningHeader> warnings;
    internal @string contentType;
    internal error err;
    internal nint statusCode;
    internal logr.Logger logger;
    internal runtime.Decoder decoder;
}

internal static (slice<byte>, error) Raw⁔(/*this*/ Result r) {
    return (r.body, r.err);
}

internal static (runtime.Object, error) Get⁔(/*this*/ Result r) {
    if (r.err != nil) {
        return (default, r.Error());
    }
    if (r.decoder == nil) {
        return (default, fmt.Errorf("serializer for %s doesn't exist"u8, r.contentType));
    }

    var (@out, _, err) = r.decoder.Decode(r.body, nil, default);
    if (err != nil) {
        return (default, err);
    }
    switch (@out.type()) {
    case ж<metav1.Status> t: {
        if (t.ΔStatus != metav1.StatusSuccess) {
            return (default, errors.FromObject(new metav1.StatusжObject(t)));
        }
        break;
    }}
    return (@out, default);
}

internal static Result StatusCode⁔(/*this*/ Result r, ж<nint> ᏑstatusCode) {
    ref var statusCode = ref ᏑstatusCode.DerefOrNull();

    statusCode = r.statusCode;
    return r;
}

internal static Result ContentType⁔(/*this*/ Result r, ж<@string> ᏑcontentType) {
    ref var contentType = ref ᏑcontentType.DerefOrNull();

    contentType = r.contentType;
    return r;
}

internal static error Into⁔(/*this*/ Result r, runtime.Object obj) {
    if (r.err != nil) {
        return r.Error();
    }
    if (r.decoder == nil) {
        return fmt.Errorf("serializer for %s doesn't exist"u8, r.contentType);
    }
    if (len(r.body) == 0) {
        return fmt.Errorf("0-length response with status code: %d and content type: %s"u8,
            r.statusCode, r.contentType);
    }

    var (@out, _, err) = r.decoder.Decode(r.body, nil, obj);
    if (err != nil || AreEqual(@out, obj)) {
        return err;
    }
    switch (@out.type()) {
    case ж<metav1.Status> t: {
        if (t.ΔStatus != metav1.StatusSuccess) {
            return errors.FromObject(new metav1.StatusжObject(t));
        }
        break;
    }}
    return default;
}

internal static Result WasCreated⁔(/*this*/ Result r, ж<bool> ᏑwasCreated) {
    ref var wasCreated = ref ᏑwasCreated.DerefOrNull();

    wasCreated = r.statusCode == http.StatusCreated;
    return r;
}

internal static error Error⁔(/*this*/ Result r) {
    if (r.err == nil || !errors.IsUnexpectedServerError(r.err) || len(r.body) == 0 || r.decoder == nil) {
        return r.err;
    }

    var (@out, _, err) = r.decoder.Decode(r.body, Ꮡ(new schema.GroupVersionKind(Version: "v1")), default);
    if (err != nil) {
        r.logger.V(5).Info("Body was not decodable (unable to check for Status)", errˢ, err);
        return r.err;
    }
    switch (@out.type()) {
    case ж<metav1.Status> t: {
        if (t.ΔStatus == metav1.StatusFailure) {
            return errors.FromObject(new metav1.StatusжObject(t));
        }
        break;
    }}
    return r.err;
}

internal static slice<net.WarningHeader> Warnings⁔(/*this*/ Result r) {
    return r.warnings;
}

public static readonly ж<slice<@string>> ᏑNameMayNotBe = new StaticBox<slice<@string>>([".", ".."]);
public static ref slice<@string> NameMayNotBe => ref ((StaticBox<slice<@string>>)ᏑNameMayNotBe).ValueSlot;

public static readonly ж<slice<@string>> ᏑNameMayNotContain = new StaticBox<slice<@string>>(["/", "%"]);
public static ref slice<@string> NameMayNotContain => ref ((StaticBox<slice<@string>>)ᏑNameMayNotContain).ValueSlot;

public static slice<@string> IsValidPathSegmentName(@string name) {
    foreach (var (_, illegalName) in range(NameMayNotBe)) {
        if (name == illegalName) {
            return slice<@string>([fmt.Sprintf(@"may not be '%s'"u8, illegalName)]);
        }
    }

    slice<@string> errors = default;
    foreach (var (_, illegalContent) in range(NameMayNotContain)) {
        if (strings.Contains(name, illegalContent)) {
            errors = append(errors, fmt.Sprintf(@"may not contain '%s'"u8, illegalContent));
        }
    }

    return errors;
}

public static slice<@string> IsValidPathSegmentPrefix(@string name) {
    slice<@string> errors = default;
    foreach (var (_, illegalContent) in range(NameMayNotContain)) {
        if (strings.Contains(name, illegalContent)) {
            errors = append(errors, fmt.Sprintf(@"may not contain '%s'"u8, illegalContent));
        }
    }

    return errors;
}

public static slice<@string> ValidatePathSegmentName(@string name, bool prefix) {
    if (prefix) {
        return IsValidPathSegmentPrefix(name);
    }
    return IsValidPathSegmentName(name);
}

} // end rest_package
