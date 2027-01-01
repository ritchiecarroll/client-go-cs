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

namespace go.k8s.io.apimachinery.pkg.util;

using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using http = net.http_package;
using strings = strings_package;
using time = time_package;
using net;
using ꓸꓸꓸStream = variadic<httpstream_package.Stream>;
using ꓸꓸꓸstring = variadic<@string>;

partial class httpstream_package {

public static readonly @string HeaderConnection = "Connection"u8;
public static readonly @string HeaderUpgrade = "Upgrade"u8;
public static readonly @string HeaderProtocolVersion = "X-Stream-Protocol-Version"u8;
public static readonly @string HeaderAcceptedProtocolVersions = "X-Accepted-Stream-Protocol-Versions"u8;

[GoDescriptorType(Self = typeof(Func<Stream, global::go.golib.RecvChanᴅ<EmptyStruct>, error>))] public delegate error NewStreamHandler(Stream stream, /*<-*/channel<EmptyStruct> replySent);

public static error NoOpNewStreamHandler(Stream stream, /*<-*/channel<EmptyStruct> replySent) { return default; }

partial interface Dialer {
    (Connection, @string, error) Dial(params ꓸꓸꓸstring protocolsʗp);
}

partial interface UpgradeRoundTripper :
    http.RoundTripper
{
    (Connection, error) NewConnection(ж<http.Response> resp);
}

partial interface ResponseUpgrader {
    Connection UpgradeResponse(http.ResponseWriter w, ж<http.Request> req, NewStreamHandler newStreamHandler);
}

partial interface Connection :
    io.Closer
{
    (Stream, error) CreateStream(http.Header headers);
    /*<-*/channel<bool> CloseChan();
    void SetIdleTimeout(time.Duration timeout);
    void RemoveStreams(params ꓸꓸꓸStream streamsʗp);
}

partial interface Stream :
    io.ReadWriteCloser
{
    error Reset();
    http.Header Headers();
    uint32 Identifier();
}

partial struct UpgradeFailureError {
    public error Cause;
}

internal static @string Error⁔(/*this*/ ref UpgradeFailureError u) {
    return fmt.Sprintf("unable to upgrade streaming request: %s"u8, u.Cause);
}

public static bool IsUpgradeFailure(error err) {
    if (err == nil) {
        return false;
    }
    ref var upgradeErr = ref heap<ж<UpgradeFailureError>>(out var ᏑupgradeErr);
    return errors.As(err, ᏑupgradeErr);
}

public static partial bool IsHTTPSProxyError(error err) {
    if (err == nil) {
        return false;
    }
    return strings.Contains(err.Error(), "proxy: unknown scheme: https");
}

public static bool IsUpgradeRequest(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var evalᴛ1 = http.CanonicalHeaderKey(HeaderConnection);
    foreach (var (_, h) in range(req.Header[evalᴛ1])) {
        if (strings.Contains(strings.ToLower(h), strings.ToLower(HeaderUpgrade))) {
            return true;
        }
    }
    return false;
}

internal static @string negotiateProtocol(slice<@string> clientProtocols, slice<@string> serverProtocols) {
    foreach (var i in range(len(clientProtocols))) {
        foreach (var j in range(len(serverProtocols))) {
            if (clientProtocols[i] == serverProtocols[j]) {
                return clientProtocols[i];
            }
        }
    }
    return "";
}

internal static slice<@string> commaSeparatedHeaderValues(slice<@string> header) {
    slice<@string> parsedClientProtocols = default;
    foreach (var i in range(len(header))) {
        foreach (var (_, clientProtocol) in range(strings.Split(header[i], ","))) {
            @string proto = strings.Trim(clientProtocol, " "); if (len(proto) > 0) {
                parsedClientProtocols = append(parsedClientProtocols, proto);
            }
        }
    }
    return parsedClientProtocols;
}

public static (@string, error) Handshake(ж<http.Request> Ꮡreq, http.ResponseWriter w, slice<@string> serverProtocols) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(serverProtocols) == 0) {
        throw panic(fmt.Errorf("unable to upgrade: serverProtocols is required"u8));
    }
    var evalᴛ1 = http.CanonicalHeaderKey(HeaderProtocolVersion);
    var (values, ok) = req.Header[evalᴛ1, ꟷ];
    if (!ok) {
        var err = fmt.Errorf("unable to upgrade: header %s does not exist in request with %d headers"u8, HeaderProtocolVersion, len(req.Header));
        http.Error(w, err.Error(), http.StatusBadRequest);
        return ("", err);
    }
    if (len(values) == 0) {
        var err = fmt.Errorf("unable to upgrade: header %s is empty"u8, HeaderProtocolVersion);
        http.Error(w, err.Error(), http.StatusBadRequest);
        return ("", err);
    }
    var clientProtocols = commaSeparatedHeaderValues(values);
    if (len(clientProtocols) == 0) {
        var err = fmt.Errorf("unable to upgrade: header %s contains %s, but no valid protocols"u8, HeaderProtocolVersion, values);
        http.Error(w, err.Error(), http.StatusBadRequest);
        return ("", err);
    }

    @string negotiatedProtocol = negotiateProtocol(clientProtocols, serverProtocols);
    if (len(negotiatedProtocol) == 0) {
        foreach (var i in range(len(serverProtocols))) {
            w.Header().Add(HeaderAcceptedProtocolVersions, serverProtocols[i]);
        }
        var err = fmt.Errorf("unable to upgrade: unable to negotiate protocol: client supports %v, server accepts %v"u8, clientProtocols, serverProtocols);
        http.Error(w, err.Error(), http.StatusForbidden);
        return ("", err);
    }

    w.Header().Add(HeaderProtocolVersion, negotiatedProtocol);
    return (negotiatedProtocol, default);
}

} // end httpstream_package
