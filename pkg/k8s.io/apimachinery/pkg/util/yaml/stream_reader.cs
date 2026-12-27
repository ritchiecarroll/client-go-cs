/*
Copyright 2025 The Kubernetes Authors.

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

using io = io_package;

partial class yaml_package {

partial struct StreamReader {
    internal io.Reader r;
    internal slice<byte> buf;
    internal nint head;
    internal nint ttlConsumed;
}

public static ж<StreamReader> NewStreamReader(io.Reader r, nint size) {
    if (size == 0) {
        size = 4096;
    }
    return Ꮡ(new StreamReader(
        r: r,
        buf: new slice<byte>(0, size)
    ));
}

internal static partial (nint n, error err) Read⁔(/*this*/ ref StreamReader r, slice<byte> p) {
    nint n = default;
    error err = default;

    if (r.head < len(r.buf)) {
        n = copy(p, r.buf.slice(r.head));
        r.head += n;
        return (n, default);
    }

    if (r.r == nil) {
        return (0, io.EOF);
    }

    (n, err) = r.r.Read(p);
    if (n > 0) {
        r.buf = appendꓸꓸꓸ(r.buf, p.slice(0, n));
        r.head += n;
    }
    if (err == nil) {
        return (n, default);
    }
    if (AreEqual(err, io.EOF)) {
        r.r = default;
    }
    return (n, err);
}

internal static (slice<byte>, error) ReadN⁔(/*this*/ ref StreamReader r, nint want) {
    var ret = new slice<byte>(want);
    nint off = 0;
    while (off < want) {
        var (n, err) = r.Read(ret.slice(off));
        if (err != nil) {
            return (ret.slice(0, off + n), err);
        }
        off += n;
    }
    return (ret, default);
}

internal static (slice<byte>, error) Peek⁔(/*this*/ ref StreamReader r, nint n) {
    var (buf, err) = r.ReadN(n);
    r.RewindN(len(buf));
    if (err != nil) {
        return (buf, err);
    }
    return (buf, default);
}

internal static void Rewind⁔(/*this*/ ref StreamReader r) {
    r.head = 0;
}

internal static void RewindN⁔(/*this*/ ref StreamReader r, nint n) {
    r.head -= min(n, r.head);
}

internal static void Consume⁔(/*this*/ ref StreamReader r, nint n) {
    n = min(n, len(r.buf));
    r.buf = r.buf.slice(n);
    r.head -= n;
    r.ttlConsumed += n;
}

internal static nint Consumed⁔(/*this*/ ref StreamReader r) {
    return r.ttlConsumed;
}

} // end yaml_package
