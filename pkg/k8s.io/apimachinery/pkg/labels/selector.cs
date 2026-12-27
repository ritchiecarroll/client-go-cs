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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using slices = slices_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using klog = go.k8s.io.klog.v2.klog_package;
using content = go.k8s.io.apimachinery.pkg.api.validate.content_package;
using selection = go.k8s.io.apimachinery.pkg.selection_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using validation = go.k8s.io.apimachinery.pkg.util.validation_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using errors = go.k8s.io.apimachinery.pkg.util.errors_package;
using go.k8s.io.apimachinery.pkg;
using go.k8s.io.apimachinery.pkg.api.validate;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.apimachinery.pkg.util.validation;
using go.k8s.io.klog.v2;
using ꓸꓸꓸRequirement = variadic<labels_package.Requirement>;
using ꓸꓸꓸfieldꓸPathOption = variadic<go.k8s.io.apimachinery.pkg.util.validation.field_package.PathOption>;

partial class labels_package {

internal static slice<@string> unaryOperators = [
    (@string)selection.Exists, (@string)selection.DoesNotExist
];
[GoLazy] partial class lazyᴛbinaryOperators { internal static slice<@string> binaryOperators = [
    (@string)selection.In, (@string)selection.NotIn,
    (@string)selection.ΔEquals, (@string)selection.DoubleEquals, (@string)selection.NotEquals,
    (@string)selection.GreaterThan, (@string)selection.LessThan
]; }
internal static slice<@string> validRequirementOperators = appendꓸꓸꓸ(binaryOperators, unaryOperators);

partial struct Requirements /*[]Requirement*/;

internal static @string String⁔(/*this*/ Requirements r) {
    ref var sb = ref heap(new strings.Builder(), out var Ꮡsb);

    foreach (var (i, vᴛ1) in range<Requirement>(r)) {
        var requirement = vᴛ1;

        if (i > 0) {
            Ꮡsb.WriteString(", ");
        }
        Ꮡsb.WriteString(requirement.String());
    }

    return sb.String();
}

partial interface Selector :
    fmt.Stringer
{
    bool Matches(Labels _);
    bool Empty();
    Selector Add(params ꓸꓸꓸRequirement rʗp);
    (Requirements requirements, bool selectable) Requirements();
    Selector DeepCopySelector();
    (@string value, bool found) RequiresExactMatch(@string label);
}

internal static Selector sharedEverythingSelector = new internalSelector(new Requirement[]{}.slice());

public static Selector Everything() {
    return sharedEverythingSelector;
}

partial struct nothingSelector {
}

internal static bool Matches⁔(/*this*/ nothingSelector n, Labels _) { return false; }
internal static bool Empty⁔(/*this*/ nothingSelector n) { return false; }
internal static @string String⁔(/*this*/ nothingSelector n) { return ""; }
internal static Selector Add⁔(/*this*/ nothingSelector n, params ꓸꓸꓸRequirement _ʗp) { return n; }
internal static (Requirements, bool) Requirements⁔(/*this*/ nothingSelector n) { return (default, false); }
internal static Selector DeepCopySelector⁔(/*this*/ nothingSelector n) { return n; }
internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ nothingSelector n, @string label) {
    return ("", false);
}

internal static Selector sharedNothingSelector = new nothingSelector();

public static Selector Nothing() {
    return sharedNothingSelector;
}

public static bool MatchesNothing(Selector selector) {
    return AreEqual(selector, sharedNothingSelector);
}

public static Selector NewSelector() {
    return ((internalSelector)default);
}

partial struct internalSelector /*[]Requirement*/;

internal static internalSelector DeepCopy⁔(/*this*/ internalSelector s) {
    if (s == nil) {
        return default;
    }
    var result = new slice<Requirement>(len(s));
    foreach (var i in range(len(s))) {
        Ꮡ(s, i).DeepCopyInto(Ꮡ(result, i));
    }
    return result;
}

internal static Selector DeepCopySelector⁔(/*this*/ internalSelector s) {
    return s.DeepCopy();
}

partial struct ByKey /*[]Requirement*/;

internal static nint Len⁔(/*this*/ ByKey a) { return len(a); }

