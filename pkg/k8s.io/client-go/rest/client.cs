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

using fmt = fmt_package;
using mime = mime_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using os = os_package;
using strconv = strconv_package;
using strings = strings_package;
using atomic = global::go.sync.atomic_package;
using time = time_package;
using goautoneg = github.com.munnerz.goautoneg_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using clientfeatures = global::go.k8s.io.client_go.features_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using features = global::go.k8s.io.client_go.features_package;
using github.com.munnerz;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.util;
using global::go.net;
using global::go.sync;

partial class rest_package {

internal static readonly @string envBackoffBase = "KUBE_CLIENT_BACKOFF_BASE"u8;
internal static readonly @string envBackoffDuration = "KUBE_CLIENT_BACKOFF_DURATION"u8;

partial interface Interface {
    flowcontrol.RateLimiter GetRateLimiter();
    ж<Request> Verb(@string verb);
    ж<Request> Post();
    ж<Request> Put();
    ж<Request> Patch(types.PatchType pt);
    ж<Request> Get();
    ж<Request> Delete();
    schema.GroupVersion APIVersion();
}

partial struct ClientContentConfig {
    public @string AcceptContentTypes;
    public @string ContentType;
    public schema.GroupVersion GroupVersion;
    public runtime.ClientNegotiator Negotiator;
}

partial struct RESTClient {
    internal ж<url.URL> @base;
    internal @string versionedAPIPath;
    internal requestClientContentConfigProvider content;
    internal Func<BackoffManagerWithContext> createBackoffMgr;
    internal flowcontrol.RateLimiter rateLimiter;
    internal WarningHandlerWithContext warningHandler;
    public ж<http.Client> Client;
}

public static (ж<RESTClient>, error) NewRESTClient(ж<url.URL> ᏑbaseURL, @string versionedAPIPath, ClientContentConfig config, flowcontrol.RateLimiter rateLimiter, ж<http.Client> client) {
    ref var baseURL = ref ᏑbaseURL.DerefOrNull();

    metrics.EnsureRegistered();

    ref var @base = ref heap<url.URL>(baseURL, out var Ꮡbase);
    if (!strings.HasSuffix(@base.Path, "/")) {
        @base.Path += "/"u8;
    }
    @base.RawQuery = "";
    @base.Fragment = "";

    return (Ꮡ(new RESTClient(
        @base: Ꮡbase,
        versionedAPIPath: versionedAPIPath,
        content: new requestClientContentConfigProvider(@base: scrubCBORContentConfigIfDisabled(config)),
        createBackoffMgr: readExpBackoffConfig,
        rateLimiter: rateLimiter,
        Client: client
    )), default);
}

internal static ClientContentConfig scrubCBORContentConfigIfDisabled(ClientContentConfig content) {
    if (clientfeatures.FeatureGates().Enabled(clientfeatures.ClientsAllowCBOR)) {
        content.Negotiator = new clientNegotiatorWithCBORSequenceStreamDecoder(content.Negotiator);
        return content;
    }

    var (mediatype, _, err) = mime.ParseMediaType(content.ContentType); if (err == nil && mediatype == "application/cbor"u8) {
        content.ContentType = "application/json";
    }

    var clauses = goautoneg.ParseAccept(content.AcceptContentTypes);
    var scrubbed = false;
    foreach (var (i, clause) in range<goautoneg.Accept>(clauses)) {
        if (clause.Type == "application"u8 && clause.SubType == "cbor"u8) {
            scrubbed = true;
            clauses[i].SubType = "json";
        }
    }
    if (!scrubbed) {
        return content;
    }

    var parts = new slice<@string>(0, len(clauses));
    foreach (var (_, clause) in range<goautoneg.Accept>(clauses)) {
        var @params = clause.Params;
        if (clause.Q < 1D) {
            if (@params == nil) {
                @params = new map<@string, @string>(1);
            }
            @params["q"] = strconv.FormatFloat(clause.Q, (byte)'g', 3, 32);
        }
        parts = append(parts, mime.FormatMediaType(fmt.Sprintf("%s/%s"u8, clause.Type, clause.SubType), @params));
    }
    content.AcceptContentTypes = strings.Join(parts, ",");

    return content;
}

internal static flowcontrol.RateLimiter GetRateLimiter⁔(/*this*/ ж<RESTClient> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.rateLimiter;
}

internal static BackoffManagerWithContext readExpBackoffConfig() {
    @string backoffBase = os.Getenv(envBackoffBase);
    @string backoffDuration = os.Getenv(envBackoffDuration);

    var (backoffBaseInt, errBase) = strconv.ParseInt(backoffBase, 10, 64);
    var (backoffDurationInt, errDuration) = strconv.ParseInt(backoffDuration, 10, 64);
    if (errBase != nil || errDuration != nil) {
        return new NoBackoffжBackoffManagerWithContext(Ꮡ(new NoBackoff()));
    }
    return new URLBackoffжBackoffManagerWithContext(Ꮡ(new URLBackoff(
        Backoff: flowcontrol.NewBackOff(
            ((time.Duration)backoffBaseInt) * time.Second,
            ((time.Duration)backoffDurationInt) * time.Second)
    )));
}

internal static ж<Request> Verb⁔(/*this*/ ж<RESTClient> Ꮡc, @string verb) {
    return NewRequest(Ꮡc).Verb(verb);
}

internal static ж<Request> Post⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("POST");
}

