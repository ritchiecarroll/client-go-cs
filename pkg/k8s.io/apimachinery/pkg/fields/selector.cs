/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using bytes = bytes_package;
using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;
using selection = go.k8s.io.apimachinery.pkg.selection_package;
using go.k8s.io.apimachinery.pkg;
using ꓸꓸꓸSelector = variadic<fields_package.Selector>;

partial class fields_package {

partial interface Selector :
    fmt.Stringer
{
    bool Matches(Fields _);
    bool Empty();
    (@string value, bool found) RequiresExactMatch(@string field);
    (Selector, error) Transform(TransformFunc fn);
    Requirements Requirements();
    Selector DeepCopySelector();
}

partial struct nothingSelector {
}

internal static bool Matches⁔(/*this*/ nothingSelector n, Fields _) { return false; }
internal static bool Empty⁔(/*this*/ nothingSelector n) { return false; }
internal static @string String⁔(/*this*/ nothingSelector n) { return ""; }
internal static Requirements Requirements⁔(/*this*/ nothingSelector n) { return default; }
internal static Selector DeepCopySelector⁔(/*this*/ nothingSelector n) { return n; }
internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ nothingSelector n, @string field) {
    return ("", false);
}
internal static (Selector, error) Transform⁔(/*this*/ nothingSelector n, TransformFunc fn) { return (n, default); }

public static Selector Nothing() {
    return new nothingSelector();
}

public static Selector Everything() {
    return new andTerm(new Selector[]{}.slice());
}

partial struct hasTerm {
    internal @string field, value;
}

internal static partial bool Matches⁔(/*this*/ ref hasTerm t, Fields ls) {
    return ls.Get(t.field) == t.value;
}

internal static bool Empty⁔(/*this*/ ref hasTerm t) {
    return false;
}

internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ ref hasTerm t, @string field) {
    if (t.field == field) {
        return (t.value, true);
    }
    return ("", false);
}

internal static partial (Selector, error) Transform⁔(/*this*/ ref hasTerm t, TransformFunc fn) {
    ref var field = ref heap<@string>(out var Ꮡfield);
    ref var value = ref heap<@string>(out var Ꮡvalue);
    (field, value, var err) = fn(t.field, t.value);
    if (err != nil) {
        return (default, err);
    }
    if (len(field) == 0 && len(value) == 0) {
        return (Everything(), default);
    }
    return (new hasTermжSelector(Ꮡ(new hasTerm(field, value))), default);
}

internal static Requirements Requirements⁔(/*this*/ ref hasTerm t) {
    return slice<Requirement>([new(
        Field: t.field,
        Operator: selection.ΔEquals,
        Value: t.value
    )
    ]);
}

internal static @string String⁔(/*this*/ ref hasTerm t) {
    var evalᴛ1 = EscapeValue(t.value);
    return fmt.Sprintf("%v=%v"u8, t.field, evalᴛ1);
}

internal static Selector DeepCopySelector⁔(/*this*/ ж<hasTerm> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return default;
    }
    var @out = @new<hasTerm>();
    @out.Value = t;
    return new hasTermжSelector(@out);
}

partial struct notHasTerm {
    internal @string field, value;
}

internal static partial bool Matches⁔(/*this*/ ref notHasTerm t, Fields ls) {
    return ls.Get(t.field) != t.value;
}

internal static bool Empty⁔(/*this*/ ref notHasTerm t) {
    return false;
}

internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ ref notHasTerm t, @string field) {
    return ("", false);
}

internal static partial (Selector, error) Transform⁔(/*this*/ ref notHasTerm t, TransformFunc fn) {
    ref var field = ref heap<@string>(out var Ꮡfield);
    ref var value = ref heap<@string>(out var Ꮡvalue);
    (field, value, var err) = fn(t.field, t.value);
    if (err != nil) {
        return (default, err);
    }
    if (len(field) == 0 && len(value) == 0) {
        return (Everything(), default);
    }
    return (new notHasTermжSelector(Ꮡ(new notHasTerm(field, value))), default);
}

internal static Requirements Requirements⁔(/*this*/ ref notHasTerm t) {
    return slice<Requirement>([new(
        Field: t.field,
        Operator: selection.NotEquals,
        Value: t.value
    )
    ]);
}

internal static @string String⁔(/*this*/ ref notHasTerm t) {
    var evalᴛ1 = EscapeValue(t.value);
    return fmt.Sprintf("%v!=%v"u8, t.field, evalᴛ1);
}

