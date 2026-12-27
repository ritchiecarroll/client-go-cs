namespace go.github.com.json_iterator.go;

using fmt = fmt_package;

partial class jsoniter_package {

internal static bool /*ret*/ ReadNil⁔(/*this*/ ref Iterator iter) {
    var c = iter.nextToken();
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return true;
    }
    iter.unreadByte();
    return false;
}

internal static bool /*ret*/ ReadBool⁔(/*this*/ ref Iterator iter) {
    bool ret = default;

    var c = iter.nextToken();
    if (c == 't') {
        iter.skipThreeBytes((byte)'r', (byte)'u', (byte)'e');
        return true;
    }
    if (c == 'f') {
        iter.skipFourBytes((byte)'a', (byte)'l', (byte)'s', (byte)'e');
        return false;
    }
    iter.ReportError("ReadBool", "expect t or f, but found "u8 + ((sstring)slice<byte>([c])));
    return ret;
}

internal static slice<byte> SkipAndReturnBytes⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.startCapture(iter.head);
    Ꮡiter.Skip();
    return iter.stopCapture();
}

internal static slice<byte> SkipAndAppendBytes⁔(/*this*/ ж<Iterator> Ꮡiter, slice<byte> buf) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.startCaptureTo(buf, iter.head);
    Ꮡiter.Skip();
    return iter.stopCapture();
}

internal static void startCaptureTo⁔(/*this*/ ref Iterator iter, slice<byte> buf, nint captureStartedAt) {
    if (iter.captured != nil) {
        throw panic("already in capture mode");
    }
    iter.captureStartedAt = captureStartedAt;
    iter.captured = buf;
}

internal static void startCapture⁔(/*this*/ ref Iterator iter, nint captureStartedAt) {
    iter.startCaptureTo(new slice<byte>(0, 32), captureStartedAt);
}

internal static slice<byte> stopCapture⁔(/*this*/ ref Iterator iter) {
    if (iter.captured == nil) {
        throw panic("not in capture mode");
    }
    var captured = iter.captured;
    var remaining = iter.buf.slice(iter.captureStartedAt, iter.head);
    iter.captureStartedAt = -1;
    iter.captured = default;
    return appendꓸꓸꓸ(captured, remaining);
}

internal static void Skip⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    switch (c) {
    case (byte)'"': {
        iter.skipString();
        break;
    }
    case (byte)'n': {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        break;
    }
    case (byte)'t': {
        iter.skipThreeBytes((byte)'r', (byte)'u', (byte)'e');
        break;
    }
    case (byte)'f': {
        iter.skipFourBytes((byte)'a', (byte)'l', (byte)'s', (byte)'e');
        break;
    }
    case (byte)'0': {
        iter.unreadByte();
        iter.ReadFloat32();
        break;
    }
    case (byte)'-' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
        iter.skipNumber();
        break;
    }
    case (byte)'[': {
        Ꮡiter.skipArray();
        break;
    }
    case (byte)'{': {
        Ꮡiter.skipObject();
        break;
    }
    default: {
        iter.ReportError("Skip", fmt.Sprintf("do not know how to skip: %v"u8, c));
        return;
    }}

}

internal static void skipFourBytes⁔(/*this*/ ref Iterator iter, byte b1, byte b2, byte b3, byte b4) {
    if (iter.readByte() != b1) {
        iter.ReportError("skipFourBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3, b4])));
        return;
    }
    if (iter.readByte() != b2) {
        iter.ReportError("skipFourBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3, b4])));
        return;
    }
    if (iter.readByte() != b3) {
        iter.ReportError("skipFourBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3, b4])));
        return;
    }
    if (iter.readByte() != b4) {
        iter.ReportError("skipFourBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3, b4])));
        return;
    }
}

internal static void skipThreeBytes⁔(/*this*/ ref Iterator iter, byte b1, byte b2, byte b3) {
    if (iter.readByte() != b1) {
        iter.ReportError("skipThreeBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3])));
        return;
    }
    if (iter.readByte() != b2) {
        iter.ReportError("skipThreeBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3])));
        return;
    }
    if (iter.readByte() != b3) {
        iter.ReportError("skipThreeBytes", fmt.Sprintf("expect %s"u8, (@string)slice<byte>([b1, b2, b3])));
        return;
    }
}

} // end jsoniter_package
