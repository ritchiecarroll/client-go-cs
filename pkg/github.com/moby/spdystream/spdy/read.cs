// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.github.com.moby.spdystream;

using zlib = compress.zlib_package;
using binary = encoding.binary_package;
using io = io_package;
using ioutil = go.io.ioutil_package;
using http = net.http_package;
using strings = strings_package;
using compress;
using encoding;
using go.io;
using net;

partial class spdy_package {

internal static error read⁔(/*this*/ ж<SynStreamFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> f) {
    return f.readSynStreamFrame(h, Ꮡframe);
}

internal static error read⁔(/*this*/ ж<SynReplyFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> f) {
    return f.readSynReplyFrame(h, Ꮡframe);
}

internal static error read⁔(/*this*/ ж<RstStreamFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) {
    ref var frame = ref Ꮡframe.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader = h;
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStreamId); if (err != nil) {
            return err;
        }
    }
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStatus); if (err != nil) {
            return err;
        }
    }
    if (frame.Status == 0) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.StreamId)));
    }
    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    return default;
}

internal static error read⁔(/*this*/ ref SettingsFrame frame, ControlFrameHeader h, ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader = h;
    ref var numSettings = ref heap(new uint32(), out var ᏑnumSettings);
    {
        var err = binary.Read(f.r, binary.BigEndian, ᏑnumSettings); if (err != nil) {
            return err;
        }
    }
    if (h.length < 4 || numSettings > (h.length - 4) / 8) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    frame.FlagIdValues = new slice<SettingsFlagIdValue>((nint)(numSettings));
    for (var i = (uint32)0; i < numSettings; i++) {
        {
            var err = binary.Read(f.r, binary.BigEndian, Ꮡ(frame.FlagIdValues, i).ᏑId); if (err != nil) {
                return err;
            }
        }
        frame.FlagIdValues[i].Flag = (SettingsFlag)(uint8)((((SettingsId)(frame.FlagIdValues[i].Id & 0xff000000U)) >> 24));
        frame.FlagIdValues[i].Id &= (SettingsId)(0xffffff);
        {
            var err = binary.Read(f.r, binary.BigEndian, Ꮡ(frame.FlagIdValues, i).of(SettingsFlagIdValue.ᏑValue)); if (err != nil) {
                return err;
            }
        }
    }
    return default;
}

internal static error read⁔(/*this*/ ж<PingFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) {
    ref var frame = ref Ꮡframe.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader = h;
    var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑId); if (err != nil) {
        return err;
    }
    if (frame.Id == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    if (frame.CFHeader.Flags != 0) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, (StreamId)frame.Id)));
    }
    return default;
}

internal static error read⁔(/*this*/ ж<GoAwayFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) {
    ref var frame = ref Ꮡframe.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader = h;
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑLastGoodStreamId); if (err != nil) {
            return err;
        }
    }
    if (frame.CFHeader.Flags != 0) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.LastGoodStreamId)));
    }
    if (frame.CFHeader.length != 8) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.LastGoodStreamId)));
    }
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStatus); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error read⁔(/*this*/ ж<HeadersFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> f) {
    return f.readHeadersFrame(h, Ꮡframe);
}

internal static error read⁔(/*this*/ ж<WindowUpdateFrame> Ꮡframe, ControlFrameHeader h, ж<Framer> Ꮡf) {
    ref var frame = ref Ꮡframe.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader = h;
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStreamId); if (err != nil) {
            return err;
        }
    }
    if (frame.CFHeader.Flags != 0) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.StreamId)));
    }
    if (frame.CFHeader.length != 8) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.StreamId)));
    }
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑDeltaWindowSize); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static partial (controlFrame, error) newControlFrame(ControlFrameType frameType) {
    var (ctor, ok) = cframeCtor[frameType, ꟷ];
    if (!ok) {
        return (default, new Errorжerror(Ꮡ(new Error(Err: InvalidControlFrame))));
    }
    return (ctor(), default);
}

