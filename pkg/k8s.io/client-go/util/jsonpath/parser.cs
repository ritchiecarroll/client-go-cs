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

namespace go.k8s.io.client_go.util;

using errors = errors_package;
using fmt = fmt_package;
using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class jsonpath_package {

internal static UntypedInt eof => -1;

internal static readonly @string leftDelim = "{"u8;
internal static readonly @string rightDelim = "}"u8;

partial struct Parser {
    public @string Name;
    public ж<ListNode> Root;
    internal @string input;
    internal nint pos;
    internal nint start;
    internal nint width;
}

public static error ErrSyntax = errors.New("invalid syntax");
internal static ж<regexp.Regexp> dictKeyRex = regexp.MustCompile(@"^'([^']*)'$");
internal static ж<regexp.Regexp> sliceOperatorRex = regexp.MustCompile(@"^(-?[\d]*)(:-?[\d]*)?(:-?[\d]*)?$");

public static (ж<Parser>, error) Parse(@string name, @string text) {
    var p = NewParser(name);
    var err = p.Parse(text);
    if (err != nil) {
        p = default;
    }
    return (p, err);
}

public static ж<Parser> NewParser(@string name) {
    return Ꮡ(new Parser(
        Name: name
    ));
}

internal static (ж<Parser>, error) parseAction(@string name, @string text) {
    var (p, err) = Parse(name, fmt.Sprintf("%s%s%s"u8, leftDelim, text, rightDelim));
    if (err != nil) {
        return (p, err);
    }
    p.Root = p.Root.Nodes[0]._<ж<ListNode>>();
    return (p, default);
}

internal static error Parse⁔(/*this*/ ж<Parser> Ꮡp, @string text) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.input = text;
    p.Root = newList();
    p.pos = 0;
    return Ꮡp.parseText(p.Root);
}

internal static @string consumeText⁔(/*this*/ ref Parser p) {
    @string value = p.input.slice(p.start, p.pos);
    p.start = p.pos;
    return value;
}

internal static rune next⁔(/*this*/ ref Parser p) {
    if (p.pos >= len(p.input)) {
        p.width = 0;
        return eof;
    }
    var (r, w) = utf8.DecodeRuneInString(p.input.slice(p.pos));
    p.width = w;
    p.pos += p.width;
    return r;
}

internal static rune peek⁔(/*this*/ ref Parser p) {
    var r = p.next();
    p.backup();
    return r;
}

internal static void backup⁔(/*this*/ ref Parser p) {
    p.pos -= p.width;
}

internal static error parseText⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    for (;;) {
        if (strings.HasPrefix(p.input.slice(p.pos), leftDelim)) {
            if (p.pos > p.start) {
                cur.append(new TextNodeжNode(newText(p.consumeText())));
            }
            return Ꮡp.parseLeftDelim(Ꮡcur);
        }
        if (p.next() == eof) {
            break;
        }
    }
    if (p.pos > p.start) {
        cur.append(new TextNodeжNode(newText(p.consumeText())));
    }
    return default;
}

internal static error parseLeftDelim⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    p.pos += len(leftDelim);
    p.consumeText();
    var newNode = newList();
    cur.append(new ListNodeжNode(newNode));
    Ꮡcur = newNode; cur = ref Ꮡcur.DerefOrNull();
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static error parseInsideAction⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> cur) {
    ref var p = ref Ꮡp.DerefOrNull();

    var prefixMap = new map<@string, Func<ж<ListNode>, error>>{
        [rightDelim] = Ꮡp.parseRightDelim,
        ["[?("] = Ꮡp.parseFilter,
        [".."] = Ꮡp.parseRecursive
    };
    foreach (var (prefix, parseFunc) in prefixMap) {
        if (strings.HasPrefix(p.input.slice(p.pos), prefix)) {
            return parseFunc(cur);
        }
    }

    var r = p.next();
    switch (ᐧ) {
    case {} when r == eof || isEndOfLine(r): {
        return fmt.Errorf("unclosed action"u8);
    }
    case {} when r is ' ': {
        p.consumeText();
        break;
    }
    case {} when r == '@' || r == '$': {
        p.consumeText();
        break;
    }
    case {} when r is '[': {
        return Ꮡp.parseArray(cur);
    }
    case {} when r == '"' || r == '\'': {
        return Ꮡp.parseQuote(cur, r);
    }
    case {} when r is '.': {
        return Ꮡp.parseField(cur);
    }
    case {} when r == '+' || r == '-' || unicode.IsDigit(r): {
        p.backup();
        return Ꮡp.parseNumber(cur);
    }
    case {} when isAlphaNumeric(r): {
        p.backup();
        return Ꮡp.parseIdentifier(cur);
    }
    default: {
        return fmt.Errorf("unrecognized character in action: %#U"u8, r);
    }}

    return Ꮡp.parseInsideAction(cur);
}

