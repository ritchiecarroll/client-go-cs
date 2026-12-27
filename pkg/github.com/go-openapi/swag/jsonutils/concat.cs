// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using bytes = bytes_package;

partial class jsonutils_package {

internal static slice<byte> nullJSON = slice<byte>("null"u8);

internal const byte comma = /* byte(',') */ 44;

internal static map<byte, byte> closers;

internal static void init() {
    closers = new map<byte, byte>{
        [(byte)'{'] = (byte)'}',
        [(byte)'['] = (byte)']'
    };
}

public static slice<byte> ConcatJSON(params variadic<slice<byte>> blobsʗp) {
    var blobs = blobsʗp.slice();

    if (len(blobs) == 0) {
        return default;
    }

    nint last = len(blobs) - 1;
    while (blobs[last] == nil || bytes.Equal(blobs[last], nullJSON)) {
        last--;
        if (last < 0) {
            return default;
        }
    }
    if (last == 0) {
        return blobs[0];
    }

    byte opening = default, closing = default;
    nint idx = default, a = default;
    var buf = bytes.NewBuffer(default);

    foreach (var (i, b) in range(blobs.slice(0, last + 1))) {
        if (b == nil || bytes.Equal(b, nullJSON)) {
            continue;
        }
        if (len(b) > 0 && opening == 0) {
            (opening, closing) = (b[0], closers[b[0]]);
        }

        if (opening != '{' && opening != '[') {
            continue;
        }

        const nint minLengthIfNotEmpty = 3;
        if (len(b) < minLengthIfNotEmpty) {
            if (i == last && a > 0) {
                _ = buf.WriteByte(closing);
            }
            continue;
        }

        idx = 0;
        if (a > 0) {
            _ = buf.WriteByte(comma);
            idx = 1;
        }

        if (i != last) {
            (_, _) = buf.Write(b.slice(idx, len(b) - 1));
        } else {
            (_, _) = buf.Write(b.slice(idx));
        }
        a++;
    }

    if (buf.Len() == 0 && (opening == '{' || opening == '[')) {
        _ = buf.WriteByte(opening);
        _ = buf.WriteByte(closing);
    }

    return buf.Bytes();
}

} // end jsonutils_package
