/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using tls = go.crypto.tls_package;
using x509 = go.crypto.x509_package;
using fmt = fmt_package;
using url = go.net.url_package;
using strings = strings_package;
using go.crypto;
using go.net;

partial class cert_package {

public static (slice<@string>, error) GetClientCANames(@string apiHost) {
    ref var acceptableCAs = ref heap<slice<@string>>(slice<@string>([]), out var ᏑacceptableCAs);
    var tlsConfig = Ꮡ(new tls.Config(
        InsecureSkipVerify: true,
        GetClientCertificate: [GoFunc("GetClientCANames.func1")] (ж<tls.CertificateRequestInfo> hello) => {
            ᏑacceptableCAs.ValueSlot = [];
            foreach (var (_, curr) in range(hello.AcceptableCAs)) {
                ᏑacceptableCAs.ValueSlot = append(ᏑacceptableCAs.ValueSlot, (@string)curr);
            }
            return (Ꮡ(new tls.Certificate()), default);
        }
    ));

    var (conn, err) = tls.Dial("tcp", apiHost, tlsConfig);
    if (err != nil) {
        return (default, err);
    }
    var errΔ1 = conn.Close(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    return (acceptableCAs, default);
}

public static (slice<@string>, error) GetClientCANamesForURL(@string kubeConfigURL) {
    var (apiserverURL, err) = url.Parse(kubeConfigURL);
    if (err != nil) {
        return (default, err);
    }
    return GetClientCANames(apiserverURL.Host);
}

public static (slice<ж<x509.Certificate>>, slice<slice<byte>>, error) GetServingCertificates(@string apiHost, @string serverName) {
    var tlsConfig = Ꮡ(new tls.Config(
        InsecureSkipVerify: true
    ));
    if (len(serverName) > 0) {
        tlsConfig.ServerName = serverName;
    }

    var (conn, err) = tls.Dial("tcp", apiHost, tlsConfig);
    if (err != nil) {
        return (default, default, err);
    }
    err = conn.Close(); if (err != nil) {
        return (default, default, fmt.Errorf("failed to close connection : %v"u8, err));
    }

    var peerCerts = conn.ConnectionState().PeerCertificates;
    var peerCertBytes = slice<slice<byte>>([]);
    foreach (var (_, a) in range(peerCerts)) {
        var (actualCert, errΔ1) = EncodeCertificates(a);
        if (errΔ1 != nil) {
            return (default, default, errΔ1);
        }
        peerCertBytes = append(peerCertBytes, slice<byte>(strings.TrimSpace((@string)actualCert)));
    }

    return (peerCerts, peerCertBytes, err);
}

public static (slice<ж<x509.Certificate>>, slice<slice<byte>>, error) GetServingCertificatesForURL(@string kubeConfigURL, @string serverName) {
    var (apiserverURL, err) = url.Parse(kubeConfigURL);
    if (err != nil) {
        return (default, default, err);
    }
    return GetServingCertificates(apiserverURL.Host, serverName);
}

} // end cert_package
