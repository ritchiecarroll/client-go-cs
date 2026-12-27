/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using bufio = bufio_package;
using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using log = log_package;
using net = global::go.net_package;
using http = global::go.net.http_package;
using httputil = global::go.net.http.httputil_package;
using url = global::go.net.url_package;
using os = os_package;
using strings = strings_package;
using time = time_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using utilnet = global::go.k8s.io.apimachinery.pkg.util.net_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using flowrate = github.com.mxk.go_flowrate.flowrate_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using github.com.go_logr;
using github.com.mxk.go_flowrate;
using global::go;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using global::go.net.http;
using logr = github.com.go_logr.logr_package;

partial class proxy_package {

partial interface UpgradeRequestRoundTripper :
    http.RoundTripper
{
    (ж<http.Request>, error) WrapRequest(ж<http.Request> _);
}

partial struct UpgradeAwareHandler {
    public bool UpgradeRequired;
    public ж<url.URL> Location;
    public bool AppendLocationPath;
    public http.RoundTripper Transport;
    public UpgradeRequestRoundTripper UpgradeTransport;
    public bool WrapTransport;
    public bool UseRequestLocation;
    public bool UseLocationHost;
    public time.Duration FlushInterval;
    public int64 MaxBytesPerSec;
    public ErrorResponder Responder;
    public bool RejectForwardingRedirects;
}

internal static time.Duration defaultFlushInterval => /* 200 * time.Millisecond */ 200000000;

partial interface ErrorResponder {
    void Error(http.ResponseWriter w, ж<http.Request> req, error err);
}

partial interface SimpleErrorResponder {
    void Error(error err);
}

public static ErrorResponder NewErrorResponder(SimpleErrorResponder r) {
    return new simpleResponder(r);
}

partial struct simpleResponder {
    internal SimpleErrorResponder responder;
}

internal static partial void Error⁔(/*this*/ simpleResponder r, http.ResponseWriter w, ж<http.Request> req, error err) {
    r.responder.Error(err);
}

partial struct upgradeRequestRoundTripper {
    /*embed*/ public global::go.net.http_package.RoundTripper RoundTripper;
    internal http.RoundTripper upgrader;
}

internal static UpgradeRequestRoundTripper _ᴛ2ʗ = new upgradeRequestRoundTripperжUpgradeRequestRoundTripper(Ꮡ(new upgradeRequestRoundTripper()));
internal static utilnet.RoundTripperWrapper _ᴛ3ʗ = new upgradeRequestRoundTripperжRoundTripperWrapper(Ꮡ(new upgradeRequestRoundTripper()));

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref upgradeRequestRoundTripper rt) {
    return rt.RoundTripper;
}

internal static partial (ж<http.Request>, error) WrapRequest⁔(/*this*/ ref upgradeRequestRoundTripper rt, ж<http.Request> req) {
    var (resp, err) = rt.upgrader.RoundTrip(req);
    if (err != nil) {
        return (default, err);
    }
    return (resp.Request, default);
}

partial struct onewayRoundTripper {
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ onewayRoundTripper _, ж<http.Request> req) {
    return (Ꮡ(new http.Response(
        Status: "200 OK",
        StatusCode: http.StatusOK,
        Body: io.NopCloser(new bytes_BufferжReader(Ꮡ(new bytes.Buffer()))),
        Request: req
    )), default);
}

public static http.RoundTripper MirrorRequest = new onewayRoundTripper();

public static UpgradeRequestRoundTripper NewUpgradeRequestRoundTripper(http.RoundTripper connection, http.RoundTripper request) {
    return new upgradeRequestRoundTripperжUpgradeRequestRoundTripper(Ꮡ(new upgradeRequestRoundTripper(
        RoundTripper: connection,
        upgrader: request
    )));
}

internal static ж<url.URL> normalizeLocation(ж<url.URL> Ꮡlocation) {
    ref var location = ref Ꮡlocation.DerefOrNull();

    var (normalized, _) = url.Parse(location.String());
    if (len(normalized.Scheme) == 0) {
        normalized.Scheme = "http";
    }
    return normalized;
}

