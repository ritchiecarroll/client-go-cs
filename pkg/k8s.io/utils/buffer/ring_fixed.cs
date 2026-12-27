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

namespace go.k8s.io.utils;

using errors = errors_package;
using io = io_package;

partial class buffer_package {

internal static io.Writer _ᴛ1ʗ = new TypedRingFixedжWriter(((ж<TypedRingFixed<byte>>)nil));

public static error ErrInvalidSize = errors.New("size must be positive");

partial struct TypedRingFixed<T> {
    internal slice<T> data;
    internal nint size;
    internal nint writeCursor;
    internal int64 written;
}

public static (ж<TypedRingFixed<T>>, error) NewTypedRingFixed<T>(nint size) {
    if (size <= 0) {
        return (default, ErrInvalidSize);
    }
    return (Ꮡ(new TypedRingFixed<T>(
        data: new slice<T>(size),
        size: size
    )), default);
}

internal static (nint, error) Write⁔<T>(/*this*/ ref TypedRingFixed<T> r, slice<T> p) {
    nint originalLen = len(p);
    r.written += (int64)originalLen;

    if (originalLen > r.size) {
        p = p.slice(originalLen - r.size);
    }

    nint n = len(p);
    nint remain = r.size - r.writeCursor;
    if (n <= remain) {
        copy(r.data.slice(r.writeCursor), p);
    } else {
        copy(r.data.slice(r.writeCursor), p.slice(0, remain));
        copy(r.data, p.slice(remain));
    }

    r.writeCursor = rem((r.writeCursor + n), r.size);
    return (originalLen, default);
}

internal static slice<T> Slice⁔<T>(/*this*/ ref TypedRingFixed<T> r) {
    if (r.written == 0) {
        return default;
    }

    if (r.written < (int64)r.size) {
        return r.data.slice(0, r.writeCursor);
    }

    if (r.writeCursor == 0) {
        return r.data;
    }

    var @out = new slice<T>(r.size);
    copy(@out, r.data.slice(r.writeCursor));
    copy(@out.slice(r.size - r.writeCursor), r.data.slice(0, r.writeCursor));
    return @out;
}

internal static nint Size⁔<T>(/*this*/ ref TypedRingFixed<T> r) {
    return r.size;
}

internal static nint Len⁔<T>(/*this*/ ref TypedRingFixed<T> r) {
    if (r.written < (int64)r.size) {
        return (nint)r.written;
    }
    return r.size;
}

internal static int64 TotalWritten⁔<T>(/*this*/ ref TypedRingFixed<T> r) {
    return r.written;
}

internal static void Reset⁔<T>(/*this*/ ref TypedRingFixed<T> r) {
    r.writeCursor = 0;
    r.written = 0;
}

} // end buffer_package
