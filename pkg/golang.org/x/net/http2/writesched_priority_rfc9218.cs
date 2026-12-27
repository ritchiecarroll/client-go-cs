// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using fmt = fmt_package;
using math = math_package;

partial class http2_package {

partial struct streamMetadata {
    internal ж<writeQueue> location;
    internal PriorityParam priority;
}

partial struct priorityWriteSchedulerRFC9218_priorityUpdateBuf /*dyn*/ {
    internal uint32 streamID;
    internal PriorityParam priority;
}

partial struct priorityWriteSchedulerRFC9218 {
    internal writeQueue control;
    internal array<array<ж<writeQueue>>> heads = new(8, () => new(2));
    internal map<uint32, streamMetadata> streams;
    internal writeQueuePool queuePool;
    internal bool prioritizeIncremental;
    internal priorityWriteSchedulerRFC9218_priorityUpdateBuf priorityUpdateBuf;
}

internal static WriteScheduler newPriorityWriteSchedulerRFC9218() {
    var ws = Ꮡ(new priorityWriteSchedulerRFC9218(
        streams: new map<uint32, streamMetadata>()
    ));
    return new priorityWriteSchedulerRFC9218жWriteScheduler(ws);
}

internal static void OpenStream⁔(/*this*/ ref priorityWriteSchedulerRFC9218 ws, uint32 streamID, OpenStreamOptions opt) {
    if (ws.streams[streamID].location != nil) {
        throw panic(fmt.Errorf("stream %d already opened"u8, streamID));
    }
    if (streamID == ws.priorityUpdateBuf.streamID) {
        ws.priorityUpdateBuf.streamID = 0;
        opt.priority = ws.priorityUpdateBuf.priority;
    }
    var q = ws.queuePool.get();
    ws.streams[streamID] = new streamMetadata(
        location: q,
        priority: opt.priority
    );

    var (u, i) = (opt.priority.urgency, opt.priority.incremental);
    if (ws.heads[u][i] == nil) {
        ws.heads[u][i] = q;
        q.next = q;
        q.prev = q;
    } else {
        q.prev = ws.heads[u][i].prev;
        q.next = ws.heads[u][i];
        q.prev.next = q;
        q.next.prev = q;
    }
}

internal static void CloseStream⁔(/*this*/ ref priorityWriteSchedulerRFC9218 ws, uint32 streamID) {
    var metadata = ws.streams[streamID];
    var (q, u, i) = (metadata.location, metadata.priority.urgency, metadata.priority.incremental);
    if (q == nil) {
        return;
    }
    if (q.next == q) {
        ws.heads[u][i] = default;
    } else {
        q.prev.next = q.next;
        q.next.prev = q.prev;
        if (ws.heads[u][i] == q) {
            ws.heads[u][i] = q.next;
        }
    }
    delete(ws.streams, streamID);
    ws.queuePool.put(q);
}

internal static void AdjustStream⁔(/*this*/ ref priorityWriteSchedulerRFC9218 ws, uint32 streamID, PriorityParam priority) {
    var metadata = ws.streams[streamID];
    var (q, u, i) = (metadata.location, metadata.priority.urgency, metadata.priority.incremental);
    if (q == nil) {
        ws.priorityUpdateBuf.streamID = streamID;
        ws.priorityUpdateBuf.priority = priority;
        return;
    }

    if (q.next == q) {
        ws.heads[u][i] = default;
    } else {
        q.prev.next = q.next;
        q.next.prev = q.prev;
        if (ws.heads[u][i] == q) {
            ws.heads[u][i] = q.next;
        }
    }

    (u, i) = (priority.urgency, priority.incremental);
    if (ws.heads[u][i] == nil) {
        ws.heads[u][i] = q;
        q.next = q;
        q.prev = q;
    } else {
        q.prev = ws.heads[u][i].prev;
        q.next = ws.heads[u][i];
        q.prev.next = q;
        q.next.prev = q;
    }

    ws.streams[streamID] = new streamMetadata(
        location: q,
        priority: priority
    );
}

internal static void Push⁔(/*this*/ ref priorityWriteSchedulerRFC9218 ws, FrameWriteRequest wr) {
    if (wr.isControl()) {
        ws.control.push(wr);
        return;
    }
    var evalᴛ1 = wr.StreamID();
    var q = ws.streams[evalᴛ1].location;
    if (q == nil) {
        if (wr.DataSize() > 0) {
            throw panic("add DATA on non-open stream");
        }
        ws.control.push(wr);
        return;
    }
    q.push(wr);
}

internal static (FrameWriteRequest, bool) Pop⁔(/*this*/ ref priorityWriteSchedulerRFC9218 ws) {
    if (!ws.control.empty()) {
        return (ws.control.shift(), true);
    }

    ws.prioritizeIncremental = !ws.prioritizeIncremental;

    foreach (var u in range(len(ws.heads))) {
        foreach (var iᴛ1 in range(/* ws.heads[u] */ 2)) {
            var i = iᴛ1;
            if (ws.prioritizeIncremental) {
                i = (i + 1) % 2;
            }
            var q = ws.heads[u][i];
            if (q == nil) {
                continue;
            }
            for (;;) {
                var (wr, ok) = q.consume(math.MaxInt32); if (ok) {
                    if (i == 1) {
                        ws.heads[u][i] = q.next;
                    } else {
                        ws.heads[u][i] = q;
                    }
                    return (wr, true);
                }
                q = q.next;
                if (q == ws.heads[u][i]) {
                    break;
                }
            }
        }
    }
    return (new FrameWriteRequest(), false);
}

} // end http2_package