public static ж<UpgradeAwareHandler> NewUpgradeAwareHandler(ж<url.URL> location, http.RoundTripper transport, bool wrapTransport, bool upgradeRequired, ErrorResponder responder) {
    return Ꮡ(new UpgradeAwareHandler(
        Location: normalizeLocation(location),
        Transport: transport,
        WrapTransport: wrapTransport,
        UpgradeRequired: upgradeRequired,
        FlushInterval: defaultFlushInterval,
        Responder: responder
    ));
}

internal static partial bool proxyRedirectsforRootPath(@string path, http.ResponseWriter w, ref http.Request req) {
    var redirect = false;
    @string method = req.Method;

    if (len(path) == 0 && (method == http.MethodGet || method == http.MethodHead)) {
        @string queryPart = default;
        if (len(req.URL.RawQuery) > 0) {
            queryPart = "?"u8 + req.URL.RawQuery;
        }
        w.Header().Set("Location", req.URL.Path + "/"u8 + queryPart);
        w.WriteHeader(http.StatusMovedPermanently);
        redirect = true;
    }
    return redirect;
}

internal static void ServeHTTP⁔(/*this*/ ж<UpgradeAwareHandler> Ꮡh, http.ResponseWriter w, ж<http.Request> Ꮡreq) {
    ref var h = ref Ꮡh.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    if (Ꮡh.tryUpgrade(w, Ꮡreq)) {
        return;
    }
    if (h.UpgradeRequired) {
        var evalᴛ1 = errors.NewBadRequest("Upgrade request required");
        h.Responder.Error(w, Ꮡreq, new errors.StatusErrorжerror(evalᴛ1));
        return;
    }

    ref var loc = ref heap<url.URL>(h.Location.Value, out var Ꮡloc);
    loc.RawQuery = req.URL.RawQuery;

    if (!strings.HasSuffix(loc.Path, "/") && strings.HasSuffix(req.URL.Path, "/")) {
        loc.Path += "/"u8;
    }

    var proxyRedirect = proxyRedirectsforRootPath(loc.Path, w, ref (Ꮡreq).DerefOrNull());
    if (proxyRedirect) {
        return;
    }

    if (h.Transport == nil || h.WrapTransport) {
        h.Transport = h.defaultProxyTransport(req.URL, h.Transport);
    }

    var newReq = req.WithContext(req.Context());
    newReq.Header = utilnet.CloneHeader(req.Header);
    if (!h.UseRequestLocation) {
        newReq.URL = Ꮡloc;
    }
    if (h.UseLocationHost) {
        newReq.Host = h.Location.Host;
    }

    var reverseProxyLocation = Ꮡ(new url.URL(Scheme: h.Location.Scheme, Host: h.Location.Host));
    if (h.AppendLocationPath) {
        reverseProxyLocation.Path = h.Location.Path;
    }

    var proxy = httputil.NewSingleHostReverseProxy(reverseProxyLocation);
    proxy.Transport = h.Transport;
    proxy.FlushInterval = h.FlushInterval;
    proxy.ErrorLog = log.New(new noSuppressPanicError(), "", log.LstdFlags);
    if (h.RejectForwardingRedirects) {
        var oldModifyResponse = proxy.ModifyResponse;
        var oldModifyResponseʗ1 = oldModifyResponse;
        proxy.ModifyResponse = [GoFunc("(*UpgradeAwareHandler).ServeHTTP.func1")] error (ж<http.Response> response) => {
            nint code = response.StatusCode;
            if (code >= 300 && code <= 399 && len(response.Header.Get("Location")) > 0) {
                response.Body.Close();
                @string msg = "the backend attempted to redirect this request, which is not permitted";
                var evalᴛ2 = http.StatusText(response.StatusCode);
                response.Value = new http.Response(
                    StatusCode: http.StatusBadGateway,
                    Status: fmt.Sprintf("%d %s"u8, response.StatusCode, evalᴛ2),
                    Body: io.NopCloser(new strings_ReaderжReader(strings.NewReader(msg))),
                    ContentLength: (int64)len(msg)
                );
            } else {
                if (oldModifyResponseʗ1 != nil) {
                    var err = oldModifyResponseʗ1(response); if (err != nil) {
                        return err;
                    }
                }
            }
            return default;
        };
    }
    if (h.Responder != nil) {
                proxy.ErrorHandler = Ꮡh.Value.Responder.Error;
    }
    proxy.ServeHTTP(w, newReq);
}

