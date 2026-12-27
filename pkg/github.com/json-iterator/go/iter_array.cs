namespace go.github.com.json_iterator.go;

partial class jsoniter_package {

internal static bool /*ret*/ ReadArray⁔(/*this*/ ref Iterator iter) {
    bool ret = default;

    var c = iter.nextToken();
    switch (c) {
    case (byte)'n': {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return false;
    }
    case (byte)'[': {
        c = iter.nextToken();
        if (c != ']') {
            iter.unreadByte();
            return true;
        }
        return false;
    }
    case (byte)']': {
        return false;
    }
    case (byte)',': {
        return true;
    }
    default: {
        iter.ReportError("ReadArray", "expect [ or , or ] or n, but found "u8 + ((sstring)slice<byte>([c])));
        return ret;
    }}

}

internal static bool /*ret*/ ReadArrayCB⁔(/*this*/ ж<Iterator> Ꮡiter, Func<ж<Iterator>, bool> callback) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    var c = iter.nextToken();
    if (c == '[') {
        if (!iter.incrementDepth()) {
            return false;
        }
        c = iter.nextToken();
        if (c != ']') {
            iter.unreadByte();
            if (!callback(Ꮡiter)) {
                iter.decrementDepth();
                return false;
            }
            c = iter.nextToken();
            while (c == ',') {
                if (!callback(Ꮡiter)) {
                    iter.decrementDepth();
                    return false;
                }
                c = iter.nextToken();
            }
            if (c != ']') {
                iter.ReportError("ReadArrayCB", "expect ] in the end, but found "u8 + ((sstring)slice<byte>([c])));
                iter.decrementDepth();
                return false;
            }
            return iter.decrementDepth();
        }
        return iter.decrementDepth();
    }
    if (c == 'n') {
        iter.skipThreeBytes((byte)'u', (byte)'l', (byte)'l');
        return true;
    }
    iter.ReportError("ReadArrayCB", "expect [ or n, but found "u8 + ((sstring)slice<byte>([c])));
    return false;
}

} // end jsoniter_package
