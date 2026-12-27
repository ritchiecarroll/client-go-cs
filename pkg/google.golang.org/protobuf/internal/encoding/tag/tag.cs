// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal.encoding;

using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using defval = global::go.google.golang.org.protobuf.@internal.encoding.defval_package;
using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using strs = global::go.google.golang.org.protobuf.@internal.strs_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.@internal.encoding;
using global::go.google.golang.org.protobuf.reflect;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;

partial class tag_package {

internal static reflect.Type byteType = reflect.TypeOf((byte)0);

public static protoreflect.FieldDescriptor Unmarshal(@string tag, reflect.Type goType, protoreflect.EnumValueDescriptors evs) {
    var f = @new<filedesc.Field>();
    f.L0.ParentFile = filedesc.SurrogateProto2;
    var packed = false;
    while (len(tag) > 0) {
        nint i = strings.IndexByte(tag, (byte)',');
        if (i < 0) {
            i = len(tag);
        }
        @string s = tag.slice(0, i);
        switch (ᐧ) {
        case {} when strings.HasPrefix(s, "name="): {
            f.L0.FullName = (protoreflect.FullName)(s[(int)(len("name="))..]);
            break;
        }
        case {} when strings.Trim(s, "0123456789") == ""u8: {
            var (n, _) = strconv.ParseUint(s, 10, 32);
            f.L1.Number = (protowire.Number)(int32)n;
            break;
        }
        case {} when s == "opt"u8: {
            f.L1.Cardinality = protoreflect.Optional;
            break;
        }
        case {} when s == "req"u8: {
            f.L1.Cardinality = protoreflect.Required;
            break;
        }
        case {} when s == "rep"u8: {
            f.L1.Cardinality = protoreflect.Repeated;
            break;
        }
        case {} when s == "varint"u8: {
            switch (goType.Kind()) {
            case var ᴛ when ᴛ == reflect.Bool: {
                f.L1.Kind = protoreflect.BoolKind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Int32: {
                f.L1.Kind = protoreflect.Int32Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Int64: {
                f.L1.Kind = protoreflect.Int64Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Uint32: {
                f.L1.Kind = protoreflect.Uint32Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Uint64: {
                f.L1.Kind = protoreflect.Uint64Kind;
                break;
            }}

            break;
        }
        case {} when s == "zigzag32"u8: {
            if (goType.Kind() == reflect.Int32) {
                f.L1.Kind = protoreflect.Sint32Kind;
            }
            break;
        }
        case {} when s == "zigzag64"u8: {
            if (goType.Kind() == reflect.Int64) {
                f.L1.Kind = protoreflect.Sint64Kind;
            }
            break;
        }
        case {} when s == "fixed32"u8: {
            switch (goType.Kind()) {
            case var ᴛ when ᴛ == reflect.Int32: {
                f.L1.Kind = protoreflect.Sfixed32Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Uint32: {
                f.L1.Kind = protoreflect.Fixed32Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Float32: {
                f.L1.Kind = protoreflect.FloatKind;
                break;
            }}

            break;
        }
        case {} when s == "fixed64"u8: {
            switch (goType.Kind()) {
            case var ᴛ when ᴛ == reflect.Int64: {
                f.L1.Kind = protoreflect.Sfixed64Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Uint64: {
                f.L1.Kind = protoreflect.Fixed64Kind;
                break;
            }
            case var ᴛ when ᴛ == reflect.Float64: {
                f.L1.Kind = protoreflect.DoubleKind;
                break;
            }}

            break;
        }
        case {} when s == "bytes"u8: {
            switch (ᐧ) {
            case {} when goType.Kind() == reflect.String: {
                f.L1.Kind = protoreflect.StringKind;
                break;
            }
            case {} when goType.Kind() == reflect.Slice && AreEqual(goType.Elem(), byteType): {
                f.L1.Kind = protoreflect.BytesKind;
                break;
            }
            default: {
                f.L1.Kind = protoreflect.MessageKind;
                break;
            }}

            break;
        }
        case {} when s == "group"u8: {
            f.L1.Kind = protoreflect.GroupKind;
            break;
        }
        case {} when strings.HasPrefix(s, "enum="): {
            f.L1.Kind = protoreflect.EnumKind;
            break;
        }
        case {} when strings.HasPrefix(s, "json="): {
            @string jsonName = s[(int)(len("json="))..];
            if (jsonName != strs.JSONCamelCase((@string)f.L0.FullName.Name())) {
                f.ᏑL1.ᏑStringName.InitJSON(jsonName);
            }
            break;
        }
        case {} when s == "packed"u8: {
            packed = true;
            break;
        }
        case {} when strings.HasPrefix(s, "def="): {
            (s, i) = (tag[(int)(len("def="))..], len(tag));
            var (v, ev, _) = defval.Unmarshal(s, f.L1.Kind, evs, defval.ΔGoTag);
            f.L1.Default = filedesc.DefaultValue(v, ev);
            break;
        }
        case {} when s == "proto3"u8: {
            f.L0.ParentFile = filedesc.SurrogateProto3;
            break;
        }}

        tag = strings.TrimPrefix(tag.slice(i), ",");
    }

    f.L1.EditionFeatures = f.L0.ParentFile.L1.EditionFeatures;
    if (packed) {
        f.L1.EditionFeatures.IsPacked = true;
    }

    if (f.L1.Kind == protoreflect.GroupKind) {
        f.L0.FullName = (protoreflect.FullName)strings.ToLower((@string)f.L0.FullName);
    }
    return new filedesc.FieldжFieldDescriptor(f);
}

public static @string Marshal(protoreflect.FieldDescriptor fd, @string enumName) {
    slice<@string> tag = default;
    switch (fd.Kind()) {
    case var ᴛ when ᴛ == protoreflect.BoolKind || ᴛ == protoreflect.EnumKind || ᴛ == protoreflect.Int32Kind || ᴛ == protoreflect.Uint32Kind || ᴛ == protoreflect.Int64Kind || ᴛ == protoreflect.Uint64Kind: {
        tag = append(tag, (@string)"varint");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sint32Kind: {
        tag = append(tag, (@string)"zigzag32");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sint64Kind: {
        tag = append(tag, (@string)"zigzag64");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed32Kind || ᴛ == protoreflect.Fixed32Kind || ᴛ == protoreflect.FloatKind: {
        tag = append(tag, (@string)"fixed32");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Sfixed64Kind || ᴛ == protoreflect.Fixed64Kind || ᴛ == protoreflect.DoubleKind: {
        tag = append(tag, (@string)"fixed64");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.StringKind || ᴛ == protoreflect.BytesKind || ᴛ == protoreflect.MessageKind: {
        tag = append(tag, (@string)"bytes");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.GroupKind: {
        tag = append(tag, (@string)"group");
        break;
    }}

    tag = append(tag, strconv.Itoa((nint)fd.Number()));
    switch (fd.Cardinality()) {
    case var ᴛ when ᴛ == protoreflect.Optional: {
        tag = append(tag, (@string)"opt");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Required: {
        tag = append(tag, (@string)"req");
        break;
    }
    case var ᴛ when ᴛ == protoreflect.Repeated: {
        tag = append(tag, (@string)"rep");
        break;
    }}

    if (fd.IsPacked()) {
        tag = append(tag, (@string)"packed");
    }
    @string name = (@string)fd.Name();
    if (fd.Kind() == protoreflect.GroupKind) {
        name = (@string)fd.Message().Name();
    }
    tag = append(tag, "name="u8 + name);
    @string jsonName = fd.JSONName(); if (jsonName != ""u8 && jsonName != name && !fd.IsExtension()) {
        tag = append(tag, "json="u8 + jsonName);
    }
    if (fd.Syntax() == protoreflect.Proto3 && !fd.IsExtension()) {
        tag = append(tag, (@string)"proto3");
    }
    if (fd.Kind() == protoreflect.EnumKind && enumName != ""u8) {
        tag = append(tag, "enum="u8 + enumName);
    }
    if (fd.ContainingOneof() != nil) {
        tag = append(tag, (@string)"oneof");
    }
    if (fd.HasDefault()) {
        var (def, _) = defval.Marshal(fd.Default(), fd.DefaultEnumValue(), fd.Kind(), defval.ΔGoTag);
        tag = append(tag, "def="u8 + def);
    }
    return strings.Join(tag, ",");
}

} // end tag_package
