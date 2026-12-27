/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.transport;

using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using strings = strings_package;
using gwebsocket = github.com.gorilla.websocket_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilnet = global::go.k8s.io.apimachinery.pkg.util.net_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using transport = global::go.k8s.io.client_go.transport_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using wsstream = global::go.k8s.io.streaming.pkg.httpstream.wsstream_package;
using context = context_package;
using crypto;
using github.com.gorilla;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.streaming.pkg;
using global::go.k8s.io.streaming.pkg.httpstream;
using global::go.net;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using rest = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using websocket = github.com.gorilla.websocket_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class websocket_package {

internal static utilnet.TLSClientConfigHolder _ᴛ1ʗ = new RoundTripperжTLSClientConfigHolder(Ꮡ(new RoundTripper()));
internal static http.RoundTripper _ᴛ2ʗ = new RoundTripperжRoundTripper(Ꮡ(new RoundTripper()));

internal static ж<runtime.Scheme> statusScheme = runtime.NewScheme();
internal static serializer.CodecFactory statusCodecs = serializer.NewCodecFactory(statusScheme);

internal static void init() {
    statusScheme.AddUnversionedTypes(metav1.SchemeGroupVersion,
        new metav1.StatusжObject(Ꮡ(new metav1.Status())));
}

partial interface ConnectionHolder {
    nint DataBufferSize();
    ж<gwebsocket.Conn> Connection();
}

partial struct RoundTripper {
    public ж<tls.Config> TLSConfig;
    public Func<ж<http.Request>, (ж<url.URL>, error)> Proxier;
    public ж<gwebsocket.Conn> Conn;
}

internal static ж<gwebsocket.Conn> Connection⁔(/*this*/ ref RoundTripper rt) {
    return rt.Conn;
}

internal static nint DataBufferSize⁔(/*this*/ ref RoundTripper rt) {
    return 32 * 1024;
}

internal static ж<tls.Config> TLSClientConfig⁔(/*this*/ ref RoundTripper rt) {
    return rt.TLSConfig;
}

internal static (ж<http.Response> retResp, error retErr) RoundTrip⁔(/*this*/ ж<RoundTripper> Ꮡrt, ж<http.Request> Ꮡrequest) { ж<http.Response> retResp = default; error retErr = default; GoFrame ᒐ = default; try {
    ref var rt = ref Ꮡrt.DerefOrNull();
    ref var request = ref Ꮡrequest.DerefOrNull();

    defer([GoFunc("(*RoundTripper).RoundTrip.func1")] () => {
        if (Ꮡrequest.Value.Body != nil) {
            var errΔ1 = Ꮡrequest.Value.Body.Close();
            if (retErr == nil) {
                retErr = errΔ1;
            }
        }
    }, ref ᒐ);

    var protocolVersions = request.Header[wsstream.WebSocketProtocolHeader];
    delete(request.Header, wsstream.WebSocketProtocolHeader);

    var evalᴛ1 = rt.DataBufferSize();
    var evalᴛ2 = rt.DataBufferSize();
    ref var dialer = ref heap<gwebsocket.Dialer>(new gwebsocket.Dialer(
        Proxy: rt.Proxier,
        TLSClientConfig: rt.TLSConfig,
        Subprotocols: protocolVersions,
        ReadBufferSize: evalᴛ1 + 1024,
        WriteBufferSize: evalᴛ2 + 1024
    ), out var Ꮡdialer);
    var exprᴛ1 = request.URL.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "https"u8: {
        request.URL.Scheme = "wss";
        break;
    }
    case {} when exprᴛ1 == "http"u8: {
        request.URL.Scheme = "ws";
        break;
    }
    default: {
        (retResp, retErr) = (default, fmt.Errorf("unknown url scheme: %s"u8, request.URL.Scheme)); goto ᒐdone;
    }}

    var (wsConn, resp, err) = Ꮡdialer.DialContext(request.Context(), request.URL.String(), request.Header);
    if (err != nil) {
        if (errors.Is(err, gwebsocket.ErrBadHandshake)) {
            var cause = err;
            if (resp != nil && len(resp.Status) > 0) {
                deferᶠ(resp.Body.Close, ref ᒐ);
                cause = fmt.Errorf("%w (%s)"u8, err, resp.Status);
                @string responseError = "";
                var (responseErrorBytes, readErr) = io.ReadAll(io.LimitReader(resp.Body, 64 * 1024));
                if (readErr != nil) {
                    cause = fmt.Errorf("%w: unable to read error from server response"u8, cause);
                } else {
                    responseError = strings.TrimSpace((@string)responseErrorBytes);
                    if (len(responseError) > 0) {
                        var (obj, _, decodeErr) = statusCodecs.UniversalDecoder().Decode(responseErrorBytes, nil, new metav1.StatusжObject(Ꮡ(new metav1.Status()))); if (decodeErr == nil) {
                            var (status, ok) = obj._<ж<metav1.Status>>(ᐧ); if (ok) {
                                cause = new apierrors.StatusErrorжerror(Ꮡ(new apierrors.StatusError(ErrStatus: status.Value)));
                            }
                        } else {
                            cause = fmt.Errorf("%w: %s"u8, cause, responseError);
                        }
                    }
                }
            }
            (retResp, retErr) = (default, new httpstream_UpgradeFailureErrorжerror(Ꮡ(new httpstream.UpgradeFailureError(Cause: cause)))); goto ᒐdone;
        }
        (retResp, retErr) = (default, err); goto ᒐdone;
    }

    var foundProtocol = false;
    foreach (var (_, protocolVersion) in range(protocolVersions)) {
        if (protocolVersion == wsConn.Subprotocol()) {
            foundProtocol = true;
            break;
        }
    }
    if (!foundProtocol) {
        wsConn.Close();
        (retResp, retErr) = (default, new httpstream_UpgradeFailureErrorжerror(Ꮡ(new httpstream.UpgradeFailureError(Cause: fmt.Errorf("invalid protocol, expected one of %q, got %q"u8, protocolVersions, wsConn.Subprotocol()))))); goto ᒐdone;
    }

    rt.Conn = wsConn;

    (retResp, retErr) = (resp, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (retResp, retErr); }

public static (http.RoundTripper, ConnectionHolder, error) RoundTripperFor(ж<restclient.Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (transportCfg, err) = Ꮡconfig.TransportConfig();
    if (err != nil) {
        return (default, default, err);
    }
    (var tlsConfig, err) = transport.TLSConfigFor(transportCfg);
    if (err != nil) {
        return (default, default, err);
    }
    var proxy = config.Proxy;
    if (proxy == nil) {
        proxy = utilnet.NewProxierWithNoProxyCIDR(http.ProxyFromEnvironment);
    }

    var upgradeRoundTripper = Ꮡ(new RoundTripper(
        TLSConfig: tlsConfig,
        Proxier: proxy
    ));
    (var wrapper, err) = transport.HTTPWrappersForConfig(transportCfg, new RoundTripperжRoundTripper(upgradeRoundTripper));
    if (err != nil) {
        return (default, default, err);
    }
    return (wrapper, new RoundTripperжConnectionHolder(upgradeRoundTripper), default);
}

public static partial (ж<gwebsocket.Conn>, error) Negotiate(http.RoundTripper rt, ConnectionHolder connectionInfo, ж<http.Request> Ꮡreq, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.slice();
    ref var req = ref Ꮡreq.DerefOrNull();

    req.Header[wsstream.WebSocketProtocolHeader] = protocols;
    var (resp, err) = rt.RoundTrip(Ꮡreq);
    if (err != nil) {
        return (default, err);
    }
    err = resp.Body.Close();
    if (err != nil) {
        connectionInfo.Connection().Close();
        return (default, fmt.Errorf("error closing response body: %v"u8, err));
    }
    return (connectionInfo.Connection(), default);
}

} // end websocket_package
