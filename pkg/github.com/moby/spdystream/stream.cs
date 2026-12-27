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

partial class spdystream_package {

public static error ErrUnreadPartialData = errors.New("unread partial data");

partial struct Stream {
    internal spdy.StreamId streamId;
    internal ж<Stream> parent;
    internal ж<Connection> conn;
    internal channel<error> startChan;
    internal sync.RWMutex dataLock;
    internal channel<slice<byte>> dataChan;
    internal slice<byte> unread;
    internal uint8 priority;
    internal http.Header headers;
    internal channel<http.Header> headerChan;
    internal sync.Mutex finishLock;
    internal bool finished;
    internal ж<sync.Cond> replyCond;
    internal bool replied;
    internal sync.Mutex closeLock;
    internal channel<bool> closeChan;
}

internal static error WriteData⁔(/*this*/ ж<Stream> Ꮡs, slice<byte> data, bool fin) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.waitWriteReply();
    ref var flags = ref heap(new spdy.DataFlags(), out var Ꮡflags);

    if (fin) {
        flags = spdy.DataFlagFin;
        s.finishLock.Lock();
        if (s.finished) {
            s.finishLock.Unlock();
            return ErrWriteClosedStream;
        }
        s.finished = true;
        s.finishLock.Unlock();
    }

    var dataFrame = Ꮡ(new spdy.DataFrame(
        StreamId: s.streamId,
        Flags: flags,
        Data: data
    ));

    debugMessage("(%p) (%d) Writing data frame", Ꮡs.OrTypedNil(), s.streamId);
    return s.conn.framer.WriteFrame(new spdy.DataFrameжFrame(dataFrame));
}

internal static (nint n, error err) Write⁔(/*this*/ ж<Stream> Ꮡs, slice<byte> data) {
    nint n = default;
    error err = default;

    err = Ꮡs.WriteData(data, false);
    if (err == nil) {
        n = len(data);
    }
    return (n, err);
}

internal static (nint n, error err) Read⁔(/*this*/ ref Stream s, slice<byte> p) {
    nint n = default;
    error err = default;

    if (s.unread == nil) {
        var selᴛ17 = s.closeChan;
        var selᴛ18 = s.dataChan;
        switch (select(ᐸꟷ(selᴛ17, ꓸꓸꓸ), ᐸꟷ(selᴛ18, ꓸꓸꓸ))) {
        case 0 when selᴛ17.ꟷᐳ(out _): {
            return (0, io.EOF);
        }
        case 1 when selᴛ18.ꟷᐳ(out var read, out var ok): {
            if (!ok) {
                return (0, io.EOF);
            }
            s.unread = read;
            break;
        }}
    }
    n = copy(p, s.unread);
    if (n < len(s.unread)) {
        s.unread = s.unread.slice(n);
    } else {
        s.unread = default;
    }
    return (n, err);
}

internal static (slice<byte>, error) ReadData⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    debugMessage("(%p) Reading data from %d", Ꮡs.OrTypedNil(), s.streamId);
    if (s.unread != nil) {
        return (default, ErrUnreadPartialData);
    }
    var selᴛ19 = s.closeChan;
    var selᴛ20 = s.dataChan;
    switch (select(ᐸꟷ(selᴛ19, ꓸꓸꓸ), ᐸꟷ(selᴛ20, ꓸꓸꓸ))) {
    case 0 when selᴛ19.ꟷᐳ(out _): {
        return (default, io.EOF);
    }
    case 1 when selᴛ20.ꟷᐳ(out var read, out var ok): {
        if (!ok) {
            return (default, io.EOF);
        }
        return (read, default);
    }}
    return default;
}

internal static void waitWriteReply⁔(/*this*/ ref Stream s) {
    if (s.replyCond != nil) {
        s.replyCond.L.Lock();
        while (!s.replied) {
            s.replyCond.Wait();
        }
        s.replyCond.L.Unlock();
    }
}

internal static error Wait⁔(/*this*/ ref Stream s) {
    return s.WaitTimeout((time.Duration)0);
}

internal static error WaitTimeout⁔(/*this*/ ref Stream s, time.Duration timeout) {
    /*<-*/channel<time.Time> timeoutChan = /*<-*/channel<time.Time>.RecvOnly;
    if (timeout > ((time.Duration)0)) {
        timeoutChan = time.After(timeout);
    }

    var selᴛ21 = s.startChan;
    var timeoutChanᴛ1 = timeoutChan;
    switch (select(ᐸꟷ(selᴛ21, ꓸꓸꓸ), ᐸꟷ(timeoutChanᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ21.ꟷᐳ(out var err): {
        if (err != nil) {
            return err;
        }
        break;
        break;
    }
    case 1 when timeoutChanᴛ1.ꟷᐳ(out _): {
        return ErrTimeout;
    }}
    return default;
}

internal static error Close⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    var selᴛ23 = s.closeChan;
    switch (builtin.trySelect(ᐸꟷ(selᴛ23, ꓸꓸꓸ))) {
    case 0 when selᴛ23.ꟷᐳ(out _): {
        s.conn.removeStream(Ꮡs);
        break;
    }
    default: {
        break;
        break;
    }}
    return Ꮡs.WriteData([], true);
}

internal static error Reset⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    s.conn.removeStream(Ꮡs);
    return Ꮡs.resetStream();
}

