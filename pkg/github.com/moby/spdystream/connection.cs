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

using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using sync = sync_package;
using time = time_package;
using spdy = go.github.com.moby.spdystream.spdy_package;
using go.github.com.moby.spdystream;
using go.net;
using ꓸꓸꓸspdyꓸFramerOption = variadic<go.github.com.moby.spdystream.spdy_package.FramerOption>;

partial class spdystream_package {

public static error ErrInvalidStreamId = errors.New("Invalid stream id");
public static error ErrTimeout = errors.New("Timeout occurred");
public static error ErrReset = errors.New("Stream reset");
public static error ErrWriteClosedStream = errors.New("Write on closed stream");

public static UntypedInt FRAME_WORKERS => 5;
public static UntypedInt QUEUE_SIZE => 50;

public delegate void StreamHandler(ж<Stream> stream);

public delegate bool AuthHandler(http.Header header, uint8 slot, uint32 parent);

partial struct idleAwareFramer {
    internal ж<spdy.Framer> f;
    internal ж<Connection> conn;
    internal sync.Mutex writeLock;
    internal channel<EmptyStruct> resetChan;
    internal sync.Mutex setTimeoutLock;
    internal channel<time.Duration> setTimeoutChan;
    internal time.Duration timeout;
}

internal static ж<idleAwareFramer> newIdleAwareFramer(ж<spdy.Framer> framer) {
    var iaf = Ꮡ(new idleAwareFramer(
        f: framer,
        resetChan: new channel<EmptyStruct>(2),
        setTimeoutChan: new channel<time.Duration>(1)
    ));
    return iaf;
}

internal static partial void monitor⁔(/*this*/ ж<idleAwareFramer> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    ж<time.Timer> timer = default;
    /*<-*/channel<time.Time> expired = /*<-*/channel<time.Time>.RecvOnly;
    channel<EmptyStruct> resetChan = i.resetChan;
    channel<time.Duration> setTimeoutChan = i.setTimeoutChan;
Loop:
    for (;;) {
        var selᴛ1 = i.setTimeoutChan;
        var resetChanᴛ1 = resetChan;
        var expiredᴛ1 = expired;
        var selᴛ4 = i.conn.closeChan;
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(resetChanᴛ1, ꓸꓸꓸ), ᐸꟷ(expiredᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out var timeout): {
            i.timeout = timeout;
            if (timeout == 0) {
                if (timer != nil) {
                    timer.Stop();
                }
            } else {
                if (timer == nil) {
                    timer = time.NewTimer(timeout);
                    expired = timer.C;
                } else {
                    timer.Reset(timeout);
                }
            }
            break;
        }
        case 1 when resetChanᴛ1.ꟷᐳ(out _): {
            if (timer != nil && i.timeout > 0) {
                timer.Reset(i.timeout);
            }
            break;
        }
        case 2 when expiredᴛ1.ꟷᐳ(out _): {
            i.conn.streamCond.L.Lock();
            var streams = i.conn.streams;
            i.conn.streams = new map<spdy.StreamId, ж<Stream>>();
            i.conn.streamCond.Broadcast();
            i.conn.streamCond.L.Unlock();
            var streamsʗ1 = streams;
            goǃ([GoFunc("(*idleAwareFramer).monitor.func1")] () => {
                foreach (var (_, stream) in streamsʗ1) {
                    stream.resetStream();
                }
                Ꮡi.Value.conn.Close();
            });
            break;
        }
        case 3 when selᴛ4.ꟷᐳ(out _): {
            if (timer != nil) {
                timer.Stop();
            }

            var resetChanʗ1 = resetChan;
            goǃ([GoFunc("(*idleAwareFramer).monitor.func2")] () => {
                foreach (var _ᴛ1 in resetChanʗ1) {
                }
            });

            var setTimeoutChanʗ1 = setTimeoutChan;
            goǃ([GoFunc("(*idleAwareFramer).monitor.func3")] () => {
                foreach (var _ᴛ2 in setTimeoutChanʗ1) {
                }
            });

            i.writeLock.Lock();
            close(resetChan);
            i.resetChan = default;
            i.writeLock.Unlock();

            i.setTimeoutLock.Lock();
            close(i.setTimeoutChan);
            i.setTimeoutChan = default;
            i.setTimeoutLock.Unlock();

            goto break_Loop;
            break;
        }}
continue_Loop:;
    }
break_Loop:;

    foreach (var _ᴛ3 in resetChan) {
    }
}

