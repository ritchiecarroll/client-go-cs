// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using fmt = fmt_package;
using math = math_package;
using sort = sort_package;

partial class http2_package {

internal static UntypedInt priorityDefaultWeightRFC7540 => 15;

public static WriteScheduler NewPriorityWriteScheduler(ж<PriorityWriteSchedulerConfig> cfg) {
    return newPriorityWriteSchedulerRFC7540(cfg);
}

internal static WriteScheduler newPriorityWriteSchedulerRFC7540(ж<PriorityWriteSchedulerConfig> Ꮡcfg) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    if (Ꮡcfg == nil) {
        Ꮡcfg = Ꮡ(new PriorityWriteSchedulerConfig(
            MaxClosedNodesInTree: 10,
            MaxIdleNodesInTree: 10,
            ThrottleOutOfOrderWrites: false
        )); cfg = ref Ꮡcfg.DerefOrNull();
    }

    var ws = Ꮡ(new priorityWriteSchedulerRFC7540(
        nodes: new map<uint32, ж<priorityNodeRFC7540>>(),
        maxClosedNodesInTree: cfg.MaxClosedNodesInTree,
        maxIdleNodesInTree: cfg.MaxIdleNodesInTree,
        enableWriteThrottle: cfg.ThrottleOutOfOrderWrites
    ));
    ws.nodes[0] = ws.Ꮡroot;
    if (cfg.ThrottleOutOfOrderWrites) {
        ws.writeThrottleLimit = 1024;
    } else {
        ws.writeThrottleLimit = math.MaxInt32;
    }
    return new priorityWriteSchedulerRFC7540жWriteScheduler(ws);
}

partial struct priorityNodeStateRFC7540 /*num:nint*/;

internal static priorityNodeStateRFC7540 priorityNodeOpenRFC7540 => /* iota */ 0;
internal static priorityNodeStateRFC7540 priorityNodeClosedRFC7540 => 1;
internal static priorityNodeStateRFC7540 priorityNodeIdleRFC7540 => 2;

partial struct priorityNodeRFC7540 {
    internal writeQueue q;
    internal uint32 id;
    internal uint8 weight;
    internal priorityNodeStateRFC7540 state;
    internal int64 bytes;
    internal int64 subtreeBytes;
    internal ж<priorityNodeRFC7540> parent;
    internal ж<priorityNodeRFC7540> kids;
    internal ж<priorityNodeRFC7540> prev, next;
}

internal static void setParent⁔(/*this*/ ж<priorityNodeRFC7540> Ꮡn, ж<priorityNodeRFC7540> Ꮡparent) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var parent = ref Ꮡparent.DerefOrNull();

    if (Ꮡn == Ꮡparent) {
        throw panic("setParent to self");
    }
    if (n.parent == Ꮡparent) {
        return;
    }
    var parentΔ1 = n.parent; if (parentΔ1 != nil) {
        if (n.prev == nil) {
            parentΔ1.kids = n.next;
        } else {
            n.prev.next = n.next;
        }
        if (n.next != nil) {
            n.next.prev = n.prev;
        }
    }
    n.parent = Ꮡparent;
    if (Ꮡparent == nil) {
        n.next = default;
        n.prev = default;
    } else {
        n.next = parent.kids;
        n.prev = default;
        if (n.next != nil) {
            n.next.prev = Ꮡn;
        }
        parent.kids = Ꮡn;
    }
}

internal static void addBytes⁔(/*this*/ ж<priorityNodeRFC7540> Ꮡn, int64 b) {
    ref var n = ref Ꮡn.DerefOrNull();

    n.bytes += b;
    for (; Ꮡn != nil; Ꮡn = n.parent, n = ref Ꮡn.DerefOrNull()) {
        n.subtreeBytes += b;
    }
}