internal static Selector DeepCopySelector⁔(/*this*/ ж<notHasTerm> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return default;
    }
    var @out = @new<notHasTerm>();
    @out.Value = t;
    return new notHasTermжSelector(@out);
}

partial struct andTerm /*[]Selector*/;

internal static bool Matches⁔(/*this*/ andTerm t, Fields ls) {
    foreach (var (_, q) in range<Selector>(t)) {
        if (!q.Matches(ls)) {
            return false;
        }
    }
    return true;
}

internal static bool Empty⁔(/*this*/ andTerm t) {
    if (t == nil) {
        return true;
    }
    if (len((slice<Selector>)t) == 0) {
        return true;
    }
    foreach (var i in range(len(t))) {
        if (!t[i].Empty()) {
            return false;
        }
    }
    return true;
}

internal static (@string, bool) RequiresExactMatch⁔(/*this*/ andTerm t, @string field) {
    if (t == nil || len((slice<Selector>)t) == 0) {
        return ("", false);
    }
    foreach (var i in range(len(t))) {
        var (value, found) = t[i].RequiresExactMatch(field); if (found) {
            return (value, found);
        }
    }
    return ("", false);
}

internal static (Selector, error) Transform⁔(/*this*/ andTerm t, TransformFunc fn) {
    var next = new slice<Selector>(0, len((slice<Selector>)t));
    foreach (var (_, s) in range(((slice<Selector>)t))) {
        var (n, err) = s.Transform(fn);
        if (err != nil) {
            return (default, err);
        }
        if (!n.Empty()) {
            next = append(next, n);
        }
    }
    return (((andTerm)next), default);
}

internal static Requirements Requirements⁔(/*this*/ andTerm t) {
    var reqs = new slice<Requirement>(0, len(t));
    foreach (var (_, s) in range(((slice<Selector>)t))) {
        var rs = s.Requirements();
        reqs = appendꓸꓸꓸ(reqs, rs);
    }
    return reqs;
}

internal static @string String⁔(/*this*/ andTerm t) {
    slice<@string> terms = default;
    foreach (var (_, q) in range<Selector>(t)) {
        terms = append(terms, q.String());
    }
    return strings.Join(terms, ",");
}

internal static Selector DeepCopySelector⁔(/*this*/ andTerm t) {
    if (t == nil) {
        return default;
    }
    var @out = new slice<Selector>(len(t));
    foreach (var i in range(len(t))) {
        @out[i] = t[i].DeepCopySelector();
    }
    return ((andTerm)@out);
}

public static Selector SelectorFromSet(Set ls) {
    if (ls == nil) {
        return Everything();
    }
    var items = new slice<Selector>(0, len(ls));
    foreach (var (kᴛ1, vᴛ1) in ls) {
        ref var field = ref heap(new @string(), out var Ꮡfield);
        field = kᴛ1;
        ref var value = ref heap(new @string(), out var Ꮡvalue);
        value = vᴛ1;

        items = append(items, (Selector)(new hasTermжSelector(Ꮡ(new hasTerm(field: field, value: value)))));
    }
    if (len(items) == 1) {
        return items[0];
    }
    return ((andTerm)items);
}

internal static ж<strings.Replacer> valueEscaper = strings.NewReplacer(
    @"\", @"\\",
    @",", @"\,",
    @"=", @"\=");

public static @string EscapeValue(@string s) {
    return valueEscaper.Replace(s);
}

partial struct InvalidEscapeSequence {
    internal @string sequence;
}

internal static @string Error⁔(/*this*/ InvalidEscapeSequence i) {
    return fmt.Sprintf("invalid field selector: invalid escape sequence: %s"u8, i.sequence);
}

partial struct UnescapedRune {
    internal rune r;
}

internal static @string Error⁔(/*this*/ UnescapedRune i) {
    return fmt.Sprintf("invalid field selector: unescaped character in value: %v"u8, i.r);
}

public static (@string, error) UnescapeValue(@string s) {
    if (!strings.ContainsAny(s, @"\,=")) {
        return (s, default);
    }

    var v = bytes.NewBuffer(new slice<byte>(0, len(s)));
    var inSlash = false;
    foreach (var (_, c) in s) {
        if (inSlash) {
            switch (c) {
            case '\\' or ',' or '=': {
                v.WriteRune(c);
                break;
            }
            default: {
                return ("", new InvalidEscapeSequence(sequence: ((@string)slice<rune>(['\\', c]))));
            }}

            inSlash = false;
            continue;
        }

        switch (c) {
        case '\\': {
            inSlash = true;
            break;
        }
        case ',' or '=': {
            return ("", new UnescapedRune(r: c));
        }
        default: {
            v.WriteRune(c);
            break;
        }}

    }

    if (inSlash) {
        return ("", new InvalidEscapeSequence(sequence: "\\"));
    }

    return (v.String(), default);
}

