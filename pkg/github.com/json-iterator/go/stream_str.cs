namespace go.github.com.json_iterator.go;

using utf8 = global::go.unicode.utf8_package;
using global::go.unicode;

partial class jsoniter_package {

[GoLazy] partial class lazyᴛhtmlSafeSet { internal static array<bool> htmlSafeSet = new array<bool>(128){
    [' '] = true,
    ['!'] = true,
    ['"'] = false,
    ['#'] = true,
    ['$'] = true,
    ['%'] = true,
    ['&'] = false,
    ['\''] = true,
    ['('] = true,
    [')'] = true,
    ['*'] = true,
    ['+'] = true,
    [','] = true,
    ['-'] = true,
    ['.'] = true,
    ['/'] = true,
    ['0'] = true,
    ['1'] = true,
    ['2'] = true,
    ['3'] = true,
    ['4'] = true,
    ['5'] = true,
    ['6'] = true,
    ['7'] = true,
    ['8'] = true,
    ['9'] = true,
    [':'] = true,
    [';'] = true,
    ['<'] = false,
    ['='] = true,
    ['>'] = false,
    ['?'] = true,
    ['@'] = true,
    ['A'] = true,
    ['B'] = true,
    ['C'] = true,
    ['D'] = true,
    ['E'] = true,
    ['F'] = true,
    ['G'] = true,
    ['H'] = true,
    ['I'] = true,
    ['J'] = true,
    ['K'] = true,
    ['L'] = true,
    ['M'] = true,
    ['N'] = true,
    ['O'] = true,
    ['P'] = true,
    ['Q'] = true,
    ['R'] = true,
    ['S'] = true,
    ['T'] = true,
    ['U'] = true,
    ['V'] = true,
    ['W'] = true,
    ['X'] = true,
    ['Y'] = true,
    ['Z'] = true,
    ['['] = true,
    ['\\'] = false,
    [']'] = true,
    ['^'] = true,
    ['_'] = true,
    ['`'] = true,
    ['a'] = true,
    ['b'] = true,
    ['c'] = true,
    ['d'] = true,
    ['e'] = true,
    ['f'] = true,
    ['g'] = true,
    ['h'] = true,
    ['i'] = true,
    ['j'] = true,
    ['k'] = true,
    ['l'] = true,
    ['m'] = true,
    ['n'] = true,
    ['o'] = true,
    ['p'] = true,
    ['q'] = true,
    ['r'] = true,
    ['s'] = true,
    ['t'] = true,
    ['u'] = true,
    ['v'] = true,
    ['w'] = true,
    ['x'] = true,
    ['y'] = true,
    ['z'] = true,
    ['{'] = true,
    ['|'] = true,
    ['}'] = true,
    ['~'] = true,
    ['\x7f'] = true
}; }

[GoLazy] partial class lazyᴛsafeSet { internal static array<bool> safeSet = new array<bool>(128){
    [' '] = true,
    ['!'] = true,
    ['"'] = false,
    ['#'] = true,
    ['$'] = true,
    ['%'] = true,
    ['&'] = true,
    ['\''] = true,
    ['('] = true,
    [')'] = true,
    ['*'] = true,
    ['+'] = true,
    [','] = true,
    ['-'] = true,
    ['.'] = true,
    ['/'] = true,
    ['0'] = true,
    ['1'] = true,
    ['2'] = true,
    ['3'] = true,
    ['4'] = true,
    ['5'] = true,
    ['6'] = true,
    ['7'] = true,
    ['8'] = true,
    ['9'] = true,
    [':'] = true,
    [';'] = true,
    ['<'] = true,
    ['='] = true,
    ['>'] = true,
    ['?'] = true,
    ['@'] = true,
    ['A'] = true,
    ['B'] = true,
    ['C'] = true,
    ['D'] = true,
    ['E'] = true,
    ['F'] = true,
    ['G'] = true,
    ['H'] = true,
    ['I'] = true,
    ['J'] = true,
    ['K'] = true,
    ['L'] = true,
    ['M'] = true,
    ['N'] = true,
    ['O'] = true,
    ['P'] = true,
    ['Q'] = true,
    ['R'] = true,
    ['S'] = true,
    ['T'] = true,
    ['U'] = true,
    ['V'] = true,
    ['W'] = true,
    ['X'] = true,
    ['Y'] = true,
    ['Z'] = true,
    ['['] = true,
    ['\\'] = false,
    [']'] = true,
    ['^'] = true,
    ['_'] = true,
    ['`'] = true,
    ['a'] = true,
    ['b'] = true,
    ['c'] = true,
    ['d'] = true,
    ['e'] = true,
    ['f'] = true,
    ['g'] = true,
    ['h'] = true,
    ['i'] = true,
    ['j'] = true,
    ['k'] = true,
    ['l'] = true,
    ['m'] = true,
    ['n'] = true,
    ['o'] = true,
    ['p'] = true,
    ['q'] = true,
    ['r'] = true,
    ['s'] = true,
    ['t'] = true,
    ['u'] = true,
    ['v'] = true,
    ['w'] = true,
    ['x'] = true,
    ['y'] = true,
    ['z'] = true,
    ['{'] = true,
    ['|'] = true,
    ['}'] = true,
    ['~'] = true,
    ['\x7f'] = true
}; }

internal static @string hex = "0123456789abcdef";

internal static void WriteStringWithHTMLEscaped⁔(/*this*/ ж<Stream> Ꮡstream, @string s) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    nint valLen = len(s);
    stream.buf = append(stream.buf, (byte)'"');
    nint i = 0;
    for (; i < valLen; i++) {
        var c = s[i];
        if (c < utf8.RuneSelf && htmlSafeSet[c]) {
            stream.buf = append(stream.buf, c);
        } else {
            break;
        }
    }
    if (i == valLen) {
        stream.buf = append(stream.buf, (byte)'"');
        return;
    }
    writeStringSlowPathWithHTMLEscaped(Ꮡstream, i, s, valLen);
}

