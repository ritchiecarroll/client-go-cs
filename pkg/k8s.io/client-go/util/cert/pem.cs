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

namespace go.k8s.io.client_go.util;

using bytes = bytes_package;
using x509 = go.crypto.x509_package;
using pem = encoding.pem_package;
using errors = errors_package;
using encoding;
using go.crypto;
using io = io_package;
using ꓸꓸꓸжx509ꓸCertificate = variadic<ж<go.crypto.x509_package.Certificate>>;

partial class cert_package {

public static readonly @string CertificateBlockType = "CERTIFICATE"u8;
public static readonly @string CertificateRequestBlockType = "CERTIFICATE REQUEST"u8;

public static (slice<ж<x509.Certificate>>, error) ParseCertsPEM(slice<byte> pemCerts) {
    var ok = false;
    var certs = slice<ж<x509.Certificate>>([]);
    while (len(pemCerts) > 0) {
        ж<pem.Block> block = default;
        (block, pemCerts) = pem.Decode(pemCerts);
        if (block == nil) {
            break;
        }
        if (block.Type != CertificateBlockType || len(block.Headers) != 0) {
            continue;
        }

        var (cert, err) = x509.ParseCertificate(block.Bytes);
        if (err != nil) {
            return (certs, err);
        }

        certs = append(certs, cert);
        ok = true;
    }

    if (!ok) {
        return (certs, errors.New("data does not contain any valid RSA or ECDSA certificates"));
    }
    return (certs, default);
}

public static (slice<byte>, error) EncodeCertificates(params ꓸꓸꓸжx509ꓸCertificate certsʗp) {
    var certs = certsʗp.sslice();

    ref var b = ref heap<bytes.Buffer>(new bytes.Buffer(), out var Ꮡb);
    foreach (var (_, cert) in range(certs)) {
        var err = pem.Encode(new bytes_BufferжWriter(Ꮡb), Ꮡ(new pem.Block(Type: CertificateBlockType, Bytes: cert.Raw))); if (err != nil) {
            return (slice<byte>([]), err);
        }
    }
    return (b.Bytes(), default);
}

} // end cert_package
