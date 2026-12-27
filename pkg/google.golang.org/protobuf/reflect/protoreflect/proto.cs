// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using doNotImplement = go.google.golang.org.protobuf.@internal.pragma_package.DoNotImplement;
global using FieldNumber = go.google.golang.org.protobuf.encoding.protowire_package.Number;

namespace go.google.golang.org.protobuf.reflect;

using fmt = fmt_package;
using strings = strings_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using go.google.golang.org.protobuf.@internal;
using go.google.golang.org.protobuf.encoding;

partial class protoreflect_package {

partial interface ProtoMessage {
    Message ProtoReflect();
}

partial struct Syntax /*num:int8*/;

public partial struct syntax /*num:int8*/;

public static Syntax Proto2 => 2;
public static Syntax Proto3 => 3;
public static Syntax Editions => 4;

internal static bool IsValid⁔(/*this*/ Syntax s) {
    switch (s) {
    case var ᴛ when ᴛ == Proto2 || ᴛ == Proto3 || ᴛ == Editions: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static @string String⁔(/*this*/ Syntax s) {
    switch (s) {
    case var ᴛ when ᴛ == Proto2: {
        return "proto2";
    }
    case var ᴛ when ᴛ == Proto3: {
        return "proto3";
    }
    case var ᴛ when ᴛ == Editions: {
        return "editions";
    }
    default: {
        return fmt.Sprintf("<unknown:%d>"u8, s);
    }}

}

internal static @string GoString⁔(/*this*/ Syntax s) {
    switch (s) {
    case var ᴛ when ᴛ == Proto2: {
        return "Proto2";
    }
    case var ᴛ when ᴛ == Proto3: {
        return "Proto3";
    }
    default: {
        return fmt.Sprintf("Syntax(%d)"u8, s);
    }}

}

partial struct Cardinality /*num:int8*/;

public partial struct cardinality /*num:int8*/;

public static Cardinality Optional => 1;
public static Cardinality Required => 2;
public static Cardinality Repeated => 3;

internal static bool IsValid⁔(/*this*/ Cardinality c) {
    switch (c) {
    case var ᴛ when ᴛ == Optional || ᴛ == Required || ᴛ == Repeated: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static @string String⁔(/*this*/ Cardinality c) {
    switch (c) {
    case var ᴛ when ᴛ == Optional: {
        return "optional";
    }
    case var ᴛ when ᴛ == Required: {
        return "required";
    }
    case var ᴛ when ᴛ == Repeated: {
        return "repeated";
    }
    default: {
        return fmt.Sprintf("<unknown:%d>"u8, c);
    }}

}

internal static @string GoString⁔(/*this*/ Cardinality c) {
    switch (c) {
    case var ᴛ when ᴛ == Optional: {
        return "Optional";
    }
    case var ᴛ when ᴛ == Required: {
        return "Required";
    }
    case var ᴛ when ᴛ == Repeated: {
        return "Repeated";
    }
    default: {
        return fmt.Sprintf("Cardinality(%d)"u8, c);
    }}

}

partial struct Kind /*num:int8*/;

public partial struct kind /*num:int8*/;

public static Kind BoolKind => 8;
public static Kind EnumKind => 14;
public static Kind Int32Kind => 5;
public static Kind Sint32Kind => 17;
public static Kind Uint32Kind => 13;
public static Kind Int64Kind => 3;
public static Kind Sint64Kind => 18;
public static Kind Uint64Kind => 4;
public static Kind Sfixed32Kind => 15;
public static Kind Fixed32Kind => 7;
public static Kind FloatKind => 2;
public static Kind Sfixed64Kind => 16;
public static Kind Fixed64Kind => 6;
public static Kind DoubleKind => 1;
public static Kind StringKind => 9;
public static Kind BytesKind => 12;
public static Kind MessageKind => 11;
public static Kind GroupKind => 10;

internal static bool IsValid⁔(/*this*/ Kind k) {
    switch (k) {
    case var ᴛ when ᴛ == BoolKind || ᴛ == EnumKind || ᴛ == Int32Kind || ᴛ == Sint32Kind || ᴛ == Uint32Kind || ᴛ == Int64Kind || ᴛ == Sint64Kind || ᴛ == Uint64Kind || ᴛ == Sfixed32Kind || ᴛ == Fixed32Kind || ᴛ == FloatKind || ᴛ == Sfixed64Kind || ᴛ == Fixed64Kind || ᴛ == DoubleKind || ᴛ == StringKind || ᴛ == BytesKind || ᴛ == MessageKind || ᴛ == GroupKind: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static @string String⁔(/*this*/ Kind k) {
    switch (k) {
    case var ᴛ when ᴛ == BoolKind: {
        return "bool";
    }
    case var ᴛ when ᴛ == EnumKind: {
        return "enum";
    }
    case var ᴛ when ᴛ == Int32Kind: {
        return "int32";
    }
    case var ᴛ when ᴛ == Sint32Kind: {
        return "sint32";
    }
    case var ᴛ when ᴛ == Uint32Kind: {
        return "uint32";
    }
    case var ᴛ when ᴛ == Int64Kind: {
        return "int64";
    }
    case var ᴛ when ᴛ == Sint64Kind: {
        return "sint64";
    }
    case var ᴛ when ᴛ == Uint64Kind: {
        return "uint64";
    }
    case var ᴛ when ᴛ == Sfixed32Kind: {
        return "sfixed32";
    }
    case var ᴛ when ᴛ == Fixed32Kind: {
        return "fixed32";
    }
    case var ᴛ when ᴛ == FloatKind: {
        return "float";
    }
    case var ᴛ when ᴛ == Sfixed64Kind: {
        return "sfixed64";
    }
    case var ᴛ when ᴛ == Fixed64Kind: {
        return "fixed64";
    }
    case var ᴛ when ᴛ == DoubleKind: {
        return "double";
    }
    case var ᴛ when ᴛ == StringKind: {
        return "string";
    }
    case var ᴛ when ᴛ == BytesKind: {
        return "bytes";
    }
    case var ᴛ when ᴛ == MessageKind: {
        return "message";
    }
    case var ᴛ when ᴛ == GroupKind: {
        return "group";
    }
    default: {
        return fmt.Sprintf("<unknown:%d>"u8, k);
    }}

}

internal static @string GoString⁔(/*this*/ Kind k) {
    switch (k) {
    case var ᴛ when ᴛ == BoolKind: {
        return "BoolKind";
    }
    case var ᴛ when ᴛ == EnumKind: {
        return "EnumKind";
    }
    case var ᴛ when ᴛ == Int32Kind: {
        return "Int32Kind";
    }
    case var ᴛ when ᴛ == Sint32Kind: {
        return "Sint32Kind";
    }
    case var ᴛ when ᴛ == Uint32Kind: {
        return "Uint32Kind";
    }
    case var ᴛ when ᴛ == Int64Kind: {
        return "Int64Kind";
    }
    case var ᴛ when ᴛ == Sint64Kind: {
        return "Sint64Kind";
    }
    case var ᴛ when ᴛ == Uint64Kind: {
        return "Uint64Kind";
    }
    case var ᴛ when ᴛ == Sfixed32Kind: {
        return "Sfixed32Kind";
    }
    case var ᴛ when ᴛ == Fixed32Kind: {
        return "Fixed32Kind";
    }
    case var ᴛ when ᴛ == FloatKind: {
        return "FloatKind";
    }
    case var ᴛ when ᴛ == Sfixed64Kind: {
        return "Sfixed64Kind";
    }
    case var ᴛ when ᴛ == Fixed64Kind: {
        return "Fixed64Kind";
    }
    case var ᴛ when ᴛ == DoubleKind: {
        return "DoubleKind";
    }
    case var ᴛ when ᴛ == StringKind: {
        return "StringKind";
    }
    case var ᴛ when ᴛ == BytesKind: {
        return "BytesKind";
    }
    case var ᴛ when ᴛ == MessageKind: {
        return "MessageKind";
    }
    case var ᴛ when ᴛ == GroupKind: {
        return "GroupKind";
    }
    default: {
        return fmt.Sprintf("Kind(%d)"u8, k);
    }}

}

partial interface FieldNumbers :
    doNotImplement
{
    nint Len();
    FieldNumber Get(nint i);
    bool Has(FieldNumber n);
}

partial interface FieldRanges :
    doNotImplement
{
    nint Len();
    [return: GoSigDims("func()([2])")] array<FieldNumber> Get(nint i);
    bool Has(FieldNumber n);
}

partial struct EnumNumber /*num:int32*/;

partial interface EnumRanges :
    doNotImplement
{
    nint Len();
    [return: GoSigDims("func()([2])")] array<EnumNumber> Get(nint i);
    bool Has(EnumNumber n);
}

partial struct Name /*@string*/;

internal static bool IsValid⁔(/*this*/ Name s) {
    return consumeIdent((@string)s) == len(s);
}

partial interface Names :
    doNotImplement
{
    nint Len();
    Name Get(nint i);
    bool Has(Name s);
}

partial struct FullName /*@string*/;

internal static bool IsValid⁔(/*this*/ FullName s) {
    nint i = consumeIdent((@string)s);
    if (i < 0) {
        return false;
    }
    while (len(s) > i) {
        if (s[i] != '.') {
            return false;
        }
        i++;
        nint n = consumeIdent((@string)(s.slice(i)));
        if (n < 0) {
            return false;
        }
        i += n;
    }
    return true;
}

internal static nint /*i*/ consumeIdent(@string s) {
    nint i = default;

    if (len(s) == 0 || !isLetter(s[i])) {
        return -1;
    }
    i++;
    while (len(s) > i && isLetterDigit(s[i])) {
        i++;
    }
    return i;
}
internal static bool isLetter(byte c) {
    return c == '_' || ('a' <= c && c <= 'z') || ('A' <= c && c <= 'Z');
}
internal static bool isLetterDigit(byte c) {
    return isLetter(c) || ('0' <= c && c <= '9');
}

internal static Name Name⁔(/*this*/ FullName n) {
    nint i = strings.LastIndexByte((@string)n, (byte)'.'); if (i >= 0) {
        return (Name)(@string)(n.slice(i + 1));
    }
    return (Name)(@string)n;
}

internal static FullName Parent⁔(/*this*/ FullName n) {
    nint i = strings.LastIndexByte((@string)n, (byte)'.'); if (i >= 0) {
        return n.slice(0, i);
    }
    return (@string)""u8;
}

internal static FullName Append⁔(/*this*/ FullName n, Name s) {
    if (n == ""u8) {
        return (FullName)(@string)s;
    }
    return n + "."u8 + ((FullName)(@string)s);
}

} // end protoreflect_package