internal static error WriteFrame⁔(/*this*/ ж<idleAwareFramer> Ꮡi, spdy.Frame frame) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    i.writeLock.Lock();
    /* defer i.writeLock.Unlock() */ ᒐd1 = true;
    if (i.resetChan == nil) {
        return io.EOF;
    }
    var err = i.f.WriteFrame(frame);
    if (err != nil) {
        return err;
    }

    i.resetChan.ᐸꟷ(new EmptyStruct());

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡi.DerefOrNull().writeLock.Unlock(); ᒐ.Run(); } }

internal static (spdy.Frame, error) ReadFrame⁔(/*this*/ ref idleAwareFramer i) {
    var (frame, err) = i.f.ReadFrame();
    if (err != nil) {
        return (default, err);
    }

    i.resetChan.ᐸꟷ(new EmptyStruct());

    return (frame, default);
}

internal static void setIdleTimeout⁔(/*this*/ ж<idleAwareFramer> Ꮡi, time.Duration timeout) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var i = ref Ꮡi.DerefOrNull();

    i.setTimeoutLock.Lock();
    /* defer i.setTimeoutLock.Unlock() */ ᒐd1 = true;

    if (i.setTimeoutChan == nil) {
        return;
    }

    i.setTimeoutChan.ᐸꟷ(timeout);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡi.DerefOrNull().setTimeoutLock.Unlock(); ᒐ.Run(); } }

partial struct Connection {
    internal net.Conn conn;
    internal ж<idleAwareFramer> framer;
    internal channel<bool> closeChan;
    internal bool goneAway;
    internal channel/*<-*/<ж<Stream>> lastStreamChan = channel/*<-*/<ж<Stream>>.SendOnly;
    internal time.Duration goAwayTimeout;
    internal time.Duration closeTimeout;
    internal ж<sync.RWMutex> streamLock;
    internal ж<sync.Cond> streamCond;
    internal map<spdy.StreamId, ж<Stream>> streams;
    internal sync.Mutex nextIdLock;
    internal sync.Mutex receiveIdLock;
    internal spdy.StreamId nextStreamId;
    internal spdy.StreamId receivedStreamId;
    internal sync.Mutex pingLock;
    internal uint32 pingId;
    internal map<uint32, channel<error>> pingChans;
    internal sync.Mutex shutdownLock;
    internal channel<error> shutdownChan;
    internal bool hasShutdown;
    internal Func<ж<spdy.DataFrame>, error> dataFrameHandler;
}

public static (ж<Connection>, error) NewConnection(net.Conn conn, bool server) {
    return NewConnectionWithOptions(conn, server);
}

public static partial (ж<Connection>, error) NewConnectionWithOptions(net.Conn conn, bool server, params ꓸꓸꓸspdyꓸFramerOption optsʗp) {
    var opts = optsʗp;

    var (framer, framerErr) = spdy.NewFramerWithOptions(net_ConnᴠWriter.ᐧFrom(conn), net_ConnᴠReader.ᐧFrom(conn), opts.ꓸꓸꓸ);
    if (framerErr != nil) {
        return (default, framerErr);
    }
    var idleAwareFramer = newIdleAwareFramer(framer);
    ref var sid = ref heap(new spdy.StreamId(), out var Ꮡsid);
    ref var rid = ref heap(new spdy.StreamId(), out var Ꮡrid);
    ref var pid = ref heap(new uint32(), out var Ꮡpid);
    if (server) {
        sid = 2;
        rid = 1;
        pid = 2;
    } else {
        sid = 1;
        rid = 2;
        pid = 1;
    }

    var streamLock = @new<sync.RWMutex>();
    var streamCond = sync.NewCond(new sync.RWMutexжLocker(streamLock));

    var session = Ꮡ(new Connection(
        conn: conn,
        framer: idleAwareFramer,

        closeChan: new channel<bool>(0),
        goAwayTimeout: ((time.Duration)0),
        closeTimeout: ((time.Duration)0),

        streamLock: streamLock,
        streamCond: streamCond,
        streams: new map<spdy.StreamId, ж<Stream>>(),
        nextStreamId: sid,
        receivedStreamId: rid,

        pingId: pid,
        pingChans: new map<uint32, channel<error>>(),

        shutdownChan: new channel<error>(0)
    ));
    var sessionʗ1 = session;
        session.dataFrameHandler = (ж<spdy.DataFrame> p1) => sessionʗ1.handleDataFrame(p1);
    idleAwareFramer.conn = session;
    var idleAwareFramerʗ1 = idleAwareFramer;
    goǃ(idleAwareFramerʗ1.monitor);

    return (session, default);
}

