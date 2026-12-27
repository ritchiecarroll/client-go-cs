// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using net = net_package;
using Δhttp = go.net.http_package;
using os = os_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using crypto;
using go.golang.org.x.net.http;
using go.net;
using io = io_package;

partial class http2_package {

public static readonly ж<bool> ᏑVerboseLogs = new StaticBox<bool>(default(bool));
public static ref bool VerboseLogs => ref ((StaticBox<bool>)ᏑVerboseLogs).ValueSlot;
internal static bool logFrameWrites;
internal static bool logFrameReads;
internal static readonly ж<bool> ᏑdisableExtendedConnectProtocol = new StaticBox<bool>(true);
internal static ref bool disableExtendedConnectProtocol => ref ((StaticBox<bool>)ᏑdisableExtendedConnectProtocol).ValueSlot;

internal static void init() {
    @string e = os.Getenv("GODEBUG");
    if (strings.Contains(e, "http2debug=1")) {
        VerboseLogs = true;
    }
    if (strings.Contains(e, "http2debug=2")) {
        VerboseLogs = true;
        logFrameWrites = true;
        logFrameReads = true;
    }
    if (strings.Contains(e, "http2xconnect=1")) {
        disableExtendedConnectProtocol = false;
    }
}

public static readonly @string ClientPreface = "PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"u8;
internal static UntypedInt initialMaxFrameSize => 16384;
public static readonly @string NextProtoTLS = "h2"u8;
internal static UntypedInt initialHeaderTableSize => 4096;
internal static UntypedInt initialWindowSize => 65535;
internal static UntypedInt defaultMaxReadFrameSize => /* 1 << 20 */ 1048576;

internal static slice<byte> clientPreface = slice<byte>(ClientPreface);

partial struct streamState /*num:nint*/;

internal static streamState stateIdle => /* iota */ 0;
internal static streamState stateOpen => 1;
internal static streamState stateHalfClosedLocal => 2;
internal static streamState stateHalfClosedRemote => 3;
internal static streamState stateClosed => 4;

internal static array<@string> stateName = new golib.SparseArray<@string>{
    [(int)stateIdle] = "Idle",
    [(int)stateOpen] = "Open",
    [(int)stateHalfClosedLocal] = "HalfClosedLocal",
    [(int)stateHalfClosedRemote] = "HalfClosedRemote",
    [(int)stateClosed] = "Closed"
}.array();

internal static @string String⁔(/*this*/ streamState st) {
    return stateName[st];
}

partial struct Setting {
    public SettingID ID;
    public uint32 Val;
}

internal static @string String⁔(/*this*/ Setting s) {
    return fmt.Sprintf("[%v = %d]"u8, s.ID, s.Val);
}

internal static error Valid⁔(/*this*/ Setting s) {
    switch (s.ID) {
    case var ᴛ when ᴛ == SettingEnablePush: {
        if (s.Val != 1 && s.Val != 0) {
            return ((ConnectionError)(uint32)ErrCodeProtocol);
        }
        break;
    }
    case var ᴛ when ᴛ == SettingInitialWindowSize: {
        if (s.Val > (uint32)(2147483648L - 1)) {
            return ((ConnectionError)(uint32)ErrCodeFlowControl);
        }
        break;
    }
    case var ᴛ when ᴛ == SettingMaxFrameSize: {
        if (s.Val < 16384 || s.Val > (1 << 24) - 1) {
            return ((ConnectionError)(uint32)ErrCodeProtocol);
        }
        break;
    }
    case var ᴛ when ᴛ == SettingEnableConnectProtocol: {
        if (s.Val != 1 && s.Val != 0) {
            return ((ConnectionError)(uint32)ErrCodeProtocol);
        }
        break;
    }}

    return default;
}

partial struct SettingID /*num:uint16*/;

public static SettingID SettingHeaderTableSize => 0x1;
public static SettingID SettingEnablePush => 0x2;
public static SettingID SettingMaxConcurrentStreams => 0x3;
public static SettingID SettingInitialWindowSize => 0x4;
public static SettingID SettingMaxFrameSize => 0x5;
public static SettingID SettingMaxHeaderListSize => 0x6;
public static SettingID SettingEnableConnectProtocol => 0x8;
public static SettingID SettingNoRFC7540Priorities => 0x9;

[GoLazy] partial class lazyᴛsettingName { internal static map<SettingID, @string> settingName = new map<SettingID, @string>{
    [SettingHeaderTableSize] = "HEADER_TABLE_SIZE",
    [SettingEnablePush] = "ENABLE_PUSH",
    [SettingMaxConcurrentStreams] = "MAX_CONCURRENT_STREAMS",
    [SettingInitialWindowSize] = "INITIAL_WINDOW_SIZE",
    [SettingMaxFrameSize] = "MAX_FRAME_SIZE",
    [SettingMaxHeaderListSize] = "MAX_HEADER_LIST_SIZE",
    [SettingEnableConnectProtocol] = "ENABLE_CONNECT_PROTOCOL",
    [SettingNoRFC7540Priorities] = "NO_RFC7540_PRIORITIES"
}; }

internal static @string String⁔(/*this*/ SettingID s) {
    var (v, ok) = settingName[s, ꟷ]; if (ok) {
        return v;
    }
    return fmt.Sprintf("UNKNOWN_SETTING_%d"u8, (uint16)s);
}

internal static bool validWireHeaderFieldName(@string v) {
    if (len(v) == 0) {
        return false;
    }
    foreach (var (_, r) in v) {
        if (!httpguts.IsTokenRune(r)) {
            return false;
        }
        if ('A' <= r && r <= 'Z') {
            return false;
        }
    }
    return true;
}

internal static @string httpCodeString(nint code) {
    switch (code) {
    case 200: {
        return "200";
    }
    case 404: {
        return "404";
    }}

    return strconv.Itoa(code);
}

partial interface stringWriter {
    (nint n, error err) WriteString(@string s);
}

partial struct closeWaiter /*chan EmptyStruct*/;

internal static void Init⁔(/*this*/ ref closeWaiter cw) {
    cw = new channel<EmptyStruct>(0);
}

internal static void Close⁔(/*this*/ closeWaiter cw) {
    close<EmptyStruct>(cw);
}

internal static void Wait⁔(/*this*/ closeWaiter cw) {
    ᐸꟷ<EmptyStruct>(cw);
}

partial struct bufferedWriter {
    internal incomparable _;
    internal net.Conn conn;
    internal ж<bufio.Writer> bw;
    internal time.Duration byteTimeout;
}

internal static ж<bufferedWriter> newBufferedWriter(net.Conn conn, time.Duration timeout) {
    return Ꮡ(new bufferedWriter(
        conn: conn,
        byteTimeout: timeout
    ));
}

internal static UntypedInt bufWriterPoolBufferSize => /* 4 << 10 */ 4096;

[GoLazy] partial class lazyᴛbufWriterPool { internal static readonly ж<sync.Pool> ᏑbufWriterPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func8")] () => bufio.NewWriterSize(default, bufWriterPoolBufferSize).OrTypedNil()
)); }
internal static ref sync.Pool bufWriterPool => ref ((StaticBox<sync.Pool>)ᏑbufWriterPool).ValueSlot;

