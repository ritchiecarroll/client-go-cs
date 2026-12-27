namespace go.github.com.json_iterator.go;

using json = global::go.encoding.json_package;
using fmt = fmt_package;
using io = io_package;
using global::go.encoding;

partial class jsoniter_package {

partial struct ValueType /*num:nint*/;

public static ValueType InvalidValue => /* iota */ 0;
public static ValueType StringValue => 1;
public static ValueType NumberValue => 2;
public static ValueType NilValue => 3;
public static ValueType BoolValue => 4;
public static ValueType ArrayValue => 5;
public static ValueType ObjectValue => 6;

internal static slice<byte> hexDigits;
internal static slice<ValueType> valueTypes;

internal static void init() {
    hexDigits = new slice<byte>(256);
    for (nint i = 0; i < len(hexDigits); i++) {
        hexDigits[i] = 255;
    }
    for (var i = (rune)'0'; i <= '9'; i++) {
        hexDigits[i] = (byte)(i - '0');
    }
    for (var i = (rune)'a'; i <= 'f'; i++) {
        hexDigits[i] = (byte)((i - 'a') + 10);
    }
    for (var i = (rune)'A'; i <= 'F'; i++) {
        hexDigits[i] = (byte)((i - 'A') + 10);
    }
    valueTypes = new slice<ValueType>(256);
    for (nint i = 0; i < len(valueTypes); i++) {
        valueTypes[i] = InvalidValue;
    }
    valueTypes[(rune)'"'] = StringValue;
    valueTypes[(rune)'-'] = NumberValue;
    valueTypes[(rune)'0'] = NumberValue;
    valueTypes[(rune)'1'] = NumberValue;
    valueTypes[(rune)'2'] = NumberValue;
    valueTypes[(rune)'3'] = NumberValue;
    valueTypes[(rune)'4'] = NumberValue;
    valueTypes[(rune)'5'] = NumberValue;
    valueTypes[(rune)'6'] = NumberValue;
    valueTypes[(rune)'7'] = NumberValue;
    valueTypes[(rune)'8'] = NumberValue;
    valueTypes[(rune)'9'] = NumberValue;
    valueTypes[(rune)'t'] = BoolValue;
    valueTypes[(rune)'f'] = BoolValue;
    valueTypes[(rune)'n'] = NilValue;
    valueTypes[(rune)'['] = ArrayValue;
    valueTypes[(rune)'{'] = ObjectValue;
}

partial struct Iterator {
    internal ж<frozenConfig> cfg;
    internal io.Reader reader;
    internal slice<byte> buf;
    internal nint head;
    internal nint tail;
    internal nint depth;
    internal nint captureStartedAt;
    internal slice<byte> captured;
    public error Error;
    public any Attachment;
}

public static ж<Iterator> NewIterator(API cfg) {
    return Ꮡ(new Iterator(
        cfg: cfg._<ж<frozenConfig>>(),
        reader: default,
        buf: default,
        head: 0,
        tail: 0,
        depth: 0
    ));
}

public static ж<Iterator> Parse(API cfg, io.Reader reader, nint bufSize) {
    return Ꮡ(new Iterator(
        cfg: cfg._<ж<frozenConfig>>(),
        reader: reader,
        buf: new slice<byte>(bufSize),
        head: 0,
        tail: 0,
        depth: 0
    ));
}

public static ж<Iterator> ParseBytes(API cfg, slice<byte> input) {
    return Ꮡ(new Iterator(
        cfg: cfg._<ж<frozenConfig>>(),
        reader: default,
        buf: input,
        head: 0,
        tail: len(input),
        depth: 0
    ));
}

public static ж<Iterator> ParseString(API cfg, @string input) {
    return ParseBytes(cfg, slice<byte>(input));
}

internal static IteratorPool Pool⁔(/*this*/ ref Iterator iter) {
    return new frozenConfigжIteratorPool(iter.cfg);
}

internal static ж<Iterator> Reset⁔(/*this*/ ж<Iterator> Ꮡiter, io.Reader reader) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.reader = reader;
    iter.head = 0;
    iter.tail = 0;
    iter.depth = 0;
    return Ꮡiter;
}

internal static ж<Iterator> ResetBytes⁔(/*this*/ ж<Iterator> Ꮡiter, slice<byte> input) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.reader = default;
    iter.buf = input;
    iter.head = 0;
    iter.tail = len(input);
    iter.depth = 0;
    return Ꮡiter;
}

internal static ValueType WhatIsNext⁔(/*this*/ ref Iterator iter) {
    var evalᴛ1 = iter.nextToken();
    ValueType valueType = valueTypes[evalᴛ1];
    iter.unreadByte();
    return valueType;
}

internal static bool skipWhitespacesWithoutLoadMore⁔(/*this*/ ref Iterator iter) {
    for (nint i = iter.head; i < iter.tail; i++) {
        var c = iter.buf[i];
        switch (c) {
        case (byte)' ' or (byte)'\n' or (byte)'\t' or (byte)'\r': {
            continue;
            break;
        }}

        iter.head = i;
        return false;
    }
    return true;
}

internal static bool isObjectEnd⁔(/*this*/ ref Iterator iter) {
    var c = iter.nextToken();
    if (c == ',') {
        return false;
    }
    if (c == '}') {
        return true;
    }
    iter.ReportError("isObjectEnd", "object ended prematurely, unexpected char "u8 + ((sstring)slice<byte>([c])));
    return true;
}