internal static (time.Duration, error) Ping⁔(/*this*/ ж<Connection> Ꮡs) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    ref var pid = ref heap<uint32>(s.pingId, out var Ꮡpid);
    s.pingLock.Lock();
    if (s.pingId > 0x7ffffffe) {
        s.pingId = s.pingId - 0x7ffffffe;
    } else {
        s.pingId = s.pingId + 2;
    }
    var pingChan = new channel<error>(0);
    s.pingChans[pid] = pingChan;
    s.pingLock.Unlock();
    var pidʗ1 = pid;
    defer([GoFunc("(*Connection).Ping.func1")] () => {
        Ꮡs.Value.pingLock.Lock();
        delete(Ꮡs.Value.pingChans, pidʗ1);
        Ꮡs.Value.pingLock.Unlock();
    }, ref ᒐ);

    var frame = Ꮡ(new spdy.PingFrame(Id: pid));
    var startTime = time.Now();
    var writeErr = s.framer.WriteFrame(new spdy.PingFrameжFrame(frame));
    if (writeErr != nil) {
        return ((time.Duration)0, writeErr);
    }
    var selᴛ5 = s.closeChan;
    var pingChanᴛ1 = pingChan;
    switch (select(ᐸꟷ(selᴛ5, ꓸꓸꓸ), ᐸꟷ(pingChanᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ5.ꟷᐳ(out _): {
        return ((time.Duration)0, errors.New("connection closed"));
    }
    case 1 when pingChanᴛ1.ꟷᐳ(out var err, out var ok): {
        if (ok && err != nil) {
            return ((time.Duration)0, err);
        }
        break;
        break;
    }}
    return (time.Since(startTime), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial void Serve⁔(/*this*/ ж<Connection> Ꮡs, StreamHandler newHandler) {
    ref var s = ref Ꮡs.DerefOrNull();

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);

    var frameQueues = new slice<ж<PriorityFrameQueue>>(FRAME_WORKERS);
    for (nint i = 0; i < FRAME_WORKERS; i++) {
        frameQueues[i] = NewPriorityFrameQueue(QUEUE_SIZE);

        goǃ([GoFunc("(*Connection).Serve.func1")] (ж<PriorityFrameQueue> frameQueue) => {
            ᐸꟷ(Ꮡs.Value.closeChan);
            frameQueue.Drain();
        }, frameQueues[i]);

        Ꮡwg.Add(1);
        goǃ([GoFunc("(*Connection).Serve.func2")] (ж<PriorityFrameQueue> frameQueue) => { GoFrame ᒐ = default; try {
            defer(Ꮡwg.Done, ref ᒐ);

            Ꮡs.frameHandler(frameQueue, newHandler);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }, frameQueues[i]);
    }

    nint partitionRoundRobin = default;
    ж<spdy.GoAwayFrame> goAwayFrame = default;
Loop:
    for (;;) {
        var (readFrame, err) = s.framer.ReadFrame();
        if (err != nil) {
            if (!AreEqual(err, io.EOF)) {
                debugMessage("frame read error: %s", err);
            } else {
                debugMessage("(%p) EOF received", Ꮡs.OrTypedNil());
            }
            var (spdyErr, ok) = err._<ж<spdy.Error>>(ᐧ); if (ok && spdyErr.Err == spdy.InvalidControlFrame) {
                _ = s.conn.Close();
            }
            break;
        }
        uint8 priority = default;
        nint partition = default;
        switch (readFrame.type()) {
        case ж<spdy.SynStreamFrame> frame: {
            if (Ꮡs.checkStreamFrame(frame)) {
                priority = frame.Priority;
                partition = (nint)(frame.StreamId % (uint32)FRAME_WORKERS);
                debugMessage("(%p) Add stream frame: %d ", Ꮡs.OrTypedNil(), frame.StreamId);
                Ꮡs.addStreamFrame(frame);
            } else {
                debugMessage("(%p) Rejected stream frame: %d ", Ꮡs.OrTypedNil(), frame.StreamId);
                continue;
            }
            break;
        }
        case ж<spdy.SynReplyFrame> frame: {
            priority = s.getStreamPriority(frame.StreamId);
            partition = (nint)(frame.StreamId % (uint32)FRAME_WORKERS);
            break;
        }
        case ж<spdy.DataFrame> frame: {
            priority = s.getStreamPriority(frame.StreamId);
            partition = (nint)(frame.StreamId % (uint32)FRAME_WORKERS);
            break;
        }
        case ж<spdy.RstStreamFrame> frame: {
            priority = s.getStreamPriority(frame.StreamId);
            partition = (nint)(frame.StreamId % (uint32)FRAME_WORKERS);
            break;
        }
        case ж<spdy.HeadersFrame> frame: {
            priority = s.getStreamPriority(frame.StreamId);
            partition = (nint)(frame.StreamId % (uint32)FRAME_WORKERS);
            break;
        }
        case ж<spdy.PingFrame> frame: {
            priority = 0;
            partition = partitionRoundRobin;
            partitionRoundRobin = (partitionRoundRobin + 1) % (nint)FRAME_WORKERS;
            break;
        }
        case ж<spdy.GoAwayFrame> frame: {
            goAwayFrame = frame;
            goto break_Loop;
            break;
        }
        default: {
            var frame = readFrame;
            priority = 7;
            partition = partitionRoundRobin;
            partitionRoundRobin = (partitionRoundRobin + 1) % (nint)FRAME_WORKERS;
            break;
        }}
        frameQueues[partition].Push(readFrame, priority);
continue_Loop:;
    }
break_Loop:;
    close(s.closeChan);

    Ꮡwg.Wait();

    if (goAwayFrame != nil) {
        Ꮡs.handleGoAwayFrame(goAwayFrame);
    }

    s.streamCond.L.Lock();
    foreach (var (_, stream) in s.streams) {
        stream.closeRemoteChannels();
    }
    s.streams = new map<spdy.StreamId, ж<Stream>>();
    s.streamCond.Broadcast();
    s.streamCond.L.Unlock();
}

internal static void frameHandler⁔(/*this*/ ж<Connection> Ꮡs, ж<PriorityFrameQueue> frameQueue, StreamHandler newHandler) {
    ref var s = ref Ꮡs.DerefOrNull();

    for (;;) {
        var popFrame = frameQueue.Pop();
        if (popFrame == nil) {
            return;
        }

        error frameErr = default;
        switch (popFrame.type()) {
        case ж<spdy.SynStreamFrame> frame: {
            frameErr = s.handleStreamFrame(frame, newHandler);
            break;
        }
        case ж<spdy.SynReplyFrame> frame: {
            frameErr = Ꮡs.handleReplyFrame(frame);
            break;
        }
        case ж<spdy.DataFrame> frame: {
            frameErr = s.dataFrameHandler(frame);
            break;
        }
        case ж<spdy.RstStreamFrame> frame: {
            frameErr = Ꮡs.handleResetFrame(frame);
            break;
        }
        case ж<spdy.HeadersFrame> frame: {
            frameErr = Ꮡs.handleHeaderFrame(frame);
            break;
        }
        case ж<spdy.PingFrame> frame: {
            frameErr = Ꮡs.handlePingFrame(frame);
            break;
        }
        case ж<spdy.GoAwayFrame> frame: {
            frameErr = Ꮡs.handleGoAwayFrame(frame);
            break;
        }
        default: {
            var frame = popFrame;
            frameErr = fmt.Errorf("unhandled frame type: %T"u8, frame);
            break;
        }}

        if (frameErr != nil) {
            debugMessage("frame handling error: %s", frameErr);
        }
    }
}

internal static uint8 getStreamPriority⁔(/*this*/ ref Connection s, spdy.StreamId streamId) {
    var (stream, streamOk) = s.getStream(streamId);
    if (!streamOk) {
        return 7;
    }
    return stream.priority;
}

internal static void addStreamFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.SynStreamFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    ж<Stream> parent = default;
    if (frame.AssociatedToStreamId != ((spdy.StreamId)0)) {
        (parent, _) = s.getStream(frame.AssociatedToStreamId);
    }

    var evalᴛ1 = new channel<error>(0);
    var evalᴛ2 = sync.NewCond(new sync.MutexжLocker(@new<sync.Mutex>()));
    var stream = Ꮡ(new Stream(
        streamId: frame.StreamId,
        parent: parent,
        conn: Ꮡs,
        startChan: evalᴛ1,
        headers: frame.Headers,
        finished: ((spdy.ControlFlags)(frame.CFHeader.Flags & spdy.ControlFlagUnidirectional)) != 0x00,
        replyCond: evalᴛ2,
        dataChan: new channel<slice<byte>>(0),
        headerChan: new channel<http.Header>(0),
        closeChan: new channel<bool>(0),
        priority: frame.Priority
    ));
    if ((spdy.ControlFlags)(frame.CFHeader.Flags & spdy.ControlFlagFin) != 0x00) {
        stream.closeRemoteChannels();
    }

    Ꮡs.addStream(stream);
}

internal static partial bool checkStreamFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.SynStreamFrame> Ꮡframe) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    s.receiveIdLock.Lock();
    /* defer s.receiveIdLock.Unlock() */ ᒐd1 = true;
    if (s.goneAway) {
        return false;
    }
    var validationErr = s.validateStreamId(frame.StreamId);
    if (validationErr != nil) {
        goǃ([GoFunc("(*Connection).checkStreamFrame.func1")] () => {
            var resetErr = Ꮡs.Value.sendResetFrame(spdy.ProtocolError, Ꮡframe.Value.StreamId);
            if (resetErr != nil) {
                debugMessage("reset error: %s", resetErr);
            }
        });
        return false;
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().receiveIdLock.Unlock(); ᒐ.Run(); } }

