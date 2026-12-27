// Copyright 2023 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using rand = crypto.rand_package;
using sha256 = crypto.sha256_package;
using base64 = encoding.base64_package;
using url = net.url_package;
using crypto;
using encoding;
using net;

partial class oauth2_package {

internal static readonly @string codeChallengeKey = "code_challenge"u8;
internal static readonly @string codeChallengeMethodKey = "code_challenge_method"u8;
internal static readonly @string codeVerifierKey = "code_verifier"u8;

public static @string GenerateVerifier() {
    var data = new slice<byte>(32);
    var (_, err) = rand.Read(data); if (err != nil) {
        throw panic(err);
    }
    return base64.RawURLEncoding.EncodeToString(data);
}

public static AuthCodeOption VerifierOption(@string verifier) {
    return new setParam(k: codeVerifierKey, v: verifier);
}

public static @string S256ChallengeFromVerifier(@string verifier) {
    var sha = sha256.Sum256(slice<byte>(verifier));
    return base64.RawURLEncoding.EncodeToString(sha[..]);
}

public static AuthCodeOption S256ChallengeOption(@string verifier) {
    return new challengeOption(
        challenge_method: "S256",
        challenge: S256ChallengeFromVerifier(verifier)
    );
}

partial struct challengeOption {
    internal @string challenge_method, challenge;
}

internal static void setValue⁔(/*this*/ challengeOption p, url.Values m) {
    m.Set(codeChallengeMethodKey, p.challenge_method);
    m.Set(codeChallengeKey, p.challenge);
}

} // end oauth2_package
