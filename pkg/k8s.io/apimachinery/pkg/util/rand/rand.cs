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

using rand = math.rand_package;
using sync = sync_package;
using time = time_package;
using math;

partial class rand_package {


partial struct rngᴛ1 /*dyn*/ {
    /*embed*/ public sync_package.Mutex Mutex;
    internal ж<rand.Rand> rand;
}
internal static readonly ж<rngᴛ1> Ꮡrng = new StaticBox<rngᴛ1>(new rngᴛ1(
    rand: rand.New(rand.NewSource(time.Now().UnixNano()))
));
internal static ref rngᴛ1 rng => ref ((StaticBox<rngᴛ1>)Ꮡrng).ValueSlot;

public static nint Int() { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);
    return rng.rand.Int();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static nint Intn(nint max) { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);
    return rng.rand.Intn(max);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static nint IntnRange(nint min, nint max) { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);
    return rng.rand.Intn(max - min) + min;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static int64 Int63nRange(int64 min, int64 max) { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);
    return rng.rand.Int63n(max - min) + min;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static void Seed(int64 seed) { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);

    rng.rand = rand.New(rand.NewSource(seed));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static slice<nint> Perm(nint n) { GoFrame ᒐ = default; try {
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);
    return rng.rand.Perm(n);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static readonly @string alphanums = "bcdfghjklmnpqrstvwxz2456789"u8;
internal static UntypedInt alphanumsIdxBits => 5;
internal static UntypedInt alphanumsIdxMask => /* 1<<alphanumsIdxBits - 1 */ 31;
internal static UntypedInt maxAlphanumsPerInt => /* 63 / alphanumsIdxBits */ 12;

public static @string String(nint n) { GoFrame ᒐ = default; try {
    var b = new slice<byte>(n);
    Ꮡrng.of(rngᴛ1.ᏑMutex).Lock();
    defer(Ꮡrng.of(rngᴛ1.ᏑMutex).Unlock, ref ᒐ);

    var randomInt63 = rng.rand.Int63();
    nint remaining = maxAlphanumsPerInt;
    for (nint i = 0; i < n; ) {
        if (remaining == 0) {
            (randomInt63, remaining) = (rng.rand.Int63(), maxAlphanumsPerInt);
        }
        nint idx = (nint)(randomInt63 & (int64)alphanumsIdxMask); if (idx < len(alphanums)) {
            b[i] = alphanums[idx];
            i++;
        }
        randomInt63 >>= (int)(alphanumsIdxBits);
        remaining--;
    }
    return (@string)b;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static @string SafeEncodeString(@string s) {
    var r = new slice<byte>(len(s));
    foreach (var (i, b) in range(slice<rune>(s))) {
        r[i] = alphanums[((nint)b % len(alphanums))];
    }
    return (@string)r;
}

} // end rand_package