internal static partial error handleStreamFrame⁔(/*this*/ ref Connection s, ж<spdy.SynStreamFrame> Ꮡframe, StreamHandler newHandler) {
    ref var frame = ref Ꮡframe.DerefOrNull();

    var (stream, ok) = s.getStream(frame.StreamId);
    if (!ok) {
        return fmt.Errorf("Missing stream: %d"u8, frame.StreamId);
    }

    newHandler(stream);

    return default;
}

internal static error handleReplyFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.SynReplyFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    debugMessage("(%p) Reply frame received for %d", Ꮡs.OrTypedNil(), frame.StreamId);
    var (stream, streamOk) = s.getStream(frame.StreamId);
    if (!streamOk) {
        debugMessage("Reply frame gone away for %d", frame.StreamId);
        return default;
    }
    if (stream.replied) {
        return default;
    }
    stream.replied = true;

    if (((spdy.ControlFlags)(frame.CFHeader.Flags & spdy.ControlFlagFin)) != 0x00) {
        Ꮡs.remoteStreamFinish(stream);
    }

    close(stream.startChan);

    return default;
}

internal static error handleResetFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.RstStreamFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    var (stream, streamOk) = s.getStream(frame.StreamId);
    if (!streamOk) {
        return default;
    }
    Ꮡs.removeStream(stream);
    stream.closeRemoteChannels();

    if (!stream.replied) {
        stream.replied = true;
        stream.startChan.ᐸꟷ(ErrReset);
        close(stream.startChan);
    }

    stream.ᏑfinishLock.Lock();
    stream.finished = true;
    stream.ᏑfinishLock.Unlock();

    return default;
}