[GoLazy] partial class lazyᴛcframeCtor { internal static map<ControlFrameType, Func<controlFrame>> cframeCtor = new map<ControlFrameType, Func<controlFrame>>{
    [TypeSynStream] = [GoFunc("init.func1")] () => new SynStreamFrameжcontrolFrame(@new<SynStreamFrame>()),
    [TypeSynReply] = [GoFunc("init.func2")] () => new SynReplyFrameжcontrolFrame(@new<SynReplyFrame>()),
    [TypeRstStream] = [GoFunc("init.func3")] () => new RstStreamFrameжcontrolFrame(@new<RstStreamFrame>()),
    [TypeSettings] = [GoFunc("init.func4")] () => new SettingsFrameжcontrolFrame(@new<SettingsFrame>()),
    [TypePing] = [GoFunc("init.func5")] () => new PingFrameжcontrolFrame(@new<PingFrame>()),
    [TypeGoAway] = [GoFunc("init.func6")] () => new GoAwayFrameжcontrolFrame(@new<GoAwayFrame>()),
    [TypeHeaders] = [GoFunc("init.func7")] () => new HeadersFrameжcontrolFrame(@new<HeadersFrame>()),
    [TypeWindowUpdate] = [GoFunc("init.func8")] () => new WindowUpdateFrameжcontrolFrame(@new<WindowUpdateFrame>())
}; }

internal static error uncorkHeaderDecompressor⁔(/*this*/ ж<Framer> Ꮡf, int64 payloadSize) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.headerDecompressor != nil) {
        f.headerReader.N = payloadSize;
        return default;
    }
    f.headerReader = new io.LimitedReader(R: f.r, N: payloadSize);
    var (decompressor, err) = zlib.NewReaderDict(new io.LimitedReaderжReader(Ꮡf.ᏑheaderReader), (slice<byte>)headerDictionary);
    if (err != nil) {
        return err;
    }
    f.headerDecompressor = decompressor;
    return default;
}

internal static (Frame, error) ReadFrame⁔(/*this*/ ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    ref var firstWord = ref heap(new uint32(), out var ᏑfirstWord);
    var err = binary.Read(f.r, binary.BigEndian, ᏑfirstWord); if (err != nil) {
        return (default, err);
    }
    if ((firstWord & 0x80000000U) != 0) {
        var frameType = (ControlFrameType)(uint16)((firstWord & 0xffff));
        var version = (uint16)(firstWord >> 16 & 0x7fff);
        return Ꮡf.parseControlFrame(version, frameType);
    }
    var (ᴛ1, ᴛ2) = f.parseDataFrame((StreamId)(firstWord & 0x7fffffff));
    return (new DataFrameжFrame(ᴛ1), ᴛ2);
}

internal static partial (Frame, error) parseControlFrame⁔(/*this*/ ж<Framer> Ꮡf, uint16 version, ControlFrameType frameType) {
    ref var f = ref Ꮡf.DerefOrNull();

    ref var length = ref heap(new uint32(), out var Ꮡlength);
    var errΔ1 = binary.Read(f.r, binary.BigEndian, Ꮡlength); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var maxControlFramePayload = (uint32)MaxDataLength;
    if (f.maxFrameLength > 0) {
        maxControlFramePayload = f.maxFrameLength;
    }

    var flags = (ControlFlags)(uint8)(((length & 0xff000000U) >> 24));
    length &= (uint32)(0xffffff);
    if (length > maxControlFramePayload) {
        var (_, errΔ2) = io.CopyN(ioutil.Discard, f.r, (int64)length); if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        return (default, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0))));
    }
    var header = new ControlFrameHeader(version, frameType, flags, length);
    var (cframe, err) = newControlFrame(frameType);
    if (err != nil) {
        return (default, err);
    }
    err = cframe.read(header, Ꮡf); if (err != nil) {
        return (default, err);
    }
    return (cframe, default);
}

