/*
   Copyright 2014-2021 Docker Inc.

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

namespace go.github.com.moby;

using heap = container.heap_package;
using sync = sync_package;
using spdy = go.github.com.moby.spdystream.spdy_package;
using container;
using go.github.com.moby.spdystream;

partial class spdystream_package {

partial struct prioritizedFrame {
    internal spdy.Frame frame;
    internal uint8 priority;
    internal uint64 insertId;
}

partial struct frameQueue /*[]ж<prioritizedFrame>*/;

internal static nint Len⁔(/*this*/ frameQueue fq) {
    return len(fq);
}

internal static bool Less⁔(/*this*/ frameQueue fq, nint i, nint j) {
    if (fq[i].priority == fq[j].priority) {
        return fq[i].insertId < fq[j].insertId;
    }
    return fq[i].priority < fq[j].priority;
}

internal static void Swap⁔(/*this*/ frameQueue fq, nint i, nint j) {
    (fq[i], fq[j]) = (fq[j], fq[i]);
}

internal static void Push⁔(/*this*/ ref frameQueue fq, any x) {
    fq = append(fq, x._<ж<prioritizedFrame>>());
}

internal static any Pop⁔(/*this*/ ref frameQueue fq) {
    var old = fq;
    nint n = len(old);
    fq = old.slice(0, n - 1);
    return old[n - 1].OrTypedNil();
}

partial struct PriorityFrameQueue {
    internal ж<frameQueue> queue;
    internal ж<sync.Cond> c;
    internal nint size;
    internal uint64 nextInsertId;
    internal bool drain;
}

public static ж<PriorityFrameQueue> NewPriorityFrameQueue(nint size) {
    ref var queue = ref heap<frameQueue>(new frameQueue(0, size), out var Ꮡqueue);
    heap.Init(new frameQueueжInterface(Ꮡqueue));

    return Ꮡ(new PriorityFrameQueue(
        queue: Ꮡqueue,
        size: size,
        c: sync.NewCond(new sync.MutexжLocker(Ꮡ(new sync.Mutex())))
    ));
}

internal static void Push⁔(/*this*/ ж<PriorityFrameQueue> Ꮡq, spdy.Frame frame, uint8 priority) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.c.L.Lock();
    defer(Ꮡq.Value.c.L.Unlock, ref ᒐ);
    while (q.queue.Len() >= q.size) {
        q.c.Wait();
    }
    var pFrame = Ꮡ(new prioritizedFrame(
        frame: frame,
        priority: priority,
        insertId: q.nextInsertId
    ));
    q.nextInsertId = q.nextInsertId + 1;
    heap.Push(new frameQueueжInterface(q.queue), pFrame.OrTypedNil());
    q.c.Signal();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static spdy.Frame Pop⁔(/*this*/ ж<PriorityFrameQueue> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.c.L.Lock();
    defer(Ꮡq.Value.c.L.Unlock, ref ᒐ);
    while (q.queue.Len() == 0) {
        if (q.drain) {
            return default;
        }
        q.c.Wait();
    }
    var frame = heap.Pop(new frameQueueжInterface(q.queue))._<ж<prioritizedFrame>>().frame;
    q.c.Signal();
    return frame;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void Drain⁔(/*this*/ ж<PriorityFrameQueue> Ꮡq) { GoFrame ᒐ = default; try {
    ref var q = ref Ꮡq.DerefOrNull();

    q.c.L.Lock();
    defer(Ꮡq.Value.c.L.Unlock, ref ᒐ);
    q.drain = true;
    q.c.Broadcast();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end spdystream_package
