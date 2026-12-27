namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using utf16 = global::go.unicode.utf16_package;
using global::go.unicode;

partial class jsoniter_package {

internal static @string /*ret*/ ReadString⁔(/*this*/ ref Iterator iter) {
    @string ret = default;

    var c = iter.nextToken();
    if (c == '"') {
        for (nint i = iter.head; i < iter.tail; i++) {
            var cΔ1 = iter.buf[i];
            if (cΔ1 == '"') {
                ret = (@string)(iter.buf.slice(iter.head, i));
                iter.head = i + 1;
                return ret;
            } else if (cΔ1 == '\\') {
                break;
            } else if (cΔ1 < ' ') {
                iter.ReportError("ReadString",
                    fmt.Sprintf(@"invalid control character found: %d"u8, cΔ1));
                return ret;
            }
        }
        return iter.readStringSlowPath();
    } else if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return "";
    }
    iter.ReportError("ReadString", @"expects "" or n, but found "u8 + ((sstring)slice<byte>([c])));
    return ret;
}

internal static @string /*ret*/ readStringSlowPath⁔(/*this*/ ref Iterator iter) {
    @string ret = default;

    slice<byte> str = default;
    byte c = default;
    while (iter.Error == nil) {
        c = iter.readByte();
        if (c == '"') {
            return (@string)str;
        }
        if (c == '\\') {
            c = iter.readByte();
            str = iter.readEscapedChar(c, str);
        } else {
            str = append(str, c);
        }
    }
    iter.ReportError("readStringSlowPath", "unexpected end of input");
    return ret;
}

