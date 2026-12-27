/*
Copyright 2014 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.util;

using bufio = bufio_package;
using bytes = bytes_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = global::go.unicode.utf8_package;
using jsonutil = global::go.k8s.io.apimachinery.pkg.util.json_package;
using yaml = sigs.k8s.io.yaml_package;
using encoding;
using global::go.unicode;
using sigs.k8s.io;

partial class yaml_package {

public static error Unmarshal(slice<byte> data, any v) {
    var preserveIntFloat = [GoFunc("Unmarshal.func1")] (ж<json.Decoder> d) => {
        d.UseNumber();
        return d;
    };
    switch (v.type()) {
    case ж<map<@string, any>> vΔ1: {
        {
            var err = yaml.Unmarshal(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ1 ? new yaml.JSONOpt(fnᴛ1) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertMapNumbers(vΔ1.ValueSlot, 0);
    }
    case ж<slice<any>> vΔ1: {
        {
            var err = yaml.Unmarshal(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ2 ? new yaml.JSONOpt(fnᴛ2) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertSliceNumbers(vΔ1.ValueSlot, 0);
    }
    case {} ΔvΔ1 when ΔvΔ1._<ж<any>>(out var vΔ1): {
        {
            var err = yaml.Unmarshal(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ3 ? new yaml.JSONOpt(fnᴛ3) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertInterfaceNumbers(vΔ1, 0);
    }
    default: {
        var vΔ1 = v;
        return yaml.Unmarshal(data, vΔ1);
    }}
}

public static error UnmarshalStrict(slice<byte> data, any v) {
    var preserveIntFloat = [GoFunc("UnmarshalStrict.func1")] (ж<json.Decoder> d) => {
        d.UseNumber();
        return d;
    };
    switch (v.type()) {
    case ж<map<@string, any>> vΔ1: {
        {
            var err = yaml.UnmarshalStrict(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ1 ? new yaml.JSONOpt(fnᴛ1) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertMapNumbers(vΔ1.ValueSlot, 0);
    }
    case ж<slice<any>> vΔ1: {
        {
            var err = yaml.UnmarshalStrict(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ2 ? new yaml.JSONOpt(fnᴛ2) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertSliceNumbers(vΔ1.ValueSlot, 0);
    }
    case {} ΔvΔ1 when ΔvΔ1._<ж<any>>(out var vΔ1): {
        {
            var err = yaml.UnmarshalStrict(data, vΔ1.OrTypedNil(), (preserveIntFloat is {} fnᴛ3 ? new yaml.JSONOpt(fnᴛ3) : null)); if (err != nil) {
                return err;
            }
        }
        return jsonutil.ConvertInterfaceNumbers(vΔ1, 0);
    }
    default: {
        var vΔ1 = v;
        return yaml.UnmarshalStrict(data, vΔ1);
    }}
}

public static partial (slice<byte>, error) ToJSON(slice<byte> data) {
    if (IsJSONBuffer(data)) {
        return (data, default);
    }
    return yaml.YAMLToJSON(data);
}

partial struct YAMLToJSONDecoder {
    internal Reader reader;
    internal nint inputOffset;
}

public static ж<YAMLToJSONDecoder> NewYAMLToJSONDecoder(io.Reader r) {
    var reader = bufio.NewReader(r);
    return Ꮡ(new YAMLToJSONDecoder(
        reader: new YAMLReaderжReader(NewYAMLReader(reader))
    ));
}

internal static partial error Decode⁔(/*this*/ ref YAMLToJSONDecoder d, any into) {
    var (bytes, err) = d.reader.Read();
    if (err != nil && !AreEqual(err, io.EOF)) {
        return err;
    }

    if (len(bytes) != 0) {
        var errΔ1 = yaml.Unmarshal(bytes, into);
        if (errΔ1 != nil) {
            return new YAMLSyntaxError(errΔ1);
        }
    }
    d.inputOffset += len(bytes);
    return err;
}

internal static nint InputOffset⁔(/*this*/ ref YAMLToJSONDecoder d) {
    return d.inputOffset;
}

partial struct YAMLDecoder {
    internal io.ReadCloser r;
    internal ж<bufio.Scanner> scanner;
    internal slice<byte> remaining;
}