internal static void Swap⁔(/*this*/ ByKey a, nint i, nint j) { (a[i], a[j]) = (a[j], a[i]); }

internal static bool Less⁔(/*this*/ ByKey a, nint i, nint j) { return a[i].key < a[j].key; }

partial struct Requirement {
    internal @string key;
    internal selection.Operator @operator;
    internal slice<@string> strValues;
}

public static (ж<Requirement>, error) NewRequirement(@string key, selection.Operator op, slice<@string> vals, params ꓸꓸꓸfieldꓸPathOption optsʗp) {
    var opts = optsʗp;

    field.ErrorList allErrs = default;
    var path = field.ToPath(opts.ꓸꓸꓸ);
    {
        var err = validateLabelKey(key, path.Child("key")); if (err != nil) {
            allErrs = append(allErrs, err);
        }
    }

    var valuePath = path.Child("values");
    switch (ᐧ) {
    case {} when op == selection.In || op == selection.NotIn: {
        if (len(vals) == 0) {
            allErrs = append(allErrs, field.Invalid(valuePath, vals, "for 'in', 'notin' operators, values set can't be empty"));
        }
        break;
    }
    case {} when op == selection.ΔEquals || op == selection.DoubleEquals || op == selection.NotEquals: {
        if (len(vals) != 1) {
            allErrs = append(allErrs, field.Invalid(valuePath, vals, "exact-match compatibility requires one single value"));
        }
        break;
    }
    case {} when op == selection.Exists || op == selection.DoesNotExist: {
        if (len(vals) != 0) {
            allErrs = append(allErrs, field.Invalid(valuePath, vals, "values set must be empty for exists and does not exist"));
        }
        break;
    }
    case {} when op == selection.GreaterThan || op == selection.LessThan: {
        if (len(vals) != 1) {
            allErrs = append(allErrs, field.Invalid(valuePath, vals, "for 'Gt', 'Lt' operators, exactly one value is required"));
        }
        foreach (var i in range(len(vals))) {
            var (_, err) = strconv.ParseInt(vals[i], 10, 64); if (err != nil) {
                allErrs = append(allErrs, field.Invalid(valuePath.Index(i), vals[i], "for 'Gt', 'Lt' operators, the value must be an integer"));
            }
        }
        break;
    }
    default: {
        allErrs = append(allErrs, field.NotSupported(path.Child("operator"), op, validRequirementOperators));
        break;
    }}

    foreach (var i in range(len(vals))) {
        var evalᴛ1 = valuePath.Index(i);
        var err = validateLabelValue(key, vals[i], evalᴛ1); if (err != nil) {
            allErrs = append(allErrs, err);
        }
    }
    return (Ꮡ(new Requirement(key: key, @operator: op, strValues: vals)), allErrs.ToAggregate());
}