public static Selector ParseSelectorOrDie(@string s) {
    var (selector, err) = ParseSelector(s);
    if (err != nil) {
        throw panic(err);
    }
    return selector;
}

public static (Selector, error) ParseSelector(@string selector) {
    return parseSelector(selector,
        [GoFunc("ParseSelector.func1")] (@string lhs, @string rhs) => {
            return (lhs, rhs, default);
        });
}

public static (Selector, error) ParseAndTransformSelector(@string selector, TransformFunc fn) {
    return parseSelector(selector, fn);
}

public delegate (@string newField, @string newValue, error err) TransformFunc(@string field, @string value);

internal static slice<@string> splitTerms(@string fieldSelector) {
    if (len(fieldSelector) == 0) {
        return default;
    }

    var terms = new slice<@string>(0, 1);
    nint startIndex = 0;
    var inSlash = false;
    foreach (var (i, c) in fieldSelector) {
        switch (ᐧ) {
        case {} when inSlash: {
            inSlash = false;
            break;
        }
        case {} when c is '\\': {
            inSlash = true;
            break;
        }
        case {} when c is ',': {
            terms = append(terms, fieldSelector.slice(startIndex, i));
            startIndex = i + 1;
            break;
        }}

    }

    terms = append(terms, fieldSelector.slice(startIndex));

    return terms;
}

internal static readonly @string notEqualOperator = "!="u8;
internal static readonly @string doubleEqualOperator = "=="u8;
internal static readonly @string equalOperator = "="u8;

internal static slice<@string> termOperators = [notEqualOperator, doubleEqualOperator, equalOperator];

internal static (@string lhs, @string op, @string rhs, bool ok) splitTerm(@string term) {
    foreach (var (i, _) in term) {
        @string remaining = term.slice(i);
        foreach (var (_, opΔ1) in range(termOperators)) {
            if (strings.HasPrefix(remaining, opΔ1)) {
                return (term.slice(0, i), opΔ1, term.slice(i + len(opΔ1)), true);
            }
        }
    }
    return ("", "", "", false);
}

internal static (Selector, error) parseSelector(@string selector, TransformFunc fn) {
    var parts = splitTerms(selector);
    ((sort.StringSlice)parts).Sort();
    slice<Selector> items = default;
    foreach (var (_, part) in range(parts)) {
        if (part == ""u8) {
            continue;
        }
        ref var lhs = ref heap<@string>(out var Ꮡlhs);
        (lhs, var op, var rhs, var ok) = splitTerm(part);
        if (!ok) {
            return (default, fmt.Errorf("invalid selector: '%s'; can't understand '%s'"u8, selector, part));
        }
        ref var unescapedRHS = ref heap<@string>(out var ᏑunescapedRHS);
        (unescapedRHS, var err) = UnescapeValue(rhs);
        if (err != nil) {
            return (default, err);
        }
        switch (ᐧ) {
        case {} when op == notEqualOperator: {
            items = append(items, (Selector)(new notHasTermжSelector(Ꮡ(new notHasTerm(field: lhs, value: unescapedRHS)))));
            break;
        }
        case {} when op == doubleEqualOperator: {
            items = append(items, (Selector)(new hasTermжSelector(Ꮡ(new hasTerm(field: lhs, value: unescapedRHS)))));
            break;
        }
        case {} when op == equalOperator: {
            items = append(items, (Selector)(new hasTermжSelector(Ꮡ(new hasTerm(field: lhs, value: unescapedRHS)))));
            break;
        }
        default: {
            return (default, fmt.Errorf("invalid selector: '%s'; can't understand '%s'"u8, selector, part));
        }}

    }
    if (len(items) == 1) {
        return items[0].Transform(fn);
    }
    return ((andTerm)items).Transform(fn);
}

public static Selector OneTermEqualSelector(@string k, @string v) {
    return new hasTermжSelector(Ꮡ(new hasTerm(field: k, value: v)));
}

public static Selector OneTermNotEqualSelector(@string k, @string v) {
    return new notHasTermжSelector(Ꮡ(new notHasTerm(field: k, value: v)));
}

public static Selector AndSelectors(params ꓸꓸꓸSelector selectorsʗp) {
    var selectors = selectorsʗp.slice();

    return ((andTerm)selectors);
}

} // end fields_package