public static io.ReadCloser NewDocumentDecoder(io.ReadCloser r) {
    var scanner = bufio.NewScanner(r);
    var buf = new slice<byte>(4 * 1024);
    scanner.Buffer(buf, 5 * 1024 * 1024);
    scanner.Split(new bufio.SplitFunc(splitYAMLDocument));
    return new YAMLDecoderжReadCloser(Ꮡ(new YAMLDecoder(
        r: r,
        scanner: scanner
    )));
}

internal static (nint n, error err) Read⁔(/*this*/ ref YAMLDecoder d, slice<byte> data) {
    nint left = len(d.remaining);
    if (left == 0) {
        if (!d.scanner.Scan()) {
            var errΔ1 = d.scanner.Err();
            if (errΔ1 == nil) {
                errΔ1 = io.EOF;
            }
            return (0, errΔ1);
        }
        var @out = d.scanner.Bytes();
        d.remaining = @out;
        left = len(@out);
    }

    if (left <= len(data)) {
        copy(data, d.remaining);
        d.remaining = default;
        return (left, default);
    }

    copy(data, d.remaining.slice(0, len(data)));
    d.remaining = d.remaining.slice(len(data));
    return (len(data), io.ErrShortBuffer);
}

internal static partial error Close⁔(/*this*/ ref YAMLDecoder d) {
    return d.r.Close();
}

internal static readonly @string yamlSeparator = "\n---"u8;
internal static readonly @string separator = "---"u8;

internal static (nint advance, slice<byte> token, error err) splitYAMLDocument(slice<byte> data, bool atEOF) {
    if (atEOF && len(data) == 0) {
        return (0, default, default);
    }
    nint sep = len(slice<byte>(yamlSeparator));
    nint i = bytes.Index(data, slice<byte>(yamlSeparator)); if (i >= 0) {
        i += sep;
        var after = data.slice(i);
        if (len(after) == 0) {
            if (atEOF) {
                return (len(data), data.slice(0, len(data) - sep), default);
            }
            return (0, default, default);
        }
        nint j = bytes.IndexByte(after, (byte)'\n'); if (j >= 0) {
            return (i + j + 1, data.slice(0, i - sep), default);
        }
        return (0, default, default);
    }
    if (atEOF) {
        return (len(data), data, default);
    }
    return (0, default, default);
}

partial struct YAMLOrJSONDecoder {
    internal ж<json.Decoder> json;
    internal int64 jsonConsumed;
    internal ж<YAMLToJSONDecoder> yaml;
    internal int64 yamlConsumed;
    internal ж<StreamReader> stream;
    internal nint count;
}

partial struct JSONSyntaxError {
    public int64 Offset;
    public error Err;
}

internal static partial @string Error⁔(/*this*/ JSONSyntaxError e) {
    return fmt.Sprintf("json: offset %d: %s"u8, e.Offset, e.Err.Error());
}

partial struct YAMLSyntaxError {
    internal error err;
}

internal static partial @string Error⁔(/*this*/ YAMLSyntaxError e) {
    return e.err.Error();
}

public static ж<YAMLOrJSONDecoder> NewYAMLOrJSONDecoder(io.Reader r, nint bufferSize) {
    var d = Ꮡ(new YAMLOrJSONDecoder());

    var (reader, _, mightBeJSON) = GuessJSONStream(r, bufferSize);
    d.stream = reader;
    if (mightBeJSON) {
        d.json = json.NewDecoder(new StreamReaderжReader(reader));
    } else {
        d.yaml = NewYAMLToJSONDecoder(new StreamReaderжReader(reader));
    }
    return d;
}

internal static error Decode⁔(/*this*/ ref YAMLOrJSONDecoder d, any into) {
    error firstErr = default;
    if (d.json != nil) {
        var err = d.json.Decode(into);
        if (err == nil) {
            d.count++;
            var consumed = d.json.InputOffset() - d.jsonConsumed;
            d.stream.Consume((nint)consumed);
            d.jsonConsumed += consumed;
            return default;
        }
        if (AreEqual(err, io.EOF)) {
            return err;
        }
        ref var syntax = ref heap<ж<json.SyntaxError>>(out var Ꮡsyntax);
        var ok = errors.As(err, Ꮡsyntax); if (ok) {
            firstErr = new JSONSyntaxError(
                Offset: syntax.Offset,
                Err: new json.SyntaxErrorжerror(syntax)
            );
        } else {
            firstErr = err;
        }
        if (d.count > 1) {
            return err;
        }
        d.stream.Rewind();
        var errΔ1 = d.consumeWhitespace(); if (errΔ1 == nil) {
            d.yaml = NewYAMLToJSONDecoder(new StreamReaderжReader(d.stream));
        }
        d.json = default;
    }
    if (d.yaml != nil) {
        var err = d.yaml.Decode(into);
        if (err == nil) {
            d.count++;
            var consumed = (int64)d.yaml.InputOffset() - d.yamlConsumed;
            d.stream.Consume((nint)consumed);
            d.yamlConsumed += consumed;
            return default;
        }
        if (AreEqual(err, io.EOF)) {
            return err;
        }
        if (firstErr == nil) {
            firstErr = err;
        }
    }
    if (firstErr != nil) {
        return firstErr;
    }
    return fmt.Errorf("decoding failed as both JSON and YAML"u8);
}

