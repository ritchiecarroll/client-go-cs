// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using ꓸꓸꓸstring = variadic<@string>;

partial class mangling_package {

public delegate @string PrefixFunc(@string _);

public delegate (@string, bool) ReplaceFunc(rune r);

public delegate void Option(ж<options> _);

public partial struct options {
    internal slice<@string> commonInitialisms;
    internal PrefixFunc goNamePrefixFunc;
    internal ж<PrefixFunc> goNamePrefixFuncPtr;
    internal Func<rune, (@string, bool)> replaceFunc;
}

internal static PrefixFunc prefixFunc⁔(/*this*/ ref options o) {
    if (o.goNamePrefixFuncPtr != nil && o.goNamePrefixFuncPtr.ValueSlot != nil) {
        return o.goNamePrefixFuncPtr.ValueSlot;
    }

    return o.goNamePrefixFunc;
}

public static Option WithGoNamePrefixFunc(PrefixFunc fn) {
    return [GoFunc("WithGoNamePrefixFunc.func1")] (ж<options> o) => {
        o.goNamePrefixFunc = fn;
    };
}

public static Option WithGoNamePrefixFuncPtr(ж<PrefixFunc> ptr) {
    return [GoFunc("WithGoNamePrefixFuncPtr.func1")] (ж<options> o) => {
        o.goNamePrefixFuncPtr = ptr;
    };
}

public static Option WithInitialisms(params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp.slice();

    var wordsʗ1 = words;
    return [GoFunc("WithInitialisms.func1")] (ж<options> o) => {
        o.commonInitialisms = wordsʗ1;
    };
}

public static Option WithAdditionalInitialisms(params ꓸꓸꓸstring wordsʗp) {
    var words = wordsʗp.slice();

    var wordsʗ1 = words;
    return [GoFunc("WithAdditionalInitialisms.func1")] (ж<options> o) => {
        o.commonInitialisms = appendꓸꓸꓸ(o.commonInitialisms, wordsʗ1);
    };
}

public static Option WithReplaceFunc(ReplaceFunc fn) {
    return [GoFunc("WithReplaceFunc.func1")] (ж<options> o) => {
        o.replaceFunc = (fn is {} fnᴛ1 ? new Func<rune, (@string, bool)>(fnᴛ1) : null);
    };
}

internal static @string defaultPrefixFunc(@string _) {
    return "X";
}

internal static (@string, bool) defaultReplaceTable(rune r) {
    switch (r) {
    case '@': {
        return ("At ", true);
    }
    case '&': {
        return ("And ", true);
    }
    case '|': {
        return ("Pipe ", true);
    }
    case '$': {
        return ("Dollar ", true);
    }
    case '!': {
        return ("Bang ", true);
    }
    case '-': {
        return ("", true);
    }
    case '_': {
        return ("", true);
    }
    default: {
        return ("", false);
    }}

}

internal static options optionsWithDefaults(slice<Option> opts) {
    ref var o = ref heap<options>(new options(
        commonInitialisms: DefaultInitialisms(),
        goNamePrefixFunc: new PrefixFunc(defaultPrefixFunc),
        replaceFunc: defaultReplaceTable
    ), out var Ꮡo);

    foreach (var (_, apply) in range(opts)) {
        apply(Ꮡo);
    }

    return o;
}

} // end mangling_package