internal static bool walkReadyInOrder⁔(/*this*/ ж<priorityNodeRFC7540> Ꮡn, bool openParent, ж<slice<ж<priorityNodeRFC7540>>> Ꮡtmp, Func<ж<priorityNodeRFC7540>, bool, bool> f) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var tmp = ref Ꮡtmp.DerefOrNull();

    if (!n.q.empty() && f(Ꮡn, openParent)) {
        return true;
    }
    if (n.kids == nil) {
        return false;
    }

    if (n.id != 0) {
        openParent = openParent || (n.state == priorityNodeOpenRFC7540);
    }

    var w = n.kids.weight;
    var needSort = false;
    for (var k = n.kids.next; k != nil; k = k.next) {
        if (k.weight != w) {
            needSort = true;
            break;
        }
    }
    if (!needSort) {
        for (var k = n.kids; k != nil; k = k.next) {
            if (k.walkReadyInOrder(openParent, Ꮡtmp, f)) {
                return true;
            }
        }
        return false;
    }

    tmp = (tmp)[..0];
    while (n.kids != nil) {
        tmp = append(tmp, n.kids);
        n.kids.setParent(nil);
    }
    sort.Sort((sortPriorityNodeSiblingsRFC7540)(tmp));
    for (nint i = len(tmp) - 1; i >= 0; i--) {
        (tmp)[i].setParent(Ꮡn);
    }
    for (var k = n.kids; k != nil; k = k.next) {
        if (k.walkReadyInOrder(openParent, Ꮡtmp, f)) {
            return true;
        }
    }
    return false;
}

partial struct sortPriorityNodeSiblingsRFC7540 /*[]ж<priorityNodeRFC7540>*/;

internal static nint Len⁔(/*this*/ sortPriorityNodeSiblingsRFC7540 z) { return len(z); }
internal static void Swap⁔(/*this*/ sortPriorityNodeSiblingsRFC7540 z, nint i, nint k) { (z[i], z[k]) = (z[k], z[i]); }
internal static bool Less⁔(/*this*/ sortPriorityNodeSiblingsRFC7540 z, nint i, nint k) {
    var (wi, bi) = ((float64)z[i].weight + 1D, (float64)z[i].subtreeBytes);
    var (wk, bk) = ((float64)z[k].weight + 1D, (float64)z[k].subtreeBytes);
    if (bi == 0D && bk == 0D) {
        return wi >= wk;
    }
    if (bk == 0D) {
        return false;
    }
    return bi / bk <= wi / wk;
}

partial struct priorityWriteSchedulerRFC7540 {
    internal priorityNodeRFC7540 root;
    internal map<uint32, ж<priorityNodeRFC7540>> nodes;
    internal uint32 maxID;
    internal slice<ж<priorityNodeRFC7540>> closedNodes, idleNodes;
    internal nint maxClosedNodesInTree;
    internal nint maxIdleNodesInTree;
    internal int32 writeThrottleLimit;
    internal bool enableWriteThrottle;
    internal slice<ж<priorityNodeRFC7540>> tmp;
    internal writeQueuePool queuePool;
}

internal static void OpenStream⁔(/*this*/ ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID, OpenStreamOptions options) {
    ref var ws = ref Ꮡws.DerefOrNull();

    var curr = ws.nodes[streamID]; if (curr != nil) {
        if (curr.state != priorityNodeIdleRFC7540) {
            throw panic(fmt.Sprintf("stream %d already opened"u8, streamID));
        }
        curr.state = priorityNodeOpenRFC7540;
        return;
    }

    var parent = ws.nodes[options.PusherID];
    if (parent == nil) {
        parent = Ꮡws.Ꮡroot;
    }
    var n = Ꮡ(new priorityNodeRFC7540(
        q: ws.queuePool.get().Value,
        id: streamID,
        weight: priorityDefaultWeightRFC7540,
        state: priorityNodeOpenRFC7540
    ));
    n.setParent(parent);
    ws.nodes[streamID] = n;
    if (streamID > ws.maxID) {
        ws.maxID = streamID;
    }
}

internal static void CloseStream⁔(/*this*/ ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID) {
    ref var ws = ref Ꮡws.DerefOrNull();

    if (streamID == 0) {
        throw panic("violation of WriteScheduler interface: cannot close stream 0");
    }
    if (ws.nodes[streamID] == nil) {
        throw panic(fmt.Sprintf("violation of WriteScheduler interface: unknown stream %d"u8, streamID));
    }
    if (ws.nodes[streamID].state != priorityNodeOpenRFC7540) {
        throw panic(fmt.Sprintf("violation of WriteScheduler interface: stream %d already closed"u8, streamID));
    }

    var n = ws.nodes[streamID];
    n.state = priorityNodeClosedRFC7540;
    n.addBytes(-n.bytes);

    ref var q = ref heap<writeQueue>(n.q, out var Ꮡq);
    ws.queuePool.put(Ꮡq);
    if (ws.maxClosedNodesInTree > 0) {
        ws.addClosedOrIdleNode(Ꮡws.ᏑclosedNodes, ws.maxClosedNodesInTree, n);
    } else {
        ws.removeNode(n);
    }
}