internal static (http.Header, error) parseHeaderValueBlock⁔(/*this*/ ref Framer f, io.Reader r, StreamId streamId) {
    ref var numHeaders = ref heap(new uint32(), out var ᏑnumHeaders);
    {
        var err = binary.Read(r, binary.BigEndian, ᏑnumHeaders); if (err != nil) {
            return (default, err);
        }
    }
    var maxHeaders = defaultMaxHeaderCount;
    if (f.maxHeaderCount > 0) {
        maxHeaders = f.maxHeaderCount;
    }
    if (numHeaders > maxHeaders) {
        return (default, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, streamId))));
    }
    var maxFieldSize = defaultMaxHeaderFieldSize;
    if (f.maxHeaderFieldSize > 0) {
        maxFieldSize = f.maxHeaderFieldSize;
    }
    error e = default;
    var h = new http.Header((nint)numHeaders);
    for (nint i = 0; i < (nint)numHeaders; i++) {
        ref var length = ref heap(new uint32(), out var Ꮡlength);
        {
            var err = binary.Read(r, binary.BigEndian, Ꮡlength); if (err != nil) {
                return (default, err);
            }
        }
        if (length > maxFieldSize) {
            return (default, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, streamId))));
        }
        var nameBytes = new slice<byte>((nint)(length));
        {
            var (_, err) = io.ReadFull(r, nameBytes); if (err != nil) {
                return (default, err);
            }
        }
        @string name = (@string)nameBytes;
        if (name != strings.ToLower(name)) {
            e = new Errorжerror(Ꮡ(new Error(UnlowercasedHeaderName, streamId)));
            name = strings.ToLower(name);
        }
        if (h[name] != nil) {
            e = new Errorжerror(Ꮡ(new Error(DuplicateHeaders, streamId)));
        }
        {
            var err = binary.Read(r, binary.BigEndian, Ꮡlength); if (err != nil) {
                return (default, err);
            }
        }
        if (length > maxFieldSize) {
            return (default, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, streamId))));
        }
        var value = new slice<byte>((nint)(length));
        {
            var (_, err) = io.ReadFull(r, value); if (err != nil) {
                return (default, err);
            }
        }
        var valueList = strings.Split((@string)value, headerValueSeparator);
        foreach (var (_, v) in range(valueList)) {
            h.Add(name, v);
        }
    }
    if (e != nil) {
        return (h, e);
    }
    return (h, default);
}

internal static error readSynStreamFrame⁔(/*this*/ ж<Framer> Ꮡf, ControlFrameHeader h, ж<SynStreamFrame> Ꮡframe) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    frame.CFHeader = h;
    error err = default;
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStreamId); if (err != nil) {
        return err;
    }
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑAssociatedToStreamId); if (err != nil) {
        return err;
    }
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑPriority); if (err != nil) {
        return err;
    }
    frame.Priority >>= 5;
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑSlot); if (err != nil) {
        return err;
    }
    var reader = f.r;
    if (!f.headerCompressionDisabled) {
        var errΔ1 = Ꮡf.uncorkHeaderDecompressor((int64)(h.length - 10));
        if (errΔ1 != nil) {
            return errΔ1;
        }
        reader = f.headerDecompressor;
    }
    (frame.Headers, err) = f.parseHeaderValueBlock(reader, frame.StreamId);
    if (!f.headerCompressionDisabled && (AreEqual(err, io.EOF) && f.headerReader.N == 0 || f.headerReader.N != 0)) {
        err = new Errorжerror(Ꮡ(new Error(WrongCompressedPayloadSize, 0)));
    }
    if (err != nil) {
        return err;
    }
    foreach (var (hΔ1, _) in frame.Headers) {
        if (invalidReqHeaders[hΔ1]) {
            return new Errorжerror(Ꮡ(new Error(InvalidHeaderPresent, frame.StreamId)));
        }
    }
    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    return default;
}

