namespace go.github.com.json_iterator.go;

using json = global::go.encoding.json_package;
using io = io_package;
using big = global::go.math.big_package;
using strconv = strconv_package;
using strings = strings_package;
using @unsafe = unsafe_package;
using global::go.encoding;
using global::go.math;

partial class jsoniter_package {

internal static slice<int8> floatDigits;

internal const int8 invalidCharForNumber = /* int8(-1) */ -1;
internal const int8 endOfNumber = /* int8(-2) */ -2;
internal const int8 dotInNumber = /* int8(-3) */ -3;

internal static void initΔ1() {
    floatDigits = new slice<int8>(256);
    for (nint i = 0; i < len(floatDigits); i++) {
        floatDigits[i] = invalidCharForNumber;
    }
    for (var i = (int8)'0'; i <= (int8)'9'; i++) {
        floatDigits[i] = (int8)(i - (int8)'0');
    }
    floatDigits[(rune)','] = endOfNumber;
    floatDigits[(rune)']'] = endOfNumber;
    floatDigits[(rune)'}'] = endOfNumber;
    floatDigits[(rune)' '] = endOfNumber;
    floatDigits[(rune)'\t'] = endOfNumber;
    floatDigits[(rune)'\n'] = endOfNumber;
    floatDigits[(rune)'.'] = dotInNumber;
}

internal static ж<big.Float> /*ret*/ ReadBigFloat⁔(/*this*/ ref Iterator iter) {
    @string str = iter.readNumberAsString();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return default;
    }
    nint prec = 64;
    if (len(str) > prec) {
        prec = len(str);
    }
    var (val, _, err) = big.ParseFloat(str, 10, (nuint)prec, big.ToZero);
    if (err != nil) {
        iter.Error = err;
        return default;
    }
    return val;
}

internal static ж<big.Int> /*ret*/ ReadBigInt⁔(/*this*/ ref Iterator iter) {
    ж<big.Int> ret = default;

    @string str = iter.readNumberAsString();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return default;
    }
    ret = big.NewInt(0);
    bool success = default;
    (ret, success) = ret.SetString(str, 10);
    if (!success) {
        iter.ReportError("ReadBigInt", "invalid big int");
        return default;
    }
    return ret;
}

internal static float32 /*ret*/ ReadFloat32⁔(/*this*/ ref Iterator iter) {
    var c = iter.nextToken();
    if (c == '-') {
        return -iter.readPositiveFloat32();
    }
    iter.unreadByte();
    return iter.readPositiveFloat32();
}

internal static float32 /*ret*/ readPositiveFloat32⁔(/*this*/ ref Iterator iter) {
    float32 ret = default;

    nint i = iter.head;
    if (i == iter.tail) {
        return iter.readFloat32SlowPath();
    }
    var c = iter.buf[i];
    i++;
    var ind = floatDigits[c];
    switch (ind) {
    case invalidCharForNumber: {
        return iter.readFloat32SlowPath();
    }
    case endOfNumber: {
        iter.ReportError("readFloat32", "empty number");
        return ret;
    }
    case dotInNumber: {
        iter.ReportError("readFloat32", "leading dot is invalid");
        return ret;
    }
    case 0: {
        if (i == iter.tail) {
            return iter.readFloat32SlowPath();
        }
        c = iter.buf[i];
        switch (c) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            iter.ReportError("readFloat32", "leading zero is invalid");
            return ret;
        }}

        break;
    }}

    var value = (uint64)ind;
non_decimal_loop:
    for (; i < iter.tail; i++) {
        c = iter.buf[i];
        var indΔ1 = floatDigits[c];
        switch (indΔ1) {
        case invalidCharForNumber: {
            return iter.readFloat32SlowPath();
        }
        case endOfNumber: {
            iter.head = i;
            return (float32)value;
        }
        case dotInNumber: {
            goto break_non_decimal_loop;
            break;
        }}

        if (value > uint64SafeToMultiple10) {
            return iter.readFloat32SlowPath();
        }
        value = (value << 3) + (value << 1) + (uint64)indΔ1;
continue_non_decimal_loop:;
    }
break_non_decimal_loop:;
    if (c == '.') {
        i++;
        nint decimalPlaces = 0;
        if (i == iter.tail) {
            return iter.readFloat32SlowPath();
        }
        for (; i < iter.tail; i++) {
            c = iter.buf[i];
            var indΔ2 = floatDigits[c];
            switch (indΔ2) {
            case endOfNumber: {
                if (decimalPlaces > 0 && decimalPlaces < len(pow10)) {
                    iter.head = i;
                    return (float32)((float64)value / (float64)pow10[decimalPlaces]);
                }
                return iter.readFloat32SlowPath();
            }
            case invalidCharForNumber or dotInNumber: {
                return iter.readFloat32SlowPath();
            }}

            decimalPlaces++;
            if (value > uint64SafeToMultiple10) {
                return iter.readFloat32SlowPath();
            }
            value = (value << 3) + (value << 1) + (uint64)indΔ2;
        }
    }
    return iter.readFloat32SlowPath();
}

