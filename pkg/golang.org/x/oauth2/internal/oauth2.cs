// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.oauth2;

using rsa = crypto.rsa_package;
using x509 = crypto.x509_package;
using pem = encoding.pem_package;
using errors = errors_package;
using fmt = fmt_package;
using crypto;
using encoding;

partial class internal_package {

public static (ж<rsa.PrivateKey>, error) ParseKey(slice<byte> key) {
    var (block, _) = pem.Decode(key);
    if (block != nil) {
        key = block.Bytes;
    }
    var (parsedKey, err) = x509.ParsePKCS8PrivateKey(key);
    if (err != nil) {
        (var parsedKeyᴛ1, err) = x509.ParsePKCS1PrivateKey(key);
        parsedKey = parsedKeyᴛ1.OrTypedNil();
        if (err != nil) {
            return (default, fmt.Errorf("private key should be a PEM or plain PKCS1 or PKCS8; parse error: %v"u8, err));
        }
    }
    var (parsed, ok) = parsedKey._<ж<rsa.PrivateKey>>(ᐧ);
    if (!ok) {
        return (default, errors.New("private key is invalid"));
    }
    return (parsed, default);
}

} // end internal_package
