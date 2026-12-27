// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using fmt = fmt_package;
using protowire = global::go.google.golang.org.protobuf.encoding.protowire_package;
using editiondefaults = global::go.google.golang.org.protobuf.@internal.editiondefaults_package;
using genid = global::go.google.golang.org.protobuf.@internal.genid_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.encoding;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

internal static map<Edition, EditionFeatures> defaultsCache = new map<Edition, EditionFeatures>();
internal static slice<Edition> defaultsKeys = [];

internal static void init() {
    unmarshalEditionDefaults(editiondefaults.Defaults);
    var evalᴛ1 = getFeaturesFor(EditionProto2);
    SurrogateProto2.L1.EditionFeatures = evalᴛ1;
    var evalᴛ2 = getFeaturesFor(EditionProto3);
    SurrogateProto3.L1.EditionFeatures = evalᴛ2;
    var evalᴛ3 = getFeaturesFor(Edition2023);
    SurrogateEdition2023.L1.EditionFeatures = evalᴛ3;
}

internal static EditionFeatures unmarshalGoFeature(slice<byte> b, EditionFeatures parent) {
    while (len(b) > 0) {
        var (num, _, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (num) {
        case var ᴛ when ᴛ == genid.GoFeatures_LegacyUnmarshalJsonEnum_field_number: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            parent.GenerateLegacyUnmarshalJSON = protowire.DecodeBool(v);
            break;
        }
        case var ᴛ when ᴛ == genid.GoFeatures_ApiLevel_field_number: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            parent.APILevel = (nint)v;
            break;
        }
        case var ᴛ when ᴛ == genid.GoFeatures_StripEnumPrefix_field_number: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            parent.StripEnumPrefix = (nint)v;
            break;
        }
        default: {
            throw panic(fmt.Sprintf("unknown field number %d while unmarshalling GoFeatures"u8, num));
            break;
        }}

    }
    return parent;
}

internal static EditionFeatures unmarshalFeatureSet(slice<byte> b, EditionFeatures parent) {
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_FieldPresence_field_number: {
                parent.IsFieldPresence = v == genid.FeatureSet_EXPLICIT_enum_value || v == genid.FeatureSet_LEGACY_REQUIRED_enum_value;
                parent.IsLegacyRequired = v == genid.FeatureSet_LEGACY_REQUIRED_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_EnumType_field_number: {
                parent.IsOpenEnum = v == genid.FeatureSet_OPEN_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_RepeatedFieldEncoding_field_number: {
                parent.IsPacked = v == genid.FeatureSet_PACKED_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_Utf8Validation_field_number: {
                parent.IsUTF8Validated = v == genid.FeatureSet_VERIFY_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_MessageEncoding_field_number: {
                parent.IsDelimitedEncoded = v == genid.FeatureSet_DELIMITED_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_JsonFormat_field_number: {
                parent.IsJSONCompliant = v == genid.FeatureSet_ALLOW_enum_value;
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_EnforceNamingStyle_field_number: {
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_DefaultSymbolVisibility_field_number: {
                break;
            }
            default: {
                throw panic(fmt.Sprintf("unknown field number %d while unmarshalling FeatureSet"u8, num));
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FeatureSet_Go_ext_number: {
                parent = unmarshalGoFeature(v, parent);
                break;
            }}

            break;
        }}

    }

    return parent;
}

internal static EditionFeatures featuresFromParentDesc(protoreflect.Descriptor parentDesc) {
    EditionFeatures parentFS = default;
    switch (parentDesc.type()) {
    case ж<File> p: {
        parentFS = p.L1.EditionFeatures;
        break;
    }
    case ж<Message> p: {
        parentFS = p.L1.EditionFeatures;
        break;
    }
    default: {
        var p = parentDesc;
        throw panic(fmt.Sprintf("unknown parent type %T"u8, parentDesc));
        break;
    }}
    return parentFS;
}

internal static void unmarshalEditionDefault(slice<byte> b) {
    Edition ed = default;
    EditionFeatures fs = default;
    while (len(b) > 0) {
        var (num, typ, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (typ) {
        case var ᴛ when ᴛ == protowire.VarintType: {
            var (v, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FeatureSetDefaults_FeatureSetEditionDefault_Edition_field_number: {
                ed = (Edition)(int32)v;
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == protowire.BytesType: {
            var (v, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            switch (num) {
            case var ᴛ2 when ᴛ2 == genid.FeatureSetDefaults_FeatureSetEditionDefault_FixedFeatures_field_number: {
                fs = unmarshalFeatureSet(v, fs);
                break;
            }
            case var ᴛ2 when ᴛ2 == genid.FeatureSetDefaults_FeatureSetEditionDefault_OverridableFeatures_field_number: {
                fs = unmarshalFeatureSet(v, fs);
                break;
            }}

            break;
        }}

    }
    defaultsCache[ed] = fs;
    defaultsKeys = append(defaultsKeys, ed);
}

internal static void unmarshalEditionDefaults(slice<byte> b) {
    while (len(b) > 0) {
        var (num, _, n) = protowire.ConsumeTag(b);
        b = b.slice(n);
        switch (num) {
        case var ᴛ when ᴛ == genid.FeatureSetDefaults_Defaults_field_number: {
            var (def, m) = protowire.ConsumeBytes(b);
            b = b.slice(m);
            unmarshalEditionDefault(def);
            break;
        }
        case var ᴛ when ᴛ == genid.FeatureSetDefaults_MinimumEdition_field_number || ᴛ == genid.FeatureSetDefaults_MaximumEdition_field_number: {
            var (_, m) = protowire.ConsumeVarint(b);
            b = b.slice(m);
            break;
        }
        default: {
            throw panic(fmt.Sprintf("unknown field number %d while unmarshalling EditionDefault"u8, num));
            break;
        }}

    }
}

internal static EditionFeatures getFeaturesFor(Edition ed) {
    var match = EditionUnknown;
    foreach (var (_, key) in range(defaultsKeys)) {
        if (key > ed) {
            break;
        }
        match = key;
    }
    if (match == EditionUnknown) {
        throw panic(fmt.Sprintf("unsupported edition: %v"u8, ed));
    }
    return defaultsCache[match];
}

} // end filedesc_package
