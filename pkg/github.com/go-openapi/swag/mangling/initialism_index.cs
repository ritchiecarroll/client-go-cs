// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using sort = sort_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;
using ꓸꓸꓸstring = variadic<@string>;

partial class mangling_package {

public static slice<@string> DefaultInitialisms() {
    return [
        "ACL",
        "API",
        "ASCII",
        "CPU",
        "CSS",
        "DNS",
        "EOF",
        "GUID",
        "HTML",
        "HTTPS",
        "HTTP",
        "ID",
        "IP",
        "IPv4",
        "IPv6",
        "JSON",
        "LHS",
        "OAI",
        "QPS",
        "RAM",
        "RHS",
        "RPC",
        "SLA",
        "SMTP",
        "SQL",
        "SSH",
        "TCP",
        "TLS",
        "TTL",
        "UDP",
        "UI",
        "UID",
        "UUID",
        "URI",
        "URL",
        "UTF8",
        "VM",
        "XML",
        "XMPP",
        "XSRF",
        "XSS"
    ];
}

partial struct indexOfInitialisms {
    /*embed*/ internal initialismsCache initialismsCache;
    internal map<@string, EmptyStruct> index;
}

internal static ж<indexOfInitialisms> newIndexOfInitialisms() {
    return Ꮡ(new indexOfInitialisms(
        index: new map<@string, EmptyStruct>()
    ));
}

internal static ж<indexOfInitialisms> add⁔(/*this*/ ж<indexOfInitialisms> Ꮡm, params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp.sslice();
    ref var m = ref Ꮡm.DerefOrNull();

    foreach (var (_, word) in range(words)) {
        @string trimmed = strings.TrimSpace(word);

        var (firstRune, _) = utf8.DecodeRuneInString(trimmed);
        if (!unicode.IsLetter(firstRune)) {
            continue;
        }

        if (trimmed == strings.ToLower(trimmed)) {
            var evalᴛ1 = strings.ToUpper(trimmed);
            m.index[evalᴛ1] = new EmptyStruct();

            continue;
        }

        m.index[trimmed] = new EmptyStruct();
    }
    return Ꮡm;
}

internal static slice<@string> sorted⁔(/*this*/ ref indexOfInitialisms m) {
    var result = new slice<@string>(0, len(m.index));
    foreach (var (k, _) in m.index) {
        result = append(result, k);
    }
    sort.Sort(sort.Reverse((byInitialism)result));
    return result;
}

internal static void buildCache⁔(/*this*/ ж<indexOfInitialisms> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    var evalᴛ1 = m.sorted();
    Ꮡm.of(indexOfInitialisms.ᏑinitialismsCache).build(evalᴛ1, Ꮡm.pluralForm);
}

partial struct initialismsCache {
    internal slice<@string> initialisms;
    internal slice<slice<rune>> initialismsRunes;
    internal slice<slice<rune>> initialismsUpperCased;
    internal slice<pluralForm> initialismsPluralForm;
}

internal static void build⁔(/*this*/ ref initialismsCache c, slice<@string> @in, Func<@string, pluralForm> pluralfunc) {
    c.initialisms = @in;
    c.initialismsRunes = asRunes(c.initialisms);
    c.initialismsUpperCased = asUpperCased(c.initialisms);
    c.initialismsPluralForm = asPluralForms(c.initialisms, pluralfunc);
}

partial struct pluralForm /*num:uint8*/;

internal static pluralForm notPlural => /* iota */ 0;
internal static pluralForm invariantPlural => 1;
internal static pluralForm simplePlural => 2;

internal static @string String⁔(/*this*/ pluralForm f) {
    switch (f) {
    case var ᴛ when ᴛ == notPlural: {
        return "notPlural";
    }
    case var ᴛ when ᴛ == invariantPlural: {
        return "invariantPlural";
    }
    case var ᴛ when ᴛ == simplePlural: {
        return "simplePlural";
    }
    default: {
        return "<unknown>";
    }}

}

internal static pluralForm pluralForm⁔(/*this*/ ref indexOfInitialisms m, @string key) {
    if (m.index[key, ꟷ] is not (_, true)) {
        return notPlural;
    }

    if (strings.HasSuffix(strings.ToUpper(key), "S")) {
        return invariantPlural;
    }

    if (m.index[key + "s"u8, ꟷ] is (_, true)) {
        return invariantPlural;
    }

    if (m.index[key + "S"u8, ꟷ] is (_, true)) {
        return invariantPlural;
    }

    return simplePlural;
}

partial struct byInitialism /*[]@string*/;

internal static nint Len⁔(/*this*/ byInitialism s) {
    return len(s);
}
internal static void Swap⁔(/*this*/ byInitialism s, nint i, nint j) {
    (s[i], s[j]) = (s[j], s[i]);
}

internal static bool Less⁔(/*this*/ byInitialism s, nint i, nint j) {
    if (len(s[i]) != len(s[j])) {
        return len(s[i]) < len(s[j]);
    }

    return s[i] < s[j];
}

internal static slice<slice<rune>> asRunes(slice<@string> @in) {
    var @out = new slice<slice<rune>>(len(@in));
    foreach (var (i, initialism) in range(@in)) {
        @out[i] = slice<rune>(initialism);
    }

    return @out;
}

internal static slice<slice<rune>> asUpperCased(slice<@string> @in) {
    var @out = new slice<slice<rune>>(len(@in));

    foreach (var (i, initialism) in range(@in)) {
        @out[i] = slice<rune>(upper(trim(initialism)));
    }

    return @out;
}

internal static slice<pluralForm> asPluralForms(slice<@string> @in, Func<@string, pluralForm> pluralFunc) {
    var @out = new slice<pluralForm>(len(@in));
    foreach (var (i, initialism) in range(@in)) {
        @out[i] = pluralFunc(initialism);
    }

    return @out;
}

} // end mangling_package