internal static bool hasValue⁔(/*this*/ ref Requirement r, @string value) {
    foreach (var i in range(len(r.strValues))) {
        if (r.strValues[i] == value) {
            return true;
        }
    }
    return false;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object valueˢ = (@string)"value"u8;
internal static readonly object labelˢ = (@string)"label"u8;
internal static readonly object errˢ = (@string)"err"u8;
internal static readonly object countˢ = (@string)"count"u8;
internal static readonly object requirementˢ = (@string)"requirement"u8;

internal static bool Matches⁔(/*this*/ ж<Requirement> Ꮡr, Labels ls) {
    ref var r = ref Ꮡr.DerefOrNull();

    var exprᴛ1 = r.@operator;
    switch (ᐧ) {
    case {} when exprᴛ1 == selection.In || exprᴛ1 == selection.ΔEquals || exprᴛ1 == selection.DoubleEquals: {
        var (val, exists) = ls.Lookup(r.key);
        if (!exists) {
            return false;
        }
        return r.hasValue(val);
    }
    case {} when exprᴛ1 == selection.NotIn || exprᴛ1 == selection.NotEquals: {
        var (val, exists) = ls.Lookup(r.key);
        if (!exists) {
            return true;
        }
        return !r.hasValue(val);
    }
    case {} when exprᴛ1 == selection.Exists: {
        return ls.Has(r.key);
    }
    case {} when exprᴛ1 == selection.DoesNotExist: {
        return !ls.Has(r.key);
    }
    case {} when exprᴛ1 == selection.GreaterThan || exprᴛ1 == selection.LessThan: {
        var (val, exists) = ls.Lookup(r.key);
        if (!exists) {
            return false;
        }
        var (lsValue, err) = strconv.ParseInt(val, 10, 64);
        if (err != nil) {
            klog.V(10).InfoS("ParseInt failed", valueˢ, val, labelˢ, ls, errˢ, err);
            return false;
        }

        if (len(r.strValues) != 1) {
            klog.V(10).InfoS("Invalid values count: for 'Gt', 'Lt' operators, exactly one value is required", countˢ, len(r.strValues), requirementˢ, Ꮡr.OrTypedNil());
            return false;
        }

        int64 rValue = default;
        foreach (var i in range(len(r.strValues))) {
            (rValue, err) = strconv.ParseInt(r.strValues[i], 10, 64);
            if (err != nil) {
                klog.V(10).InfoS("ParseInt failed: for 'Gt', 'Lt' operators, the value must be an integer", valueˢ, r.strValues[i], requirementˢ, Ꮡr.OrTypedNil(), errˢ, err);
                return false;
            }
        }
        return (r.@operator == selection.GreaterThan && lsValue > rValue) || (r.@operator == selection.LessThan && lsValue < rValue);
    }
    default: {
        return false;
    }}

}

internal static @string Key⁔(/*this*/ ref Requirement r) {
    return r.key;
}

internal static selection.Operator Operator⁔(/*this*/ ref Requirement r) {
    return r.@operator;
}

internal static sets.String Values⁔(/*this*/ ref Requirement r) {
    var ret = new sets.String(new map<@string, sets.Empty>{});
    foreach (var i in range(len(r.strValues))) {
        ret.Insert(r.strValues[i]);
    }
    return ret;
}

internal static slice<@string> ValuesUnsorted⁔(/*this*/ ref Requirement r) {
    var ret = new slice<@string>(0, len(r.strValues));
    ret = appendꓸꓸꓸ(ret, r.strValues);
    return ret;
}

internal static bool Equal⁔(/*this*/ Requirement r, Requirement x) {
    if (r.key != x.key) {
        return false;
    }
    if (r.@operator != x.@operator) {
        return false;
    }
    return slices.Equal<slice<@string>, @string>(r.strValues, x.strValues);
}

internal static bool Empty⁔(/*this*/ internalSelector s) {
    if (s == nil) {
        return true;
    }
    return len(s) == 0;
}

internal static @string String⁔(/*this*/ ref Requirement r) {
    ref var sb = ref heap(new strings.Builder(), out var Ꮡsb);
    Ꮡsb.Grow(
        len(r.key) + len(r.@operator) + 2 + +5 * len(r.strValues));
    if (r.@operator == selection.DoesNotExist) {
        Ꮡsb.WriteString("!");
    }
    Ꮡsb.WriteString(r.key);

    var exprᴛ1 = r.@operator;
    switch (ᐧ) {
    case {} when exprᴛ1 == selection.ΔEquals: {
        Ꮡsb.WriteString("=");
        break;
    }
    case {} when exprᴛ1 == selection.DoubleEquals: {
        Ꮡsb.WriteString("==");
        break;
    }
    case {} when exprᴛ1 == selection.NotEquals: {
        Ꮡsb.WriteString("!=");
        break;
    }
    case {} when exprᴛ1 == selection.In: {
        Ꮡsb.WriteString(" in ");
        break;
    }
    case {} when exprᴛ1 == selection.NotIn: {
        Ꮡsb.WriteString(" notin ");
        break;
    }
    case {} when exprᴛ1 == selection.GreaterThan: {
        Ꮡsb.WriteString(">");
        break;
    }
    case {} when exprᴛ1 == selection.LessThan: {
        Ꮡsb.WriteString("<");
        break;
    }
    case {} when exprᴛ1 == selection.Exists || exprᴛ1 == selection.DoesNotExist: {
        return sb.String();
    }}

    var exprᴛ2 = r.@operator;
    switch (ᐧ) {
    case {} when exprᴛ2 == selection.In || exprᴛ2 == selection.NotIn: {
        Ꮡsb.WriteString("(");
        break;
    }}

    if (len(r.strValues) == 1) {
        Ꮡsb.WriteString(r.strValues[0]);
    } else {
        Ꮡsb.WriteString(strings.Join(safeSort(r.strValues), ","));
    }

    var exprᴛ3 = r.@operator;
    switch (ᐧ) {
    case {} when exprᴛ3 == selection.In || exprᴛ3 == selection.NotIn: {
        Ꮡsb.WriteString(")");
        break;
    }}

    return sb.String();
}

internal static slice<@string> safeSort(slice<@string> @in) {
    if (sort.StringsAreSorted(@in)) {
        return @in;
    }
    var @out = new slice<@string>(len(@in));
    copy(@out, @in);
    sort.Strings(@out);
    return @out;
}

internal static Selector Add⁔(/*this*/ internalSelector s, params ꓸꓸꓸRequirement reqsʗp) {
    var reqs = reqsʗp.sslice();

    var ret = new internalSelector(0, len(s) + len(reqs));
    ret = appendꓸꓸꓸ(ret, s);
    ret = appendꓸꓸꓸ(ret, reqs);
    sort.Sort((ByKey)(slice<Requirement>)(ret));
    return ret;
}

internal static bool Matches⁔(/*this*/ internalSelector s, Labels l) {
    foreach (var ix in range(len(s))) {
        var matches = Ꮡ(s, ix).Matches(l); if (!matches) {
            return false;
        }
    }
    return true;
}

internal static (Requirements, bool) Requirements⁔(/*this*/ internalSelector s) { return ((Requirements)(slice<Requirement>)(s), true); }

internal static @string String⁔(/*this*/ internalSelector s) {
    slice<@string> reqs = default;
    foreach (var ix in range(len(s))) {
        reqs = append(reqs, s[ix].String());
    }
    return strings.Join(reqs, ",");
}

internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ internalSelector s, @string label) {
    foreach (var ix in range(len(s))) {
        if (s[ix].key == label) {
            var exprᴛ1 = s[ix].@operator;
            switch (ᐧ) {
            case {} when exprᴛ1 == selection.ΔEquals || exprᴛ1 == selection.DoubleEquals || exprᴛ1 == selection.In: {
                if (len(s[ix].strValues) == 1) {
                    return (s[ix].strValues[0], true);
                }
                break;
            }}

            return ("", false);
        }
    }
    return ("", false);
}