internal static nint Available⁔(/*this*/ ref bufferedWriter w) {
    if (w.bw == nil) {
        return bufWriterPoolBufferSize;
    }
    return w.bw.Available();
}

internal static (nint n, error err) Write⁔(/*this*/ ж<bufferedWriter> Ꮡw, slice<byte> p) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (w.bw == nil) {
        var bw = ᏑbufWriterPool.Get()._<ж<bufio.Writer>>();
        bw.Reset(new bufferedWriterTimeoutWriterжWriter(Ꮡw.Reinterpret<bufferedWriter, bufferedWriterTimeoutWriter>()));
        w.bw = bw;
    }
    return w.bw.Write(p);
}

internal static error Flush⁔(/*this*/ ref bufferedWriter w) {
    var bw = w.bw;
    if (bw == nil) {
        return default;
    }
    var err = bw.Flush();
    bw.Reset(default);
    ᏑbufWriterPool.Put(bw.OrTypedNil());
    w.bw = default;
    return err;
}

partial struct bufferedWriterTimeoutWriter /*bufferedWriter*/;

internal static (nint n, error err) Write⁔(/*this*/ ref bufferedWriterTimeoutWriter w, slice<byte> p) {
    return writeWithByteTimeout(w.conn, w.byteTimeout, p);
}

