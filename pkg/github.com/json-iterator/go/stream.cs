namespace go.github.com.json_iterator.go;

using io = io_package;

partial class jsoniter_package {

partial struct Stream {
    internal ж<frozenConfig> cfg;
    internal io.Writer @out;
    internal slice<byte> buf;
    public error Error;
    internal nint indention;
    public any Attachment;
}

public static ж<Stream> NewStream(API cfg, io.Writer @out, nint bufSize) {
    return Ꮡ(new Stream(
        cfg: cfg._<ж<frozenConfig>>(),
        @out: @out,
        buf: new slice<byte>(0, bufSize),
        Error: default,
        indention: 0
    ));
}

internal static StreamPool Pool⁔(/*this*/ ref Stream stream) {
    return new frozenConfigжStreamPool(stream.cfg);
}

internal static void Reset⁔(/*this*/ ref Stream stream, io.Writer @out) {
    stream.@out = @out;
    stream.buf = stream.buf[..0];
}

internal static nint Available⁔(/*this*/ ref Stream stream) {
    return cap(stream.buf) - len(stream.buf);
}

internal static nint Buffered⁔(/*this*/ ref Stream stream) {
    return len(stream.buf);
}

internal static slice<byte> Buffer⁔(/*this*/ ref Stream stream) {
    return stream.buf;
}

internal static void SetBuffer⁔(/*this*/ ref Stream stream, slice<byte> buf) {
    stream.buf = buf;
}

internal static partial (nint nn, error err) Write⁔(/*this*/ ref Stream stream, slice<byte> p) {
    nint nn = default;
    error err = default;

    stream.buf = appendꓸꓸꓸ(stream.buf, p);
    if (stream.@out != nil) {
        (nn, err) = stream.@out.Write(stream.buf);
        stream.buf = stream.buf.slice(nn);
        return (nn, err);
    }
    return (len(p), default);
}

internal static void writeByte⁔(/*this*/ ref Stream stream, byte c) {
    stream.buf = append(stream.buf, c);
}

internal static void writeTwoBytes⁔(/*this*/ ref Stream stream, byte c1, byte c2) {
    stream.buf = append(stream.buf, c1, c2);
}

internal static void writeThreeBytes⁔(/*this*/ ref Stream stream, byte c1, byte c2, byte c3) {
    stream.buf = append(stream.buf, c1, c2, c3);
}

internal static void writeFourBytes⁔(/*this*/ ref Stream stream, byte c1, byte c2, byte c3, byte c4) {
    stream.buf = append(stream.buf, c1, c2, c3, c4);
}

internal static void writeFiveBytes⁔(/*this*/ ref Stream stream, byte c1, byte c2, byte c3, byte c4, byte c5) {
    stream.buf = append(stream.buf, c1, c2, c3, c4, c5);
}

internal static partial error Flush⁔(/*this*/ ref Stream stream) {
    if (stream.@out == nil) {
        return default;
    }
    if (stream.Error != nil) {
        return stream.Error;
    }
    var (_, err) = stream.@out.Write(stream.buf);
    if (err != nil) {
        if (stream.Error == nil) {
            stream.Error = err;
        }
        return err;
    }
    stream.buf = stream.buf[..0];
    return default;
}

internal static void WriteRaw⁔(/*this*/ ref Stream stream, @string s) {
    stream.buf = append(stream.buf, s.ꓸꓸꓸ);
}

internal static void WriteNil⁔(/*this*/ ref Stream stream) {
    stream.writeFourBytes((byte)'n', (byte)'u', (byte)'l', (byte)'l');
}

internal static void WriteTrue⁔(/*this*/ ref Stream stream) {
    stream.writeFourBytes((byte)'t', (byte)'r', (byte)'u', (byte)'e');
}

internal static void WriteFalse⁔(/*this*/ ref Stream stream) {
    stream.writeFiveBytes((byte)'f', (byte)'a', (byte)'l', (byte)'s', (byte)'e');
}

internal static void WriteBool⁔(/*this*/ ref Stream stream, bool val) {
    if (val) {
        stream.WriteTrue();
    } else {
        stream.WriteFalse();
    }
}

internal static void WriteObjectStart⁔(/*this*/ ref Stream stream) {
    stream.indention += stream.cfg.indentionStep;
    stream.writeByte((byte)'{');
    stream.writeIndention(0);
}

internal static void WriteObjectField⁔(/*this*/ ж<Stream> Ꮡstream, @string field) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    Ꮡstream.WriteString(field);
    if (stream.indention > 0) {
        stream.writeTwoBytes((byte)':', (byte)' ');
    } else {
        stream.writeByte((byte)':');
    }
}

internal static void WriteObjectEnd⁔(/*this*/ ref Stream stream) {
    stream.writeIndention(stream.cfg.indentionStep);
    stream.indention -= stream.cfg.indentionStep;
    stream.writeByte((byte)'}');
}

internal static void WriteEmptyObject⁔(/*this*/ ref Stream stream) {
    stream.writeByte((byte)'{');
    stream.writeByte((byte)'}');
}

internal static void WriteMore⁔(/*this*/ ref Stream stream) {
    stream.writeByte((byte)',');
    stream.writeIndention(0);
}

internal static void WriteArrayStart⁔(/*this*/ ref Stream stream) {
    stream.indention += stream.cfg.indentionStep;
    stream.writeByte((byte)'[');
    stream.writeIndention(0);
}

internal static void WriteEmptyArray⁔(/*this*/ ref Stream stream) {
    stream.writeTwoBytes((byte)'[', (byte)']');
}

internal static void WriteArrayEnd⁔(/*this*/ ref Stream stream) {
    stream.writeIndention(stream.cfg.indentionStep);
    stream.indention -= stream.cfg.indentionStep;
    stream.writeByte((byte)']');
}

internal static void writeIndention⁔(/*this*/ ref Stream stream, nint delta) {
    if (stream.indention == 0) {
        return;
    }
    stream.writeByte((byte)'\n');
    nint toWrite = stream.indention - delta;
    for (nint i = 0; i < toWrite; i++) {
        stream.buf = append(stream.buf, (byte)' ');
    }
}

} // end jsoniter_package
