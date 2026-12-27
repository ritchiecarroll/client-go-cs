// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using os = os_package;
using runtime = runtime_package;
using strconv = strconv_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using go.sync;

partial class http2_package {

public static readonly ж<bool> ᏑDebugGoroutines = new StaticBox<bool>(os.Getenv("DEBUG_HTTP2_GOROUTINES") == "1"u8);
public static ref bool DebugGoroutines => ref ((StaticBox<bool>)ᏑDebugGoroutines).ValueSlot;

internal static readonly ж<atomic.Bool> ᏑdisableDebugGoroutines = new StaticBox<atomic.Bool>(default(atomic.Bool));
internal static ref atomic.Bool disableDebugGoroutines => ref ((StaticBox<atomic.Bool>)ᏑdisableDebugGoroutines).ValueSlot;

partial struct goroutineLock /*num:uint64*/;

internal static goroutineLock newGoroutineLock() {
    if (!DebugGoroutines || ᏑdisableDebugGoroutines.Load()) {
        return 0;
    }
    return (goroutineLock)curGoroutineID();
}

internal static void check⁔(/*this*/ goroutineLock g) {
    if (!DebugGoroutines || ᏑdisableDebugGoroutines.Load()) {
        return;
    }
    if (curGoroutineID() != (uint64)g) {
        throw panic("running on the wrong goroutine");
    }
}

internal static void checkNotOn⁔(/*this*/ goroutineLock g) {
    if (!DebugGoroutines || ᏑdisableDebugGoroutines.Load()) {
        return;
    }
    if (curGoroutineID() == (uint64)g) {
        throw panic("running on the wrong goroutine");
    }
}

internal static slice<byte> goroutineSpace = slice<byte>("goroutine "u8);

internal static partial uint64 curGoroutineID() { GoFrame ᒐ = default; try {
    var bp = ᏑlittleBuf.Get()._<ж<slice<byte>>>();
    defer(ᏑlittleBuf.Put, bp.OrTypedNil(), ref ᒐ);
    var b = bp.ValueSlot;
    b = b.slice(0, runtime.Stack(b, false));
    b = bytes.TrimPrefix(b, goroutineSpace);
    nint i = bytes.IndexByte(b, (byte)' ');
    if (i < 0) {
        throw panic(fmt.Sprintf("No space found in %q"u8, b));
    }
    b = b.slice(0, i);
    var (n, err) = parseUintBytes(b, 10, 64);
    if (err != nil) {
        throw panic(fmt.Sprintf("Failed to parse goroutine ID out of %q: %v"u8, b, err));
    }
    return n;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

[GoLazy] partial class lazyᴛlittleBuf { internal static readonly ж<sync.Pool> ᏑlittleBuf = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func7")] () => {
        ref var buf = ref heap<slice<byte>>(new slice<byte>(64), out var Ꮡbuf);
        return Ꮡbuf;
    }
)); }
internal static ref sync.Pool littleBuf => ref ((StaticBox<sync.Pool>)ᏑlittleBuf).ValueSlot;

internal static (uint64 n, error err) parseUintBytes(slice<byte> s, nint @base, nint bitSize) {
    uint64 n = default;
    error err = default;

    uint64 cutoff = default, maxVal = default;

    if (bitSize == 0) {
        bitSize = (nint)strconv.IntSize;
    }

    var s0 = s;
    switch (ᐧ) {
    case {} when len(s) is < 1: {
        err = strconv.ErrSyntax;
        goto Error;
        break;
    }
    case {} when 2 <= @base && @base <= 36: {
        break;
    }
    case {} when @base is 0: {
        switch (ᐧ) {
        case {} when s[0] == (byte)'0' && len(s) > 1 && (s[1] == (byte)'x' || s[1] == (byte)'X'): {
            @base = 16;
            s = s[2..];
            if (len(s) < 1) {
                err = strconv.ErrSyntax;
                goto Error;
            }
            break;
        }
        case {} when s[0] is (byte)'0': {
            @base = 8;
            break;
        }
        default: {
            @base = 10;
            break;
        }}

        break;
    }
    default: {
        err = errors.New("invalid base "u8 + strconv.Itoa(@base));
        goto Error;
        break;
    }}

    n = 0;
    cutoff = cutoff64(@base);
    maxVal = ((uint64)1).Lsh((nuint)bitSize) - 1;

    for (nint i = 0; i < len(s); i++) {
        byte v = default;
        var d = s[i];
        switch (ᐧ) {
        case {} when (byte)'0' <= d && d <= (byte)'9': {
            v = (byte)(d - '0');
            break;
        }
        case {} when (byte)'a' <= d && d <= (byte)'z': {
            v = (byte)(d - 'a' + 10);
            break;
        }
        case {} when (byte)'A' <= d && d <= (byte)'Z': {
            v = (byte)(d - 'A' + 10);
            break;
        }
        default: {
            n = 0;
            err = strconv.ErrSyntax;
            goto Error;
            break;
        }}

        if ((nint)v >= @base) {
            n = 0;
            err = strconv.ErrSyntax;
            goto Error;
        }

        if (n >= cutoff) {
            n = 18446744073709551615UL;
            err = strconv.ErrRange;
            goto Error;
        }
        n *= (uint64)@base;

        var n1 = n + (uint64)v;
        if (n1 < n || n1 > maxVal) {
            n = 18446744073709551615UL;
            err = strconv.ErrRange;
            goto Error;
        }
        n = n1;
    }

    return (n, default);

Error:
    return (n, new strconv.NumErrorжerror(Ꮡ(new strconv.NumError(Func: "ParseUint", Num: ((@string)s0), Err: err))));
}

internal static uint64 cutoff64(nint @base) {
    if (@base < 2) {
        return 0;
    }
    return (18446744073709551615UL) / (uint64)@base + 1;
}

} // end http2_package
