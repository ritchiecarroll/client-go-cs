// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using strings = strings_package;
using unicode = unicode_package;
using bytes = bytes_package;
using ꓸꓸꓸOption = variadic<mangling_package.Option>;
using ꓸꓸꓸstring = variadic<@string>;

partial class mangling_package {

partial struct NameMangler {
    /*embed*/ internal options options;
    internal ж<indexOfInitialisms> index;
    internal splitter splitter;
    internal splitter splitterWithPostSplit;
    internal EmptyStruct _;
}

public static NameMangler NewNameMangler(params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    ref var m = ref heap<NameMangler>(new NameMangler(
        options: optionsWithDefaults(opts),
        index: newIndexOfInitialisms()
    ), out var Ꮡm);
    m.addInitialisms(m.commonInitialisms.ꓸꓸꓸ);

    m.splitter = newSplitter(
        withInitialismsCache(m.index.ᏑinitialismsCache),
        ((withReplaceFunc((m.replaceFunc is {} fnᴛ1 ? new ReplaceFunc(fnᴛ1) : null))) is {} fnᴛ2 ? new splitterOption(fnᴛ2) : null));

    m.splitterWithPostSplit = newSplitter(
        withInitialismsCache(m.index.ᏑinitialismsCache),
        ((withReplaceFunc((m.replaceFunc is {} fnᴛ3 ? new ReplaceFunc(fnᴛ3) : null))) is {} fnᴛ4 ? new splitterOption(fnᴛ4) : null),
        new splitterOption(withPostSplitInitialismCheck));

    return m;
}

internal static void AddInitialisms⁔(/*this*/ ref NameMangler m, params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp;

    m.addInitialisms(words.ꓸꓸꓸ);
}

internal static slice<@string> Initialisms⁔(/*this*/ ref NameMangler m) {
    return m.index.initialisms;
}

internal static @string Camelize⁔(/*this*/ NameMangler m, @string word) { GoFrame ᒐ = default; try {
    var ru = slice<rune>(word);

    switch (len(ru)) {
    case 0: {
        return "";
    }
    case 1: {
        return (@string)unicode.ToUpper(ru[0]);
    }
    default: {
        var camelized = poolOfBuffers.BorrowBuffer(len(word));
        camelized.Grow(len(word));
        var camelizedʗ1 = camelized;
        defer([GoFunc("NameMangler.Camelize.func1")] () => {
            poolOfBuffers.RedeemBuffer(camelizedʗ1);
        }, ref ᒐ);

        camelized.WriteRune(unicode.ToUpper(ru[0]));
        foreach (var (_, ruΔ2) in range(ru[1..])) {
            camelized.WriteRune(unicode.ToLower(ruΔ2));
        }

        return camelized.String();
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string ToFileName⁔(/*this*/ NameMangler m, @string name) {
    var inptr = m.split(name);
    var @in = inptr.ValueSlot;
    var @out = new slice<@string>(0, len(@in));

    foreach (var (_, w) in range(@in)) {
        @out = append(@out, lower(w));
    }
    poolOfStrings.RedeemStrings(inptr);

    return strings.Join(@out, "_");
}

internal static @string ToCommandName⁔(/*this*/ NameMangler m, @string name) {
    var inptr = m.split(name);
    var @in = inptr.ValueSlot;
    var @out = new slice<@string>(0, len(@in));

    foreach (var (_, w) in range(@in)) {
        @out = append(@out, lower(w));
    }
    poolOfStrings.RedeemStrings(inptr);

    return strings.Join(@out, "-");
}

internal static @string ToHumanNameLower⁔(/*this*/ NameMangler m, @string name) {
    var s = m.splitterWithPostSplit;
    var @in = s.split(name);
    var @out = new slice<@string>(0, len(@in.ValueSlot));

    foreach (var (_, w) in range(@in.ValueSlot)) {
        if (!w.IsInitialism()) {
            @out = append(@out, lower(w.GetOriginal()));
        } else {
            @out = append(@out, trim(w.GetOriginal()));
        }
    }

    poolOfLexems.RedeemLexems(@in);

    return strings.Join(@out, " ");
}

internal static @string ToHumanNameTitle⁔(/*this*/ NameMangler m, @string name) {
    var s = m.splitterWithPostSplit;
    var @in = s.split(name);

    var @out = new slice<@string>(0, len(@in.ValueSlot));
    foreach (var (_, w) in range(@in.ValueSlot)) {
        @string original = trim(w.GetOriginal());
        if (!w.IsInitialism()) {
            @out = append(@out, m.Camelize(original));
        } else {
            @out = append(@out, original);
        }
    }
    poolOfLexems.RedeemLexems(@in);

    return strings.Join(@out, " ");
}

internal static @string ToJSONName⁔(/*this*/ NameMangler m, @string name) {
    var inptr = m.split(name);
    var @in = inptr.ValueSlot;
    var @out = new slice<@string>(0, len(@in));

    foreach (var (i, w) in range(@in)) {
        if (i == 0) {
            @out = append(@out, lower(w));
            continue;
        }
        @out = append(@out, m.Camelize(trim(w)));
    }

    poolOfStrings.RedeemStrings(inptr);

    return strings.Join(@out, "");
}

internal static @string ToVarName⁔(/*this*/ NameMangler m, @string name) {
    return m.goIdentifier(name, false);
}

internal static @string ToGoName⁔(/*this*/ NameMangler m, @string name) {
    return m.goIdentifier(name, true);
}

internal static @string goIdentifier⁔(/*this*/ NameMangler m, @string name, bool exported) { GoFrame ᒐ = default; try {
    var s = m.splitterWithPostSplit;
    var lexems = s.split(name);
    var lexemsʗ1 = lexems;
    defer([GoFunc("NameMangler.goIdentifier.func1")] () => {
        poolOfLexems.RedeemLexems(lexemsʗ1);
    }, ref ᒐ);
    var lexemes = lexems.ValueSlot;

    if (len(lexemes) == 0) {
        return "";
    }

    var result = poolOfBuffers.BorrowBuffer(len(name));
    var resultʗ1 = result;
    defer([GoFunc("NameMangler.goIdentifier.func2")] () => {
        poolOfBuffers.RedeemBuffer(resultʗ1);
    }, ref ᒐ);

    var firstPart = lexemes[0];
    if (!exported) {
        var ok = firstPart.WriteLower(result, true); if (!ok) {
            result.WriteString(strings.ToLower(m.options.prefixFunc()(name)));
            result.WriteString(lexemes[0].GetOriginal());
        }
    } else {
        var ok = firstPart.WriteTitleized(result, true); if (!ok) {
            result.WriteString(m.options.prefixFunc()(name));
            result.WriteString(lexemes[0].GetOriginal());
        }
    }

    foreach (var (_, lexem) in range(lexemes[1..])) {
        var ok = lexem.WriteTitleized(result, false); if (!ok) {
            result.WriteString(lexem.GetOriginal());
        }
    }

    return result.String();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void addInitialisms⁔(/*this*/ ref NameMangler m, params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp;

    m.index.add(words.ꓸꓸꓸ);
    m.index.buildCache();
}

internal static ж<slice<@string>> split⁔(/*this*/ NameMangler m, @string str) {
    var s = m.splitter;
    var lexems = s.split(str);
    var result = poolOfStrings.BorrowStrings();

    foreach (var (_, lexem) in range(lexems.ValueSlot)) {
        var evalᴛ1 = lexem.GetOriginal();
        result.ValueSlot = append(result.ValueSlot, evalᴛ1);
    }
    poolOfLexems.RedeemLexems(lexems);

    return result;
}

} // end mangling_package
