// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using errors = errors_package;
using fmt = fmt_package;
using sync = sync_package;

partial class http2_package {

[GoLazy] partial class lazyᴛdataChunkPools { internal static readonly ж<array<sync.Pool>> ᏑdataChunkPools = new StaticBox<array<sync.Pool>>(new sync.Pool[]{
    new(New: [GoFunc("init.func1")] () => Ꮡ(new array<byte>(1024))),
    new(New: [GoFunc("init.func2")] () => Ꮡ(new array<byte>(2048))),
    new(New: [GoFunc("init.func3")] () => Ꮡ(new array<byte>(4096))),
    new(New: [GoFunc("init.func4")] () => Ꮡ(new array<byte>(8192))),
    new(New: [GoFunc("init.func5")] () => Ꮡ(new array<byte>(16384)))
}.array()); }
internal static ref array<sync.Pool> dataChunkPools => ref ((StaticBox<array<sync.Pool>>)ᏑdataChunkPools).ValueSlot;

internal static slice<byte> getDataBufferChunk(int64 size) {
    switch (ᐧ) {
    case {} when size <= (int64)1 << 10: {
        return ᏑdataChunkPools.at<sync.Pool>(0).Get()._<ж<array<byte>>>(1024).slice();
    }
    case {} when size <= (int64)2 << 10: {
        return ᏑdataChunkPools.at<sync.Pool>(1).Get()._<ж<array<byte>>>(2048).slice();
    }
    case {} when size <= (int64)4 << 10: {
        return ᏑdataChunkPools.at<sync.Pool>(2).Get()._<ж<array<byte>>>(4096).slice();
    }
    case {} when size <= (int64)8 << 10: {
        return ᏑdataChunkPools.at<sync.Pool>(3).Get()._<ж<array<byte>>>(8192).slice();
    }
    default: {
        return ᏑdataChunkPools.at<sync.Pool>(4).Get()._<ж<array<byte>>>(16384).slice();
    }}

}

internal static void putDataBufferChunk(slice<byte> p) {
    switch (len(p)) {
    case var ᴛ when ᴛ == (1 << 10): {
        ᏑdataChunkPools.at<sync.Pool>(0).Put(Ꮡ(array<byte>.Alias(p, 1024)).OrTypedNil(1024L));
        break;
    }
    case var ᴛ when ᴛ == (2 << 10): {
        ᏑdataChunkPools.at<sync.Pool>(1).Put(Ꮡ(array<byte>.Alias(p, 2048)).OrTypedNil(2048L));
        break;
    }
    case var ᴛ when ᴛ == (4 << 10): {
        ᏑdataChunkPools.at<sync.Pool>(2).Put(Ꮡ(array<byte>.Alias(p, 4096)).OrTypedNil(4096L));
        break;
    }
    case var ᴛ when ᴛ == (8 << 10): {
        ᏑdataChunkPools.at<sync.Pool>(3).Put(Ꮡ(array<byte>.Alias(p, 8192)).OrTypedNil(8192L));
        break;
    }
    case var ᴛ when ᴛ == (16 << 10): {
        ᏑdataChunkPools.at<sync.Pool>(4).Put(Ꮡ(array<byte>.Alias(p, 16384)).OrTypedNil(16384L));
        break;
    }
    default: {
        throw panic(fmt.Sprintf("unexpected buffer len=%v"u8, len(p)));
        break;
    }}

}

partial struct dataBuffer {
    internal slice<slice<byte>> chunks;
    internal nint r;
    internal nint w;
    internal nint size;
    internal int64 expected;
}

internal static error errReadEmpty = errors.New("read from empty dataBuffer");

internal static (nint, error) Read⁔(/*this*/ ref dataBuffer b, slice<byte> p) {
    if (b.size == 0) {
        return (0, errReadEmpty);
    }
    nint ntotal = default;
    while (len(p) > 0 && b.size > 0) {
        var readFrom = b.bytesFromFirstChunk();
        nint n = copy(p, readFrom);
        p = p.slice(n);
        ntotal += n;
        b.r += n;
        b.size -= n;
        if (b.r == len(b.chunks[0])) {
            putDataBufferChunk(b.chunks[0]);
            nint end = len(b.chunks) - 1;
            copy(b.chunks.slice(0, end), b.chunks[1..]);
            b.chunks[end] = default;
            b.chunks = b.chunks.slice(0, end);
            b.r = 0;
        }
    }
    return (ntotal, default);
}

internal static slice<byte> bytesFromFirstChunk⁔(/*this*/ ref dataBuffer b) {
    if (len(b.chunks) == 1) {
        return b.chunks[0].slice(b.r, b.w);
    }
    return b.chunks[0].slice(b.r);
}

internal static nint Len⁔(/*this*/ ref dataBuffer b) {
    return b.size;
}

internal static (nint, error) Write⁔(/*this*/ ref dataBuffer b, slice<byte> p) {
    nint ntotal = len(p);
    while (len(p) > 0) {
        var want = (int64)len(p);
        if (b.expected > want) {
            want = b.expected;
        }
        var chunk = b.lastChunkOrAlloc(want);
        nint n = copy(chunk.slice(b.w), p);
        p = p.slice(n);
        b.w += n;
        b.size += n;
        b.expected -= (int64)n;
    }
    return (ntotal, default);
}

internal static slice<byte> lastChunkOrAlloc⁔(/*this*/ ref dataBuffer b, int64 want) {
    if (len(b.chunks) != 0) {
        var last = b.chunks[len(b.chunks) - 1];
        if (b.w < len(last)) {
            return last;
        }
    }
    var chunk = getDataBufferChunk(want);
    b.chunks = append(b.chunks, chunk);
    b.w = 0;
    return chunk;
}

} // end http2_package
