namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using io = io_package;
using big = global::go.math.big_package;

partial class jsoniter_package {

internal static void skipNumber⁔(/*this*/ ref Iterator iter) {
    if (!iter.trySkipNumber()) {
        iter.unreadByte();
        if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
            return;
        }
        iter.ReadFloat64();
        if (iter.Error != nil && !AreEqual(iter.Error, io.EOF)) {
            iter.Error = default;
            iter.ReadBigFloat();
        }
    }
}

internal static bool trySkipNumber⁔(/*this*/ ref Iterator iter) {
    var dotFound = false;
    for (nint i = iter.head; i < iter.tail; i++) {
        var c = iter.buf[i];
        switch (c) {
        case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
            break;
        }
        case (byte)'.': {
            if (dotFound) {
                iter.ReportError("validateNumber", @"more than one dot found in number");
                return true;
            }
            if (i + 1 == iter.tail) {
                return false;
            }
            c = iter.buf[i + 1];
            switch (c) {
            case (byte)'0' or (byte)'1' or (byte)'2' or (byte)'3' or (byte)'4' or (byte)'5' or (byte)'6' or (byte)'7' or (byte)'8' or (byte)'9': {
                break;
            }
            default: {
                iter.ReportError("validateNumber", @"missing digit after dot");
                return true;
            }}

            dotFound = true;
            break;
        }
        default: {
            switch (c) {
            case (byte)',' or (byte)']' or (byte)'}' or (byte)' ' or (byte)'\t' or (byte)'\n' or (byte)'\r': {
                if (iter.head == i) {
                    return false;
                }
                iter.head = i;
                return true;
            }}

            return false;
        }}

    }
    return false;
}

internal static void skipString⁔(/*this*/ ref Iterator iter) {
    if (!iter.trySkipString()) {
        iter.unreadByte();
        iter.ReadString();
    }
}

internal static bool trySkipString⁔(/*this*/ ref Iterator iter) {
    for (nint i = iter.head; i < iter.tail; i++) {
        var c = iter.buf[i];
        if (c == '"') {
            iter.head = i + 1;
            return true;
        } else if (c == '\\') {
            return false;
        } else if (c < ' ') {
            iter.ReportError("trySkipString",
                fmt.Sprintf(@"invalid control character found: %d"u8, c));
            return true;
        }
    }
    return false;
}

internal static void skipObject⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.unreadByte();
    Ꮡiter.ReadObjectCB([GoFunc("(*Iterator).skipObject.func1")] (ж<Iterator> iterΔ1, @string field) => {
        iterΔ1.Skip();
        return true;
    });
}

internal static void skipArray⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.unreadByte();
    Ꮡiter.ReadArrayCB([GoFunc("(*Iterator).skipArray.func1")] (ж<Iterator> iterΔ1) => {
        iterΔ1.Skip();
        return true;
    });
}

} // end jsoniter_package
