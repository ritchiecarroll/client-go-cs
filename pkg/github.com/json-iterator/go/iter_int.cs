namespace go.github.com.json_iterator.go;

using math = math_package;
using strconv = strconv_package;

partial class jsoniter_package {

internal static slice<int8> intDigits;

internal const uint32 uint32SafeToMultiply10 = /* uint32(0xffffffff)/10 - 1 */ 429496728;
internal const uint64 uint64SafeToMultiple10 = /* uint64(0xffffffffffffffff)/10 - 1 */ 1844674407370955160;
internal static UntypedInt maxFloat64 => /* 1<<53 - 1 */ 9007199254740991;

internal static void initΔ2() {
    intDigits = new slice<int8>(256);
    for (nint i = 0; i < len(intDigits); i++) {
        intDigits[i] = invalidCharForNumber;
    }
    for (var i = (int8)'0'; i <= (int8)'9'; i++) {
        intDigits[i] = (int8)(i - (int8)'0');
    }
}

internal static nuint ReadUint⁔(/*this*/ ref Iterator iter) {
    if (strconv.IntSize == 32) {
        return (nuint)iter.ReadUint32();
    }
    return (nuint)iter.ReadUint64();
}

internal static nint ReadInt⁔(/*this*/ ref Iterator iter) {
    if (strconv.IntSize == 32) {
        return (nint)iter.ReadInt32();
    }
    return (nint)iter.ReadInt64();
}

internal static int8 /*ret*/ ReadInt8⁔(/*this*/ ref Iterator iter) {
    int8 ret = default;

    var c = iter.nextToken();
    if (c == '-') {
        var valΔ1 = iter.readUint32(iter.readByte());
        if (valΔ1 > (uint32)(math.MaxInt8 + 1)) {
            iter.ReportError("ReadInt8", "overflow: "u8 + strconv.FormatInt((int64)valΔ1, 10));
            return ret;
        }
        return (int8)(-(int8)valΔ1);
    }
    var val = iter.readUint32(c);
    if (val > math.MaxInt8) {
        iter.ReportError("ReadInt8", "overflow: "u8 + strconv.FormatInt((int64)val, 10));
        return ret;
    }
    return (int8)val;
}

internal static uint8 /*ret*/ ReadUint8⁔(/*this*/ ref Iterator iter) {
    uint8 ret = default;

    var val = iter.readUint32(iter.nextToken());
    if (val > math.MaxUint8) {
        iter.ReportError("ReadUint8", "overflow: "u8 + strconv.FormatInt((int64)val, 10));
        return ret;
    }
    return (uint8)val;
}

internal static int16 /*ret*/ ReadInt16⁔(/*this*/ ref Iterator iter) {
    int16 ret = default;

    var c = iter.nextToken();
    if (c == '-') {
        var valΔ1 = iter.readUint32(iter.readByte());
        if (valΔ1 > (uint32)(math.MaxInt16 + 1)) {
            iter.ReportError("ReadInt16", "overflow: "u8 + strconv.FormatInt((int64)valΔ1, 10));
            return ret;
        }
        return (int16)(-(int16)valΔ1);
    }
    var val = iter.readUint32(c);
    if (val > math.MaxInt16) {
        iter.ReportError("ReadInt16", "overflow: "u8 + strconv.FormatInt((int64)val, 10));
        return ret;
    }
    return (int16)val;
}

internal static uint16 /*ret*/ ReadUint16⁔(/*this*/ ref Iterator iter) {
    uint16 ret = default;

    var val = iter.readUint32(iter.nextToken());
    if (val > math.MaxUint16) {
        iter.ReportError("ReadUint16", "overflow: "u8 + strconv.FormatInt((int64)val, 10));
        return ret;
    }
    return (uint16)val;
}

internal static int32 /*ret*/ ReadInt32⁔(/*this*/ ref Iterator iter) {
    int32 ret = default;

    var c = iter.nextToken();
    if (c == '-') {
        var valΔ1 = iter.readUint32(iter.readByte());
        if (valΔ1 > (uint32)(math.MaxInt32 + 1)) {
            iter.ReportError("ReadInt32", "overflow: "u8 + strconv.FormatInt((int64)valΔ1, 10));
            return ret;
        }
        return -(int32)valΔ1;
    }
    var val = iter.readUint32(c);
    if (val > math.MaxInt32) {
        iter.ReportError("ReadInt32", "overflow: "u8 + strconv.FormatInt((int64)val, 10));
        return ret;
    }
    return (int32)val;
}

internal static uint32 /*ret*/ ReadUint32⁔(/*this*/ ref Iterator iter) {
    return iter.readUint32(iter.nextToken());
}

internal static uint32 /*ret*/ readUint32⁔(/*this*/ ref Iterator iter, byte c) {
    uint32 ret = default;

    var ind = intDigits[c];
    if (ind == 0) {
        iter.assertInteger();
        return 0;
    }
    if (ind == invalidCharForNumber) {
        iter.ReportError("readUint32", "unexpected character: "u8 + ((sstring)slice<byte>([(byte)ind])));
        return ret;
    }
    var value = (uint32)ind;
    if (iter.tail - iter.head > 10) {
        nint i = iter.head;
        var ind2 = intDigits[iter.buf[i]];
        if (ind2 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value;
        }
        i++;
        var ind3 = intDigits[iter.buf[i]];
        if (ind3 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 10 + (uint32)ind2;
        }
        i++;
        var ind4 = intDigits[iter.buf[i]];
        if (ind4 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 100 + (uint32)ind2 * 10 + (uint32)ind3;
        }
        i++;
        var ind5 = intDigits[iter.buf[i]];
        if (ind5 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 1000 + (uint32)ind2 * 100 + (uint32)ind3 * 10 + (uint32)ind4;
        }
        i++;
        var ind6 = intDigits[iter.buf[i]];
        if (ind6 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 10000 + (uint32)ind2 * 1000 + (uint32)ind3 * 100 + (uint32)ind4 * 10 + (uint32)ind5;
        }
        i++;
        var ind7 = intDigits[iter.buf[i]];
        if (ind7 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 100000 + (uint32)ind2 * 10000 + (uint32)ind3 * 1000 + (uint32)ind4 * 100 + (uint32)ind5 * 10 + (uint32)ind6;
        }
        i++;
        var ind8 = intDigits[iter.buf[i]];
        if (ind8 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 1000000 + (uint32)ind2 * 100000 + (uint32)ind3 * 10000 + (uint32)ind4 * 1000 + (uint32)ind5 * 100 + (uint32)ind6 * 10 + (uint32)ind7;
        }
        i++;
        var ind9 = intDigits[iter.buf[i]];
        value = value * 10000000 + (uint32)ind2 * 1000000 + (uint32)ind3 * 100000 + (uint32)ind4 * 10000 + (uint32)ind5 * 1000 + (uint32)ind6 * 100 + (uint32)ind7 * 10 + (uint32)ind8;
        iter.head = i;
        if (ind9 == invalidCharForNumber) {
            iter.assertInteger();
            return value;
        }
    }
    for (;;) {
        for (nint i = iter.head; i < iter.tail; i++) {
            ind = intDigits[iter.buf[i]];
            if (ind == invalidCharForNumber) {
                iter.head = i;
                iter.assertInteger();
                return value;
            }
            if (value > uint32SafeToMultiply10) {
                var value2 = (value << 3) + (value << 1) + (uint32)ind;
                if (value2 < value) {
                    iter.ReportError("readUint32", "overflow");
                    return ret;
                }
                value = value2;
                continue;
            }
            value = (value << 3) + (value << 1) + (uint32)ind;
        }
        if (!iter.loadMore()) {
            iter.assertInteger();
            return value;
        }
    }
}

internal static int64 /*ret*/ ReadInt64⁔(/*this*/ ref Iterator iter) {
    int64 ret = default;

    var c = iter.nextToken();
    if (c == '-') {
        var valΔ1 = iter.readUint64(iter.readByte());
        if (valΔ1 > (uint64)(math.MaxInt64 + 1)) {
            iter.ReportError("ReadInt64", "overflow: "u8 + strconv.FormatUint((uint64)valΔ1, 10));
            return ret;
        }
        return -(int64)valΔ1;
    }
    var val = iter.readUint64(c);
    if (val > math.MaxInt64) {
        iter.ReportError("ReadInt64", "overflow: "u8 + strconv.FormatUint((uint64)val, 10));
        return ret;
    }
    return (int64)val;
}

internal static uint64 ReadUint64⁔(/*this*/ ref Iterator iter) {
    return iter.readUint64(iter.nextToken());
}

internal static uint64 /*ret*/ readUint64⁔(/*this*/ ref Iterator iter, byte c) {
    uint64 ret = default;

    var ind = intDigits[c];
    if (ind == 0) {
        iter.assertInteger();
        return 0;
    }
    if (ind == invalidCharForNumber) {
        iter.ReportError("readUint64", "unexpected character: "u8 + ((sstring)slice<byte>([(byte)ind])));
        return ret;
    }
    var value = (uint64)ind;
    if (iter.tail - iter.head > 10) {
        nint i = iter.head;
        var ind2 = intDigits[iter.buf[i]];
        if (ind2 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value;
        }
        i++;
        var ind3 = intDigits[iter.buf[i]];
        if (ind3 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 10 + (uint64)ind2;
        }
        i++;
        var ind4 = intDigits[iter.buf[i]];
        if (ind4 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 100 + (uint64)ind2 * 10 + (uint64)ind3;
        }
        i++;
        var ind5 = intDigits[iter.buf[i]];
        if (ind5 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 1000 + (uint64)ind2 * 100 + (uint64)ind3 * 10 + (uint64)ind4;
        }
        i++;
        var ind6 = intDigits[iter.buf[i]];
        if (ind6 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 10000 + (uint64)ind2 * 1000 + (uint64)ind3 * 100 + (uint64)ind4 * 10 + (uint64)ind5;
        }
        i++;
        var ind7 = intDigits[iter.buf[i]];
        if (ind7 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 100000 + (uint64)ind2 * 10000 + (uint64)ind3 * 1000 + (uint64)ind4 * 100 + (uint64)ind5 * 10 + (uint64)ind6;
        }
        i++;
        var ind8 = intDigits[iter.buf[i]];
        if (ind8 == invalidCharForNumber) {
            iter.head = i;
            iter.assertInteger();
            return value * 1000000 + (uint64)ind2 * 100000 + (uint64)ind3 * 10000 + (uint64)ind4 * 1000 + (uint64)ind5 * 100 + (uint64)ind6 * 10 + (uint64)ind7;
        }
        i++;
        var ind9 = intDigits[iter.buf[i]];
        value = value * 10000000 + (uint64)ind2 * 1000000 + (uint64)ind3 * 100000 + (uint64)ind4 * 10000 + (uint64)ind5 * 1000 + (uint64)ind6 * 100 + (uint64)ind7 * 10 + (uint64)ind8;
        iter.head = i;
        if (ind9 == invalidCharForNumber) {
            iter.assertInteger();
            return value;
        }
    }
    for (;;) {
        for (nint i = iter.head; i < iter.tail; i++) {
            ind = intDigits[iter.buf[i]];
            if (ind == invalidCharForNumber) {
                iter.head = i;
                iter.assertInteger();
                return value;
            }
            if (value > uint64SafeToMultiple10) {
                var value2 = (value << 3) + (value << 1) + (uint64)ind;
                if (value2 < value) {
                    iter.ReportError("readUint64", "overflow");
                    return ret;
                }
                value = value2;
                continue;
            }
            value = (value << 3) + (value << 1) + (uint64)ind;
        }
        if (!iter.loadMore()) {
            iter.assertInteger();
            return value;
        }
    }
}

internal static void assertInteger⁔(/*this*/ ref Iterator iter) {
    if (iter.head < iter.tail && iter.buf[iter.head] == '.') {
        iter.ReportError("assertInteger", "can not decode float as int");
    }
}

} // end jsoniter_package