internal static error handleHeaderFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.HeadersFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    var (stream, streamOk) = s.getStream(frame.StreamId);
    if (!streamOk) {
        return default;
    }
    if (!stream.replied) {
        return default;
    }

    var selᴛ7 = stream.closeChan;
    var selᴛ8 = stream.headerChan.ᐸꟷ(frame.Headers, ꓸꓸꓸ);
    switch (select(ᐸꟷ(selᴛ7, ꓸꓸꓸ), selᴛ8)) {
    case 0 when selᴛ7.ꟷᐳ(out _): {
        return default;
    }
    case 1: {
        break;
    }}

    if (((spdy.ControlFlags)(frame.CFHeader.Flags & spdy.ControlFlagFin)) != 0x00) {
        Ꮡs.remoteStreamFinish(stream);
    }

    return default;
}

internal static error handleDataFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.DataFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    debugMessage("(%p) Data frame received for %d", Ꮡs.OrTypedNil(), frame.StreamId);
    var (stream, streamOk) = s.getStream(frame.StreamId);
    if (!streamOk) {
        debugMessage("(%p) Data frame gone away for %d", Ꮡs.OrTypedNil(), frame.StreamId);
        return default;
    }
    if (!stream.replied) {
        debugMessage("(%p) Data frame not replied %d", Ꮡs.OrTypedNil(), frame.StreamId);
        return default;
    }

    debugMessage("(%p) (%d) Data frame handling", stream.OrTypedNil(), stream.streamId);
    if (len(frame.Data) > 0) {
        stream.ᏑdataLock.RLock();
        var selᴛ9 = stream.closeChan;
        var selᴛ10 = stream.dataChan.ᐸꟷ(frame.Data, ꓸꓸꓸ);
        switch (select(ᐸꟷ(selᴛ9, ꓸꓸꓸ), selᴛ10)) {
        case 0 when selᴛ9.ꟷᐳ(out _): {
            debugMessage("(%p) (%d) Data frame not sent (stream shut down)", stream.OrTypedNil(), stream.streamId);
            break;
        }
        case 1: {
            debugMessage("(%p) (%d) Data frame sent", stream.OrTypedNil(), stream.streamId);
            break;
        }}
        stream.ᏑdataLock.RUnlock();
    }
    if (((spdy.DataFlags)(frame.Flags & spdy.DataFlagFin)) != 0x00) {
        Ꮡs.remoteStreamFinish(stream);
    }
    return default;
}

