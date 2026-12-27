// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.github.com.moby.spdystream;

using binary = encoding.binary_package;
using io = io_package;
using math = math_package;
using http = net.http_package;
using strings = strings_package;
using compress;
using encoding;
using net;

partial class spdy_package {

internal static partial error write⁔(/*this*/ ж<SynStreamFrame> Ꮡframe, ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return f.writeSynStreamFrame(Ꮡframe);
}

internal static partial error write⁔(/*this*/ ж<SynReplyFrame> Ꮡframe, ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return f.writeSynReplyFrame(Ꮡframe);
}

internal static error /*err*/ write⁔(/*this*/ ref RstStreamFrame frame, ж<Framer> Ꮡf) {
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeRstStream;
    frame.CFHeader.Flags = 0;
    frame.CFHeader.length = 8;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    if (frame.Status == 0) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, frame.StreamId)));
    }
    err = binary.Write(f.w, binary.BigEndian, frame.Status); if (err != nil) {
        return err;
    }
    return err;
}

internal static error /*err*/ write⁔(/*this*/ ref SettingsFrame frame, ж<Framer> Ꮡf) {
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeSettings;
    nint payloadLen = len(frame.FlagIdValues) * 8 + 4;
    if (payloadLen > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    frame.CFHeader.length = (uint32)payloadLen;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    nint n = len(frame.FlagIdValues);
    if ((uint64)n > math.MaxUint32) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    err = binary.Write(f.w, binary.BigEndian, (uint32)n); if (err != nil) {
        return err;
    }
    foreach (var (_, flagIdValue) in range(frame.FlagIdValues)) {
        var flagId = (uint32)flagIdValue.Flag << 24 | (uint32)flagIdValue.Id;
        err = binary.Write(f.w, binary.BigEndian, flagId); if (err != nil) {
            return err;
        }
        err = binary.Write(f.w, binary.BigEndian, flagIdValue.Value); if (err != nil) {
            return err;
        }
    }
    return err;
}

internal static error /*err*/ write⁔(/*this*/ ref PingFrame frame, ж<Framer> Ꮡf) {
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    if (frame.Id == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypePing;
    frame.CFHeader.Flags = 0;
    frame.CFHeader.length = 4;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.Id); if (err != nil) {
        return err;
    }
    return err;
}

internal static error /*err*/ write⁔(/*this*/ ref GoAwayFrame frame, ж<Framer> Ꮡf) {
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeGoAway;
    frame.CFHeader.Flags = 0;
    frame.CFHeader.length = 8;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.LastGoodStreamId); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.Status); if (err != nil) {
        return err;
    }
    return default;
}

internal static partial error write⁔(/*this*/ ж<HeadersFrame> Ꮡframe, ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return f.writeHeadersFrame(Ꮡframe);
}

internal static error /*err*/ write⁔(/*this*/ ref WindowUpdateFrame frame, ж<Framer> Ꮡf) {
    error err = default;
    ref var f = ref Ꮡf.DerefOrNull();

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeWindowUpdate;
    frame.CFHeader.Flags = 0;
    frame.CFHeader.length = 8;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.DeltaWindowSize); if (err != nil) {
        return err;
    }
    return default;
}

internal static partial error write⁔(/*this*/ ж<DataFrame> Ꮡframe, ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    return f.writeDataFrame(Ꮡframe);
}

internal static partial error WriteFrame⁔(/*this*/ ж<Framer> Ꮡf, Frame frame) {
    return frame.write(Ꮡf);
}

internal static error writeControlFrameHeader(io.Writer w, ControlFrameHeader h) {
    {
        var err = binary.Write(w, binary.BigEndian, (uint16)(0x8000 | h.version)); if (err != nil) {
            return err;
        }
    }
    {
        var err = binary.Write(w, binary.BigEndian, h.frameType); if (err != nil) {
            return err;
        }
    }
    var flagsAndLength = (uint32)h.Flags << 24 | h.length;
    {
        var err = binary.Write(w, binary.BigEndian, flagsAndLength); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static (nint n, error err) writeHeaderValueBlock(io.Writer w, http.Header h) {
    nint n = default;
    error err = default;

    n = 0;
    nint numHeaders = len(h);
    if (numHeaders > math.MaxInt32) {
        return (n, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0))));
    }
    err = binary.Write(w, binary.BigEndian, (uint32)numHeaders); if (err != nil) {
        return (n, err);
    }
    n += 4;
    foreach (var (kᴛ1, values) in h) {
        var name = kᴛ1;

        nint nameLen = len(name);
        if (nameLen > math.MaxInt32) {
            return (n, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0))));
        }
        err = binary.Write(w, binary.BigEndian, (uint32)nameLen); if (err != nil) {
            return (n, err);
        }
        n += 4;
        name = strings.ToLower(name);
        (_, err) = io.WriteString(w, name); if (err != nil) {
            return (n, err);
        }
        n += nameLen;
        @string v = strings.Join(values, headerValueSeparator);
        nint vLen = len(v);
        if (vLen > math.MaxInt32) {
            return (n, new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0))));
        }
        err = binary.Write(w, binary.BigEndian, (uint32)vLen); if (err != nil) {
            return (n, err);
        }
        n += 4;
        (_, err) = io.WriteString(w, v); if (err != nil) {
            return (n, err);
        }
        n += vLen;
    }
    return (n, err);
}