internal static error resetStream⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    Ꮡs.closeRemoteChannels();

    s.finishLock.Lock();
    if (s.finished) {
        s.finishLock.Unlock();
        return default;
    }
    s.finished = true;
    s.finishLock.Unlock();

    var resetFrame = Ꮡ(new spdy.RstStreamFrame(
        StreamId: s.streamId,
        Status: spdy.Cancel
    ));
    return s.conn.framer.WriteFrame(new spdy.RstStreamFrameжFrame(resetFrame));
}

internal static (ж<Stream>, error) CreateSubStream⁔(/*this*/ ж<Stream> Ꮡs, http.Header headers, bool fin) {
    ref var s = ref Ꮡs.DerefOrNull();

    return s.conn.CreateStream(headers, Ꮡs, fin);
}

internal static void SetPriority⁔(/*this*/ ref Stream s, uint8 priority) {
    s.priority = priority;
}

internal static error SendHeader⁔(/*this*/ ж<Stream> Ꮡs, http.Header headers, bool fin) {
    ref var s = ref Ꮡs.DerefOrNull();

    return s.conn.sendHeaders(headers, Ꮡs, fin);
}

internal static error SendReply⁔(/*this*/ ж<Stream> Ꮡs, http.Header headers, bool fin) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.replyCond == nil) {
        return errors.New("cannot reply on initiated stream");
    }
    s.replyCond.L.Lock();
    defer(Ꮡs.Value.replyCond.L.Unlock, ref ᒐ);
    if (s.replied) {
        return default;
    }

    var err = s.conn.sendReply(headers, Ꮡs, fin);
    if (err != nil) {
        return err;
    }

    s.replied = true;
    s.replyCond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Refuse⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (s.replied) {
        return default;
    }
    s.replied = true;
    return s.conn.sendReset(spdy.RefusedStream, Ꮡs);
}

internal static error Cancel⁔(/*this*/ ж<Stream> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    return s.conn.sendReset(spdy.Cancel, Ꮡs);
}

internal static (http.Header, error) ReceiveHeader⁔(/*this*/ ref Stream s) {
    var selᴛ24 = s.closeChan;
    var selᴛ25 = s.headerChan;
    switch (select(ᐸꟷ(selᴛ24, ꓸꓸꓸ), ᐸꟷ(selᴛ25, ꓸꓸꓸ))) {
    case 0 when selᴛ24.ꟷᐳ(out _): {
        break;
        break;
    }
    case 1 when selᴛ25.ꟷᐳ(out var header, out var ok): {
        if (!ok) {
            return (default, fmt.Errorf("header chan closed"u8));
        }
        return (header, default);
    }}
    return (default, fmt.Errorf("stream closed"u8));
}

internal static ж<Stream> Parent⁔(/*this*/ ref Stream s) {
    return s.parent;
}

internal static http.Header Headers⁔(/*this*/ ref Stream s) {
    return s.headers;
}

internal static @string String⁔(/*this*/ ref Stream s) {
    return fmt.Sprintf("stream:%d"u8, s.streamId);
}

internal static uint32 Identifier⁔(/*this*/ ref Stream s) {
    return (uint32)s.streamId;
}

internal static bool IsFinished⁔(/*this*/ ж<Stream> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.finishLock.Lock();
    /* defer s.finishLock.Unlock() */ ᒐd1 = true;
    return s.finished;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().finishLock.Unlock(); ᒐ.Run(); } }

internal static partial net.Addr LocalAddr⁔(/*this*/ ref Stream s) {
    return s.conn.conn.LocalAddr();
}

internal static partial net.Addr RemoteAddr⁔(/*this*/ ref Stream s) {
    return s.conn.conn.RemoteAddr();
}

internal static partial error SetDeadline⁔(/*this*/ ref Stream s, time.Time t) {
    return s.conn.conn.SetDeadline(t);
}

internal static partial error SetReadDeadline⁔(/*this*/ ref Stream s, time.Time t) {
    return s.conn.conn.SetReadDeadline(t);
}

internal static partial error SetWriteDeadline⁔(/*this*/ ref Stream s, time.Time t) {
    return s.conn.conn.SetWriteDeadline(t);
}

internal static void closeRemoteChannels⁔(/*this*/ ж<Stream> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.closeLock.Lock();
    /* defer s.closeLock.Unlock() */ ᒐd1 = true;
    var selᴛ26 = s.closeChan;
    switch (builtin.trySelect(ᐸꟷ(selᴛ26, ꓸꓸꓸ))) {
    case 0 when selᴛ26.ꟷᐳ(out _): {
        break;
    }
    default: {
        close(s.closeChan);
        break;
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡs.DerefOrNull().closeLock.Unlock(); ᒐ.Run(); } }

} // end spdystream_package