internal static error handlePingFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.PingFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    s.pingLock.Lock();
    var pingId = s.pingId;
    var (pingChan, pingOk) = s.pingChans[frame.Id, ꟷ];
    s.pingLock.Unlock();

    if ((pingId & 0x01) != (frame.Id & 0x01)) {
        return s.framer.WriteFrame(new spdy.PingFrameжFrame(Ꮡframe));
    }
    if (pingOk) {
        close(pingChan);
    }
    return default;
}

internal static partial error handleGoAwayFrame⁔(/*this*/ ж<Connection> Ꮡs, ж<spdy.GoAwayFrame> Ꮡframe) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    debugMessage("(%p) Go away received", Ꮡs.OrTypedNil());
    s.receiveIdLock.Lock();
    if (s.goneAway) {
        s.receiveIdLock.Unlock();
        return default;
    }
    s.goneAway = true;
    s.receiveIdLock.Unlock();

    if (s.lastStreamChan != nil) {
        var (stream, _) = s.getStream(frame.LastGoodStreamId);
        var streamʗ1 = stream;
        goǃ([GoFunc("(*Connection).handleGoAwayFrame.func1")] () => {
            Ꮡs.Value.lastStreamChan.ᐸꟷ(streamʗ1);
        });
    }

    goǃ(Ꮡs.shutdown, Ꮡs.Value.goAwayTimeout);

    return default;
}

internal static void remoteStreamFinish⁔(/*this*/ ж<Connection> Ꮡs, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    Ꮡstream.closeRemoteChannels();

    stream.finishLock.Lock();
    if (stream.finished) {
        Ꮡs.removeStream(Ꮡstream);
    }
    stream.finishLock.Unlock();
}

internal static (ж<Stream>, error) CreateStream⁔(/*this*/ ж<Connection> Ꮡs, http.Header headers, ж<Stream> parent, bool fin) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.nextIdLock.Lock();
    /* defer s.nextIdLock.Unlock() */ ᒐd1 = true;

    ref var streamId = ref heap<spdy.StreamId>(s.getNextStreamId(), out var ᏑstreamId);
    if (streamId == 0) {
        return (default, fmt.Errorf("Unable to get new stream id"u8));
    }

    var stream = Ꮡ(new Stream(
        streamId: streamId,
        parent: parent,
        conn: Ꮡs,
        startChan: new channel<error>(0),
        headers: headers,
        dataChan: new channel<slice<byte>>(0),
        headerChan: new channel<http.Header>(0),
        closeChan: new channel<bool>(0)
    ));

    debugMessage("(%p) (%p) Create stream", Ꮡs.OrTypedNil(), stream.OrTypedNil());

    Ꮡs.addStream(stream);

    return (stream, s.sendStream(stream, fin));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().nextIdLock.Unlock(); ᒐ.Run(); } }

