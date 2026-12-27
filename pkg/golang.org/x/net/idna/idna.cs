// Copyright 2016 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using fmt = fmt_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using bidirule = go.golang.org.x.text.secure.bidirule_package;
using bidi = go.golang.org.x.text.unicode.bidi_package;
using norm = go.golang.org.x.text.unicode.norm_package;
using go.golang.org.x.text.secure;
using go.golang.org.x.text.unicode;
using go.unicode;
using ꓸꓸꓸOption = variadic<idna_package.Option>;

partial class idna_package {

internal const bool unicode16 = /* unicode.Version >= "16.0.0" */ false;

public static (@string, error) ToASCII(@string s) {
    return Punycode.process(s, true);
}

public static (@string, error) ToUnicode(@string s) {
    return Punycode.process(s, false);
}

public delegate void Option(ж<options> _);

public static Option Transitional(bool transitional) {
    return [GoFunc("Transitional.func1")] (ж<options> o) => {
        o.transitional = transitional;
    };
}

public static Option VerifyDNSLength(bool verify) {
    return [GoFunc("VerifyDNSLength.func1")] (ж<options> o) => {
        o.verifyDNSLength = verify;
    };
}

public static Option RemoveLeadingDots(bool remove) {
    return [GoFunc("RemoveLeadingDots.func1")] (ж<options> o) => {
        o.removeLeadingDots = remove;
    };
}

public static Option ValidateLabels(bool enable) {
    return [GoFunc("ValidateLabels.func1")] (ж<options> o) => {
        if (o.mapping == nil && enable) {
            o.mapping = normalize;
        }
        o.trie = trie;
        o.checkJoiners = enable;
        o.checkHyphens = enable;
        if (enable) {
            o.fromPuny = validateFromPunycode;
        } else {
            o.fromPuny = default;
        }
    };
}

internal static bool validateLabels⁔(/*this*/ ref Profile p) {
    return p.fromPuny != nil;
}

public static Option CheckHyphens(bool enable) {
    return [GoFunc("CheckHyphens.func1")] (ж<options> o) => {
        o.checkHyphens = enable;
    };
}

public static Option CheckJoiners(bool enable) {
    return [GoFunc("CheckJoiners.func1")] (ж<options> o) => {
        o.trie = trie;
        o.checkJoiners = enable;
    };
}

public static Option StrictDomainName(bool use) {
    return [GoFunc("StrictDomainName.func1")] (ж<options> o) => {
        o.useSTD3Rules = use;
    };
}

public static Option BidiRule() {
    return [GoFunc("BidiRule.func1")] (ж<options> o) => {
        o.bidirule = bidirule.ValidString;
    };
}

public static Option ValidateForRegistration() {
    return [GoFunc("ValidateForRegistration.func1")] (ж<options> o) => {
        o.mapping = validateRegistration;
        StrictDomainName(true)(o);
        ValidateLabels(true)(o);
        VerifyDNSLength(true)(o);
        BidiRule()(o);
    };
}

public static Option MapForLookup() {
    return [GoFunc("MapForLookup.func1")] (ж<options> o) => {
        o.mapping = validateAndMap;
        StrictDomainName(true)(o);
        ValidateLabels(true)(o);
    };
}

public partial struct options {
    internal bool transitional;
    internal bool useSTD3Rules;
    internal bool checkHyphens;
    internal bool checkJoiners;
    internal bool verifyDNSLength;
    internal bool removeLeadingDots;
    internal ж<idnaTrie> trie;
    internal Func<ж<Profile>, @string, error> fromPuny;
    internal Func<ж<Profile>, @string, (@string mapped, bool isBidi, error err)> mapping;
    internal Func<@string, bool> bidirule;
}

partial struct Profile {
    /*embed*/ internal options options;
}

internal static void apply(ж<options> o, slice<Option> opts) {
    foreach (var (_, f) in range(opts)) {
        f(o);
    }
}

public static ж<Profile> New(params ꓸꓸꓸOption oʗp) {
    var o = oʗp.slice();

    var p = Ꮡ(new Profile());
    apply(p.Ꮡoptions, o);
    return p;
}

internal static (@string, error) ToASCII⁔(/*this*/ ж<Profile> Ꮡp, @string s) {
    return Ꮡp.process(s, true);
}

internal static (@string, error) ToUnicode⁔(/*this*/ ref Profile p, @string s) {
    ref var pp = ref heap<Profile>(p, out var Ꮡpp);
    pp.transitional = false;
    return Ꮡpp.process(s, false);
}

internal static @string String⁔(/*this*/ ref Profile p) {
    @string s = "";
    if (p.transitional) {
        s = "Transitional";
    } else {
        s = "NonTransitional";
    }
    if (p.useSTD3Rules) {
        s += ":UseSTD3Rules"u8;
    }
    if (p.checkHyphens) {
        s += ":CheckHyphens"u8;
    }
    if (p.checkJoiners) {
        s += ":CheckJoiners"u8;
    }
    if (p.verifyDNSLength) {
        s += ":VerifyDNSLength"u8;
    }
    return s;
}

internal const bool transitionalLookup = false;

public static ж<Profile> Punycode;
internal static void initᴛPunycode() { Punycode = punycode; }
[GoLazy] partial class lazyᴛLookup { public static ж<Profile> Lookup = lookup; }
[GoLazy] partial class lazyᴛDisplay { public static ж<Profile> Display = display; }
[GoLazy] partial class lazyᴛRegistration { public static ж<Profile> Registration = registration; }
internal static ж<Profile> punycode = Ꮡ(new Profile());
[GoLazy] partial class lazyᴛlookup { internal static ж<Profile> lookup = Ꮡ(new Profile(new options(
    transitional: transitionalLookup,
    useSTD3Rules: true,
    checkHyphens: true,
    checkJoiners: true,
    trie: trie,
    fromPuny: validateFromPunycode,
    mapping: validateAndMap,
    bidirule: bidirule.ValidString
)
)); }
[GoLazy] partial class lazyᴛdisplay { internal static ж<Profile> display = Ꮡ(new Profile(new options(
    useSTD3Rules: true,
    checkHyphens: true,
    checkJoiners: true,
    trie: trie,
    fromPuny: validateFromPunycode,
    mapping: validateAndMap,
    bidirule: bidirule.ValidString
)
)); }
[GoLazy] partial class lazyᴛregistration { internal static ж<Profile> registration = Ꮡ(new Profile(new options(
    useSTD3Rules: true,
    verifyDNSLength: true,
    checkHyphens: true,
    checkJoiners: true,
    trie: trie,
    fromPuny: validateFromPunycode,
    mapping: validateRegistration,
    bidirule: bidirule.ValidString
)
)); }

partial struct labelError {
    internal @string label, code_;
}

internal static @string code⁔(/*this*/ labelError e) { return e.code_; }
internal static @string Error⁔(/*this*/ labelError e) {
    return fmt.Sprintf("idna: invalid label %q"u8, e.label);
}

partial struct runeError {
    internal rune r;
    internal @string code_;
}

internal static @string code⁔(/*this*/ runeError e) { return e.code_; }
internal static @string Error⁔(/*this*/ runeError e) {
    return fmt.Sprintf("idna: disallowed rune %U"u8, e.r);
}

internal static @string code16(@string old, @string @new) {
    if (unicode16) {
        return @new;
    }
    return old;
}

internal static (@string, error) process⁔(/*this*/ ж<Profile> Ꮡp, @string s, bool toASCII) {
    ref var p = ref Ꮡp.DerefOrNull();

    error err = default;
    bool isBidi = default;
    if (p.mapping != nil) {
        (s, isBidi, err) = p.mapping(Ꮡp, s);
    }
    if (p.removeLeadingDots) {
        for (; len(s) > 0 && s[0] == '.'; s = s[1..]) {
        }
    }
    @string labelCode = "X4_2";
    if (!unicode16 || toASCII) {
        labelCode = "A4";
    }
    if (err == nil && p.verifyDNSLength && s == ""u8) {
        err = new labelError(s, labelCode);
    }
    var labels = new labelIter(orig: s);
    for (; !labels.done(); labels.next()) {
        @string label = labels.label();
        if (label == ""u8) {
            if (err == nil && p.verifyDNSLength) {
                err = new labelError(s, labelCode);
            }
            continue;
        }
        if (strings.HasPrefix(label, acePrefix)) {
            @string enc = label[(int)(len(acePrefix))..];
            var (u, err2) = decode(enc);
            if (err2 != nil) {
                if (err == nil) {
                    err = err2;
                }
                continue;
            }
            if (err == nil && len(u) > 0 && isASCII(u)) {
                err = punyError(enc);
            }
            isBidi = isBidi || bidirule.DirectionString(u) != bidi.LeftToRight;
            labels.set(u);
            if (err == nil && p.fromPuny != nil) {
                err = p.fromPuny(Ꮡp, u);
            }
            if (err == nil) {
                err = p.validateLabel(u, labelCode);
            }
        } else if (err == nil) {
            err = p.validateLabel(label, labelCode);
        }
    }
    if (isBidi && p.bidirule != nil && err == nil) {
        for (labels.reset(); !labels.done(); labels.next()) {
            if (!p.bidirule(labels.label())) {
                err = new labelError(s, "B");
                break;
            }
        }
    }
    if (toASCII) {
        for (labels.reset(); !labels.done(); labels.next()) {
            @string label = labels.label();
            if (!ascii(label)) {
                var (a, err2) = encode(acePrefix, label);
                if (err == nil) {
                    err = err2;
                }
                label = a;
                labels.set(a);
            }
            nint n = len(label);
            if (p.verifyDNSLength && err == nil && (n == 0 || n > 63)) {
                err = new labelError(label, labelCode);
            }
        }
    }
    s = labels.result();
    if (toASCII && p.verifyDNSLength && err == nil) {
        if (unicode16 && strings.HasSuffix(s, ".")) {
            err = new labelError(s, labelCode);
        }
        nint n = len(s);
        if (n > 0 && s[n - 1] == '.') {
            n--;
        }
        if (len(s) < 1 || n > 253) {
            err = new labelError(s, labelCode);
        }
    }
    return (s, err);
}

internal static bool isASCII(@string s) {
    foreach (var (_, c) in range(slice<byte>(s))) {
        if (c >= 0x80) {
            return false;
        }
    }
    return true;
}

internal static (@string mapped, bool isBidi, error err) normalize(ж<Profile> p, @string s) {
    @string mapped = default;
    bool isBidi = default;

    mapped = norm.NFC.String(s);
    isBidi = bidirule.DirectionString(mapped) == bidi.RightToLeft;
    return (mapped, isBidi, default);
}

internal static (@string idem, bool bidi, error err) validateRegistration(ж<Profile> Ꮡp, @string s) {
    bool bidi = default;
    ref var p = ref Ꮡp.DerefOrNull();

    if (!norm.NFC.IsNormalString(s)) {
        return (s, false, new labelError(s, "V1"));
    }
    for (nint i = 0; i < len(s); ) {
        var (v, sz) = trie.lookupString(s.slice(i));
        if (sz == 0) {
            return (s, bidi, new runeError(utf8.RuneError, "P1"));
        }
        bidi = bidi || ((info)v).isBidi(s.slice(i));
        switch (p.simplify(((info)v).category())) {
        case var ᴛ when ᴛ == valid || ᴛ == deviation: {
            if (sz == 1 && p.useSTD3Rules && !allowedSTD3((rune)s[i])) {
                return (s, bidi, new runeError((rune)s[i], "P1"));
            }
            break;
        }
        case var ᴛ when ᴛ == disallowed || ᴛ == mapped || ᴛ == unknown || ᴛ == ignored: {
            var (r, _) = utf8.DecodeRuneInString(s.slice(i));
            return (s, bidi, new runeError(r, "P1"));
        }}

        i += sz;
    }
    return (s, bidi, default);
}

internal static bool isBidi⁔(/*this*/ info c, @string s) {
    if (!c.isMapped()) {
        return (info)(c & (uint16)attributesMask) == rtl;
    }
    var (p, _) = bidi.LookupString(s);
    switch (p.Class()) {
    case var ᴛ when ᴛ == bidi.R || ᴛ == bidi.AL || ᴛ == bidi.AN: {
        return true;
    }}

    return false;
}

internal static (@string vm, bool bidi, error err) validateAndMap(ж<Profile> Ꮡp, @string s) {
    bool bidi = default;
    error err = default;
    ref var p = ref Ꮡp.DerefOrNull();

    slice<byte> b = default;
    nint k = default;
    info combinedInfoBits = default;
    for (nint i = 0; i < len(s); ) {
        var (v, sz) = trie.lookupString(s.slice(i));
        if (sz == 0) {
            b = append(b, s.slice(k, i).ꓸꓸꓸ);
            b = append(b, ((@string)"\ufffd").ꓸꓸꓸ);
            k = len(s);
            if (err == nil) {
                err = new runeError(utf8.RuneError, "P1");
            }
            break;
        }
        combinedInfoBits |= (info)(((info)v));
        bidi = bidi || ((info)v).isBidi(s.slice(i));
        nint start = i;
        i += sz;
        var exprᴛ1 = p.simplify(((info)v).category());
        var matchᴛ1 = false;
        if (exprᴛ1 == valid) { matchᴛ1 = true;
            continue;
        }
        else if (exprᴛ1 == disallowed) { matchᴛ1 = true;
            if (!unicode16 && err == nil) {
                var (r, _) = utf8.DecodeRuneInString(s.slice(start));
                err = new runeError(r, "P1");
            }
            continue;
        }
        else if (exprᴛ1 == deviation) { matchᴛ1 = true;
            do {
                if (unicode16 && !p.transitional) {
                    break;
                }
                fallthrough = true;
            } while (false);
        }
        if (fallthrough || !matchᴛ1 && exprᴛ1 == mapped) { matchᴛ1 = true;
            b = append(b, s.slice(k, start).ꓸꓸꓸ);
            if (unicode16 && p.transitional && s.slice(start, start + sz) == "ẞ") {
                b = append(b, ((@string)"ss").ꓸꓸꓸ);
            } else {
                b = ((info)v).appendMapping(b, s.slice(start, i));
            }
        }
        else if (exprᴛ1 == ignored) {
            b = append(b, s.slice(k, start).ꓸꓸꓸ);
        }
        else if (exprᴛ1 == unknown) { matchᴛ1 = true;
            b = append(b, s.slice(k, start).ꓸꓸꓸ);
            b = append(b, ((@string)"\ufffd").ꓸꓸꓸ);
        }

        k = i;
    }
    if (k == 0) {
        if ((info)(combinedInfoBits & (uint16)mayNeedNorm) != 0) {
            s = norm.NFC.String(s);
        }
    } else {
        b = append(b, s.slice(k).ꓸꓸꓸ);
        if (norm.NFC.QuickSpan(b) != len(b)) {
            b = norm.NFC.Bytes(b);
        }
        s = (@string)b;
    }
    return (s, bidi, err);
}

partial struct labelIter {
    internal @string orig;
    internal slice<@string> Δslice;
    internal nint curStart;
    internal nint curEnd;
    internal nint i;
}

internal static void reset⁔(/*this*/ ref labelIter l) {
    l.curStart = 0;
    l.curEnd = 0;
    l.i = 0;
}

internal static bool done⁔(/*this*/ ref labelIter l) {
    return l.curStart >= len(l.orig);
}

internal static @string result⁔(/*this*/ ref labelIter l) {
    if (l.Δslice != nil) {
        return strings.Join(l.Δslice, ".");
    }
    return l.orig;
}

internal static @string label⁔(/*this*/ ref labelIter l) {
    if (l.Δslice != nil) {
        return l.Δslice[l.i];
    }
    nint p = strings.IndexByte(l.orig.slice(l.curStart), (byte)'.');
    l.curEnd = l.curStart + p;
    if (p == -1) {
        l.curEnd = len(l.orig);
    }
    return l.orig.slice(l.curStart, l.curEnd);
}

internal static void next⁔(/*this*/ ref labelIter l) {
    l.i++;
    if (l.Δslice != nil) {
        if (l.i >= len(l.Δslice) || l.i == len(l.Δslice) - 1 && l.Δslice[l.i] == "") {
            l.curStart = len(l.orig);
        }
    } else {
        l.curStart = l.curEnd + 1;
        if (l.curStart == len(l.orig) - 1 && l.orig[l.curStart] == '.') {
            l.curStart = len(l.orig);
        }
    }
}

internal static void set⁔(/*this*/ ref labelIter l, @string s) {
    if (l.Δslice == nil) {
        l.Δslice = strings.Split(l.orig, ".");
    }
    l.Δslice[l.i] = s;
}

internal static readonly @string acePrefix = "xn--"u8;

internal static category simplify⁔(/*this*/ ref Profile p, category cat) {
    switch (cat) {
    case var ᴛ when ᴛ == disallowedSTD3Mapped: {
        if (p.useSTD3Rules) {
            cat = disallowed;
        } else {
            cat = mapped;
        }
        break;
    }
    case var ᴛ when ᴛ == disallowedSTD3Valid: {
        if (p.useSTD3Rules) {
            cat = disallowed;
        } else {
            cat = valid;
        }
        break;
    }
    case var ᴛ when ᴛ == deviation: {
        if (!p.transitional) {
            cat = valid;
        }
        break;
    }
    case var ᴛ when ᴛ == validNV8 || ᴛ == validXV8: {
        cat = valid;
        break;
    }}

    return cat;
}

internal static error validateFromPunycode(ж<Profile> Ꮡp, @string s) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (!norm.NFC.IsNormalString(s)) {
        return new labelError(s, "V1");
    }
    for (nint i = 0; i < len(s); ) {
        var (v, sz) = trie.lookupString(s.slice(i));
        if (sz == 0) {
            return new runeError(utf8.RuneError, "P1");
        }
        var cat = ((info)v).category();
        var c = p.simplify(cat); if (c != valid && c != deviation) {
            return new labelError(s, code16("V6", "V7"));
        }
        i += sz;
    }
    return default;
}