internal static error consumeWhitespace⁔(/*this*/ ref YAMLOrJSONDecoder d) {
    nint consumed = 0;
    for (;;) {
        var (buf, err) = d.stream.ReadN(4);
        if (err != nil && AreEqual(err, io.EOF)) {
            return err;
        }
        var (r, sz) = utf8.DecodeRune(buf);
        if (r == utf8.RuneError || sz == 0) {
            return fmt.Errorf("invalid utf8 rune"u8);
        }
        d.stream.RewindN(len(buf) - sz);
        if (!unicode.IsSpace(r)) {
            d.stream.RewindN(sz);
            d.stream.Consume(consumed);
            return default;
        }
        consumed += sz;
        if (r == '\n') {
            d.stream.Consume(consumed);
            return default;
        }
        if (AreEqual(err, io.EOF)) {
            break;
        }
    }
    return io.EOF;
}

partial interface Reader {
    (slice<byte>, error) Read();
}

partial struct YAMLReader {
    internal Reader reader;
}

public static ж<YAMLReader> NewYAMLReader(ж<bufio.Reader> r) {
    return Ꮡ(new YAMLReader(
        reader: new LineReaderжReader(Ꮡ(new LineReader(reader: r)))
    ));
}

internal static (slice<byte>, error) Read⁔(/*this*/ ref YAMLReader r) {
    bytes.Buffer buffer = default;
    for (;;) {
        var (line, err) = r.reader.Read();
        if (err != nil && !AreEqual(err, io.EOF)) {
            return (default, err);
        }

        nint sep = len(slice<byte>(separator));
        nint i = bytes.Index(line, slice<byte>(separator)); if (i == 0) {
            i += sep;
            @string trimmed = strings.TrimSpace((@string)(line.slice(i)));
            if (len(trimmed) > 0 && ((@string)trimmed[0]) != "#"u8) {
                return (default, new YAMLSyntaxError(
                    err: fmt.Errorf("invalid Yaml document separator: %s"u8, trimmed)
                ));
            }
            if (buffer.Len() != 0) {
                return (buffer.Bytes(), default);
            }
            if (AreEqual(err, io.EOF)) {
                return (default, err);
            }
        }
        if (AreEqual(err, io.EOF)) {
            if (buffer.Len() != 0) {
                return (buffer.Bytes(), default);
            }
            return (default, err);
        }
        buffer.Write(line);
    }
}

partial struct LineReader {
    internal ж<bufio.Reader> reader;
}

internal static (slice<byte>, error) Read⁔(/*this*/ ref LineReader r) {
    bool isPrefix = true;
    error err = default;
    slice<byte> line = default;
    bytes.Buffer buffer = default;

    while (isPrefix && err == nil) {
        (line, isPrefix, err) = r.reader.ReadLine();
        buffer.Write(line);
    }
    buffer.WriteByte((byte)'\n');
    return (buffer.Bytes(), err);
}

public static (ж<StreamReader>, slice<byte>, bool) GuessJSONStream(io.Reader r, nint size) {
    var buffer = NewStreamReader(r, size);
    var (b, _) = buffer.Peek(size);
    return (buffer, b, IsJSONBuffer(b));
}

public static bool IsJSONBuffer(slice<byte> buf) {
    return hasPrefix(buf, jsonPrefix);
}

internal static slice<byte> jsonPrefix = slice<byte>("{"u8);

internal static bool hasPrefix(slice<byte> buf, slice<byte> prefix) {
    var trim = bytes.TrimLeftFunc(buf, unicode.IsSpace);
    return bytes.HasPrefix(trim, prefix);
}

} // end yaml_package