partial struct Token /*num:nint*/;

public static Token ErrorToken => /* iota */ 0;
public static Token EndOfStringToken => 1;
public static Token ClosedParToken => 2;
public static Token CommaToken => 3;
public static Token DoesNotExistToken => 4;
public static Token DoubleEqualsToken => 5;
public static Token EqualsToken => 6;
public static Token GreaterThanToken => 7;
public static Token IdentifierToken => 8;
public static Token InToken => 9;
public static Token LessThanToken => 10;
public static Token NotEqualsToken => 11;
public static Token NotInToken => 12;
public static Token OpenParToken => 13;

[GoLazy] partial class lazyᴛstring2token { internal static map<@string, Token> string2token = new map<@string, Token>{
    [")"] = ClosedParToken,
    [","] = CommaToken,
    ["!"] = DoesNotExistToken,
    ["=="] = DoubleEqualsToken,
    ["="] = EqualsToken,
    [">"] = GreaterThanToken,
    ["in"] = InToken,
    ["<"] = LessThanToken,
    ["!="] = NotEqualsToken,
    ["notin"] = NotInToken,
    ["("] = OpenParToken
}; }

partial struct ScannedItem {
    internal Token tok;
    internal @string literal;
}

internal static bool isWhitespace(byte ch) {
    return ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n';
}

internal static bool isSpecialSymbol(byte ch) {
    switch (ch) {
    case (byte)'=' or (byte)'!' or (byte)'(' or (byte)')' or (byte)',' or (byte)'>' or (byte)'<': {
        return true;
    }}

    return false;
}

partial struct Lexer {
    internal @string s;
    internal nint pos;
}