internal static @string /*ret*/ readNumberAsString⁔(/*this*/ ref Iterator iter) {
    @string ret = default;

    var strBuf = new byte[]{}.array(16);
    ref var str = ref heap<slice<byte>>(strBuf[0..0], out var Ꮡstr);
load_loop:
    for (;;) {
        for (nint i = iter.head; i < iter.tail; i++) {
            var c = iter.buf[i];
            switch (c) {
            case (byte)'+' or (byte)'-' or (byte)'.' or (byte)'e' or (byte)'E' or (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
                str = append(str, c);
                continue;
                break;
            }
            default: {
                iter.head = i;
                goto break_load_loop;
                break;
            }}

        }
        if (!iter.loadMore()) {
            break;
        }
continue_load_loop:;
    }
break_load_loop:;
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return ret;
    }
    if (len(str) == 0) {
        iter.ReportError("readNumberAsString", "invalid number");
    }
    return ~Ꮡstr.Reinterpret<slice<byte>, @string>();
}

internal static float32 /*ret*/ readFloat32SlowPath⁔(/*this*/ ref Iterator iter) {
    float32 ret = default;

    @string str = iter.readNumberAsString();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return ret;
    }
    @string errMsg = validateFloat(str);
    if (errMsg != ""u8) {
        iter.ReportError("readFloat32SlowPath", errMsg);
        return ret;
    }
    var (val, err) = strconv.ParseFloat(str, 32);
    if (err != nil) {
        iter.Error = err;
        return ret;
    }
    return (float32)val;
}

internal static float64 /*ret*/ ReadFloat64⁔(/*this*/ ref Iterator iter) {
    var c = iter.nextToken();
    if (c == '-') {
        return -iter.readPositiveFloat64();
    }
    iter.unreadByte();
    return iter.readPositiveFloat64();
}

internal static float64 /*ret*/ readPositiveFloat64⁔(/*this*/ ref Iterator iter) {
    float64 ret = default;

    nint i = iter.head;
    if (i == iter.tail) {
        return iter.readFloat64SlowPath();
    }
    var c = iter.buf[i];
    i++;
    var ind = floatDigits[c];
    switch (ind) {
    case invalidCharForNumber: {
        return iter.readFloat64SlowPath();
    }
    case endOfNumber: {
        iter.ReportError("readFloat64", "empty number");
        return ret;
    }
    case dotInNumber: {
        iter.ReportError("readFloat64", "leading dot is invalid");
        return ret;
    }
    case 0: {
        if (i == iter.tail) {
            return iter.readFloat64SlowPath();
        }
        c = iter.buf[i];
        switch (c) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            iter.ReportError("readFloat64", "leading zero is invalid");
            return ret;
        }}

        break;
    }}

    var value = (uint64)ind;
non_decimal_loop:
    for (; i < iter.tail; i++) {
        c = iter.buf[i];
        var indΔ1 = floatDigits[c];
        switch (indΔ1) {
        case invalidCharForNumber: {
            return iter.readFloat64SlowPath();
        }
        case endOfNumber: {
            iter.head = i;
            return (float64)value;
        }
        case dotInNumber: {
            goto break_non_decimal_loop;
            break;
        }}

        if (value > uint64SafeToMultiple10) {
            return iter.readFloat64SlowPath();
        }
        value = (value << 3) + (value << 1) + (uint64)indΔ1;
continue_non_decimal_loop:;
    }
break_non_decimal_loop:;
    if (c == '.') {
        i++;
        nint decimalPlaces = 0;
        if (i == iter.tail) {
            return iter.readFloat64SlowPath();
        }
        for (; i < iter.tail; i++) {
            c = iter.buf[i];
            var indΔ2 = floatDigits[c];
            switch (indΔ2) {
            case endOfNumber: {
                if (decimalPlaces > 0 && decimalPlaces < len(pow10)) {
                    iter.head = i;
                    return (float64)value / (float64)pow10[decimalPlaces];
                }
                return iter.readFloat64SlowPath();
            }
            case invalidCharForNumber or dotInNumber: {
                return iter.readFloat64SlowPath();
            }}

            decimalPlaces++;
            if (value > uint64SafeToMultiple10) {
                return iter.readFloat64SlowPath();
            }
            value = (value << 3) + (value << 1) + (uint64)indΔ2;
            if (value > maxFloat64) {
                return iter.readFloat64SlowPath();
            }
        }
    }
    return iter.readFloat64SlowPath();
}

internal static float64 /*ret*/ readFloat64SlowPath⁔(/*this*/ ref Iterator iter) {
    float64 ret = default;

    @string str = iter.readNumberAsString();
    if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
        return ret;
    }
    @string errMsg = validateFloat(str);
    if (errMsg != ""u8) {
        iter.ReportError("readFloat64SlowPath", errMsg);
        return ret;
    }
    var (val, err) = strconv.ParseFloat(str, 64);
    if (err != nil) {
        iter.Error = err;
        return ret;
    }
    return val;
}

internal static @string validateFloat(@string str) {
    if (len(str) == 0) {
        return "empty number";
    }
    if (str[0] == '-') {
        return "-- is not valid";
    }
    nint dotPos = strings.IndexByte(str, (byte)'.');
    if (dotPos != -1) {
        if (dotPos == len(str) - 1) {
            return "dot can not be last character";
        }
        switch (str[dotPos + 1]) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            break;
        }
        default: {
            return "missing digit after dot";
        }}

    }
    return "";
}

internal static json.Number /*ret*/ ReadNumber⁔(/*this*/ ref Iterator iter) {
    return (json.Number)iter.readNumberAsString();
}

} // end jsoniter_package