internal static error parseRightDelim⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> cur) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.pos += len(rightDelim);
    p.consumeText();
    return Ꮡp.parseText(p.Root);
}

internal static error parseIdentifier⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    rune r = default;
    for (;;) {
        r = p.next();
        if (isTerminator(r)) {
            p.backup();
            break;
        }
    }
    @string value = p.consumeText();

    if (isBool(value)) {
        var (v, err) = strconv.ParseBool(value);
        if (err != nil) {
            return fmt.Errorf("can not parse bool '%s': %s"u8, value, err.Error());
        }

        cur.append(new BoolNodeжNode(newBool(v)));
    } else {
        cur.append(new IdentifierNodeжNode(newIdentifier(value)));
    }

    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static partial error parseRecursive⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    nint lastIndex = len(cur.Nodes) - 1; if (lastIndex >= 0 && cur.Nodes[lastIndex].Type() == NodeRecursive) {
        return fmt.Errorf("invalid multiple recursive descent"u8);
    }
    p.pos += len("..");
    p.consumeText();
    cur.append(new RecursiveNodeжNode(newRecursive()));
    var r = p.peek(); if (isAlphaNumeric(r)) {
        return Ꮡp.parseField(Ꮡcur);
    }
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static error parseNumber⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    var r = p.peek();
    if (r == '+' || r == '-') {
        p.next();
    }
    for (;;) {
        r = p.next();
        if (r != '.' && !unicode.IsDigit(r)) {
            p.backup();
            break;
        }
    }
    @string value = p.consumeText();
    var (i, err) = strconv.Atoi(value);
    if (err == nil) {
        cur.append(new IntNodeжNode(newInt(i)));
        return Ꮡp.parseInsideAction(Ꮡcur);
    }
    (var d, err) = strconv.ParseFloat(value, 64);
    if (err == nil) {
        cur.append(new FloatNodeжNode(newFloat(d)));
        return Ꮡp.parseInsideAction(Ꮡcur);
    }
    return fmt.Errorf("cannot parse number %s"u8, value);
}

internal static error parseArray⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

Loop:
    for (;;) {
        switch (p.next()) {
        case var ᴛ when ᴛ == eof || ᴛ == '\n': {
            return fmt.Errorf("unterminated array"u8);
        }
        case ']': {
            goto break_Loop;
            break;
        }}

continue_Loop:;
    }
break_Loop:;
    @string text = p.consumeText();
    text = text.slice(1, len(text) - 1);
    if (text == "*"u8) {
        text = ":";
    }

    var strs = strings.Split(text, ",");
    if (len(strs) > 1) {
        var union = slice<ж<ListNode>>([]);
        foreach (var (_, str) in range(strs)) {
            var (parser, err) = parseAction("union", fmt.Sprintf("[%s]"u8, strings.Trim(str, " ")));
            if (err != nil) {
                return err;
            }
            union = append(union, parser.Root);
        }
        cur.append(new UnionNodeжNode(newUnion(union)));
        return Ꮡp.parseInsideAction(Ꮡcur);
    }

    var value = dictKeyRex.FindStringSubmatch(text);
    if (value != nil) {
        var (parser, err) = parseAction("arraydict", fmt.Sprintf(".%s"u8, value[1]));
        if (err != nil) {
            return err;
        }
        foreach (var (_, node) in range(parser.Root.Nodes)) {
            cur.append(node);
        }
        return Ꮡp.parseInsideAction(Ꮡcur);
    }

    value = sliceOperatorRex.FindStringSubmatch(text);
    if (value == nil) {
        return fmt.Errorf("invalid array index %s"u8, text);
    }
    value = value[1..];
    var @params = new ParamsEntry[]{}.array(3);
    for (nint i = 0; i < 3; i++) {
        if (value[i] != "") {
            if (i > 0) {
                value[i] = value[i][1..];
            }
            if (i > 0 && value[i] == "") {
                @params[i].Known = false;
            } else {
                error err = default;
                @params[i].Known = true;
                (@params[i].Value, err) = strconv.Atoi(value[i]);
                if (err != nil) {
                    return fmt.Errorf("array index %s is not a number"u8, value[i]);
                }
            }
        } else {
            if (i == 1) {
                @params[i].Known = true;
                @params[i].Value = @params[0].Value + 1;
                @params[i].Derived = true;
            } else {
                @params[i].Known = false;
                @params[i].Value = 0;
            }
        }
    }
    cur.append(new ArrayNodeжNode(newArray(@params)));
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static error parseFilter⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    p.pos += len("[?(");
    p.consumeText();
    var begin = false;
    var end = false;
    rune pair = default;

Loop:
    for (;;) {
        var r = p.next();
        switch (r) {
        case var ᴛ when ᴛ == eof || ᴛ == '\n': {
            return fmt.Errorf("unterminated filter"u8);
        }
        case '"' or '\'': {
            if (begin == false) {
                begin = true;
                pair = r;
                continue;
            }
            if (p.input[p.pos - 2] != '\\' && r == pair) {
                end = true;
            }
            break;
        }
        case ')': {
            if (begin == end) {
                goto break_Loop;
            }
            break;
        }}

continue_Loop:;
    }