internal static byte /*b*/ read⁔(/*this*/ ref Lexer l) {
    byte b = default;

    b = 0;
    if (l.pos < len(l.s)) {
        b = l.s[l.pos];
        l.pos++;
    }
    return b;
}

internal static void unread⁔(/*this*/ ref Lexer l) {
    l.pos--;
}

internal static (Token tok, @string lit) scanIDOrKeyword⁔(/*this*/ ref Lexer l) {
    slice<byte> buffer = default;
IdentifierLoop:
    for (;;) {
        var ch = l.read();
        switch (ᐧ) {
        case {} when ch is 0: {
            goto break_IdentifierLoop;
            break;
        }
        case {} when isSpecialSymbol(ch) || isWhitespace(ch): {
            l.unread();
            goto break_IdentifierLoop;
            break;
        }
        default: {
            buffer = append(buffer, ch);
            break;
        }}

continue_IdentifierLoop:;
    }
break_IdentifierLoop:;
    @string s = (@string)buffer;
    var (val, ok) = string2token[s, ꟷ]; if (ok) {
        return (val, s);
    }
    return (IdentifierToken, s);
}

internal static (Token, @string) scanSpecialSymbol⁔(/*this*/ ref Lexer l) {
    var lastScannedItem = new ScannedItem();
    slice<byte> buffer = default;
SpecialSymbolLoop:
    for (;;) {
        var ch = l.read();
        switch (ᐧ) {
        case {} when ch is 0: {
            goto break_SpecialSymbolLoop;
            break;
        }
        case {} when isSpecialSymbol(ch): {
            buffer = append(buffer, ch);
            var (token, ok) = string2token[builtin.tmpstring(buffer), ꟷ]; if (ok) {
                lastScannedItem = new ScannedItem(tok: token, literal: ((@string)buffer));
            } else if (lastScannedItem.tok != 0) {
                l.unread();
                goto break_SpecialSymbolLoop;
            }
            break;
        }
        default: {
            l.unread();
            goto break_SpecialSymbolLoop;
            break;
        }}

continue_SpecialSymbolLoop:;
    }
break_SpecialSymbolLoop:;
    if (lastScannedItem.tok == 0) {
        return (ErrorToken, fmt.Sprintf("error expected: keyword found '%s'"u8, buffer));
    }
    return (lastScannedItem.tok, lastScannedItem.literal);
}

internal static byte skipWhiteSpaces⁔(/*this*/ ref Lexer l, byte ch) {
    for (;;) {
        if (!isWhitespace(ch)) {
            return ch;
        }
        ch = l.read();
    }
}

internal static (Token tok, @string lit) Lex⁔(/*this*/ ref Lexer l) {
    var ch = l.skipWhiteSpaces(l.read());
    switch (ᐧ) {
    case {} when ch is 0: {
        return (EndOfStringToken, "");
    }
    case {} when isSpecialSymbol(ch): {
        l.unread();
        return l.scanSpecialSymbol();
    }
    default: {
        l.unread();
        return l.scanIDOrKeyword();
    }}

}

partial struct Parser {
    internal ж<Lexer> l;
    internal slice<ScannedItem> scannedItems;
    internal nint position;
    internal ж<field.Path> path;
}

partial struct ParserContext /*num:nint*/;

public static ParserContext KeyAndOperator => /* iota */ 0;
public static ParserContext Values => 1;

internal static (Token, @string) lookahead⁔(/*this*/ ref Parser p, ParserContext context) {
    Token tok = p.scannedItems[p.position].tok;
    @string lit = p.scannedItems[p.position].literal;
    if (context == Values) {
        switch (tok) {
        case var ᴛ when ᴛ == InToken || ᴛ == NotInToken: {
            tok = IdentifierToken;
            break;
        }}

    }
    return (tok, lit);
}

internal static (Token, @string) consume⁔(/*this*/ ref Parser p, ParserContext context) {
    p.position++;
    Token tok = p.scannedItems[p.position - 1].tok;
    @string lit = p.scannedItems[p.position - 1].literal;
    if (context == Values) {
        switch (tok) {
        case var ᴛ when ᴛ == InToken || ᴛ == NotInToken: {
            tok = IdentifierToken;
            break;
        }}

    }
    return (tok, lit);
}