internal static void AdjustStream⁔(/*this*/ ж<priorityWriteSchedulerRFC7540> Ꮡws, uint32 streamID, PriorityParam priority) {
    ref var ws = ref Ꮡws.DerefOrNull();

    if (streamID == 0) {
        throw panic("adjustPriority on root");
    }

    var n = ws.nodes[streamID];
    if (n == nil) {
        if (streamID <= ws.maxID || ws.maxIdleNodesInTree == 0) {
            return;
        }
        ws.maxID = streamID;
        n = Ꮡ(new priorityNodeRFC7540(
            q: ws.queuePool.get().Value,
            id: streamID,
            weight: priorityDefaultWeightRFC7540,
            state: priorityNodeIdleRFC7540
        ));
        n.setParent(Ꮡws.Ꮡroot);
        ws.nodes[streamID] = n;
        ws.addClosedOrIdleNode(Ꮡws.ᏑidleNodes, ws.maxIdleNodesInTree, n);
    }

    var parent = ws.nodes[priority.StreamDep];
    if (parent == nil) {
        n.setParent(Ꮡws.Ꮡroot);
        n.weight = priorityDefaultWeightRFC7540;
        return;
    }

    if (n == parent) {
        return;
    }

    for (var x = parent.parent; x != nil; x = x.parent) {
        if (x == n) {
            parent.setParent(n.parent);
            break;
        }
    }

    if (priority.Exclusive) {
        var k = parent.kids;
        while (k != nil) {
            var next = k.next;
            if (k != n) {
                k.setParent(n);
            }
            k = next;
        }
    }

    n.setParent(parent);
    n.weight = priority.Weight;
}

internal static void Push⁔(/*this*/ ж<priorityWriteSchedulerRFC7540> Ꮡws, FrameWriteRequest wr) {
    ref var ws = ref Ꮡws.DerefOrNull();

    ж<priorityNodeRFC7540> n = default;
    if (wr.isControl()) {
        n = Ꮡws.Ꮡroot;
    } else {
        var id = wr.StreamID();
        n = ws.nodes[id];
        if (n == nil) {
            if (wr.DataSize() > 0) {
                throw panic("add DATA on non-open stream");
            }
            n = Ꮡws.Ꮡroot;
        }
    }
    n.Ꮡq.push(wr);
}

internal static (FrameWriteRequest wr, bool ok) Pop⁔(/*this*/ ж<priorityWriteSchedulerRFC7540> Ꮡws) {
    FrameWriteRequest wr = default;
    bool ok = default;

    Ꮡws.Ꮡroot.walkReadyInOrder(false, Ꮡws.Ꮡtmp, [GoFunc("(*priorityWriteSchedulerRFC7540).Pop.func1")] (ж<priorityNodeRFC7540> n, bool openParent) => {
        var limit = (int32)math.MaxInt32;
        if (openParent) {
            limit = Ꮡws.Value.writeThrottleLimit;
        }
        (wr, ok) = n.Ꮡq.consume(limit);
        if (!ok) {
            return false;
        }
        n.addBytes((int64)wr.DataSize());
        if (openParent) {
            Ꮡws.Value.writeThrottleLimit += 1024;
            if (Ꮡws.Value.writeThrottleLimit < 0) {
                Ꮡws.Value.writeThrottleLimit = math.MaxInt32;
            }
        } else if (Ꮡws.Value.enableWriteThrottle) {
            Ꮡws.Value.writeThrottleLimit = 1024;
        }
        return true;
    });
    return (wr, ok);
}

internal static void addClosedOrIdleNode⁔(/*this*/ ref priorityWriteSchedulerRFC7540 ws, ж<slice<ж<priorityNodeRFC7540>>> Ꮡlist, nint maxSize, ж<priorityNodeRFC7540> n) {
    ref var list = ref Ꮡlist.DerefOrNull();

    if (maxSize == 0) {
        return;
    }
    if (len(list) == maxSize) {
        ws.removeNode((list)[0]);
        var x = (list)[1..];
        copy(list, x);
        list = (list).slice(0, len(x));
    }
    list = append(list, n);
}

internal static void removeNode⁔(/*this*/ ref priorityWriteSchedulerRFC7540 ws, ж<priorityNodeRFC7540> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    while (n.kids != nil) {
        n.kids.setParent(n.parent);
    }
    Ꮡn.setParent(nil);
    delete(ws.nodes, n.id);
}

} // end http2_package