internal static (nint n, error err) writeWithByteTimeout(net.Conn conn, time.Duration timeout, slice<byte> p) {
    nint n = default;

    if (timeout <= 0) {
        return conn.Write(p);
    }
    for (;;) {
        conn.SetWriteDeadline(time.Now().Add(timeout));
        var (nn, errΔ1) = conn.Write(p.slice(n));
        n += nn;
        if (n == len(p) || nn == 0 || !errors.Is(errΔ1, os.ErrDeadlineExceeded)) {
            conn.SetWriteDeadline(new time.Time());
            return (n, errΔ1);
        }
    }
}

internal static uint32 mustUint31(int32 v) {
    if (v < 0 || v > 2147483647) {
        throw panic("out of range");
    }
    return (uint32)v;
}

internal static bool bodyAllowedForStatus(nint status) {
    switch (ᐧ) {
    case {} when status >= 100 && status <= 199: {
        return false;
    }
    case {} when status is 204: {
        return false;
    }
    case {} when status is 304: {
        return false;
    }}

    return true;
}

partial struct httpError {
    internal incomparable _;
    internal @string msg;
    internal bool timeout;
}

internal static @string Error⁔(/*this*/ ref httpError e) { return e.msg; }
internal static bool Timeout⁔(/*this*/ ref httpError e) { return e.timeout; }
internal static bool Temporary⁔(/*this*/ ref httpError e) { return true; }

internal static error errTimeout = new httpErrorжerror(Ꮡ(new httpError(msg: "http2: timeout awaiting response headers", timeout: true)));

partial interface connectionStater {
    tls.ConnectionState ConnectionState();
}

internal static readonly ж<sync.Pool> ᏑsorterPool = new StaticBox<sync.Pool>(new sync.Pool(New: [GoFunc("init.func9")] () => @new<sorter>()));
internal static ref sync.Pool sorterPool => ref ((StaticBox<sync.Pool>)ᏑsorterPool).ValueSlot;

partial struct sorter {
    internal slice<@string> v;
}

internal static nint Len⁔(/*this*/ ref sorter s) { return len(s.v); }
internal static void Swap⁔(/*this*/ ref sorter s, nint i, nint j) { (s.v[i], s.v[j]) = (s.v[j], s.v[i]); }
internal static bool Less⁔(/*this*/ ref sorter s, nint i, nint j) { return s.v[i] < s.v[j]; }

internal static slice<@string> Keys⁔(/*this*/ ж<sorter> Ꮡs, Δhttp.Header h) {
    ref var s = ref Ꮡs.DerefOrNull();

    var keys = s.v[..0];
    foreach (var (k, _) in h) {
        keys = append(keys, k);
    }
    s.v = keys;
    sort.Sort(new sorterжInterface(Ꮡs));
    return keys;
}

internal static void SortStrings⁔(/*this*/ ж<sorter> Ꮡs, slice<@string> ss) {
    ref var s = ref Ꮡs.DerefOrNull();

    var save = s.v;
    s.v = ss;
    sort.Sort(new sorterжInterface(Ꮡs));
    s.v = save;
}

partial struct incomparable /*[0]Action*/;

} // end http2_package
