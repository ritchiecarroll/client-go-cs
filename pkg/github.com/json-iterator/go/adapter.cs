namespace go.github.com.json_iterator.go;

using bytes = bytes_package;
using io = io_package;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct RawMessage /*[]byte*/;

public static partial error Unmarshal(slice<byte> data, any v) {
    return ConfigDefault.Unmarshal(data, v);
}

public static partial error UnmarshalFromString(@string str, any v) {
    return ConfigDefault.UnmarshalFromString(str, v);
}

public static partial Any Get(slice<byte> data, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp;

    return ConfigDefault.Get(data, path.ꓸꓸꓸ);
}

public static partial (slice<byte>, error) Marshal(any v) {
    return ConfigDefault.Marshal(v);
}

public static partial (slice<byte>, error) MarshalIndent(any v, @string prefix, @string indent) {
    return ConfigDefault.MarshalIndent(v, prefix, indent);
}

public static partial (@string, error) MarshalToString(any v) {
    return ConfigDefault.MarshalToString(v);
}

public static partial ж<Decoder> NewDecoder(io.Reader reader) {
    return ConfigDefault.NewDecoder(reader);
}

partial struct Decoder {
    internal ж<Iterator> iter;
}

internal static error Decode⁔(/*this*/ ref Decoder adapter, any obj) {
    if (adapter.iter.head == adapter.iter.tail && adapter.iter.reader != nil) {
        if (!adapter.iter.loadMore()) {
            return io.EOF;
        }
    }
    adapter.iter.ReadVal(obj);
    var err = adapter.iter.Error;
    if (AreEqual(err, io.EOF)) {
        return default;
    }
    return adapter.iter.Error;
}

internal static bool More⁔(/*this*/ ref Decoder adapter) {
    var iter = adapter.iter;
    if (iter.Error != nil) {
        return false;
    }
    var c = iter.nextToken();
    if (c == 0) {
        return false;
    }
    iter.unreadByte();
    return c != ']' && c != '}';
}

internal static io.Reader Buffered⁔(/*this*/ ref Decoder adapter) {
    var remaining = adapter.iter.buf.slice(adapter.iter.head, adapter.iter.tail);
    return new bytes_ReaderжReader(bytes.NewReader(remaining));
}

internal static void UseNumber⁔(/*this*/ ref Decoder adapter) {
    var cfg = adapter.iter.cfg.configBeforeFrozen;
    cfg.UseNumber = true;
    var evalᴛ1 = cfg.frozeWithCacheReuse(adapter.iter.cfg.extraExtensions);
    adapter.iter.cfg = evalᴛ1;
}

internal static void DisallowUnknownFields⁔(/*this*/ ref Decoder adapter) {
    var cfg = adapter.iter.cfg.configBeforeFrozen;
    cfg.DisallowUnknownFields = true;
    var evalᴛ1 = cfg.frozeWithCacheReuse(adapter.iter.cfg.extraExtensions);
    adapter.iter.cfg = evalᴛ1;
}

public static partial ж<Encoder> NewEncoder(io.Writer writer) {
    return ConfigDefault.NewEncoder(writer);
}

partial struct Encoder {
    internal ж<Stream> stream;
}

internal static error Encode⁔(/*this*/ ref Encoder adapter, any val) {
    adapter.stream.WriteVal(val);
    adapter.stream.WriteRaw("\n");
    adapter.stream.Flush();
    return adapter.stream.Error;
}

internal static void SetIndent⁔(/*this*/ ref Encoder adapter, @string prefix, @string indent) {
    var config = adapter.stream.cfg.configBeforeFrozen;
    config.IndentionStep = len(indent);
    var evalᴛ1 = config.frozeWithCacheReuse(adapter.stream.cfg.extraExtensions);
    adapter.stream.cfg = evalᴛ1;
}

internal static void SetEscapeHTML⁔(/*this*/ ref Encoder adapter, bool escapeHTML) {
    var config = adapter.stream.cfg.configBeforeFrozen;
    config.EscapeHTML = escapeHTML;
    var evalᴛ1 = config.frozeWithCacheReuse(adapter.stream.cfg.extraExtensions);
    adapter.stream.cfg = evalᴛ1;
}

public static partial bool Valid(slice<byte> data) {
    return ConfigDefault.Valid(data);
}

} // end jsoniter_package