internal static ж<Request> Put⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("PUT");
}

internal static ж<Request> Patch⁔(/*this*/ ж<RESTClient> Ꮡc, types.PatchType pt) {
    return Ꮡc.Verb("PATCH").SetHeader("Content-Type", (@string)pt);
}

internal static ж<Request> Get⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("GET");
}

internal static ж<Request> Delete⁔(/*this*/ ж<RESTClient> Ꮡc) {
    return Ꮡc.Verb("DELETE");
}

internal static schema.GroupVersion APIVersion⁔(/*this*/ ж<RESTClient> Ꮡc) {
    var (config, _) = Ꮡc.Ꮡcontent.GetClientContentConfig();
    return config.GroupVersion;
}

partial struct requestClientContentConfigProvider {
    internal ClientContentConfig @base;
    internal atomic.Bool sawUnsupportedMediaTypeForCBOR;
}

internal static partial (ClientContentConfig, bool) GetClientContentConfig⁔(/*this*/ ж<requestClientContentConfigProvider> Ꮡp) {
    ref var p = ref Ꮡp.DerefOrNull();

    var config = p.@base;

    var defaulted = config.ContentType == ""u8;
    if (defaulted) {
        config.ContentType = "application/json";
    }

    if (!clientfeatures.FeatureGates().Enabled(clientfeatures.ClientsAllowCBOR)) {
        return (config, defaulted);
    }

    if (defaulted && clientfeatures.FeatureGates().Enabled(clientfeatures.ClientsPreferCBOR)) {
        config.ContentType = "application/cbor";
    }

    var sawUnsupportedMediaTypeForCBOR = Ꮡp.ᏑsawUnsupportedMediaTypeForCBOR.Load(); if (!sawUnsupportedMediaTypeForCBOR) {
        return (config, defaulted);
    }

    var (mediaType, _, _) = mime.ParseMediaType(config.ContentType); if (mediaType != runtime.ContentTypeCBOR) {
        return (config, defaulted);
    }

    config.ContentType = runtime.ContentTypeJSON;
    return (config, defaulted);
}

internal static void UnsupportedMediaType⁔(/*this*/ ж<requestClientContentConfigProvider> Ꮡp, @string requestContentType) {
    if (!clientfeatures.FeatureGates().Enabled(clientfeatures.ClientsAllowCBOR)) {
        return;
    }

    (requestContentType, _, _) = mime.ParseMediaType(requestContentType);
    switch (ᐧ) {
    case {} when requestContentType == runtime.ContentTypeCBOR || requestContentType == ((@string)types.ApplyCBORPatchType): {
        Ꮡp.ᏑsawUnsupportedMediaTypeForCBOR.Store(true);
        break;
    }}

}

partial struct clientNegotiatorWithCBORSequenceStreamDecoder {
    internal runtime.ClientNegotiator negotiator;
}

internal static partial (runtime.Encoder, error) Encoder⁔(/*this*/ clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) {
    return n.negotiator.Encoder(contentType, @params);
}

internal static partial (runtime.Decoder, error) Decoder⁔(/*this*/ clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) {
    return n.negotiator.Decoder(contentType, @params);
}

internal static (runtime.Decoder, runtime.Serializer, runtime.Framer, error) StreamDecoder⁔(/*this*/ clientNegotiatorWithCBORSequenceStreamDecoder n, @string contentType, map<@string, @string> @params) {
    if (!clientfeatures.FeatureGates().Enabled(clientfeatures.ClientsAllowCBOR)) {
        return n.negotiator.StreamDecoder(contentType, @params);
    }

    switch (ᐧ) {
    case {} when contentType == runtime.ContentTypeCBORSequence: {
        return n.negotiator.StreamDecoder(runtime.ContentTypeCBOR, @params);
    }
    case {} when contentType == runtime.ContentTypeCBOR: {
        return (default, default, default, new runtime.NegotiateError(ContentType: contentType, Stream: true));
    }
    default: {
        return n.negotiator.StreamDecoder(contentType, @params);
    }}

}

} // end rest_package
