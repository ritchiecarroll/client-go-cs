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

namespace go.k8s.io.apimachinery.pkg.api;

using strconv = strconv_package;

partial class resource_package {

partial struct suffix /*@string*/;

partial interface suffixer {
    (int32 @base, int32 exponent, Format fmt, bool ok) interpret(suffix _);
    (suffix s, bool ok) construct(int32 @base, int32 exponent, Format fmt);
    (slice<byte> s, bool ok) constructBytes(int32 @base, int32 exponent, Format fmt);
}

internal static suffixer quantitySuffixer;
internal static void initᴛquantitySuffixer() { quantitySuffixer = newSuffixer(); }

partial struct bePair {
    internal int32 @base, exponent;
}

partial struct listSuffixer {
    internal map<suffix, bePair> suffixToBE;
    internal map<bePair, suffix> beToSuffix;
    internal map<bePair, slice<byte>> beToSuffixBytes;
}

internal static void addSuffix⁔(/*this*/ ref listSuffixer ls, suffix s, bePair pair) {
    if (ls.suffixToBE == nil) {
        ls.suffixToBE = new map<suffix, bePair>{};
    }
    if (ls.beToSuffix == nil) {
        ls.beToSuffix = new map<bePair, suffix>{};
    }
    if (ls.beToSuffixBytes == nil) {
        ls.beToSuffixBytes = new map<bePair, slice<byte>>{};
    }
    ls.suffixToBE[s] = pair;
    ls.beToSuffix[pair] = s;
    ls.beToSuffixBytes[pair] = slice<byte>((@string)s);
}

internal static (int32 @base, int32 exponent, bool ok) lookup⁔(/*this*/ ref listSuffixer ls, suffix s) {
    bool ok = default;

    (var pair, ok) = ls.suffixToBE[s, ꟷ];
    if (!ok) {
        return (0, 0, false);
    }
    return (pair.@base, pair.exponent, true);
}

internal static (suffix s, bool ok) construct⁔(/*this*/ ref listSuffixer ls, int32 @base, int32 exponent) {
    suffix s = default;
    bool ok = default;

    (s, ok) = ls.beToSuffix[new bePair(@base, exponent), ꟷ];
    return (s, ok);
}

internal static (slice<byte> s, bool ok) constructBytes⁔(/*this*/ ref listSuffixer ls, int32 @base, int32 exponent) {
    slice<byte> s = default;
    bool ok = default;

    (s, ok) = ls.beToSuffixBytes[new bePair(@base, exponent), ꟷ];
    return (s, ok);
}

partial struct suffixHandler {
    internal listSuffixer decSuffixes;
    internal listSuffixer binSuffixes;
}

partial struct fastLookup {
    /*embed*/ internal ж<suffixHandler> suffixHandler;
}

internal static (int32 @base, int32 exponent, Format format, bool ok) interpret⁔(/*this*/ fastLookup l, suffix s) {
    switch (ᐧ) {
    case {} when s == (suffix)(""u8): {
        return (10, 0, DecimalSI, true);
    }
    case {} when s == (suffix)("n"u8): {
        return (10, -9, DecimalSI, true);
    }
    case {} when s == (suffix)("u"u8): {
        return (10, -6, DecimalSI, true);
    }
    case {} when s == (suffix)("m"u8): {
        return (10, -3, DecimalSI, true);
    }
    case {} when s == (suffix)("k"u8): {
        return (10, 3, DecimalSI, true);
    }
    case {} when s == (suffix)("M"u8): {
        return (10, 6, DecimalSI, true);
    }
    case {} when s == (suffix)("G"u8): {
        return (10, 9, DecimalSI, true);
    }}

    return l.suffixHandler.interpret(s);
}

internal static suffixer newSuffixer() {
    var sh = Ꮡ(new suffixHandler());

    sh.ᏑbinSuffixes.addSuffix((@string)"Ki", new bePair(2, 10));
    sh.ᏑbinSuffixes.addSuffix((@string)"Mi", new bePair(2, 20));
    sh.ᏑbinSuffixes.addSuffix((@string)"Gi", new bePair(2, 30));
    sh.ᏑbinSuffixes.addSuffix((@string)"Ti", new bePair(2, 40));
    sh.ᏑbinSuffixes.addSuffix((@string)"Pi", new bePair(2, 50));
    sh.ᏑbinSuffixes.addSuffix((@string)"Ei", new bePair(2, 60));
    sh.ᏑdecSuffixes.addSuffix(""u8, new bePair(2, 0));

    sh.ᏑdecSuffixes.addSuffix((@string)"n", new bePair(10, -9));
    sh.ᏑdecSuffixes.addSuffix((@string)"u", new bePair(10, -6));
    sh.ᏑdecSuffixes.addSuffix((@string)"m", new bePair(10, -3));
    sh.ᏑdecSuffixes.addSuffix(""u8, new bePair(10, 0));
    sh.ᏑdecSuffixes.addSuffix((@string)"k", new bePair(10, 3));
    sh.ᏑdecSuffixes.addSuffix((@string)"M", new bePair(10, 6));
    sh.ᏑdecSuffixes.addSuffix((@string)"G", new bePair(10, 9));
    sh.ᏑdecSuffixes.addSuffix((@string)"T", new bePair(10, 12));
    sh.ᏑdecSuffixes.addSuffix((@string)"P", new bePair(10, 15));
    sh.ᏑdecSuffixes.addSuffix((@string)"E", new bePair(10, 18));

    return new fastLookup(sh);
}

internal static (suffix s, bool ok) construct⁔(/*this*/ ref suffixHandler sh, int32 @base, int32 exponent, Format fmt) {
    switch (ᐧ) {
    case {} when fmt == DecimalSI: {
        return sh.decSuffixes.construct(@base, exponent);
    }
    case {} when fmt == BinarySI: {
        return sh.binSuffixes.construct(@base, exponent);
    }
    case {} when fmt == DecimalExponent: {
        if (@base != 10) {
            return ((@string)"", false);
        }
        if (exponent == 0) {
            return ((@string)"", true);
        }
        return ((suffix)("e"u8 + strconv.FormatInt((int64)exponent, 10)), true);
    }}

    return ((@string)"", false);
}

internal static (slice<byte> s, bool ok) constructBytes⁔(/*this*/ ref suffixHandler sh, int32 @base, int32 exponent, Format format) {
    switch (ᐧ) {
    case {} when format == DecimalSI: {
        return sh.decSuffixes.constructBytes(@base, exponent);
    }
    case {} when format == BinarySI: {
        return sh.binSuffixes.constructBytes(@base, exponent);
    }
    case {} when format == DecimalExponent: {
        if (@base != 10) {
            return (default, false);
        }
        if (exponent == 0) {
            return (default, true);
        }
        var result = new slice<byte>(8);
        result[0] = (byte)'e';
        var number = strconv.AppendInt(result[1..1], (int64)exponent, 10);
        if (Ꮡelem(result, 1) == Ꮡelem(number, 0)) {
            return (result.slice(0, 1 + len(number)), true);
        }
        result = appendꓸꓸꓸ(result[..1], number);
        return (result, true);
    }}

    return (default, false);
}

internal static (int32 @base, int32 exponent, Format fmt, bool ok) interpret⁔(/*this*/ ref suffixHandler sh, suffix suffix) {
    {
        var (b, e, okΔ1) = sh.decSuffixes.lookup(suffix); if (okΔ1) {
            return (b, e, DecimalSI, true);
        }
    }
    {
        var (b, e, okΔ2) = sh.binSuffixes.lookup(suffix); if (okΔ2) {
            return (b, e, BinarySI, true);
        }
    }

    if (len(suffix) > 1 && (suffix[0] == 'E' || suffix[0] == 'e')) {
        var (parsed, err) = strconv.ParseInt((@string)(suffix[1..]), 10, 64);
        if (err != nil) {
            return (0, 0, DecimalExponent, false);
        }
        return (10, (int32)parsed, DecimalExponent, true);
    }

    return (0, 0, DecimalExponent, false);
}

} // end resource_package
