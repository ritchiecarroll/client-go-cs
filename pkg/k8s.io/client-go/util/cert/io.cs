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

using x509 = go.crypto.x509_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using fs = go.io.fs_package;
using go.crypto;
using path;

partial class cert_package {

public static (bool, error) CanReadCertAndKey(@string certPath, @string keyPath) {
    var certReadable = canReadFile(certPath);
    var keyReadable = canReadFile(keyPath);

    if (certReadable == false && keyReadable == false) {
        return (false, default);
    }

    if (certReadable == false) {
        return (false, fmt.Errorf("error reading %s, certificate and key must be supplied as a pair"u8, certPath));
    }

    if (keyReadable == false) {
        return (false, fmt.Errorf("error reading %s, certificate and key must be supplied as a pair"u8, keyPath));
    }

    return (true, default);
}

internal static bool canReadFile(@string path) { GoFrame ᒐ = default; try {
    var (f, err) = os.Open(path);
    if (err != nil) {
        return false;
    }

    var fʗ1 = f;
    defer(() => fʗ1.Close(), ref ᒐ);

    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static error WriteCert(@string certPath, slice<byte> data) {
    var err = os.MkdirAll(filepath.Dir(certPath), (fs.FileMode)493); if (err != nil) {
        return err;
    }
    return os.WriteFile(certPath, data, (fs.FileMode)420);
}

public static (ж<x509.CertPool>, error) NewPool(@string filename) {
    var (pemBlock, err) = os.ReadFile(filename);
    if (err != nil) {
        return (default, err);
    }

    (var pool, err) = NewPoolFromBytes(pemBlock);
    if (err != nil) {
        return (default, fmt.Errorf("error creating pool from %s: %s"u8, filename, err));
    }
    return (pool, default);
}

public static (ж<x509.CertPool>, error) NewPoolFromBytes(slice<byte> pemBlock) {
    var (certs, err) = ParseCertsPEM(pemBlock);
    if (err != nil) {
        return (default, err);
    }
    var pool = x509.NewCertPool();
    foreach (var (_, cert) in range(certs)) {
        pool.AddCert(cert);
    }
    return (pool, default);
}

public static (slice<ж<x509.Certificate>>, error) CertsFromFile(@string @file) {
    var (pemBlock, err) = os.ReadFile(@file);
    if (err != nil) {
        return (default, err);
    }
    (var certs, err) = ParseCertsPEM(pemBlock);
    if (err != nil) {
        return (default, fmt.Errorf("error reading %s: %s"u8, @file, err));
    }
    return (certs, default);
}

} // end cert_package
