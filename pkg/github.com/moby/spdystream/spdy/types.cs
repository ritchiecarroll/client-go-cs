// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

// Modifications Copyright 2014-2021 Docker Inc.

namespace go.github.com.moby.spdystream;

using bytes = bytes_package;
using zlib = compress.zlib_package;
using io = io_package;
using http = net.http_package;
using compress;
using net;
using ꓸꓸꓸFramerOption = variadic<spdy_package.FramerOption>;

partial class spdy_package {

public static UntypedInt Version => 3;

partial struct ControlFrameType /*num:uint16*/;

public static ControlFrameType TypeSynStream => 0x0001;
public static ControlFrameType TypeSynReply => 0x0002;
public static ControlFrameType TypeRstStream => 0x0003;
public static ControlFrameType TypeSettings => 0x0004;
public static ControlFrameType TypePing => 0x0006;
public static ControlFrameType TypeGoAway => 0x0007;
public static ControlFrameType TypeHeaders => 0x0008;
public static ControlFrameType TypeWindowUpdate => 0x0009;

partial struct ControlFlags /*num:uint8*/;

public static ControlFlags ControlFlagFin => 0x01;
public static ControlFlags ControlFlagUnidirectional => 0x02;
public static ControlFlags ControlFlagSettingsClearSettings => 0x01;

partial struct DataFlags /*num:uint8*/;

public static DataFlags DataFlagFin => 0x01;

public static UntypedInt MaxDataLength => /* 1<<24 - 1 */ 16777215;

internal const uint32 defaultMaxHeaderFieldSize = /* 1 << 20 */ 1048576;
internal const uint32 defaultMaxHeaderCount = 1000;

internal static readonly @string headerValueSeparator = "\x00"u8;

partial interface Frame {
    error write(ж<Framer> f);
}

partial struct ControlFrameHeader {
    internal uint16 version;
    internal ControlFrameType frameType;
    public ControlFlags Flags;
    internal uint32 length;
}

partial interface controlFrame :
    Frame
{
    error read(ControlFrameHeader h, ж<Framer> f);
}

partial struct StreamId /*num:uint32*/;

partial struct SynStreamFrame {
    public ControlFrameHeader CFHeader;
    public StreamId StreamId;
    public StreamId AssociatedToStreamId;
    public uint8 Priority;
    public uint8 Slot;
    public http.Header Headers;
}

partial struct SynReplyFrame {
    public ControlFrameHeader CFHeader;
    public StreamId StreamId;
    public http.Header Headers;
}

partial struct RstStreamStatus /*num:uint32*/;

public static RstStreamStatus ProtocolError => /* iota + 1 */ 1;
public static RstStreamStatus InvalidStream => 2;
public static RstStreamStatus RefusedStream => 3;
public static RstStreamStatus UnsupportedVersion => 4;
public static RstStreamStatus Cancel => 5;
public static RstStreamStatus InternalError => 6;
public static RstStreamStatus FlowControlError => 7;
public static RstStreamStatus StreamInUse => 8;
public static RstStreamStatus StreamAlreadyClosed => 9;
public static RstStreamStatus InvalidCredentials => 10;
public static RstStreamStatus FrameTooLarge => 11;

partial struct RstStreamFrame {
    public ControlFrameHeader CFHeader;
    public StreamId StreamId;
    public RstStreamStatus Status;
}

partial struct SettingsFlag /*num:uint8*/;

public static SettingsFlag FlagSettingsPersistValue => 0x1;
public static SettingsFlag FlagSettingsPersisted => 0x2;

partial struct SettingsId /*num:uint32*/;

public static SettingsId SettingsUploadBandwidth => /* iota + 1 */ 1;
public static SettingsId SettingsDownloadBandwidth => 2;
public static SettingsId SettingsRoundTripTime => 3;
public static SettingsId SettingsMaxConcurrentStreams => 4;
public static SettingsId SettingsCurrentCwnd => 5;
public static SettingsId SettingsDownloadRetransRate => 6;
public static SettingsId SettingsInitialWindowSize => 7;
public static SettingsId SettingsClientCretificateVectorSize => 8;

partial struct SettingsFlagIdValue {
    public SettingsFlag Flag;
    public SettingsId Id;
    public uint32 Value;
}

partial struct SettingsFrame {
    public ControlFrameHeader CFHeader;
    public slice<SettingsFlagIdValue> FlagIdValues;
}

partial struct PingFrame {
    public ControlFrameHeader CFHeader;
    public uint32 Id;
}

partial struct GoAwayStatus /*num:uint32*/;

public static GoAwayStatus GoAwayOK => /* iota */ 0;
public static GoAwayStatus GoAwayProtocolError => 1;
public static GoAwayStatus GoAwayInternalError => 2;

partial struct GoAwayFrame {
    public ControlFrameHeader CFHeader;
    public StreamId LastGoodStreamId;
    public GoAwayStatus Status;
}

partial struct HeadersFrame {
    public ControlFrameHeader CFHeader;
    public StreamId StreamId;
    public http.Header Headers;
}

partial struct WindowUpdateFrame {
    public ControlFrameHeader CFHeader;
    public StreamId StreamId;
    public uint32 DeltaWindowSize;
}

partial struct DataFrame {
    public StreamId StreamId;
    public DataFlags Flags;
    public slice<byte> Data;
}

partial struct ErrorCode /*@string*/;

public static readonly ErrorCode UnlowercasedHeaderName = "header was not lowercased"u8;
public static readonly ErrorCode DuplicateHeaders = "multiple headers with same name"u8;
public static readonly ErrorCode WrongCompressedPayloadSize = "compressed payload size was incorrect"u8;
public static readonly ErrorCode UnknownFrameType = "unknown frame type"u8;
public static readonly ErrorCode InvalidControlFrame = "invalid control frame"u8;
public static readonly ErrorCode InvalidDataFrame = "invalid data frame"u8;
public static readonly ErrorCode InvalidHeaderPresent = "frame contained invalid header"u8;
public static readonly ErrorCode ZeroStreamId = "stream id zero is disallowed"u8;

partial struct Error {
    public ErrorCode Err;
    public StreamId StreamId;
}

internal static @string Error⁔(/*this*/ ref Error e) {
    return (@string)e.Err;
}

internal static map<@string, bool> invalidReqHeaders = new map<@string, bool>{
    ["Connection"] = true,
    ["Host"] = true,
    ["Keep-Alive"] = true,
    ["Proxy-Connection"] = true,
    ["Transfer-Encoding"] = true
};

internal static map<@string, bool> invalidRespHeaders = new map<@string, bool>{
    ["Connection"] = true,
    ["Keep-Alive"] = true,
    ["Proxy-Connection"] = true,
    ["Transfer-Encoding"] = true
};

partial struct Framer {
    internal bool headerCompressionDisabled;
    internal io.Writer w;
    internal ж<bytes.Buffer> headerBuf;
    internal ж<zlib.Writer> headerCompressor;
    internal io.Reader r;
    internal io.LimitedReader headerReader;
    internal io.ReadCloser headerDecompressor;
    internal uint32 maxFrameLength;
    internal uint32 maxHeaderFieldSize;
    internal uint32 maxHeaderCount;
}

public static (ж<Framer>, error) NewFramer(io.Writer w, io.Reader r) {
    return newFramer(w, r);
}

public static (ж<Framer>, error) NewFramerWithOptions(io.Writer w, io.Reader r, params ꓸꓸꓸFramerOption optsʗp) {
    var opts = optsʗp;

    return newFramer(w, r, opts.ꓸꓸꓸ);
}

internal static (ж<Framer>, error) newFramer(io.Writer w, io.Reader r, params ꓸꓸꓸFramerOption optsʗp) {
    var opts = optsʗp.sslice();

    var compressBuf = @new<bytes.Buffer>();
    var (compressor, err) = zlib.NewWriterLevelDict(new bytes_BufferжWriter(compressBuf), zlib.BestCompression, (slice<byte>)headerDictionary);
    if (err != nil) {
        return (default, err);
    }
    var framer = Ꮡ(new Framer(
        w: w,
        headerBuf: compressBuf,
        headerCompressor: compressor,
        r: r
    ));
    foreach (var (_, opt) in range(opts)) {
        if (opt != nil) {
            opt(framer);
        }
    }
    return (framer, default);
}

} // end spdy_package
