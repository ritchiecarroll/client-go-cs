// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using binary = encoding.binary_package;
using fnv = hash.fnv_package;
using os = os_package;
using encoding;
using fs = io.fs_package;
using hash;
using hash = hash_package;
using io;

partial class detrand_package {

public static void Disable() {
    randSeed = 0;
}

public static bool Bool() {
    return randSeed % 2 == 1;
}

public static nint Intn(nint n) {
    if (n <= 0) {
        throw panic("must be positive");
    }
    return (nint)(randSeed % (uint64)n);
}

internal static uint64 randSeed = binaryHash();

internal static uint64 binaryHash() { GoFrame ᒐ = default; try {
    var (s, err) = os.Executable();
    if (err != nil) {
        return 0;
    }
    (var f, err) = os.Open(s);
    if (err != nil) {
        return 0;
    }
    var fʗ1 = f;
    defer(() => fʗ1.Close(), ref ᒐ);

    const int64 numSamples = 8;
    array<byte> buf = new(64);
    var h = fnv.New64();
    (var fi, err) = f.Stat();
    if (err != nil) {
        return 0;
    }
    var evalᴛ1 = buf[..8];
    var evalᴛ2 = fi.Size();
    binary.LittleEndian.PutUint64(evalᴛ1, (uint64)evalᴛ2);
    h.Write(buf[..8]);
    for (var i = (int64)0; i < numSamples; i++) {
        var (_, errΔ1) = f.ReadAt(buf[..], i * fi.Size() / numSamples); if (errΔ1 != nil) {
            return 0;
        }
        h.Write(buf[..]);
    }
    return h.Sum64();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end detrand_package
