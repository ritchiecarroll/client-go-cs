// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_go_features_proto = "google/protobuf/go_features.proto"u8;

public static readonly protoreflect.Name GoFeatures_message_name = "GoFeatures"u8;
public static readonly protoreflect.FullName GoFeatures_message_fullname = "pb.GoFeatures"u8;

public static readonly protoreflect.Name GoFeatures_LegacyUnmarshalJsonEnum_field_name = "legacy_unmarshal_json_enum"u8;
public static readonly protoreflect.Name GoFeatures_ApiLevel_field_name = "api_level"u8;
public static readonly protoreflect.Name GoFeatures_StripEnumPrefix_field_name = "strip_enum_prefix"u8;
public static readonly protoreflect.FullName GoFeatures_LegacyUnmarshalJsonEnum_field_fullname = "pb.GoFeatures.legacy_unmarshal_json_enum"u8;
public static readonly protoreflect.FullName GoFeatures_ApiLevel_field_fullname = "pb.GoFeatures.api_level"u8;
public static readonly protoreflect.FullName GoFeatures_StripEnumPrefix_field_fullname = "pb.GoFeatures.strip_enum_prefix"u8;

public static protowire.Number GoFeatures_LegacyUnmarshalJsonEnum_field_number => 1;
public static protowire.Number GoFeatures_ApiLevel_field_number => 2;
public static protowire.Number GoFeatures_StripEnumPrefix_field_number => 3;

public static readonly @string GoFeatures_APILevel_enum_fullname = "pb.GoFeatures.APILevel"u8;
public static readonly @string GoFeatures_APILevel_enum_name = "APILevel"u8;

public static UntypedInt GoFeatures_API_LEVEL_UNSPECIFIED_enum_value => 0;
public static UntypedInt GoFeatures_API_OPEN_enum_value => 1;
public static UntypedInt GoFeatures_API_HYBRID_enum_value => 2;
public static UntypedInt GoFeatures_API_OPAQUE_enum_value => 3;

public static readonly @string GoFeatures_StripEnumPrefix_enum_fullname = "pb.GoFeatures.StripEnumPrefix"u8;
public static readonly @string GoFeatures_StripEnumPrefix_enum_name = "StripEnumPrefix"u8;

public static UntypedInt GoFeatures_STRIP_ENUM_PREFIX_UNSPECIFIED_enum_value => 0;
public static UntypedInt GoFeatures_STRIP_ENUM_PREFIX_KEEP_enum_value => 1;
public static UntypedInt GoFeatures_STRIP_ENUM_PREFIX_GENERATE_BOTH_enum_value => 2;
public static UntypedInt GoFeatures_STRIP_ENUM_PREFIX_STRIP_enum_value => 3;

public static protowire.Number FeatureSet_Go_ext_number => 1002;

} // end genid_package