internal static readonly @string zwnj = "\u200c"u8;
internal static readonly @string zwj = "\u200d"u8;

partial struct joinState /*num:int8*/;

internal static joinState stateStart => /* iota */ 0;
internal static joinState stateVirama => 1;
internal static joinState stateBefore => 2;
internal static joinState stateBeforeVirama => 3;
internal static joinState stateAfter => 4;
internal static joinState stateFAIL => 5;

[GoLazy] partial class lazyᴛjoinStates { internal static slice<array<joinState>> joinStates = GoReflect.WithElemDims(new golib.SparseArray<array<joinState>>{
    [stateStart] = new golib.SparseArray<joinState>{
        [joiningL] = stateBefore,
        [joiningD] = stateBefore,
        [joinZWNJ] = stateFAIL,
        [joinZWJ] = stateFAIL,
        [joinVirama] = stateVirama}.array(8),
    [stateVirama] = new golib.SparseArray<joinState>{
        [joiningL] = stateBefore,
        [joiningD] = stateBefore}.array(8),
    [stateBefore] = new golib.SparseArray<joinState>{
        [joiningL] = stateBefore,
        [joiningD] = stateBefore,
        [joiningT] = stateBefore,
        [joinZWNJ] = stateAfter,
        [joinZWJ] = stateFAIL,
        [joinVirama] = stateBeforeVirama}.array(8),
    [stateBeforeVirama] = new golib.SparseArray<joinState>{
        [joiningL] = stateBefore,
        [joiningD] = stateBefore,
        [joiningT] = stateBefore}.array(8),
    [stateAfter] = new golib.SparseArray<joinState>{
        [joiningL] = stateFAIL,
        [joiningD] = stateBefore,
        [joiningT] = stateAfter,
        [joiningR] = stateStart,
        [joinZWNJ] = stateFAIL,
        [joinZWJ] = stateFAIL,
        [joinVirama] = stateAfter}.array(8),
    [stateFAIL] = new golib.SparseArray<joinState>{
        [0] = stateFAIL,
        [joiningL] = stateFAIL,
        [joiningD] = stateFAIL,
        [joiningT] = stateFAIL,
        [joiningR] = stateFAIL,
        [joinZWNJ] = stateFAIL,
        [joinZWJ] = stateFAIL,
        [joinVirama] = stateFAIL}.array(8)
}.slice(), 8); }