internal static void scan⁔(/*this*/ ref Parser p) {
    for (;;) {
        var (token, literal) = p.l.Lex();
        p.scannedItems = append(p.scannedItems, new ScannedItem(token, literal));
        if (token == EndOfStringToken) {
            break;
        }
    }
}

internal static (internalSelector, error) parse⁔(/*this*/ ref Parser p) {
    p.scan();

    internalSelector requirements = default;
    for (;;) {
        var (tok, lit) = p.lookahead(Values);
        switch (tok) {
        case var ᴛ when ᴛ == IdentifierToken || ᴛ == DoesNotExistToken: {
            var (r, err) = p.parseRequirement();
            if (err != nil) {
                return (default, fmt.Errorf("unable to parse requirement: %v"u8, err));
            }
            requirements = append(requirements, r.Value);
            var (t, l) = p.consume(Values);
            switch (t) {
            case var ᴛ2 when ᴛ2 == EndOfStringToken: {
                return (requirements, default);
            }
            case var ᴛ2 when ᴛ2 == CommaToken: {
                var (t2, l2) = p.lookahead(Values);
                if (t2 != IdentifierToken && t2 != DoesNotExistToken) {
                    return (default, fmt.Errorf("found '%s', expected: identifier after ','"u8, l2));
                }
                break;
            }
            default: {
                return (default, fmt.Errorf("found '%s', expected: ',' or 'end of string'"u8, l));
            }}

            break;
        }
        case var ᴛ when ᴛ == EndOfStringToken: {
            return (requirements, default);
        }
        default: {
            return (default, fmt.Errorf("found '%s', expected: !, identifier, or 'end of string'"u8, lit));
        }}

    }
}

