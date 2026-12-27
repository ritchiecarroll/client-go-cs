// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using math = math_package;

partial class http2_package {

public static WriteScheduler NewRandomWriteScheduler() {
    return new randomWriteSchedulerжWriteScheduler(Ꮡ(new randomWriteScheduler(sq: new map<uint32, ж<writeQueue>>())));
}

partial struct randomWriteScheduler {
    internal writeQueue zero;
    internal map<uint32, ж<writeQueue>> sq;
    internal writeQueuePool queuePool;
}

internal static void OpenStream⁔(/*this*/ ref randomWriteScheduler ws, uint32 streamID, OpenStreamOptions options) {
}

internal static void CloseStream⁔(/*this*/ ref randomWriteScheduler ws, uint32 streamID) {
    var (q, ok) = ws.sq[streamID, ꟷ];
    if (!ok) {
        return;
    }
    delete(ws.sq, streamID);
    ws.queuePool.put(q);
}

internal static void AdjustStream⁔(/*this*/ ref randomWriteScheduler ws, uint32 streamID, PriorityParam priority) {
}

internal static void Push⁔(/*this*/ ref randomWriteScheduler ws, FrameWriteRequest wr) {
    if (wr.isControl()) {
        ws.zero.push(wr);
        return;
    }
    var id = wr.StreamID();
    var (q, ok) = ws.sq[id, ꟷ];
    if (!ok) {
        q = ws.queuePool.get();
        ws.sq[id] = q;
    }
    q.push(wr);
}

internal static (FrameWriteRequest, bool) Pop⁔(/*this*/ ref randomWriteScheduler ws) {
    if (!ws.zero.empty()) {
        return (ws.zero.shift(), true);
    }
    foreach (var (streamID, q) in ws.sq) {
        var (wr, ok) = q.consume(math.MaxInt32); if (ok) {
            if (q.empty()) {
                delete(ws.sq, streamID);
                ws.queuePool.put(q);
            }
            return (wr, true);
        }
    }
    return (new FrameWriteRequest(), false);
}

} // end http2_package