internal static error readSynReplyFrame⁔(/*this*/ ж<Framer> Ꮡf, ControlFrameHeader h, ж<SynReplyFrame> Ꮡframe) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    frame.CFHeader = h;
    error err = default;
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStreamId); if (err != nil) {
        return err;
    }
    var reader = f.r;
    if (!f.headerCompressionDisabled) {
        var errΔ1 = Ꮡf.uncorkHeaderDecompressor((int64)(h.length - 4));
        if (errΔ1 != nil) {
            return errΔ1;
        }
        reader = f.headerDecompressor;
    }
    (frame.Headers, err) = f.parseHeaderValueBlock(reader, frame.StreamId);
    if (!f.headerCompressionDisabled && (AreEqual(err, io.EOF) && f.headerReader.N == 0 || f.headerReader.N != 0)) {
        err = new Errorжerror(Ꮡ(new Error(WrongCompressedPayloadSize, 0)));
    }
    if (err != nil) {
        return err;
    }
    foreach (var (hΔ1, _) in frame.Headers) {
        if (invalidRespHeaders[hΔ1]) {
            return new Errorжerror(Ꮡ(new Error(InvalidHeaderPresent, frame.StreamId)));
        }
    }
    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    return default;
}

internal static error readHeadersFrame⁔(/*this*/ ж<Framer> Ꮡf, ControlFrameHeader h, ж<HeadersFrame> Ꮡframe) {
    ref var f = ref Ꮡf.DerefOrNull();
    ref var frame = ref Ꮡframe.DerefOrNull();

    frame.CFHeader = h;
    error err = default;
    err = binary.Read(f.r, binary.BigEndian, Ꮡframe.ᏑStreamId); if (err != nil) {
        return err;
    }
    var reader = f.r;
    if (!f.headerCompressionDisabled) {
        var errΔ1 = Ꮡf.uncorkHeaderDecompressor((int64)(h.length - 4));
        if (errΔ1 != nil) {
            return errΔ1;
        }
        reader = f.headerDecompressor;
    }
    (frame.Headers, err) = f.parseHeaderValueBlock(reader, frame.StreamId);
    if (!f.headerCompressionDisabled && (AreEqual(err, io.EOF) && f.headerReader.N == 0 || f.headerReader.N != 0)) {
        err = new Errorжerror(Ꮡ(new Error(WrongCompressedPayloadSize, 0)));
    }
    if (err != nil) {
        return err;
    }
    map<@string, bool> invalidHeaders = default;
    if (frame.StreamId % 2 == 0) {
        invalidHeaders = invalidReqHeaders;
    } else {
        invalidHeaders = invalidRespHeaders;
    }
    foreach (var (hΔ1, _) in frame.Headers) {
        if (invalidHeaders[hΔ1]) {
            return new Errorжerror(Ꮡ(new Error(InvalidHeaderPresent, frame.StreamId)));
        }
    }
    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    return default;
}

internal static (ж<DataFrame>, error) parseDataFrame⁔(/*this*/ ref Framer f, StreamId streamId) {
    ref var length = ref heap(new uint32(), out var Ꮡlength);
    {
        var err = binary.Read(f.r, binary.BigEndian, Ꮡlength); if (err != nil) {
            return (default, err);
        }
    }
    ref var frame = ref heap(new DataFrame(), out var Ꮡframe);
    frame.StreamId = streamId;
    frame.Flags = (DataFlags)(uint8)((length >> 24));
    length &= (uint32)(0xffffff);
    frame.Data = new slice<byte>((nint)(length));
    {
        var (_, err) = io.ReadFull(f.r, frame.Data); if (err != nil) {
            return (default, err);
        }
    }
    if (frame.StreamId == 0) {
        return (default, new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0))));
    }
    return (Ꮡframe, default);
}

} // end spdy_package