internal static byte nextToken⁔(/*this*/ ref Iterator iter) {
    for (;;) {
        for (nint i = iter.head; i < iter.tail; i++) {
            var c = iter.buf[i];
            switch (c) {
            case (byte)' ' or (byte)'\n' or (byte)'\t' or (byte)'\r': {
                continue;
                break;
            }}

            iter.head = i + 1;
            return c;
        }
        if (!iter.loadMore()) {
            return 0;
        }
    }
}

internal static void ReportError⁔(/*this*/ ref Iterator iter, @string operation, @string msg) {
    if (iter.Error != nil) {
        if (!AreEqual(iter.Error, io.EOF)) {
            return;
        }
    }
    nint peekStart = iter.head - 10;
    if (peekStart < 0) {
        peekStart = 0;
    }
    nint peekEnd = iter.head + 10;
    if (peekEnd > iter.tail) {
        peekEnd = iter.tail;
    }
    @string parsing = (@string)(iter.buf.slice(peekStart, peekEnd));
    nint contextStart = iter.head - 50;
    if (contextStart < 0) {
        contextStart = 0;
    }
    nint contextEnd = iter.head + 50;
    if (contextEnd > iter.tail) {
        contextEnd = iter.tail;
    }
    @string context = (@string)(iter.buf.slice(contextStart, contextEnd));
    iter.Error = fmt.Errorf("%s: %s, error found in #%v byte of ...|%s|..., bigger context ...|%s|..."u8,
        operation, msg, iter.head - peekStart, parsing, context);
}

internal static @string CurrentBuffer⁔(/*this*/ ref Iterator iter) {
    nint peekStart = iter.head - 10;
    if (peekStart < 0) {
        peekStart = 0;
    }
    return fmt.Sprintf("parsing #%v byte, around ...|%s|..., whole buffer ...|%s|..."u8, iter.head,
        (@string)(iter.buf.slice(peekStart, iter.head)), (@string)(iter.buf.slice(0, iter.tail)));
}

internal static byte /*ret*/ readByte⁔(/*this*/ ref Iterator iter) {
    byte ret = default;

    if (iter.head == iter.tail) {
        if (iter.loadMore()) {
            ret = iter.buf[iter.head];
            iter.head++;
            return ret;
        }
        return 0;
    }
    ret = iter.buf[iter.head];
    iter.head++;
    return ret;
}

internal static bool loadMore⁔(/*this*/ ref Iterator iter) {
    if (iter.reader == nil) {
        if (iter.Error == nil) {
            iter.head = iter.tail;
            iter.Error = io.EOF;
        }
        return false;
    }
    if (iter.captured != nil) {
        iter.captured = appendꓸꓸꓸ(iter.captured,
            iter.buf.slice(iter.captureStartedAt, iter.tail));
        iter.captureStartedAt = 0;
    }
    for (;;) {
        var (n, err) = iter.reader.Read(iter.buf);
        if (n == 0) {
            if (err != nil) {
                if (iter.Error == nil) {
                    iter.Error = err;
                }
                return false;
            }
        } else {
            iter.head = 0;
            iter.tail = n;
            return true;
        }
    }
}

internal static void unreadByte⁔(/*this*/ ref Iterator iter) {
    if (iter.Error != nil) {
        return;
    }
    iter.head--;
    return;
}

internal static any Read⁔(/*this*/ ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    ValueType valueType = iter.WhatIsNext();
    switch (valueType) {
    case var ᴛ when ᴛ == StringValue: {
        return iter.ReadString();
    }
    case var ᴛ when ᴛ == NumberValue: {
        if (iter.cfg.configBeforeFrozen.UseNumber) {
            return (json.Number)iter.readNumberAsString();
        }
        return iter.ReadFloat64();
    }
    case var ᴛ when ᴛ == NilValue: {
        iter.skipFourBytes((byte)'n', (byte)'u', (byte)'l', (byte)'l');
        return default;
    }
    case var ᴛ when ᴛ == BoolValue: {
        return iter.ReadBool();
    }
    case var ᴛ when ᴛ == ArrayValue: {
        ref var arr = ref heap<slice<any>>(slice<any>([]), out var Ꮡarr);
        Ꮡiter.ReadArrayCB([GoFunc("(*Iterator).Read.func1")] (ж<Iterator> iterΔ2) => {
            ref var elem = ref heap<any>(out var Ꮡelem);
            iterΔ2.ReadVal(Ꮡelem);
            Ꮡarr.ValueSlot = append(Ꮡarr.ValueSlot, elem);
            return true;
        });
        return arr;
    }
    case var ᴛ when ᴛ == ObjectValue: {
        var obj = new map<@string, any>{};
        var objʗ1 = obj;
        Ꮡiter.ReadMapCB([GoFunc("(*Iterator).Read.func2")] (ж<Iterator> Iter, @string field) => {
            ref var elem = ref heap<any>(out var Ꮡelem);
            Ꮡiter.ReadVal(Ꮡelem);
            objʗ1[field] = elem;
            return true;
        });
        return obj;
    }
    default: {
        iter.ReportError("Read", fmt.Sprintf("unexpected value type: %v"u8, valueType));
        return default;
    }}

}

internal static UntypedInt maxDepth => 10000;

internal static bool /*success*/ incrementDepth⁔(/*this*/ ref Iterator iter) {
    iter.depth++;
    if (iter.depth <= maxDepth) {
        return true;
    }
    iter.ReportError("incrementDepth", "exceeded max depth");
    return false;
}

internal static bool /*success*/ decrementDepth⁔(/*this*/ ref Iterator iter) {
    iter.depth--;
    if (iter.depth >= 0) {
        return true;
    }
    iter.ReportError("decrementDepth", "unexpected negative nesting");
    return false;
}

} // end jsoniter_package