internal static slice<byte> readEscapedChar⁔(/*this*/ ref Iterator iter, byte c, slice<byte> str) {
    switch (c) {
    case (byte)'u': {
        var r = iter.readU4();
        if (utf16.IsSurrogate(r)) {
            c = iter.readByte();
            if (iter.Error != nil) {
                return default;
            }
            if (c != '\\') {
                iter.unreadByte();
                str = appendRune(str, r);
                return str;
            }
            c = iter.readByte();
            if (iter.Error != nil) {
                return default;
            }
            if (c != 'u') {
                str = appendRune(str, r);
                return iter.readEscapedChar(c, str);
            }
            var r2 = iter.readU4();
            if (iter.Error != nil) {
                return default;
            }
            var combined = utf16.DecodeRune(r, r2);
            if (combined == '\uFFFD') {
                str = appendRune(str, r);
                str = appendRune(str, r2);
            } else {
                str = appendRune(str, combined);
            }
        } else {
            str = appendRune(str, r);
        }
        break;
    }
    case (byte)'"': {
        str = append(str, (byte)'"');
        break;
    }
    case (byte)'\\': {
        str = append(str, (byte)'\\');
        break;
    }
    case (byte)'/': {
        str = append(str, (byte)'/');
        break;
    }
    case (byte)'b': {
        str = append(str, (byte)'\b');
        break;
    }
    case (byte)'f': {
        str = append(str, (byte)'\f');
        break;
    }
    case (byte)'n': {
        str = append(str, (byte)'\n');
        break;
    }
    case (byte)'r': {
        str = append(str, (byte)'\r');
        break;
    }
    case (byte)'t': {
        str = append(str, (byte)'\t');
        break;
    }
    default: {
        iter.ReportError("readEscapedChar",
            @"invalid escape char after \");
        return default;
    }}

    return str;
}

internal static slice<byte> /*ret*/ ReadStringAsSlice⁔(/*this*/ ref Iterator iter) {
    slice<byte> ret = default;

    var c = iter.nextToken();
    if (c == '"') {
        for (nint i = iter.head; i < iter.tail; i++) {
            if (iter.buf[i] == '"') {
                ret = iter.buf.slice(iter.head, i);
                iter.head = i + 1;
                return ret;
            }
        }
        nint readLen = iter.tail - iter.head;
        var copied = new slice<byte>(readLen, readLen * 2);
        copy(copied, iter.buf.slice(iter.head, iter.tail));
        iter.head = iter.tail;
        while (iter.Error == nil) {
            var cΔ1 = iter.readByte();
            if (cΔ1 == '"') {
                return copied;
            }
            copied = append(copied, cΔ1);
        }
        return copied;
    }
    iter.ReportError("ReadStringAsSlice", @"expects "" or n, but found "u8 + ((sstring)slice<byte>([c])));
    return ret;
}

internal static rune /*ret*/ readU4⁔(/*this*/ ref Iterator iter) {
    rune ret = default;

    for (nint i = 0; i < 4; i++) {
        var c = iter.readByte();
        if (iter.Error != nil) {
            return ret;
        }
        if (c >= '0' && c <= '9') {
            ret = ret * 16 + (rune)((byte)(c - '0'));
        } else if (c >= 'a' && c <= 'f') {
            ret = ret * 16 + (rune)((byte)(c - 'a' + 10));
        } else if (c >= 'A' && c <= 'F') {
            ret = ret * 16 + (rune)((byte)(c - 'A' + 10));
        } else {
            iter.ReportError("readU4", "expects 0~9 or a~f, but found "u8 + ((sstring)slice<byte>([c])));
            return ret;
        }
    }
    return ret;
}

internal static UntypedInt t1 => 0x00;
internal static UntypedInt tx => 0x80;
internal static UntypedInt t2 => 0xC0;
internal static UntypedInt t3 => 0xE0;
internal static UntypedInt t4 => 0xF0;
internal static UntypedInt t5 => 0xF8;
internal static UntypedInt maskx => 0x3F;
internal static UntypedInt mask2 => 0x1F;
internal static UntypedInt mask3 => 0x0F;
internal static UntypedInt mask4 => 0x07;
internal static UntypedInt rune1Max => /* 1<<7 - 1 */ 127;
internal static UntypedInt rune2Max => /* 1<<11 - 1 */ 2047;
internal static UntypedInt rune3Max => /* 1<<16 - 1 */ 65535;
internal static UntypedInt surrogateMin => 0xD800;
internal static UntypedInt surrogateMax => 0xDFFF;
internal static UntypedInt maxRune => /* '\U0010FFFF' */ 1114111;
internal static UntypedInt runeError => /* '\uFFFD' */ 65533;

internal static slice<byte> appendRune(slice<byte> p, rune r) {
    var i = (uint32)r;
    var matchᴛ1 = false;
    if (i <= rune1Max) { matchᴛ1 = true;
        p = append(p, (byte)r);
        return p;
    }
    if (i <= rune2Max) { matchᴛ1 = true;
        p = append(p, (byte)((byte)t2 | (byte)(r >> 6)));
        p = append(p, (byte)((byte)tx | (byte)((byte)r & (byte)maskx)));
        return p;
    }
    if ((i > maxRune) || (surrogateMin <= i && i <= surrogateMax)) { matchᴛ1 = true;
        r = runeError;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && (i <= rune3Max)) {
        p = append(p, (byte)((byte)t3 | (byte)(r >> 12)));
        p = append(p, (byte)((byte)tx | (byte)((byte)(r >> 6) & (byte)maskx)));
        p = append(p, (byte)((byte)tx | (byte)((byte)r & (byte)maskx)));
        return p;
    }
    if (!matchᴛ1) { /* default: */
        p = append(p, (byte)((byte)t4 | (byte)(r >> 18)));
        p = append(p, (byte)((byte)tx | (byte)((byte)(r >> 12) & (byte)maskx)));
        p = append(p, (byte)((byte)tx | (byte)((byte)(r >> 6) & (byte)maskx)));
        p = append(p, (byte)((byte)tx | (byte)((byte)r & (byte)maskx)));
        return p;
    }
    return default;

}

} // end jsoniter_package