internal static (ж<Requirement>, error) parseRequirement⁔(/*this*/ ref Parser p) {
    var (key, @operator, err) = p.parseKeyAndInferOperator();
    if (err != nil) {
        return (default, err);
    }
    if (@operator == selection.Exists || @operator == selection.DoesNotExist) {
        return NewRequirement(key, @operator, [], field.WithPath(p.path));
    }
    (@operator, err) = p.parseOperator();
    if (err != nil) {
        return (default, err);
    }
    sets.String values = default;
    switch (ᐧ) {
    case {} when @operator == selection.In || @operator == selection.NotIn: {
        (values, err) = p.parseValues();
        break;
    }
    case {} when @operator == selection.ΔEquals || @operator == selection.DoubleEquals || @operator == selection.NotEquals || @operator == selection.GreaterThan || @operator == selection.LessThan: {
        (values, err) = p.parseExactValue();
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    return NewRequirement(key, @operator, values.List(), field.WithPath(p.path));
}

internal static (@string, selection.Operator, error) parseKeyAndInferOperator⁔(/*this*/ ref Parser p) {
    selection.Operator @operator = default;
    var (tok, literal) = p.consume(Values);
    if (tok == DoesNotExistToken) {
        @operator = selection.DoesNotExist;
        (tok, literal) = p.consume(Values);
    }
    if (tok != IdentifierToken) {
        var err = fmt.Errorf("found '%s', expected: identifier"u8, literal);
        return ("", (@string)"", err);
    }
    {
        var err = validateLabelKey(literal, p.path); if (err != nil) {
            return ("", (@string)"", new field.Errorжerror(err));
        }
    }
    var (t, _) = p.lookahead(Values); if (t == EndOfStringToken || t == CommaToken) {
        if (@operator != selection.DoesNotExist) {
            @operator = selection.Exists;
        }
    }
    return (literal, @operator, default);
}

internal static (selection.Operator op, error err) parseOperator⁔(/*this*/ ref Parser p) {
    selection.Operator op = default;

    var (tok, lit) = p.consume(KeyAndOperator);
    switch (tok) {
    case var ᴛ when ᴛ == InToken: {
        op = selection.In;
        break;
    }
    case var ᴛ when ᴛ == EqualsToken: {
        op = selection.ΔEquals;
        break;
    }
    case var ᴛ when ᴛ == DoubleEqualsToken: {
        op = selection.DoubleEquals;
        break;
    }
    case var ᴛ when ᴛ == GreaterThanToken: {
        op = selection.GreaterThan;
        break;
    }
    case var ᴛ when ᴛ == LessThanToken: {
        op = selection.LessThan;
        break;
    }
    case var ᴛ when ᴛ == NotInToken: {
        op = selection.NotIn;
        break;
    }
    case var ᴛ when ᴛ == NotEqualsToken: {
        op = selection.NotEquals;
        break;
    }
    default: {
        return ((@string)"", fmt.Errorf("found '%s', expected: %v"u8, lit, strings.Join(binaryOperators, ", ")));
    }}

    return (op, default);
}

internal static (sets.String, error) parseValues⁔(/*this*/ ref Parser p) {
    var (tok, lit) = p.consume(Values);
    if (tok != OpenParToken) {
        return (default, fmt.Errorf("found '%s' expected: '('"u8, lit));
    }
    (tok, lit) = p.lookahead(Values);
    switch (tok) {
    case var ᴛ when ᴛ == IdentifierToken || ᴛ == CommaToken: {
        var (s, err) = p.parseIdentifiersList();
        if (err != nil) {
            return (s, err);
        }
        (tok, _) = p.consume(Values); if (tok != ClosedParToken) {
            return (default, fmt.Errorf("found '%s', expected: ')'"u8, lit));
        }
        return (s, default);
    }
    case var ᴛ when ᴛ == ClosedParToken: {
        p.consume(Values);
        return (sets.NewString(""), default);
    }
    default: {
        return (default, fmt.Errorf("found '%s', expected: ',', ')' or identifier"u8, lit));
    }}

}

internal static (sets.String, error) parseIdentifiersList⁔(/*this*/ ref Parser p) {
    var s = sets.NewString();
    for (;;) {
        var (tok, lit) = p.consume(Values);
        switch (tok) {
        case var ᴛ when ᴛ == IdentifierToken: {
            s.Insert(lit);
            var (tok2, lit2) = p.lookahead(Values);
            switch (tok2) {
            case var ᴛ2 when ᴛ2 == CommaToken: {
                continue;
                break;
            }
            case var ᴛ2 when ᴛ2 == ClosedParToken: {
                return (s, default);
            }
            default: {
                return (default, fmt.Errorf("found '%s', expected: ',' or ')'"u8, lit2));
            }}

            break;
        }
        case var ᴛ when ᴛ == CommaToken: {
            if (s.Len() == 0) {
                s.Insert("");
            }
            var (tok2, _) = p.lookahead(Values);
            if (tok2 == ClosedParToken) {
                s.Insert("");
                return (s, default);
            }
            if (tok2 == CommaToken) {
                s.Insert("");
            }
            break;
        }
        default: {
            return (s, fmt.Errorf("found '%s', expected: ',', or identifier"u8, lit));
        }}

    }
}

internal static (sets.String, error) parseExactValue⁔(/*this*/ ref Parser p) {
    var s = sets.NewString();
    var (tok, _) = p.lookahead(Values);
    if (tok == EndOfStringToken || tok == CommaToken) {
        s.Insert("");
        return (s, default);
    }
    (tok, var lit) = p.consume(Values);
    if (tok == IdentifierToken) {
        s.Insert(lit);
        return (s, default);
    }
    return (default, fmt.Errorf("found '%s', expected: identifier"u8, lit));
}

public static (Selector, error) Parse(@string selector, params ꓸꓸꓸfieldꓸPathOption optsʗp) {
    var opts = optsʗp;

    var (parsedSelector, err) = parse(selector, field.ToPath(opts.ꓸꓸꓸ));
    if (err == nil) {
        return (parsedSelector, default);
    }
    return (default, err);
}

internal static (internalSelector, error) parse(@string selector, ж<field.Path> path) {
    var p = Ꮡ(new Parser(l: Ꮡ(new Lexer(s: selector, pos: 0)), path: path));
    var (items, err) = p.parse();
    if (err != nil) {
        return (default, err);
    }
    sort.Sort((ByKey)(slice<Requirement>)(items));
    return ((internalSelector)items, err);
}

internal static ж<field.Error> validateLabelKey(@string k, ж<field.Path> path) {
    var errs = content.IsLabelKey(k); if (len(errs) != 0) {
        return field.Invalid(path, k, strings.Join(errs, "; "));
    }
    return default;
}

internal static partial ж<field.Error> validateLabelValue(@string k, @string v, ж<field.Path> path) {
    var errs = validation.IsValidLabelValue(v); if (len(errs) != 0) {
        return field.Invalid(path.Key(k), v, strings.Join(errs, "; "));
    }
    return default;
}

public static Selector SelectorFromSet(Set ls) {
    return SelectorFromValidatedSet(ls);
}

public static (Selector, error) ValidatedSelectorFromSet(Set ls) {
    if (ls == nil || len(ls) == 0) {
        return (new internalSelector(new Requirement[]{}.slice()), default);
    }
    var requirements = new slice<Requirement>(0, len(ls));
    foreach (var (label, value) in ls) {
        var (r, err) = NewRequirement(label, selection.ΔEquals, [value]);
        if (err != nil) {
            return (default, err);
        }
        requirements = append(requirements, r.Value);
    }
    sort.Sort((ByKey)requirements);
    return (((internalSelector)requirements), default);
}

public static Selector SelectorFromValidatedSet(Set ls) {
    if (ls == nil || len(ls) == 0) {
        return new internalSelector(new Requirement[]{}.slice());
    }
    var requirements = new slice<Requirement>(0, len(ls));
    foreach (var (label, value) in ls) {
        requirements = append(requirements, new Requirement(key: label, @operator: selection.ΔEquals, strValues: [value]));
    }
    sort.Sort((ByKey)requirements);
    return ((internalSelector)requirements);
}

public static (slice<Requirement>, error) ParseToRequirements(@string selector, params ꓸꓸꓸfieldꓸPathOption optsʗp) {
    var opts = optsʗp;

    return parse(selector, field.ToPath(opts.ꓸꓸꓸ));
}

partial struct ValidatedSetSelector /*Set*/;

internal static bool Matches⁔(/*this*/ ValidatedSetSelector s, Labels labels) {
    foreach (var (k, v) in s) {
        var (val, exists) = labels.Lookup(k);
        if (!exists || v != val) {
            return false;
        }
    }
    return true;
}

internal static bool Empty⁔(/*this*/ ValidatedSetSelector s) {
    return len(s) == 0;
}

internal static @string String⁔(/*this*/ ValidatedSetSelector s) {
    var keys = new slice<@string>(0, len(s));
    foreach (var (k, _) in s) {
        keys = append(keys, k);
    }
    sort.Strings(keys);
    ref var b = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡb);
    foreach (var (i, key) in range(keys)) {
        @string v = s[key];
        Ꮡb.Grow(len(key) + 2 + len(v));
        if (i != 0) {
            Ꮡb.WriteString(",");
        }
        Ꮡb.WriteString(key);
        Ꮡb.WriteString("=");
        Ꮡb.WriteString(v);
    }
    return b.String();
}

internal static partial Selector Add⁔(/*this*/ ValidatedSetSelector s, params ꓸꓸꓸRequirement rʗp) {
    var r = rʗp;

    return s.toFullSelector().Add(r.ꓸꓸꓸ);
}

internal static partial (Requirements requirements, bool selectable) Requirements⁔(/*this*/ ValidatedSetSelector s) {
    return s.toFullSelector().Requirements();
}

internal static Selector DeepCopySelector⁔(/*this*/ ValidatedSetSelector s) {
    var res = new ValidatedSetSelector(len(s));
    foreach (var (k, v) in s) {
        res[k] = v;
    }
    return res;
}

internal static (@string value, bool found) RequiresExactMatch⁔(/*this*/ ValidatedSetSelector s, @string label) {
    var (v, f) = s[label, ꟷ];
    return (v, f);
}

internal static Selector toFullSelector⁔(/*this*/ ValidatedSetSelector s) {
    return SelectorFromValidatedSet((Set)s);
}

internal static Selector _ᴛ1ʗ = new ValidatedSetSelector(new map<@string, @string>{});

} // end labels_package
