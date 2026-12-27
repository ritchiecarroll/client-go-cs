// Copyright 2023 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using fmt = fmt_package;
using math = math_package;

partial class http2_package {

partial struct roundRobinWriteScheduler {
    internal writeQueue control;
    internal map<uint32, ж<writeQueue>> streams;
    internal ж<writeQueue> head;
    internal writeQueuePool queuePool;
}

internal static WriteScheduler newRoundRobinWriteScheduler() {
    var ws = Ꮡ(new roundRobinWriteScheduler(
        streams: new map<uint32, ж<writeQueue>>()
    ));
    return new roundRobinWriteSchedulerжWriteScheduler(ws);
}

internal static void OpenStream⁔(/*this*/ ref roundRobinWriteScheduler ws, uint32 streamID, OpenStreamOptions options) {
    if (ws.streams[streamID] != nil) {
        throw panic(fmt.Errorf("stream %d already opened"u8, streamID));
    }
    var q = ws.queuePool.get();
    ws.streams[streamID] = q;
    if (ws.head == nil) {
        ws.head = q;
        q.next = q;
        q.prev = q;
    } else {
        q.prev = ws.head.prev;
        q.next = ws.head;
        q.prev.next = q;
        q.next.prev = q;
    }
}

internal static void CloseStream⁔(/*this*/ ref roundRobinWriteScheduler ws, uint32 streamID) {
    var q = ws.streams[streamID];
    if (q == nil) {
        return;
    }
    if (q.next == q) {
        ws.head = default;
    } else {
        q.prev.next = q.next;
        q.next.prev = q.prev;
        if (ws.head == q) {
            ws.head = q.next;
        }
    }
    delete(ws.streams, streamID);
    ws.queuePool.put(q);
}

internal static void AdjustStream⁔(/*this*/ ref roundRobinWriteScheduler ws, uint32 streamID, PriorityParam priority) { }

internal static void Push⁔(/*this*/ ref roundRobinWriteScheduler ws, FrameWriteRequest wr) {
    if (wr.isControl()) {
        ws.control.push(wr);
        return;
    }
    var evalᴛ1 = wr.StreamID();
    var q = ws.streams[evalᴛ1];
    if (q == nil) {
        if (wr.DataSize() > 0) {
            throw panic("add DATA on non-open stream");
        }
        ws.control.push(wr);
        return;
    }
    q.push(wr);
}

internal static (FrameWriteRequest, bool) Pop⁔(/*this*/ ref roundRobinWriteScheduler ws) {
    if (!ws.control.empty()) {
        return (ws.control.shift(), true);
    }
    if (ws.head == nil) {
        return (new FrameWriteRequest(), false);
    }
    var q = ws.head;
    for (;;) {
        var (wr, ok) = q.consume(math.MaxInt32); if (ok) {
            ws.head = q.next;
            return (wr, true);
        }
        q = q.next;
        if (q == ws.head) {
            break;
        }
    }
    return (new FrameWriteRequest(), false);
}

} // end http2_package