internal static void writeStringSlowPathWithHTMLEscaped(ж<Stream> Ꮡstream, nint i, @string s, nint valLen) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    nint start = i;
    while (i < valLen) {
        var b = s[i]; if (b < utf8.RuneSelf) {
            if (htmlSafeSet[b]) {
                i++;
                continue;
            }
            if (start < i) {
                stream.WriteRaw(s.slice(start, i));
            }
            switch (b) {
            case (byte)'\\' or (byte)'"': {
                stream.writeTwoBytes((byte)'\\', b);
                break;
            }
            case (byte)'\n': {
                stream.writeTwoBytes((byte)'\\', (byte)'n');
                break;
            }
            case (byte)'\r': {
                stream.writeTwoBytes((byte)'\\', (byte)'r');
                break;
            }
            case (byte)'\t': {
                stream.writeTwoBytes((byte)'\\', (byte)'t');
                break;
            }
            default: {
                stream.WriteRaw(@"\u00");
                stream.writeTwoBytes(hex[(b >> 4)], hex[(byte)(b & 0xF)]);
                break;
            }}

            i++;
            start = i;
            continue;
        }
        var (c, size) = utf8.DecodeRuneInString(s.slice(i));
        if (c == utf8.RuneError && size == 1) {
            if (start < i) {
                stream.WriteRaw(s.slice(start, i));
            }
            stream.WriteRaw(@"\ufffd");
            i++;
            start = i;
            continue;
        }
        if (c == '\u2028' || c == '\u2029') {
            if (start < i) {
                stream.WriteRaw(s.slice(start, i));
            }
            stream.WriteRaw(@"\u202");
            stream.writeByte(hex[(c & 0xF)]);
            i += size;
            start = i;
            continue;
        }
        i += size;
    }
    if (start < len(s)) {
        stream.WriteRaw(s.slice(start));
    }
    stream.writeByte((byte)'"');
}

internal static void WriteString⁔(/*this*/ ж<Stream> Ꮡstream, @string s) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    nint valLen = len(s);
    stream.buf = append(stream.buf, (byte)'"');
    nint i = 0;
    for (; i < valLen; i++) {
        var c = s[i];
        if (c > 31 && c != '"' && c != '\\') {
            stream.buf = append(stream.buf, c);
        } else {
            break;
        }
    }
    if (i == valLen) {
        stream.buf = append(stream.buf, (byte)'"');
        return;
    }
    writeStringSlowPath(Ꮡstream, i, s, valLen);
}

internal static void writeStringSlowPath(ж<Stream> Ꮡstream, nint i, @string s, nint valLen) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    nint start = i;
    while (i < valLen) {
        var b = s[i]; if (b < utf8.RuneSelf) {
            if (safeSet[b]) {
                i++;
                continue;
            }
            if (start < i) {
                stream.WriteRaw(s.slice(start, i));
            }
            switch (b) {
            case (byte)'\\' or (byte)'"': {
                stream.writeTwoBytes((byte)'\\', b);
                break;
            }
            case (byte)'\n': {
                stream.writeTwoBytes((byte)'\\', (byte)'n');
                break;
            }
            case (byte)'\r': {
                stream.writeTwoBytes((byte)'\\', (byte)'r');
                break;
            }
            case (byte)'\t': {
                stream.writeTwoBytes((byte)'\\', (byte)'t');
                break;
            }
            default: {
                stream.WriteRaw(@"\u00");
                stream.writeTwoBytes(hex[(b >> 4)], hex[(byte)(b & 0xF)]);
                break;
            }}

            i++;
            start = i;
            continue;
        }
        i++;
        continue;
    }
    if (start < len(s)) {
        stream.WriteRaw(s.slice(start));
    }
    stream.writeByte((byte)'"');
}

} // end jsoniter_package