internal static partial void shutdown⁔(/*this*/ ж<Connection> Ꮡs, time.Duration closeTimeout) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.shutdownLock.Lock();
    if (s.hasShutdown) {
        s.shutdownLock.Unlock();
        return;
    }
    s.hasShutdown = true;
    s.shutdownLock.Unlock();

    /*<-*/channel<time.Time> timeout = /*<-*/channel<time.Time>.RecvOnly;
    if (closeTimeout > ((time.Duration)0)) {
        var timer = time.NewTimer(closeTimeout);
        var timerʗ1 = timer;
        defer(() => timerʗ1.Stop(), ref ᒐ);
        timeout = timer.C;
    }
    var streamsClosed = new channel<bool>(0);

    var streamsClosedʗ1 = streamsClosed;
    goǃ([GoFunc("(*Connection).shutdown.func1")] () => {
        Ꮡs.Value.streamCond.L.Lock();
        while (len(Ꮡs.Value.streams) > 0) {
            debugMessage("Streams opened: %d, %#v", len(Ꮡs.Value.streams), Ꮡs.Value.streams);
            Ꮡs.Value.streamCond.Wait();
        }
        Ꮡs.Value.streamCond.L.Unlock();
        close(streamsClosedʗ1);
    });

    error err = default;
    var streamsClosedᴛ1 = streamsClosed;
    var timeoutᴛ1 = timeout;
    switch (select(ᐸꟷ(streamsClosedᴛ1, ꓸꓸꓸ), ᐸꟷ(timeoutᴛ1, ꓸꓸꓸ))) {
    case 0 when streamsClosedᴛ1.ꟷᐳ(out _): {
        err = s.conn.Close();
        break;
    }
    case 1 when timeoutᴛ1.ꟷᐳ(out _): {
        err = s.conn.Close();
        ᐸꟷ(streamsClosed);
        break;
    }}

    if (err != nil) {
        var duration = time.Second;
        if (closeTimeout > time.Second) {
            duration = closeTimeout;
        }
        if (duration > (time.Duration)(600000000000L)) {
            duration = (time.Duration)(600000000000L);
        }
        var timer = time.NewTimer(duration);
        var timerʗ2 = timer;
        defer(() => timerʗ2.Stop(), ref ᒐ);
        var selᴛ13 = s.shutdownChan.ᐸꟷ(err, ꓸꓸꓸ);
        var selᴛ14 = timer.C;
        switch (select(selᴛ13, ᐸꟷ(selᴛ14, ꓸꓸꓸ))) {
        case 0: {
            break;
        }
        case 1 when selᴛ14.ꟷᐳ(out _): {
            debugMessage("Unhandled close error after %s: %s", duration, err);
            break;
        }}
    }
    close(s.shutdownChan);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial error Close⁔(/*this*/ ж<Connection> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.receiveIdLock.Lock();
    if (s.goneAway) {
        s.receiveIdLock.Unlock();
        return default;
    }
    s.goneAway = true;
    s.receiveIdLock.Unlock();

    ref var lastStreamId = ref heap(new spdy.StreamId(), out var ᏑlastStreamId);
    if (s.receivedStreamId > 2) {
        lastStreamId = s.receivedStreamId - 2;
    }

    var goAwayFrame = Ꮡ(new spdy.GoAwayFrame(
        LastGoodStreamId: lastStreamId,
        Status: spdy.GoAwayOK
    ));

    var err = s.framer.WriteFrame(new spdy.GoAwayFrameжFrame(goAwayFrame));
    goǃ(Ꮡs.shutdown, Ꮡs.Value.closeTimeout);
    if (err != nil) {
        return err;
    }

    return default;
}

internal static error CloseWait⁔(/*this*/ ж<Connection> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    var closeErr = Ꮡs.Close();
    if (closeErr != nil) {
        return closeErr;
    }
    var (shutdownErr, ok) = ᐸꟷ(s.shutdownChan, ꟷ);
    if (ok) {
        return shutdownErr;
    }
    return default;
}

internal static error Wait⁔(/*this*/ ж<Connection> Ꮡs, time.Duration waitTimeout) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    /*<-*/channel<time.Time> timeout = /*<-*/channel<time.Time>.RecvOnly;
    if (waitTimeout > ((time.Duration)0)) {
        var timer = time.NewTimer(waitTimeout);
        var timerʗ1 = timer;
        defer(() => timerʗ1.Stop(), ref ᒐ);
        timeout = timer.C;
    }

    var selᴛ15 = s.shutdownChan;
    var timeoutᴛ1 = timeout;
    switch (select(ᐸꟷ(selᴛ15, ꓸꓸꓸ), ᐸꟷ(timeoutᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ15.ꟷᐳ(out var err, out var ok): {
        if (ok) {
            return err;
        }
        break;
    }
    case 1 when timeoutᴛ1.ꟷᐳ(out _): {
        return ErrTimeout;
    }}
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void NotifyClose⁔(/*this*/ ref Connection s, channel/*<-*/<ж<Stream>> c, time.Duration timeout) {
    s.goAwayTimeout = timeout;
    s.lastStreamChan = c;
}

internal static void SetCloseTimeout⁔(/*this*/ ref Connection s, time.Duration timeout) {
    s.closeTimeout = timeout;
}

internal static void SetIdleTimeout⁔(/*this*/ ref Connection s, time.Duration timeout) {
    s.framer.setIdleTimeout(timeout);
}

internal static error sendHeaders⁔(/*this*/ ref Connection s, http.Header headers, ж<Stream> Ꮡstream, bool fin) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    spdy.ControlFlags flags = default;
    if (fin) {
        flags = spdy.ControlFlagFin;
    }

    var headerFrame = Ꮡ(new spdy.HeadersFrame(
        StreamId: stream.streamId,
        Headers: headers,
        CFHeader: new spdy.ControlFrameHeader(Flags: flags)
    ));

    return s.framer.WriteFrame(new spdy.HeadersFrameжFrame(headerFrame));
}

internal static error sendReply⁔(/*this*/ ref Connection s, http.Header headers, ж<Stream> Ꮡstream, bool fin) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    spdy.ControlFlags flags = default;
    if (fin) {
        flags = spdy.ControlFlagFin;
    }

    var replyFrame = Ꮡ(new spdy.SynReplyFrame(
        StreamId: stream.streamId,
        Headers: headers,
        CFHeader: new spdy.ControlFrameHeader(Flags: flags)
    ));

    return s.framer.WriteFrame(new spdy.SynReplyFrameжFrame(replyFrame));
}