internal static partial error /*err*/ writeSynStreamFrame⁔(/*this*/ ref Framer f, ж<SynStreamFrame> Ꮡframe) {
    error err = default;
    ref var frame = ref Ꮡframe.DerefOrNull();

    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    io.Writer writer = new bytes_BufferжWriter(f.headerBuf);
    if (!f.headerCompressionDisabled) {
        writer = new zlib_WriterжWriter(f.headerCompressor);
    }
    (_, err) = writeHeaderValueBlock(writer, frame.Headers); if (err != nil) {
        return err;
    }
    if (!f.headerCompressionDisabled) {
        f.headerCompressor.Flush();
    }

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeSynStream;
    nint hLen = len(f.headerBuf.Bytes()) + 10;
    if (hLen > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    frame.CFHeader.length = (uint32)hLen;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.AssociatedToStreamId); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, (uint8)(frame.Priority << 5)); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.Slot); if (err != nil) {
        return err;
    }
    var evalᴛ1 = f.headerBuf.Bytes();
    (_, err) = f.w.Write(evalᴛ1); if (err != nil) {
        return err;
    }
    f.headerBuf.Reset();
    return default;
}

internal static partial error /*err*/ writeSynReplyFrame⁔(/*this*/ ref Framer f, ж<SynReplyFrame> Ꮡframe) {
    error err = default;
    ref var frame = ref Ꮡframe.DerefOrNull();

    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    io.Writer writer = new bytes_BufferжWriter(f.headerBuf);
    if (!f.headerCompressionDisabled) {
        writer = new zlib_WriterжWriter(f.headerCompressor);
    }
    (_, err) = writeHeaderValueBlock(writer, frame.Headers); if (err != nil) {
        return err;
    }
    if (!f.headerCompressionDisabled) {
        f.headerCompressor.Flush();
    }

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeSynReply;
    nint hLen = len(f.headerBuf.Bytes()) + 4;
    if (hLen > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    frame.CFHeader.length = (uint32)hLen;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    var evalᴛ1 = f.headerBuf.Bytes();
    (_, err) = f.w.Write(evalᴛ1); if (err != nil) {
        return err;
    }
    f.headerBuf.Reset();
    return err;
}

internal static partial error /*err*/ writeHeadersFrame⁔(/*this*/ ref Framer f, ж<HeadersFrame> Ꮡframe) {
    error err = default;
    ref var frame = ref Ꮡframe.DerefOrNull();

    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    io.Writer writer = new bytes_BufferжWriter(f.headerBuf);
    if (!f.headerCompressionDisabled) {
        writer = new zlib_WriterжWriter(f.headerCompressor);
    }
    (_, err) = writeHeaderValueBlock(writer, frame.Headers); if (err != nil) {
        return err;
    }
    if (!f.headerCompressionDisabled) {
        f.headerCompressor.Flush();
    }

    frame.CFHeader.version = Version;
    frame.CFHeader.frameType = TypeHeaders;
    nint hLen = len(f.headerBuf.Bytes()) + 4;
    if (hLen > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidControlFrame, 0)));
    }
    frame.CFHeader.length = (uint32)hLen;

    err = writeControlFrameHeader(f.w, frame.CFHeader); if (err != nil) {
        return err;
    }
    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    var evalᴛ1 = f.headerBuf.Bytes();
    (_, err) = f.w.Write(evalᴛ1); if (err != nil) {
        return err;
    }
    f.headerBuf.Reset();
    return err;
}

internal static partial error /*err*/ writeDataFrame⁔(/*this*/ ref Framer f, ж<DataFrame> Ꮡframe) {
    error err = default;
    ref var frame = ref Ꮡframe.DerefOrNull();

    if (frame.StreamId == 0) {
        return new Errorжerror(Ꮡ(new Error(ZeroStreamId, 0)));
    }
    if ((StreamId)(frame.StreamId & 0x80000000U) != 0 || len(frame.Data) > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidDataFrame, frame.StreamId)));
    }

    err = binary.Write(f.w, binary.BigEndian, frame.StreamId); if (err != nil) {
        return err;
    }
    nint dLen = len(frame.Data);
    if (dLen > MaxDataLength) {
        return new Errorжerror(Ꮡ(new Error(InvalidDataFrame, frame.StreamId)));
    }
    var flagsAndLength = (uint32)frame.Flags << 24 | (uint32)dLen;
    err = binary.Write(f.w, binary.BigEndian, flagsAndLength); if (err != nil) {
        return err;
    }
    (_, err) = f.w.Write(frame.Data); if (err != nil) {
        return err;
    }
    return default;
}

} // end spdy_package