partial struct noSuppressPanicError {
}

internal static (nint n, error err) Write⁔(/*this*/ noSuppressPanicError _, slice<byte> p) {
    if (strings.Contains((@string)p, "suppressing panic")) {
        return (len(p), default);
    }
    return os.Stderr.Write(p);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object locationˢ = (@string)"location"u8;
internal static readonly object headersˢ = (@string)"headers"u8;
internal static readonly object statusCodeˢ = (@string)"statusCode"u8;
internal static readonly object lengthˢ = (@string)"length"u8;

internal static partial bool tryUpgrade⁔(/*this*/ ж<UpgradeAwareHandler> Ꮡh, http.ResponseWriter w, ж<http.Request> Ꮡreq) { GoFrame ᒐ = default; try {
    ref var h = ref Ꮡh.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    ref var logger = ref heap<logr.Logger>(klog.FromContext(req.Context()), out var Ꮡlogger);
    if (!httpstream.IsUpgradeRequest(Ꮡreq)) {
        logger.V(6).Info("Request was not an upgrade");
        return false;
    }

    net.Conn backendConn = default;
    slice<byte> rawResponse = default;
    error err = default;

    ref var location = ref heap<url.URL>(h.Location.Value, out var Ꮡlocation);
    if (h.UseRequestLocation) {
        location = req.URL.Value;
        location.Scheme = h.Location.Scheme;
        location.Host = h.Location.Host;
        if (h.AppendLocationPath) {
            location.Path = singleJoiningSlash(h.Location.Path, location.Path);
        }
    }

    var clone = utilnet.CloneRequest(Ꮡreq);
    utilnet.AppendForwardedForHeader(clone);
    logger.V(6).Info("Connecting to backend proxy (direct dial)", locationˢ, Ꮡlocation, headersˢ, clone.Header);
    if (h.UseLocationHost) {
        clone.Host = h.Location.Host;
    }
    clone.URL = Ꮡlocation;
    logger.V(6).Info("UpgradeAwareProxy: dialing for SPDY upgrade with headers", headersˢ, clone.Header);
    (backendConn, err) = h.DialForUpgrade(clone);
    if (err != nil) {
        logger.V(6).Info("Proxy connection error", errˢ, err);
        h.Responder.Error(w, Ꮡreq, err);
        return true;
    }
    deferᶠ(backendConn.Close, ref ᒐ);

    (var backendHTTPResponse, var headerBytes, err) = getResponse(io.MultiReader(new bytes_ReaderжReader(bytes.NewReader(rawResponse)), net_ConnᴠReader.ᐧFrom(backendConn)));
    if (err != nil) {
        logger.V(6).Info("Proxy connection error", errˢ, err);
        h.Responder.Error(w, Ꮡreq, err);
        return true;
    }
    if (len(headerBytes) > len(rawResponse)) {
        rawResponse = headerBytes;
    }

    if (backendHTTPResponse.StatusCode != http.StatusSwitchingProtocols && backendHTTPResponse.StatusCode < 400) {
        var errΔ1 = fmt.Errorf("invalid upgrade response: status code %d"u8, backendHTTPResponse.StatusCode);
        logger.Error(errΔ1, "Proxy upgrade error");
        h.Responder.Error(w, Ꮡreq, errΔ1);
        return true;
    }

    var (requestHijacker, ok) = w._<http.Hijacker>(ᐧ);
    if (!ok) {
        logger.Error(default, "Unable to hijack response writer", "type", fmt.Sprintf("%T"u8, w));
        var evalᴛ1 = fmt.Errorf("request connection cannot be hijacked: %T"u8, w);
        h.Responder.Error(w, Ꮡreq, evalᴛ1);
        return true;
    }
    (var requestHijackedConn, _, err) = requestHijacker.Hijack();
    if (err != nil) {
        logger.Error(err, "Unable to hijack response");
        var evalᴛ2 = fmt.Errorf("error hijacking connection: %v"u8, err);
        h.Responder.Error(w, Ꮡreq, evalᴛ2);
        return true;
    }
    deferᶠ(requestHijackedConn.Close, ref ᒐ);

    if (backendHTTPResponse.StatusCode != http.StatusSwitchingProtocols) {
        logger.V(6).Info("Proxy upgrade error", statusCodeˢ, backendHTTPResponse.StatusCode);
        var deadline = time.Now().Add((time.Duration)(10000000000L));
        backendConn.SetReadDeadline(deadline);
        requestHijackedConn.SetWriteDeadline(deadline);
        var errΔ2 = backendHTTPResponse.Write(net_ConnᴠWriter.ᐧFrom(requestHijackedConn));
        if (errΔ2 != nil && !strings.Contains(errΔ2.Error(), "use of closed network connection")) {
            logger.Error(errΔ2, "Error proxying data from backend to client");
        }
        return true;
    }

    if (len(rawResponse) > 0) {
        logger.V(6).Info("Writing to hijacked connection", lengthˢ, len(rawResponse));
        (_, err) = requestHijackedConn.Write(rawResponse); if (err != nil) {
            utilruntime.HandleErrorWithLogger(logger, err, "Error proxying response from backend to client");
        }
    }

    var writerComplete = new channel<EmptyStruct>(0);
    var readerComplete = new channel<EmptyStruct>(0);

    var backendConnʗ1 = backendConn;
    var loggerʗ1 = logger;
    var requestHijackedConnʗ1 = requestHijackedConn;
    var writerCompleteʗ1 = writerComplete;
    goǃ([GoFunc("(*UpgradeAwareHandler).tryUpgrade.func1")] () => {
        io.WriteCloser writer = default;
        if (Ꮡh.Value.MaxBytesPerSec > 0) {
            writer = new flowrate_WriterжWriteCloser(flowrate.NewWriter(net_ConnᴠWriter.ᐧFrom(backendConnʗ1), Ꮡh.Value.MaxBytesPerSec));
        } else {
            writer = net_ConnᴠWriteCloser.ᐧFrom(backendConnʗ1);
        }
        var (_, errΔ3) = io.Copy(writer, net_ConnᴠReader.ᐧFrom(requestHijackedConnʗ1));
        if (errΔ3 != nil && !strings.Contains(errΔ3.Error(), "use of closed network connection")) {
            loggerʗ1.Error(errΔ3, "Error proxying data from client to backend");
        }
        close(writerCompleteʗ1);
    });

    var backendConnʗ2 = backendConn;
    var loggerʗ2 = logger;
    var readerCompleteʗ1 = readerComplete;
    var requestHijackedConnʗ2 = requestHijackedConn;
    goǃ([GoFunc("(*UpgradeAwareHandler).tryUpgrade.func2")] () => {
        io.ReadCloser reader = default;
        if (Ꮡh.Value.MaxBytesPerSec > 0) {
            reader = new flowrate_ReaderжReadCloser(flowrate.NewReader(net_ConnᴠReader.ᐧFrom(backendConnʗ2), Ꮡh.Value.MaxBytesPerSec));
        } else {
            reader = net_ConnᴠReadCloser.ᐧFrom(backendConnʗ2);
        }
        var (_, errΔ4) = io.Copy(net_ConnᴠWriter.ᐧFrom(requestHijackedConnʗ2), reader);
        if (errΔ4 != nil && !strings.Contains(errΔ4.Error(), "use of closed network connection")) {
            loggerʗ2.Error(errΔ4, "Error proxying data from backend to client");
        }
        close(readerCompleteʗ1);
    });

    var writerCompleteᴛ1 = writerComplete;
    var readerCompleteᴛ1 = readerComplete;
    switch (select(ᐸꟷ(writerCompleteᴛ1, ꓸꓸꓸ), ᐸꟷ(readerCompleteᴛ1, ꓸꓸꓸ))) {
    case 0 when writerCompleteᴛ1.ꟷᐳ(out _): {
        break;
    }
    case 1 when readerCompleteᴛ1.ꟷᐳ(out _): {
        break;
    }}
    logger.V(6).Info("Disconnecting from backend proxy", locationˢ, Ꮡlocation, headersˢ, clone.Header);

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string singleJoiningSlash(@string a, @string b) {
    var aslash = strings.HasSuffix(a, "/");
    var bslash = strings.HasPrefix(b, "/");
    switch (ᐧ) {
    case {} when aslash && bslash: {
        return a + b[1..];
    }
    case {} when !aslash && !bslash: {
        return a + "/"u8 + b;
    }}

    return a + b;
}

internal static partial (net.Conn, error) DialForUpgrade⁔(/*this*/ ref UpgradeAwareHandler h, ж<http.Request> req) {
    if (h.UpgradeTransport == nil) {
        return dial(req, h.Transport);
    }
    var (updatedReq, err) = h.UpgradeTransport.WrapRequest(req);
    if (err != nil) {
        return (default, err);
    }
    return dial(updatedReq, h.UpgradeTransport);
}

internal static (ж<http.Response>, slice<byte>, error) getResponse(io.Reader r) {
    var rawResponse = bytes.NewBuffer(new slice<byte>(0, 256));
    var (resp, err) = http.ReadResponse(bufio.NewReader(io.TeeReader(r, new bytes_BufferжWriter(rawResponse))), nil);
    if (err != nil) {
        return (default, default, err);
    }
    return (resp, rawResponse.Bytes(), default);
}

internal static partial (net.Conn, error) dial(ж<http.Request> Ꮡreq, http.RoundTripper transport) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var (conn, err) = DialURL(req.Context(), req.URL, transport);
    if (err != nil) {
        return (default, fmt.Errorf("error dialing backend: %v"u8, err));
    }

    err = Ꮡreq.Write(net_ConnᴠWriter.ᐧFrom(conn)); if (err != nil) {
        conn.Close();
        return (default, fmt.Errorf("error sending request: %v"u8, err));
    }

    return (conn, err);
}

internal static http.RoundTripper defaultProxyTransport⁔(/*this*/ ref UpgradeAwareHandler h, ж<url.URL> Ꮡurl, http.RoundTripper internalTransport) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    ref var scheme = ref heap<@string>(urlΔ1.Scheme, out var Ꮡscheme);
    ref var host = ref heap<@string>(urlΔ1.Host, out var Ꮡhost);
    @string suffix = h.Location.Path;
    if (strings.HasSuffix(urlΔ1.Path, "/") && !strings.HasSuffix(suffix, "/")) {
        suffix += "/"u8;
    }
    ref var pathPrepend = ref heap<@string>(strings.TrimSuffix(urlΔ1.Path, suffix), out var ᏑpathPrepend);
    var rewritingTransport = Ꮡ(new Transport(
        Scheme: scheme,
        Host: host,
        PathPrepend: pathPrepend,
        RoundTripper: internalTransport
    ));
    return new corsRemovingTransportжRoundTripper(Ꮡ(new corsRemovingTransport(
        RoundTripper: new TransportжRoundTripper(rewritingTransport)
    )));
}

partial struct corsRemovingTransport {
    /*embed*/ public global::go.net.http_package.RoundTripper RoundTripper;
}

internal static utilnet.RoundTripperWrapper _ᴛ4ʗ = ((utilnet.RoundTripperWrapper)new corsRemovingTransportжRoundTripperWrapper(Ꮡ(new corsRemovingTransport())));

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref corsRemovingTransport rt, ж<http.Request> req) {
    var (resp, err) = rt.RoundTripper.RoundTrip(req);
    if (err != nil) {
        return (default, err);
    }
    removeCORSHeaders(ref (resp).DerefOrNull());
    return (resp, default);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref corsRemovingTransport rt) {
    return rt.RoundTripper;
}

internal static void removeCORSHeaders(ref http.Response resp) {
    resp.Header.Del("Access-Control-Allow-Credentials");
    resp.Header.Del("Access-Control-Allow-Headers");
    resp.Header.Del("Access-Control-Allow-Methods");
    resp.Header.Del("Access-Control-Allow-Origin");
}

} // end proxy_package