break_Loop:;
    if (p.next() != ']') {
        return fmt.Errorf("unclosed array expect ]"u8);
    }
    var reg = regexp.MustCompile(@"^([^!<>=]+)([!<>=]+)(.+?)$");
    @string text = p.consumeText();
    text = text.slice(0, len(text) - 2);
    var value = reg.FindStringSubmatch(text);
    if (value == nil) {
        var (parser, err) = parseAction("text", text);
        if (err != nil) {
            return err;
        }
        var evalᴛ1 = newList();
        cur.append(new FilterNodeжNode(newFilter(parser.Root, evalᴛ1, "exists")));
    } else {
        var (leftParser, err) = parseAction("left", value[1]);
        if (err != nil) {
            return err;
        }
        (var rightParser, err) = parseAction("right", value[3]);
        if (err != nil) {
            return err;
        }
        cur.append(new FilterNodeжNode(newFilter(leftParser.Root, rightParser.Root, value[2])));
    }
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static error parseQuote⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur, rune end) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

Loop:
    for (;;) {
        switch (p.next()) {
        case var ᴛ when ᴛ == eof || ᴛ == '\n': {
            return fmt.Errorf("unterminated quoted string"u8);
        }
        case var ᴛ when ᴛ == end: {
            if (p.input[p.pos - 2] != '\\') {
                goto break_Loop;
            }
            break;
        }}

continue_Loop:;
    }
break_Loop:;
    @string value = p.consumeText();
    var (s, err) = UnquoteExtend(value);
    if (err != nil) {
        return fmt.Errorf("unquote string %s error %v"u8, value, err);
    }
    cur.append(new TextNodeжNode(newText(s)));
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static error parseField⁔(/*this*/ ж<Parser> Ꮡp, ж<ListNode> Ꮡcur) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var cur = ref Ꮡcur.DerefOrNull();

    p.consumeText();
    while (p.advance()) {
    }
    @string value = p.consumeText();
    if (value == "*"u8) {
        cur.append(new WildcardNodeжNode(newWildcard()));
    } else {
        cur.append(new FieldNodeжNode(newField(strings.Replace(value, "\\", "", -1))));
    }
    return Ꮡp.parseInsideAction(Ꮡcur);
}

internal static bool advance⁔(/*this*/ ref Parser p) {
    var r = p.next();
    if (r == '\\') {
        p.next();
    } else if (isTerminator(r)) {
        p.backup();
        return false;
    }
    return true;
}

internal static bool isTerminator(rune r) {
    if (isSpace(r) || isEndOfLine(r)) {
        return true;
    }
    switch (r) {
    case var ᴛ when ᴛ == eof || ᴛ == '.' || ᴛ == ',' || ᴛ == '[' || ᴛ == ']' || ᴛ == '$' || ᴛ == '@' || ᴛ == '{' || ᴛ == '}': {
        return true;
    }}

    return false;
}

internal static bool isSpace(rune r) {
    return r == ' ' || r == '\t';
}

internal static bool isEndOfLine(rune r) {
    return r == '\r' || r == '\n';
}

internal static bool isAlphaNumeric(rune r) {
    return r == '_' || unicode.IsLetter(r) || unicode.IsDigit(r);
}

internal static bool isBool(@string s) {
    return s == "true"u8 || s == "false"u8;
}

public static (@string, error) UnquoteExtend(@string s) {
    nint n = len(s);
    if (n < 2) {
        return ("", ErrSyntax);
    }
    var quote = s[0];
    if (quote != s[n - 1]) {
        return ("", ErrSyntax);
    }
    s = s.slice(1, n - 1);

    if (quote != '"' && quote != '\'') {
        return ("", ErrSyntax);
    }

    if (!contains(s, (byte)'\\') && !contains(s, quote)) {
        return (s, default);
    }

    array<byte> runeTmp = new(4); /* utf8.UTFMax */
    var buf = new slice<byte>(0, 3 * len(s) / 2);
    while (len(s) > 0) {
        var (c, multibyte, ss, err) = strconv.UnquoteChar(s, quote);
        if (err != nil) {
            return ("", err);
        }
        s = ss;
        if (c < utf8.RuneSelf || !multibyte) {
            buf = append(buf, (byte)c);
        } else {
            nint nΔ1 = utf8.EncodeRune(runeTmp[..], c);
            buf = appendꓸꓸꓸ(buf, runeTmp.slice(0, nΔ1));
        }
    }
    return ((@string)buf, default);
}

internal static bool contains(@string s, byte c) {
    for (nint i = 0; i < len(s); i++) {
        if (s[i] == c) {
            return true;
        }
    }
    return false;
}

} // end jsonpath_package
