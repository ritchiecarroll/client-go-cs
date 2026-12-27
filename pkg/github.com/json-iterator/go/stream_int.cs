namespace go.github.com.json_iterator.go;

partial class jsoniter_package {

internal static slice<uint32> digits;

internal static void initΔ4() {
    digits = new slice<uint32>(1000);
    for (var i = (uint32)0; i < 1000; i++) {
        digits[i] = (((i / 100) + '0') << 16) + ((((i / 10) % 10) + '0') << 8) + i % 10 + '0';
        if (i < 10) {
            digits[i] += ((uint32)2 << 24);
        } else if (i < 100) {
            digits[i] += ((uint32)1 << 24);
        }
    }
}

internal static slice<byte> writeFirstBuf(slice<byte> space, uint32 v) {
    var start = v >> 24;
    if (start == 0) {
        space = append(space, (byte)(v >> 16), (byte)(v >> 8));
    } else if (start == 1) {
        space = append(space, (byte)(v >> 8));
    }
    space = append(space, (byte)v);
    return space;
}

internal static slice<byte> writeBuf(slice<byte> buf, uint32 v) {
    return append(buf, (byte)(v >> 16), (byte)(v >> 8), (byte)v);
}

internal static void WriteUint8⁔(/*this*/ ref Stream stream, uint8 val) {
    stream.buf = writeFirstBuf(stream.buf, digits[val]);
}

internal static void WriteInt8⁔(/*this*/ ref Stream stream, int8 nval) {
    uint8 val = default;
    if (nval < 0) {
        val = (uint8)(-nval);
        stream.buf = append(stream.buf, (byte)'-');
    } else {
        val = (uint8)nval;
    }
    stream.buf = writeFirstBuf(stream.buf, digits[val]);
}

internal static void WriteUint16⁔(/*this*/ ref Stream stream, uint16 val) {
    var q1 = (uint16)(val / 1000);
    if (q1 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[val]);
        return;
    }
    var r1 = (uint16)(val - q1 * 1000);
    stream.buf = writeFirstBuf(stream.buf, digits[q1]);
    stream.buf = writeBuf(stream.buf, digits[r1]);
    return;
}

internal static void WriteInt16⁔(/*this*/ ref Stream stream, int16 nval) {
    uint16 val = default;
    if (nval < 0) {
        val = (uint16)(-nval);
        stream.buf = append(stream.buf, (byte)'-');
    } else {
        val = (uint16)nval;
    }
    stream.WriteUint16(val);
}

internal static void WriteUint32⁔(/*this*/ ref Stream stream, uint32 val) {
    var q1 = val / 1000;
    if (q1 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[val]);
        return;
    }
    var r1 = val - q1 * 1000;
    var q2 = q1 / 1000;
    if (q2 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q1]);
        stream.buf = writeBuf(stream.buf, digits[r1]);
        return;
    }
    var r2 = q1 - q2 * 1000;
    var q3 = q2 / 1000;
    if (q3 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q2]);
    } else {
        var r3 = q2 - q3 * 1000;
        stream.buf = append(stream.buf, (byte)(q3 + '0'));
        stream.buf = writeBuf(stream.buf, digits[r3]);
    }
    stream.buf = writeBuf(stream.buf, digits[r2]);
    stream.buf = writeBuf(stream.buf, digits[r1]);
}

internal static void WriteInt32⁔(/*this*/ ref Stream stream, int32 nval) {
    uint32 val = default;
    if (nval < 0) {
        val = (uint32)(-nval);
        stream.buf = append(stream.buf, (byte)'-');
    } else {
        val = (uint32)nval;
    }
    stream.WriteUint32(val);
}

internal static void WriteUint64⁔(/*this*/ ref Stream stream, uint64 val) {
    var q1 = val / 1000;
    if (q1 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[val]);
        return;
    }
    var r1 = val - q1 * 1000;
    var q2 = q1 / 1000;
    if (q2 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q1]);
        stream.buf = writeBuf(stream.buf, digits[r1]);
        return;
    }
    var r2 = q1 - q2 * 1000;
    var q3 = q2 / 1000;
    if (q3 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q2]);
        stream.buf = writeBuf(stream.buf, digits[r2]);
        stream.buf = writeBuf(stream.buf, digits[r1]);
        return;
    }
    var r3 = q2 - q3 * 1000;
    var q4 = q3 / 1000;
    if (q4 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q3]);
        stream.buf = writeBuf(stream.buf, digits[r3]);
        stream.buf = writeBuf(stream.buf, digits[r2]);
        stream.buf = writeBuf(stream.buf, digits[r1]);
        return;
    }
    var r4 = q3 - q4 * 1000;
    var q5 = q4 / 1000;
    if (q5 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q4]);
        stream.buf = writeBuf(stream.buf, digits[r4]);
        stream.buf = writeBuf(stream.buf, digits[r3]);
        stream.buf = writeBuf(stream.buf, digits[r2]);
        stream.buf = writeBuf(stream.buf, digits[r1]);
        return;
    }
    var r5 = q4 - q5 * 1000;
    var q6 = q5 / 1000;
    if (q6 == 0) {
        stream.buf = writeFirstBuf(stream.buf, digits[q5]);
    } else {
        stream.buf = writeFirstBuf(stream.buf, digits[q6]);
        var r6 = q5 - q6 * 1000;
        stream.buf = writeBuf(stream.buf, digits[r6]);
    }
    stream.buf = writeBuf(stream.buf, digits[r5]);
    stream.buf = writeBuf(stream.buf, digits[r4]);
    stream.buf = writeBuf(stream.buf, digits[r3]);
    stream.buf = writeBuf(stream.buf, digits[r2]);
    stream.buf = writeBuf(stream.buf, digits[r1]);
}

internal static void WriteInt64⁔(/*this*/ ref Stream stream, int64 nval) {
    uint64 val = default;
    if (nval < 0) {
        val = (uint64)(-nval);
        stream.buf = append(stream.buf, (byte)'-');
    } else {
        val = (uint64)nval;
    }
    stream.WriteUint64(val);
}

internal static void WriteInt⁔(/*this*/ ref Stream stream, nint val) {
    stream.WriteInt64((int64)val);
}

internal static void WriteUint⁔(/*this*/ ref Stream stream, nuint val) {
    stream.WriteUint64((uint64)val);
}

} // end jsoniter_package
