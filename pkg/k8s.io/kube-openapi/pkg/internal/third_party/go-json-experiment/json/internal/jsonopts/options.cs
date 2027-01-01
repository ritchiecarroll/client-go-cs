// Copyright 2023 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal;

using @internal = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.internal_package;
using jsonflags = go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal.jsonflags_package;
using go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json;
using go.k8s.io.kube_openapi.pkg.@internal.third_party.go_json_experiment.json.@internal;
using ꓸꓸꓸOptions = variadic<jsonopts_package.Options>;

partial class jsonopts_package {

partial interface Options {
    void JSONOptions(@internal.NotForPublicUse _);
}

partial struct Struct {
    public jsonflags.Flags Flags;
    /*embed*/ public CoderValues CoderValues;
    /*embed*/ public ArshalValues ArshalValues;
}

partial struct CoderValues {
    public @string Indent;
    public @string IndentPrefix;
    public int64 ByteLimit;
    public nint DepthLimit;
}

partial struct ArshalValues {
    public any Marshalers;
    public any Unmarshalers;
    public @string Format;
    public nint FormatDepth;
}

[GoLazy] partial class lazyᴛDefaultOptionsV2 { public static readonly ж<Struct> ᏑDefaultOptionsV2 = new StaticBox<Struct>(new Struct(
    Flags: new jsonflags.Flags(
        Presence: (uint64)((jsonflags.Bools)(jsonflags.AllFlags & ~((jsonflags.Bools)jsonflags.WhitespaceFlags))),
        Values: (uint64)0
    )
)); }
public static ref Struct DefaultOptionsV2 => ref ((StaticBox<Struct>)ᏑDefaultOptionsV2).ValueSlot;

[GoLazy] partial class lazyᴛDefaultOptionsV1 { public static readonly ж<Struct> ᏑDefaultOptionsV1 = new StaticBox<Struct>(new Struct(
    Flags: new jsonflags.Flags(
        Presence: (uint64)((jsonflags.Bools)(jsonflags.AllFlags & ~((jsonflags.Bools)jsonflags.WhitespaceFlags))),
        Values: (uint64)jsonflags.DefaultV1Flags
    )
)); }
public static ref Struct DefaultOptionsV1 => ref ((StaticBox<Struct>)ᏑDefaultOptionsV1).ValueSlot;

internal static void JSONOptions⁔(/*this*/ ref Struct _Δp0, @internal.NotForPublicUse _Δp1) { }

public static readonly ж<Func<Struct, Options, (any, bool)>> ᏑGetUnknownOption = new StaticBox<Func<Struct, Options, (any, bool)>>([GoFunc("init.func1")] (Struct _Δp0, Options _Δp1) => {
    throw panic("unknown option");
});
public static ref Func<Struct, Options, (any, bool)> GetUnknownOption => ref ((StaticBox<Func<Struct, Options, (any, bool)>>)ᏑGetUnknownOption).ValueSlot;

public static (T, bool) GetOption<T>(Options opts, Func<T, Options> setter) {
    var (structOpts, ok) = opts._<ж<Struct>>(ᐧ);
    if (!ok) {
        ref var structOpts2 = ref heap(new Struct(), out var ᏑstructOpts2);
        structOpts2.Join(opts);
        structOpts = ᏑstructOpts2;
    }

    T zero = builtin.GoZero<T>();
    var switchᴛ1 = setter(zero);
    switch (switchᴛ1.type()) {
    case jsonflags.Bools opt: {
        var v = structOpts.Flags.Get(opt);
        var okΔ1 = structOpts.Flags.Has(opt);
        return (((any)v)._<T>([]), okΔ1);
    }
    case Indent opt: {
        if (!structOpts.Flags.Has(jsonflags.Indent)) {
            return (zero, false);
        }
        return (((any)structOpts.Indent)._<T>([]), true);
    }
    case IndentPrefix opt: {
        if (!structOpts.Flags.Has(jsonflags.IndentPrefix)) {
            return (zero, false);
        }
        return (((any)structOpts.IndentPrefix)._<T>([]), true);
    }
    case ByteLimit opt: {
        if (!structOpts.Flags.Has(jsonflags.ByteLimit)) {
            return (zero, false);
        }
        return (((any)structOpts.ByteLimit)._<T>([]), true);
    }
    case DepthLimit opt: {
        if (!structOpts.Flags.Has(jsonflags.DepthLimit)) {
            return (zero, false);
        }
        return (((any)structOpts.DepthLimit)._<T>([]), true);
    }
    default: {
        var opt = switchᴛ1;
        var (v, okΔ2) = GetUnknownOption(structOpts.Value, opt);
        return (v._<T>([]), okΔ2);
    }}
}

public static readonly ж<Func<Struct, Options, Struct>> ᏑJoinUnknownOption = new StaticBox<Func<Struct, Options, Struct>>([GoFunc("init.func2")] (Struct _Δp0, Options _Δp1) => {
    throw panic("unknown option");
});
public static ref Func<Struct, Options, Struct> JoinUnknownOption => ref ((StaticBox<Func<Struct, Options, Struct>>)ᏑJoinUnknownOption).ValueSlot;

internal static void Join⁔(/*this*/ ref Struct dst, params ꓸꓸꓸOptions srcsʗp) {
    var srcs = srcsʗp;

    dst.join(false, srcs.ꓸꓸꓸ);
}

internal static void JoinWithoutCoderOptions⁔(/*this*/ ref Struct dst, params ꓸꓸꓸOptions srcsʗp) {
    var srcs = srcsʗp;

    dst.join(true, srcs.ꓸꓸꓸ);
}

internal static void join⁔(/*this*/ ref Struct dst, bool excludeCoderOptions, params ꓸꓸꓸOptions srcsʗp) {
    var srcs = srcsʗp.sslice();

    foreach (var (_, src) in range(srcs)) {
        switch (src.type()) {
        case null: {
            continue;
            break;
        }
        case jsonflags.Bools srcΔ1: {
            if (excludeCoderOptions) {
                srcΔ1 &= (jsonflags.Bools)(~((jsonflags.Bools)jsonflags.AllCoderFlags));
            }
            dst.Flags.Set(srcΔ1);
            break;
        }
        case Indent srcΔ1: {
            if (excludeCoderOptions) {
                continue;
            }
            dst.Flags.Set((jsonflags.Bools)((jsonflags.Bools)(jsonflags.Multiline | jsonflags.Indent) | 1));
            dst.Indent = (@string)srcΔ1;
            break;
        }
        case IndentPrefix srcΔ1: {
            if (excludeCoderOptions) {
                continue;
            }
            dst.Flags.Set((jsonflags.Bools)((jsonflags.Bools)(jsonflags.Multiline | jsonflags.IndentPrefix) | 1));
            dst.IndentPrefix = (@string)srcΔ1;
            break;
        }
        case ByteLimit srcΔ1: {
            if (excludeCoderOptions) {
                continue;
            }
            dst.Flags.Set((jsonflags.Bools)(jsonflags.ByteLimit | 1));
            dst.ByteLimit = (int64)srcΔ1;
            break;
        }
        case DepthLimit srcΔ1: {
            if (excludeCoderOptions) {
                continue;
            }
            dst.Flags.Set((jsonflags.Bools)(jsonflags.DepthLimit | 1));
            dst.DepthLimit = (nint)srcΔ1;
            break;
        }
        case ж<Struct> srcΔ1: {
            var srcFlags = srcΔ1.Flags;
            if (excludeCoderOptions) {
                srcFlags.Clear(jsonflags.AllCoderFlags);
            }
            dst.Flags.Join(srcFlags);
            if (srcFlags.Has(jsonflags.NonBooleanFlags)) {
                if (srcFlags.Has(jsonflags.Indent)) {
                    dst.Indent = srcΔ1.Indent;
                }
                if (srcFlags.Has(jsonflags.IndentPrefix)) {
                    dst.IndentPrefix = srcΔ1.IndentPrefix;
                }
                if (srcFlags.Has(jsonflags.ByteLimit)) {
                    dst.ByteLimit = srcΔ1.ByteLimit;
                }
                if (srcFlags.Has(jsonflags.DepthLimit)) {
                    dst.DepthLimit = srcΔ1.DepthLimit;
                }
                if (srcFlags.Has(jsonflags.Marshalers)) {
                    dst.Marshalers = srcΔ1.Marshalers;
                }
                if (srcFlags.Has(jsonflags.Unmarshalers)) {
                    dst.Unmarshalers = srcΔ1.Unmarshalers;
                }
            }
            break;
        }
        default: {
            var srcΔ1 = src;
            dst = JoinUnknownOption(dst, srcΔ1);
            break;
        }}
    }
}

partial struct Indent /*@string*/;

partial struct IndentPrefix /*@string*/;

partial struct ByteLimit /*num:int64*/;

partial struct DepthLimit /*num:nint*/;

internal static void JSONOptions⁔(/*this*/ Indent _Δp0, @internal.NotForPublicUse _Δp1) { }
internal static void JSONOptions⁔(/*this*/ IndentPrefix _Δp0, @internal.NotForPublicUse _Δp1) { }
internal static void JSONOptions⁔(/*this*/ ByteLimit _Δp0, @internal.NotForPublicUse _Δp1) { }
internal static void JSONOptions⁔(/*this*/ DepthLimit _Δp0, @internal.NotForPublicUse _Δp1) { }

} // end jsonopts_package
