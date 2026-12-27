// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using fmt = fmt_package;

partial class http2_package {

partial struct FrameWriteRequest {
    internal writeFramer write;
    internal ж<stream> stream;
    internal channel<error> done;
}

internal static uint32 StreamID⁔(/*this*/ FrameWriteRequest wr) {
    if (wr.stream == nil) {
        var (se, ok) = wr.write._<StreamError>(ᐧ); if (ok) {
            return se.StreamID;
        }
        return 0;
    }
    return wr.stream.id;
}

internal static bool isControl⁔(/*this*/ FrameWriteRequest wr) {
    return wr.stream == nil;
}

internal static nint DataSize⁔(/*this*/ FrameWriteRequest wr) {
    var (wd, ok) = wr.write._<ж<writeData>>(ᐧ); if (ok) {
        return len(wd.p);
    }
    return 0;
}

internal static (FrameWriteRequest, FrameWriteRequest, nint) Consume⁔(/*this*/ FrameWriteRequest wr, int32 n) {
    FrameWriteRequest empty = default;

    var (wd, ok) = wr.write._<ж<writeData>>(ᐧ);
    if (!ok || len(wd.p) == 0) {
        return (wr, empty, 1);
    }

    var allowed = wr.stream.Ꮡflow.available();
    if (n < allowed) {
        allowed = n;
    }
    if (wr.stream.sc.maxFrameSize < allowed) {
        allowed = wr.stream.sc.maxFrameSize;
    }
    if (allowed <= 0) {
        return (empty, empty, 0);
    }
    if (len(wd.p) > (nint)allowed) {
        wr.stream.Ꮡflow.take(allowed);
        var consumed = new FrameWriteRequest(
            stream: wr.stream,
            write: new writeDataжwriteFramer(Ꮡ(new writeData(
                streamID: wd.streamID,
                p: wd.p.slice(0, allowed),
                endStream: false
            ))),
            done: default
        );
        var rest = new FrameWriteRequest(
            stream: wr.stream,
            write: new writeDataжwriteFramer(Ꮡ(new writeData(
                streamID: wd.streamID,
                p: wd.p.slice(allowed),
                endStream: wd.endStream
            ))),
            done: wr.done
        );
        return (consumed, rest, 2);
    }

    wr.stream.Ꮡflow.take((int32)len(wd.p));
    return (wr, empty, 1);
}

internal static partial @string String⁔(/*this*/ FrameWriteRequest wr) {
    @string des = default;
    var (s, ok) = wr.write._<fmt.Stringer>(ᐧ); if (ok) {
        des = s.String();
    } else {
        des = fmt.Sprintf("%T"u8, wr.write);
    }
    return fmt.Sprintf("[FrameWriteRequest stream=%d, ch=%v, writer=%v]"u8, wr.StreamID(), wr.done != nil, des);
}

internal static void replyToWriter⁔(/*this*/ ref FrameWriteRequest wr, error err) {
    if (wr.done == nil) {
        return;
    }
    var selᴛ80 = wr.done.ᐸꟷ(err, ꓸꓸꓸ);
    switch (builtin.trySelect(selᴛ80)) {
    case 0: {
        break;
    }
    default: {
        throw panic(fmt.Sprintf("unbuffered done channel passed in for type %T"u8, wr.write));
        break;
    }}
    wr.write = default;
}

partial struct writeQueue {
    internal slice<FrameWriteRequest> currQueue;
    internal slice<FrameWriteRequest> nextQueue;
    internal nint currPos;
    internal ж<writeQueue> prev, next;
}

internal static bool empty⁔(/*this*/ ref writeQueue q) {
    return (len(q.currQueue) - q.currPos + len(q.nextQueue)) == 0;
}

internal static void push⁔(/*this*/ ref writeQueue q, FrameWriteRequest wr) {
    q.nextQueue = append(q.nextQueue, wr);
}

internal static FrameWriteRequest shift⁔(/*this*/ ref writeQueue q) {
    if (q.empty()) {
        throw panic("invalid use of queue");
    }
    if (q.currPos >= len(q.currQueue)) {
        (q.currQueue, q.currPos, q.nextQueue) = (q.nextQueue, 0, q.currQueue[..0]);
    }
    var wr = q.currQueue[q.currPos];
    q.currQueue[q.currPos] = new FrameWriteRequest();
    q.currPos++;
    return wr;
}

internal static ж<FrameWriteRequest> peek⁔(/*this*/ ref writeQueue q) {
    if (q.currPos < len(q.currQueue)) {
        return Ꮡ(q.currQueue, q.currPos);
    }
    if (len(q.nextQueue) > 0) {
        return Ꮡ(q.nextQueue, 0);
    }
    return default;
}

internal static (FrameWriteRequest, bool) consume⁔(/*this*/ ref writeQueue q, int32 n) {
    if (q.empty()) {
        return (new FrameWriteRequest(), false);
    }
    var (consumed, rest, numresult) = q.peek().Consume(n);
    switch (numresult) {
    case 0: {
        return (new FrameWriteRequest(), false);
    }
    case 1: {
        q.shift();
        break;
    }
    case 2: {
        q.peek().Value = rest;
        break;
    }}

    return (consumed, true);
}

partial struct writeQueuePool /*[]ж<writeQueue>*/;

internal static void put⁔(/*this*/ ref writeQueuePool p, ж<writeQueue> Ꮡq) {
    ref var q = ref Ꮡq.DerefOrNull();

    foreach (var i in range(len(q.currQueue))) {
        q.currQueue[i] = new FrameWriteRequest();
    }
    foreach (var i in range(len(q.nextQueue))) {
        q.nextQueue[i] = new FrameWriteRequest();
    }
    q.currQueue = q.currQueue[..0];
    q.nextQueue = q.nextQueue[..0];
    q.currPos = 0;
    p = append(p, Ꮡq);
}

internal static ж<writeQueue> get⁔(/*this*/ ref writeQueuePool p) {
    nint ln = len(p);
    if (ln == 0) {
        return @new<writeQueue>();
    }
    nint x = ln - 1;
    var q = (p)[x];
    (p)[x] = default;
    p = (p).slice(0, x);
    return q;
}

} // end http2_package
