// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using errors = errors_package;
using io = io_package;
using sync = sync_package;

partial class http2_package {

partial struct pipe {
    internal sync.Mutex mu;
    internal sync.Cond c;
    internal pipeBuffer b;
    internal nint unread;
    internal error err;
    internal error breakErr;
    internal channel<EmptyStruct> donec;
    internal Action readFn;
}

partial interface pipeBuffer :
    io.Writer,
    io.Reader,
    io.ReadWriter
{
    nint Len();
}

internal static void setBuffer⁔(/*this*/ ж<pipe> Ꮡp, pipeBuffer b) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    if (p.err != nil || p.breakErr != nil) {
        return;
    }
    p.b = b;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static nint Len⁔(/*this*/ ж<pipe> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    if (p.b == nil) {
        return p.unread;
    }
    return p.b.Len();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static (nint n, error err) Read⁔(/*this*/ ж<pipe> Ꮡp, slice<byte> d) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    defer(Ꮡp.Ꮡmu.Unlock, ref ᒐ);
    if (p.c.L == nil) {
        p.c.L = new sync.MutexжLocker(Ꮡp.Ꮡmu);
    }
    for (;;) {
        if (p.breakErr != nil) {
            (n, err) = (0, p.breakErr); goto ᒐdone;
        }
        if (p.b != nil && p.b.Len() > 0) {
            (n, err) = p.b.Read(d); goto ᒐdone;
        }
        if (p.err != nil) {
            if (p.readFn != nil) {
                p.readFn();
                p.readFn = default;
            }
            p.b = default;
            (n, err) = (0, p.err); goto ᒐdone;
        }
        Ꮡp.Ꮡc.Wait();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static error errClosedPipeWrite = errors.New("write on closed buffer");
internal static error errUninitializedPipeWrite = errors.New("write on uninitialized buffer");

internal static (nint n, error err) Write⁔(/*this*/ ж<pipe> Ꮡp, slice<byte> d) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    defer(Ꮡp.Ꮡmu.Unlock, ref ᒐ);
    if (p.c.L == nil) {
        p.c.L = new sync.MutexжLocker(Ꮡp.Ꮡmu);
    }
    defer(Ꮡp.Ꮡc.Signal, ref ᒐ);
    if (p.err != nil || p.breakErr != nil) {
        (n, err) = (0, errClosedPipeWrite); goto ᒐdone;
    }
    if (p.b == nil) {
        (n, err) = (0, errUninitializedPipeWrite); goto ᒐdone;
    }
    (n, err) = p.b.Write(d);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static void CloseWithError⁔(/*this*/ ж<pipe> Ꮡp, error err) { Ꮡp.closeWithError(Ꮡp.Ꮡerr, err, default); }

internal static void BreakWithError⁔(/*this*/ ж<pipe> Ꮡp, error err) { Ꮡp.closeWithError(Ꮡp.ᏑbreakErr, err, default); }

internal static void closeWithErrorAndCode⁔(/*this*/ ж<pipe> Ꮡp, error err, Action fn) { Ꮡp.closeWithError(Ꮡp.Ꮡerr, err, fn); }

internal static void closeWithError⁔(/*this*/ ж<pipe> Ꮡp, ж<error> Ꮡdst, error err, Action fn) { GoFrame ᒐ = default; bool ᒐd1 = false; bool ᒐd2 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var dst = ref Ꮡdst.DerefOrNull();

    if (err == nil) {
        throw panic("err must be non-nil");
    }
    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    if (p.c.L == nil) {
        p.c.L = new sync.MutexжLocker(Ꮡp.Ꮡmu);
    }
    /* defer p.c.Signal() */ ᒐd2 = true;
    if (dst != nil) {
        return;
    }
    p.readFn = fn;
    if (Ꮡdst == Ꮡp.ᏑbreakErr) {
        if (p.b != nil) {
            var evalᴛ1 = p.b.Len();
            p.unread += evalᴛ1;
        }
        p.b = default;
    }
    dst = err;
    p.closeDoneLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd2) Ꮡp.Ꮡc.Signal(); if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void closeDoneLocked⁔(/*this*/ ref pipe p) {
    if (p.donec == nil) {
        return;
    }
    var selᴛ1 = p.donec;
    switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        break;
    }
    default: {
        close(p.donec);
        break;
    }}
}

internal static error Err⁔(/*this*/ ж<pipe> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    if (p.breakErr != nil) {
        return p.breakErr;
    }
    return p.err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ж<pipe> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    if (p.donec == nil) {
        p.donec = new channel<EmptyStruct>(0);
        if (p.err != nil || p.breakErr != nil) {
            p.closeDoneLocked();
        }
    }
    return p.donec.AsRecvOnly();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

} // end http2_package