internal static bool allowedSTD3(rune r) {
    return r >= 0x80 || 'a' <= r && r <= 'z' || '0' <= r && r <= '9' || r == '-' || r == '.';
}

internal static error /*err*/ validateLabel⁔(/*this*/ ref Profile p, @string s, @string labelCode) {
    if (s == ""u8) {
        if (p.verifyDNSLength) {
            return new labelError(s, labelCode);
        }
        return default;
    }
    if (p.checkHyphens) {
        if (len(s) > 4 && s[2] == '-' && s[3] == '-') {
            return new labelError(s, "V2");
        }
        if (s[0] == '-' || s[len(s) - 1] == '-') {
            return new labelError(s, "V3");
        }
    }

    if (unicode16 && p.validateLabels()) {
        for (nint i = 0; i < len(s); ) {
            var (vΔ1, szΔ1) = idna_package.trie.lookupString(s.slice(i));
            if (szΔ1 == 0) {
                return new runeError(utf8.RuneError, "P1");
            }
            var cat = ((info)vΔ1).category();
            var c = p.simplify(cat); if (c != valid && (!p.transitional || c != deviation)) {
                return new labelError(s, "V7");
            }
            if (szΔ1 == 1 && p.useSTD3Rules && !allowedSTD3((rune)s[i])) {
                return new runeError((rune)s[i], "U1");
            }
            i += szΔ1;
        }
    }

    if (!p.checkJoiners) {
        return default;
    }
    var trieΔ1 = p.trie;
    var (v, sz) = trieΔ1.lookupString(s);
    var x = (info)v;
    if (x.isModifier()) {
        return new labelError(s, code16("V5", "V6"));
    }
    if (strings.Index(s, zwj) == -1 && strings.Index(s, zwnj) == -1) {
        return default;
    }
    var st = stateStart;
    for (nint i = 0; ; ) {
        var jt = x.joinType();
        if (s.slice(i, i + sz) == zwj) {
            jt = joinZWJ;
        } else if (s.slice(i, i + sz) == zwnj) {
            jt = joinZWNJ;
        }
        st = joinStates[st][jt];
        if (x.isViramaModifier()) {
            st = joinStates[st][joinVirama];
        }
        i += sz; if (i == len(s)) {
            break;
        }
        (v, sz) = trieΔ1.lookupString(s.slice(i));
        x = (info)v;
    }
    if (st == stateFAIL || st == stateAfter) {
        return new labelError(s, "C");
    }

    return default;
}

internal static bool ascii(@string s) {
    for (nint i = 0; i < len(s); i++) {
        if (s[i] >= utf8.RuneSelf) {
            return false;
        }
    }
    return true;
}

internal static slice<byte> appendMapping⁔(/*this*/ info c, slice<byte> b, @string s) {
    nint index = (nint)(c >> (int)(indexShift));
    if ((info)(c & (uint16)xorBit) == 0) {
        nint p = index;
        return append(b, mappings.slice(mappingIndex[p], mappingIndex[p + 1]).ꓸꓸꓸ);
    }
    b = append(b, s.ꓸꓸꓸ);
    if ((info)(c & (uint16)inlineXOR) == inlineXOR) {
        b[len(b) - 1] ^= (byte)((byte)index);
    } else {
        for (nint p = len(b) - (nint)xorData[index]; p < len(b); p++) {
            index++;
            b[p] ^= (byte)(xorData[index]);
        }
    }
    return b;
}

} // end idna_package