internal static error sendResetFrame⁔(/*this*/ ref Connection s, spdy.RstStreamStatus status, spdy.StreamId streamId) {
    var resetFrame = Ꮡ(new spdy.RstStreamFrame(
        StreamId: streamId,
        Status: status
    ));

    return s.framer.WriteFrame(new spdy.RstStreamFrameжFrame(resetFrame));
}

internal static error sendReset⁔(/*this*/ ref Connection s, spdy.RstStreamStatus status, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    return s.sendResetFrame(status, stream.streamId);
}

internal static error sendStream⁔(/*this*/ ref Connection s, ж<Stream> Ꮡstream, bool fin) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    spdy.ControlFlags flags = default;
    if (fin) {
        flags = spdy.ControlFlagFin;
        stream.finished = true;
    }

    spdy.StreamId parentId = default;
    if (stream.parent != nil) {
        parentId = stream.parent.streamId;
    }

    var streamFrame = Ꮡ(new spdy.SynStreamFrame(
        StreamId: stream.streamId,
        AssociatedToStreamId: parentId,
        Headers: stream.headers,
        CFHeader: new spdy.ControlFrameHeader(Flags: flags)
    ));

    return s.framer.WriteFrame(new spdy.SynStreamFrameжFrame(streamFrame));
}

internal static spdy.StreamId getNextStreamId⁔(/*this*/ ref Connection s) {
    var sid = s.nextStreamId;
    if (sid > 0x7fffffff) {
        return 0;
    }
    s.nextStreamId = s.nextStreamId + 2;
    return sid;
}

internal static spdy.StreamId PeekNextStreamId⁔(/*this*/ ref Connection s) {
    var sid = s.nextStreamId;
    return sid;
}

internal static error validateStreamId⁔(/*this*/ ref Connection s, spdy.StreamId rid) {
    if (rid > 0x7fffffff || rid < s.receivedStreamId) {
        return ErrInvalidStreamId;
    }
    s.receivedStreamId = rid + 2;
    return default;
}

internal static partial void addStream⁔(/*this*/ ж<Connection> Ꮡs, ж<Stream> Ꮡstream) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var stream = ref Ꮡstream.DerefOrNull();

    s.streamCond.L.Lock();
    s.streams[stream.streamId] = Ꮡstream;
    debugMessage("(%p) (%p) Stream added, broadcasting: %d", Ꮡs.OrTypedNil(), Ꮡstream.OrTypedNil(), stream.streamId);
    s.streamCond.Broadcast();
    s.streamCond.L.Unlock();
}

internal static partial void removeStream⁔(/*this*/ ж<Connection> Ꮡs, ж<Stream> Ꮡstream) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var stream = ref Ꮡstream.DerefOrNull();

    s.streamCond.L.Lock();
    delete(s.streams, stream.streamId);
    debugMessage("(%p) (%p) Stream removed, broadcasting: %d", Ꮡs.OrTypedNil(), Ꮡstream.OrTypedNil(), stream.streamId);
    s.streamCond.Broadcast();
    s.streamCond.L.Unlock();
}

internal static (ж<Stream> stream, bool ok) getStream⁔(/*this*/ ref Connection s, spdy.StreamId streamId) {
    ж<Stream> stream = default;
    bool ok = default;

    s.streamLock.RLock();
    (stream, ok) = s.streams[streamId, ꟷ];
    s.streamLock.RUnlock();
    return (stream, ok);
}

internal static ж<Stream> FindStream⁔(/*this*/ ж<Connection> Ꮡs, uint32 streamId) {
    ref var s = ref Ꮡs.DerefOrNull();

    ж<Stream> stream = default;
    bool ok = default;
    s.streamCond.L.Lock();
    (stream, ok) = s.streams[((spdy.StreamId)streamId), ꟷ];
    debugMessage("(%p) Found stream %d? %t", Ꮡs.OrTypedNil(), (spdy.StreamId)streamId, ok);
    while (!ok && streamId >= (uint32)s.receivedStreamId) {
        s.streamCond.Wait();
        (stream, ok) = s.streams[((spdy.StreamId)streamId), ꟷ];
    }
    s.streamCond.L.Unlock();
    return stream;
}

internal static /*<-*/channel<bool> CloseChan⁔(/*this*/ ref Connection s) {
    return s.closeChan.AsRecvOnly();
}

} // end spdystream_package
