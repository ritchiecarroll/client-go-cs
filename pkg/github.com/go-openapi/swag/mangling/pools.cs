// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using bytes = bytes_package;
using sync = sync_package;

partial class mangling_package {

internal static UntypedInt maxAllocMatches => 8;

partial struct matchesPool {
    /*embed*/ public ж<sync_package.Pool> Pool;
}

partial struct buffersPool {
    /*embed*/ public ж<sync_package.Pool> Pool;
}

partial struct lexemsPool {
    /*embed*/ public ж<sync_package.Pool> Pool;
}

partial struct stringsPool {
    /*embed*/ public ж<sync_package.Pool> Pool;
}

[GoLazy] partial class lazyᴛpoolOfMatches { internal static matchesPool poolOfMatches = new matchesPool(
    Pool: Ꮡ(new sync.Pool(
        New: [GoFunc("init.func1")] () => {
            ref var s = ref heap<initialismMatches>(new initialismMatches(0, maxAllocMatches), out var Ꮡs);

            return Ꮡs;
        }
    ))
); }
[GoLazy] partial class lazyᴛpoolOfBuffers { internal static buffersPool poolOfBuffers = new buffersPool(
    Pool: Ꮡ(new sync.Pool(
        New: [GoFunc("init.func2")] () => @new<bytes.Buffer>()
    ))
); }
[GoLazy] partial class lazyᴛpoolOfLexems { internal static lexemsPool poolOfLexems = new lexemsPool(
    Pool: Ꮡ(new sync.Pool(
        New: [GoFunc("init.func3")] () => {
            ref var s = ref heap<slice<nameLexem>>(new slice<nameLexem>(0, maxAllocMatches), out var Ꮡs);

            return Ꮡs;
        }
    ))
); }
[GoLazy] partial class lazyᴛpoolOfStrings { internal static stringsPool poolOfStrings = new stringsPool(
    Pool: Ꮡ(new sync.Pool(
        New: [GoFunc("init.func4")] () => {
            ref var s = ref heap<slice<@string>>(new slice<@string>(0, maxAllocMatches), out var Ꮡs);

            return Ꮡs;
        }
    ))
); }

internal static ж<initialismMatches> BorrowMatches⁔(/*this*/ matchesPool p) {
    var s = p.Pool.Get()._<ж<initialismMatches>>();
    s.ValueSlot = (s.ValueSlot)[..0];

    return s;
}

internal static ж<bytes.Buffer> BorrowBuffer⁔(/*this*/ buffersPool p, nint size) {
    var s = p.Pool.Get()._<ж<bytes.Buffer>>();
    s.Reset();

    if (s.Cap() < size) {
        s.Grow(size);
    }

    return s;
}

internal static ж<slice<nameLexem>> BorrowLexems⁔(/*this*/ lexemsPool p) {
    var s = p.Pool.Get()._<ж<slice<nameLexem>>>();
    s.ValueSlot = (s.ValueSlot)[..0];

    return s;
}

internal static ж<slice<@string>> BorrowStrings⁔(/*this*/ stringsPool p) {
    var s = p.Pool.Get()._<ж<slice<@string>>>();
    s.ValueSlot = (s.ValueSlot)[..0];

    return s;
}

internal static void RedeemMatches⁔(/*this*/ matchesPool p, ж<initialismMatches> s) {
    p.Pool.Put(s.OrTypedNil());
}

internal static void RedeemBuffer⁔(/*this*/ buffersPool p, ж<bytes.Buffer> s) {
    p.Pool.Put(s.OrTypedNil());
}

internal static void RedeemLexems⁔(/*this*/ lexemsPool p, ж<slice<nameLexem>> s) {
    p.Pool.Put(s.OrTypedNil());
}

internal static void RedeemStrings⁔(/*this*/ stringsPool p, ж<slice<@string>> s) {
    p.Pool.Put(s.OrTypedNil());
}

} // end mangling_package
