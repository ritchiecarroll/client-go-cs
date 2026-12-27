/*
Copyright 2016 The Kubernetes Authors.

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

using cryptorand = go.crypto.rand_package;
using rsa = go.crypto.rsa_package;
using x509 = go.crypto.x509_package;
using pkix = go.crypto.x509.pkix_package;
using pem = encoding.pem_package;
using net = net_package;
using encoding;
using go.crypto;
using go.crypto.x509;
using go.math;
using io = io_package;

partial class cert_package {

public static (slice<byte> csr, error err) MakeCSR(any privateKey, ж<pkix.Name> Ꮡsubject, slice<@string> dnsSANs, slice<net.IP> ipSANs) {
    ref var subject = ref Ꮡsubject.DerefOrNull();

    var template = Ꮡ(new x509.CertificateRequest(
        Subject: subject,
        DNSNames: dnsSANs,
        IPAddresses: ipSANs
    ));

    return MakeCSRFromTemplate(privateKey, template);
}

public static (slice<byte>, error) MakeCSRFromTemplate(any privateKey, ж<x509.CertificateRequest> Ꮡtemplate) {
    ref var template = ref Ꮡtemplate.DerefOrNull();

    ref var t = ref heap<x509.CertificateRequest>(template, out var Ꮡt);
    t.SignatureAlgorithm = sigType(privateKey);

    var (csrDER, err) = x509.CreateCertificateRequest(cryptorand.Reader, Ꮡt, privateKey);
    if (err != nil) {
        return (default, err);
    }

    var csrPemBlock = Ꮡ(new pem.Block(
        Type: CertificateRequestBlockType,
        Bytes: csrDER
    ));

    return (pem.EncodeToMemory(csrPemBlock), default);
}

internal static x509.SignatureAlgorithm sigType(any privateKey) {
    var (privateKeyΔ1, ok) = privateKey._<ж<rsa.PrivateKey>>(ᐧ); if (ok) {
        nint keySize = privateKeyΔ1.N.BitLen();
        switch (ᐧ) {
        case {} when keySize is >= 4096: {
            return x509.SHA512WithRSA;
        }
        case {} when keySize is >= 3072: {
            return x509.SHA384WithRSA;
        }
        default: {
            return x509.SHA256WithRSA;
        }}

    }
    return x509.UnknownSignatureAlgorithm;
}

} // end cert_package
