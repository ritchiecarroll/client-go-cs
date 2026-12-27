namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using strings = strings_package;

partial class jsoniter_package {

internal static @string /*ret*/ ReadObject⁔(/*this*/ ref Iterator iter) {
    @string ret = default;

    var c = iter.nextToken();
    switch (c) {
    case (byte)'n': {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return "";
    }
    case (byte)'{': {
        c = iter.nextToken();
        if (c == '"') {
            iter.unreadByte();
            @string field = iter.ReadString();
            c = iter.nextToken();
            if (c != ':') {
                iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
            }
            return field;
        }
        if (c == '}') {
            return "";
        }
        iter.ReportError("ReadObject", @"expect "" after {, but found "u8 + ((sstring)slice<byte>([c])));
        return ret;
    }
    case (byte)',': {
        @string field = iter.ReadString();
        c = iter.nextToken();
        if (c != ':') {
            iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
        }
        return field;
    }
    case (byte)'}': {
        return "";
    }
    default: {
        iter.ReportError("ReadObject", fmt.Sprintf(@"expect { or , or } or n, but found %s"u8, (@string)slice<byte>([c])));
        return ret;
    }}

}

internal static int64 readFieldHash⁔(/*this*/ ref Iterator iter) {
    var hash = (int64)0x811c9dc5L;
    var c = iter.nextToken();
    if (c != '"') {
        iter.ReportError("readFieldHash", @"expect "", but found "u8 + ((sstring)slice<byte>([c])));
        return 0;
    }
    for (;;) {
        for (nint i = iter.head; i < iter.tail; i++) {
            var b = iter.buf[i];
            if (b == '\\') {
                iter.head = i;
                foreach (var (_, rᴛ1) in iter.readStringSlowPath()) {
                    var bΔ1 = rᴛ1;

                    if ('A' <= bΔ1 && bΔ1 <= 'Z' && !iter.cfg.caseSensitive) {
                        bΔ1 += (rune)'a' - (rune)'A';
                    }
                    hash ^= (int64)((int64)bΔ1);
                    hash *= 0x1000193;
                }
                c = iter.nextToken();
                if (c != ':') {
                    iter.ReportError("readFieldHash", @"expect :, but found "u8 + ((sstring)slice<byte>([c])));
                    return 0;
                }
                return hash;
            }
            if (b == '"') {
                iter.head = i + 1;
                c = iter.nextToken();
                if (c != ':') {
                    iter.ReportError("readFieldHash", @"expect :, but found "u8 + ((sstring)slice<byte>([c])));
                    return 0;
                }
                return hash;
            }
            if ('A' <= b && b <= 'Z' && !iter.cfg.caseSensitive) {
                b += (byte)((rune)'a' - (rune)'A');
            }
            hash ^= (int64)((int64)b);
            hash *= 0x1000193;
        }
        if (!iter.loadMore()) {
            iter.ReportError("readFieldHash", @"incomplete field name");
            return 0;
        }
    }
}

internal static int64 calcHash(@string str, bool caseSensitive) {
    if (!caseSensitive) {
        str = strings.ToLower(str);
    }
    var hash = (int64)0x811c9dc5L;
    foreach (var (_, b) in range(slice<byte>(str))) {
        hash ^= (int64)((int64)b);
        hash *= 0x1000193;
    }
    return (int64)hash;
}

internal static bool ReadObjectCB⁔(/*this*/ ж<Iterator> Ꮡiter, Func<ж<Iterator>, @string, bool> callback) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    @string field = default;
    if (c == '{') {
        if (!iter.incrementDepth()) {
            return false;
        }
        c = iter.nextToken();
        if (c == '"') {
            iter.unreadByte();
            field = iter.ReadString();
            c = iter.nextToken();
            if (c != ':') {
                iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
            }
            if (!callback(Ꮡiter, field)) {
                iter.decrementDepth();
                return false;
            }
            c = iter.nextToken();
            while (c == ',') {
                field = iter.ReadString();
                c = iter.nextToken();
                if (c != ':') {
                    iter.ReportError("ReadObject", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
                }
                if (!callback(Ꮡiter, field)) {
                    iter.decrementDepth();
                    return false;
                }
                c = iter.nextToken();
            }
            if (c != '}') {
                iter.ReportError("ReadObjectCB", @"object not ended with }");
                iter.decrementDepth();
                return false;
            }
            return iter.decrementDepth();
        }
        if (c == '}') {
            return iter.decrementDepth();
        }
        iter.ReportError("ReadObjectCB", @"expect "" after {, but found "u8 + ((sstring)slice<byte>([c])));
        iter.decrementDepth();
        return false;
    }
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return true;
    }
    iter.ReportError("ReadObjectCB", @"expect { or n, but found "u8 + ((sstring)slice<byte>([c])));
    return false;
}

