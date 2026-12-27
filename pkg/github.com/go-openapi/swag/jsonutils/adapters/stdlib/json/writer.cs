// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using bytes = bytes_package;
using json = encoding.json_package;
using strings = strings_package;
using encoding;

partial class json_package {

partial struct jwriter {
    internal ж<bytes.Buffer> buf;
    internal error err;
}

internal static void Reset⁔(/*this*/ ref jwriter w) {
    if (w.buf != nil) {
        w.buf.Reset();
    }
    w.err = default;
}

internal static void SetErr⁔(/*this*/ ref jwriter w, error err) {
    if (w.err != nil) {
        return;
    }
    w.err = err;
}

internal static void RawString⁔(/*this*/ ref jwriter w, @string s) {
    if (w.err != nil) {
        return;
    }
    w.buf.WriteString(s);
}

internal static void Raw⁔(/*this*/ ref jwriter w, slice<byte> b, error err) {
    if (w.err != nil) {
        return;
    }
    if (err != nil) {
        w.err = err;
        return;
    }

    (_, _) = w.buf.Write(b);
}

internal static void RawByte⁔(/*this*/ ref jwriter w, byte c) {
    if (w.err != nil) {
        return;
    }
    w.buf.WriteByte(c);
}

internal static ж<strings.Replacer> quoteReplacer;
internal static void initᴛquoteReplacer() { quoteReplacer = strings.NewReplacer(@"""", @"\""", @"\", @"\\"); }

internal static void String⁔(/*this*/ ref jwriter w, @string s) {
    if (w.err != nil) {
        return;
    }
    s = quoteReplacer.Replace(s);

    _ = w.buf.WriteByte((byte)'"');
    json.HTMLEscape(w.buf, slice<byte>(s));
    _ = w.buf.WriteByte((byte)'"');
}

internal static (slice<byte>, error) BuildBytes⁔(/*this*/ ref jwriter w) {
    if (w.err != nil) {
        return (default, w.err);
    }

    return (bytes.Clone(w.buf.Bytes()), default);
}

internal static void setBuf⁔(/*this*/ ref jwriter w) {
    if (w.buf != nil) {
        return;
    }

    var buf = new slice<byte>(0, sensibleBufferSize);
    w.buf = bytes.NewBuffer(buf);
}

} // end json_package
