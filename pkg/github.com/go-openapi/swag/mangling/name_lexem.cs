// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using bytes = bytes_package;
using strings = strings_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class mangling_package {

partial struct lexemKind /*num:uint8*/;

partial struct nameLexem {
    internal @string original;
    internal @string matchedInitialism;
    internal lexemKind kind;
}

internal static lexemKind lexemKindCasualName => /* iota */ 0;
internal static lexemKind lexemKindInitialismName => 1;

internal static nameLexem newInitialismNameLexem(@string original, @string matchedInitialism) {
    return new nameLexem(
        kind: lexemKindInitialismName,
        original: original,
        matchedInitialism: matchedInitialism
    );
}

internal static nameLexem newCasualNameLexem(@string original) {
    return new nameLexem(
        kind: lexemKindCasualName,
        original: trim(original)
    );
}

internal static bool WriteTitleized⁔(/*this*/ nameLexem l, ж<bytes.Buffer> Ꮡw, bool alwaysUpper) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (l.kind == lexemKindInitialismName) {
        w.WriteString(l.matchedInitialism);

        return true;
    }

    if (len(l.original) == 0) {
        return true;
    }

    if (len(l.original) == 1) {
        var firstByte = l.original[0];
        switch (ᐧ) {
        case {} when (byte)'A' <= firstByte && firstByte <= (byte)'Z': {
            w.WriteByte(firstByte);

            return true;
        }
        case {} when alwaysUpper && (byte)'a' <= firstByte && firstByte <= (byte)'z': {
            w.WriteByte((byte)(firstByte - 'a' + 'A'));

            return true;
        }
        default: {
            return false;
        }}

    }

    {
        var firstByte = l.original[0]; if (firstByte < utf8.RuneSelf) {
            switch (ᐧ) {
            case {} when (byte)'A' <= firstByte && firstByte <= (byte)'Z': {
                w.WriteString(l.original);

                return true;
            }
            case {} when (byte)'a' <= firstByte && firstByte <= (byte)'z': {
                w.WriteByte((byte)(firstByte - 'a' + 'A'));
                w.WriteString(l.original[1..]);

                return true;
            }
            default: {
                return false;
            }}

        }
    }

    var (firstRune, idx) = utf8.DecodeRuneInString(l.original);
    if (!unicode.IsLetter(firstRune) || !unicode.IsUpper(unicode.ToUpper(firstRune))) {
        return false;
    }

    @string rest = l.original.slice(idx);
    w.WriteRune(unicode.ToUpper(firstRune));
    w.WriteString(strings.ToLower(rest));

    return true;
}

internal static bool WriteLower⁔(/*this*/ nameLexem l, ж<bytes.Buffer> Ꮡw, bool alwaysLower) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (l.kind == lexemKindInitialismName) {
        w.WriteString(lower(l.matchedInitialism));

        return true;
    }

    if (len(l.original) == 0) {
        return true;
    }

    if (len(l.original) == 1) {
        var firstByte = l.original[0];
        switch (ᐧ) {
        case {} when (byte)'a' <= firstByte && firstByte <= (byte)'z': {
            w.WriteByte(firstByte);

            return true;
        }
        case {} when alwaysLower && (byte)'A' <= firstByte && firstByte <= (byte)'Z': {
            w.WriteByte((byte)(firstByte - 'A' + 'a'));

            return true;
        }
        default: {
            return false;
        }}

    }

    {
        var firstByte = l.original[0]; if (firstByte < utf8.RuneSelf) {
            switch (ᐧ) {
            case {} when (byte)'a' <= firstByte && firstByte <= (byte)'z': {
                w.WriteString(l.original);

                return true;
            }
            case {} when (byte)'A' <= firstByte && firstByte <= (byte)'Z': {
                w.WriteByte((byte)(firstByte - 'A' + 'a'));
                w.WriteString(l.original[1..]);

                return true;
            }
            default: {
                return false;
            }}

        }
    }

    var (firstRune, idx) = utf8.DecodeRuneInString(l.original);
    if (!unicode.IsLetter(firstRune) || !unicode.IsLower(unicode.ToLower(firstRune))) {
        return false;
    }

    @string rest = l.original.slice(idx);
    w.WriteRune(unicode.ToLower(firstRune));
    w.WriteString(rest);

    return true;
}

internal static @string GetOriginal⁔(/*this*/ nameLexem l) {
    return l.original;
}

internal static bool IsInitialism⁔(/*this*/ nameLexem l) {
    return l.kind == lexemKindInitialismName;
}

} // end mangling_package
