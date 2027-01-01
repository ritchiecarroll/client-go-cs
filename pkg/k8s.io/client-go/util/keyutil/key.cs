/*
Copyright 2018 The Kubernetes Authors.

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

using crypto = crypto_package;
using ecdsa = go.crypto.ecdsa_package;
using elliptic = go.crypto.elliptic_package;
using cryptorand = go.crypto.rand_package;
using rsa = go.crypto.rsa_package;
using x509 = go.crypto.x509_package;
using pem = encoding.pem_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using encoding;
using fs = go.io.fs_package;
using go.crypto;
using io = io_package;
using path;

partial class keyutil_package {

public static readonly @string ECPrivateKeyBlockType = "EC PRIVATE KEY"u8;
public static readonly @string RSAPrivateKeyBlockType = "RSA PRIVATE KEY"u8;
public static readonly @string PrivateKeyBlockType = "PRIVATE KEY"u8;
public static readonly @string PublicKeyBlockType = "PUBLIC KEY"u8;

public static (slice<byte>, error) MakeEllipticPrivateKeyPEM() {
    var (privateKey, err) = ecdsa.GenerateKey(elliptic.P256(), cryptorand.Reader);
    if (err != nil) {
        return (default, err);
    }

    (var derBytes, err) = x509.MarshalECPrivateKey(privateKey);
    if (err != nil) {
        return (default, err);
    }

    var privateKeyPemBlock = Ꮡ(new pem.Block(
        Type: ECPrivateKeyBlockType,
        Bytes: derBytes
    ));
    return (pem.EncodeToMemory(privateKeyPemBlock), default);
}

public static error WriteKey(@string keyPath, slice<byte> data) {
    var err = os.MkdirAll(filepath.Dir(keyPath), (fs.FileMode)493); if (err != nil) {
        return err;
    }
    return os.WriteFile(keyPath, data, (fs.FileMode)384);
}

public static (slice<byte> data, bool wasGenerated, error err) LoadOrGenerateKeyFile(@string keyPath) {
    error err = default;

    (var loadedData, err) = os.ReadFile(keyPath);
    if (err == nil && verifyKeyData(loadedData)) {
        return (loadedData, false, err);
    }
    if (!os.IsNotExist(err)) {
        return (default, false, fmt.Errorf("error loading key from %s: %v"u8, keyPath, err));
    }

    (var generatedData, err) = MakeEllipticPrivateKeyPEM();
    if (err != nil) {
        return (default, false, fmt.Errorf("error generating key: %v"u8, err));
    }
    var errΔ1 = WriteKey(keyPath, generatedData); if (errΔ1 != nil) {
        return (default, false, fmt.Errorf("error writing key to %s: %v"u8, keyPath, errΔ1));
    }
    return (generatedData, true, default);
}

public static (slice<byte>, error) MarshalPrivateKeyToPEM(cryptoꓸPrivateKey privateKey) {
    switch (privateKey.type()) {
    case ж<ecdsa.PrivateKey> t: {
        var (derBytes, err) = x509.MarshalECPrivateKey(t);
        if (err != nil) {
            return (default, err);
        }
        var block = Ꮡ(new pem.Block(
            Type: ECPrivateKeyBlockType,
            Bytes: derBytes
        ));
        return (pem.EncodeToMemory(block), default);
    }
    case ж<rsa.PrivateKey> t: {
        var block = Ꮡ(new pem.Block(
            Type: RSAPrivateKeyBlockType,
            Bytes: x509.MarshalPKCS1PrivateKey(t)
        ));
        return (pem.EncodeToMemory(block), default);
    }
    default: {
        var t = privateKey;
        return (default, fmt.Errorf("private key is not a recognized type: %T"u8, privateKey));
    }}
}

public static (any, error) PrivateKeyFromFile(@string @file) {
    var (data, err) = os.ReadFile(@file);
    if (err != nil) {
        return (default, err);
    }
    (var key, err) = ParsePrivateKeyPEM(data);
    if (err != nil) {
        return (default, fmt.Errorf("error reading private key file %s: %v"u8, @file, err));
    }
    return (key, default);
}

public static (slice<any>, error) PublicKeysFromFile(@string @file) {
    var (data, err) = os.ReadFile(@file);
    if (err != nil) {
        return (default, err);
    }
    (var keys, err) = ParsePublicKeysPEM(data);
    if (err != nil) {
        return (default, fmt.Errorf("error reading public key file %s: %v"u8, @file, err));
    }
    return (keys, default);
}

internal static bool verifyKeyData(slice<byte> data) {
    if (len(data) == 0) {
        return false;
    }
    var (_, err) = ParsePrivateKeyPEM(data);
    return err == nil;
}

public static (any, error) ParsePrivateKeyPEM(slice<byte> keyData) {
    ж<pem.Block> privateKeyPemBlock = default;
    for (;;) {
        (privateKeyPemBlock, keyData) = pem.Decode(keyData);
        if (privateKeyPemBlock == nil) {
            break;
        }

        var exprᴛ1 = privateKeyPemBlock.Type;
        switch (ᐧ) {
        case {} when exprᴛ1 == ECPrivateKeyBlockType: {
            {
                var (key, err) = x509.ParseECPrivateKey(privateKeyPemBlock.Bytes); if (err == nil) {
                    return (key.OrTypedNil(), default);
                }
            }
            break;
        }
        case {} when exprᴛ1 == RSAPrivateKeyBlockType: {
            {
                var (key, err) = x509.ParsePKCS1PrivateKey(privateKeyPemBlock.Bytes); if (err == nil) {
                    return (key.OrTypedNil(), default);
                }
            }
            break;
        }
        case {} when exprᴛ1 == PrivateKeyBlockType: {
            {
                var (key, err) = x509.ParsePKCS8PrivateKey(privateKeyPemBlock.Bytes); if (err == nil) {
                    return (key, default);
                }
            }
            break;
        }}

    }

    return (default, fmt.Errorf("data does not contain a valid RSA or ECDSA private key"u8));
}

public static (slice<any>, error) ParsePublicKeysPEM(slice<byte> keyData) {
    ж<pem.Block> block = default;
    var keys = slice<any>([]);
    for (;;) {
        (block, keyData) = pem.Decode(keyData);
        if (block == nil) {
            break;
        }

        {
            var (privateKey, err) = parseRSAPrivateKey(block.Bytes); if (err == nil) {
                keys = append(keys, (any)(privateKey.ᏑPublicKey));
                continue;
            }
        }
        {
            var (publicKey, err) = parseRSAPublicKey(block.Bytes); if (err == nil) {
                keys = append(keys, (any)(publicKey.OrTypedNil()));
                continue;
            }
        }
        {
            var (privateKey, err) = parseECPrivateKey(block.Bytes); if (err == nil) {
                keys = append(keys, (any)(privateKey.ᏑPublicKey));
                continue;
            }
        }
        {
            var (publicKey, err) = parseECPublicKey(block.Bytes); if (err == nil) {
                keys = append(keys, (any)(publicKey.OrTypedNil()));
                continue;
            }
        }
    }

    if (len(keys) == 0) {
        return (default, fmt.Errorf("data does not contain any valid RSA or ECDSA public keys"u8));
    }
    return (keys, default);
}

internal static (ж<rsa.PublicKey>, error) parseRSAPublicKey(slice<byte> data) {
    error err = default;

    any parsedKey = default;
    (parsedKey, err) = x509.ParsePKIXPublicKey(data); if (err != nil) {
        var (cert, errΔ1) = x509.ParseCertificate(data); if (errΔ1 == nil) {
            parsedKey = cert.PublicKey;
        } else {
            return (default, errΔ1);
        }
    }

    ж<rsa.PublicKey> pubKey = default;
    bool ok = default;
    (pubKey, ok) = parsedKey._<ж<rsa.PublicKey>>(ᐧ); if (!ok) {
        return (default, fmt.Errorf("data doesn't contain valid RSA Public Key"u8));
    }

    return (pubKey, default);
}

internal static (ж<rsa.PrivateKey>, error) parseRSAPrivateKey(slice<byte> data) {
    error err = default;

    any parsedKey = default;
    (var parsedKeyᴛ1, err) = x509.ParsePKCS1PrivateKey(data);
    parsedKey = parsedKeyᴛ1.OrTypedNil(); if (err != nil) {
        (parsedKey, err) = x509.ParsePKCS8PrivateKey(data); if (err != nil) {
            return (default, err);
        }
    }

    ж<rsa.PrivateKey> privKey = default;
    bool ok = default;
    (privKey, ok) = parsedKey._<ж<rsa.PrivateKey>>(ᐧ); if (!ok) {
        return (default, fmt.Errorf("data doesn't contain valid RSA Private Key"u8));
    }

    return (privKey, default);
}

internal static (ж<ecdsa.PublicKey>, error) parseECPublicKey(slice<byte> data) {
    error err = default;

    any parsedKey = default;
    (parsedKey, err) = x509.ParsePKIXPublicKey(data); if (err != nil) {
        var (cert, errΔ1) = x509.ParseCertificate(data); if (errΔ1 == nil) {
            parsedKey = cert.PublicKey;
        } else {
            return (default, errΔ1);
        }
    }

    ж<ecdsa.PublicKey> pubKey = default;
    bool ok = default;
    (pubKey, ok) = parsedKey._<ж<ecdsa.PublicKey>>(ᐧ); if (!ok) {
        return (default, fmt.Errorf("data doesn't contain valid ECDSA Public Key"u8));
    }

    return (pubKey, default);
}

internal static (ж<ecdsa.PrivateKey>, error) parseECPrivateKey(slice<byte> data) {
    error err = default;

    any parsedKey = default;
    (var parsedKeyᴛ1, err) = x509.ParseECPrivateKey(data);
    parsedKey = parsedKeyᴛ1.OrTypedNil(); if (err != nil) {
        return (default, err);
    }

    ж<ecdsa.PrivateKey> privKey = default;
    bool ok = default;
    (privKey, ok) = parsedKey._<ж<ecdsa.PrivateKey>>(ᐧ); if (!ok) {
        return (default, fmt.Errorf("data doesn't contain valid ECDSA Private Key"u8));
    }

    return (privKey, default);
}

} // end keyutil_package
