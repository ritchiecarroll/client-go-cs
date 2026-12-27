// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using @unsafe = unsafe_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.reflect;

partial class strs_package {

public static @string UnsafeString(slice<byte> b) {
    return @unsafe.String(@unsafe.SliceData(b), len(b));
}

public static slice<byte> UnsafeBytes(@string s) {
    return @unsafe.Slice(@unsafe.StringData(s), len(s));
}

partial struct Builder {
    internal slice<byte> buf;
}

internal static protoreflect.FullName AppendFullName⁔(/*this*/ ref Builder sb, protoreflect.FullName prefix, protoreflect.Name name) {
    nint n = len(prefix) + len(".") + len(name);
    if (len(prefix) == 0) {
        n -= len(".");
    }
    sb.grow(n);
    sb.buf = append(sb.buf, prefix.ꓸꓸꓸ);
    sb.buf = append(sb.buf, (byte)'.');
    sb.buf = append(sb.buf, name.ꓸꓸꓸ);
    return (protoreflect.FullName)sb.last(n);
}

internal static @string MakeString⁔(/*this*/ ref Builder sb, slice<byte> b) {
    sb.grow(len(b));
    sb.buf = appendꓸꓸꓸ(sb.buf, b);
    return sb.last(len(b));
}

internal static void grow⁔(/*this*/ ref Builder sb, nint n) {
    if (cap(sb.buf) - len(sb.buf) >= n) {
        return;
    }

    sb.buf = new slice<byte>(0, 2 * (cap(sb.buf) + n));
}

internal static @string last⁔(/*this*/ ref Builder sb, nint n) {
    return UnsafeString(sb.buf.slice(len(sb.buf) - n));
}

} // end strs_package