internal static bool ReadMapCB⁔(/*this*/ ж<Iterator> Ꮡiter, Func<ж<Iterator>, @string, bool> callback) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    if (c == '{') {
        if (!iter.incrementDepth()) {
            return false;
        }
        c = iter.nextToken();
        if (c == '"') {
            iter.unreadByte();
            @string field = iter.ReadString();
            if (iter.nextToken() != ':') {
                iter.ReportError("ReadMapCB", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
                iter.decrementDepth();
                return false;
            }
            if (!callback(Ꮡiter, field)) {
                iter.decrementDepth();
                return false;
            }
            c = iter.nextToken();
            while (c == ',') {
                field = iter.ReadString();
                if (iter.nextToken() != ':') {
                    iter.ReportError("ReadMapCB", "expect : after object field, but found "u8 + ((sstring)slice<byte>([c])));
                    iter.decrementDepth();
                    return false;
                }
                if (!callback(Ꮡiter, field)) {
                    iter.decrementDepth();
                    return false;
                }
                c = iter.nextToken();
            }
            if (c != '}') {
                iter.ReportError("ReadMapCB", @"object not ended with }");
                iter.decrementDepth();
                return false;
            }
            return iter.decrementDepth();
        }
        if (c == '}') {
            return iter.decrementDepth();
        }
        iter.ReportError("ReadMapCB", @"expect "" after {, but found "u8 + ((sstring)slice<byte>([c])));
        iter.decrementDepth();
        return false;
    }
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return true;
    }
    iter.ReportError("ReadMapCB", @"expect { or n, but found "u8 + ((sstring)slice<byte>([c])));
    return false;
}

internal static bool readObjectStart⁔(/*this*/ ref Iterator iter) {
    var c = iter.nextToken();
    if (c == '{') {
        c = iter.nextToken();
        if (c == '}') {
            return false;
        }
        iter.unreadByte();
        return true;
    } else if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return false;
    }
    iter.ReportError("readObjectStart", "expect { or n, but found "u8 + ((sstring)slice<byte>([c])));
    return false;
}

internal static slice<byte> /*ret*/ readObjectFieldAsBytes⁔(/*this*/ ref Iterator iter) {
    slice<byte> ret = default;

    var str = iter.ReadStringAsSlice();
    if (iter.skipWhitespacesWithoutLoadMore()) {
        if (ret == nil) {
            ret = new slice<byte>(len(str));
            copy(ret, str);
        }
        if (!iter.loadMore()) {
            return ret;
        }
    }
    if (iter.buf[iter.head] != ':') {
        iter.ReportError("readObjectFieldAsBytes", "expect : after object field, but found "u8 + ((sstring)slice<byte>([iter.buf[iter.head]])));
        return ret;
    }
    iter.head++;
    if (iter.skipWhitespacesWithoutLoadMore()) {
        if (ret == nil) {
            ret = new slice<byte>(len(str));
            copy(ret, str);
        }
        if (!iter.loadMore()) {
            return ret;
        }
    }
    if (ret == nil) {
        return str;
    }
    return ret;
}

} // end jsoniter_package
