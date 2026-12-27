// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_type_proto = "google/protobuf/type.proto"u8;

public static readonly @string Syntax_enum_fullname = "google.protobuf.Syntax"u8;
public static readonly @string Syntax_enum_name = "Syntax"u8;

public static UntypedInt Syntax_SYNTAX_PROTO2_enum_value => 0;
public static UntypedInt Syntax_SYNTAX_PROTO3_enum_value => 1;
public static UntypedInt Syntax_SYNTAX_EDITIONS_enum_value => 2;

public static readonly protoreflect.Name Type_message_name = "Type"u8;
public static readonly protoreflect.FullName Type_message_fullname = "google.protobuf.Type"u8;

public static readonly protoreflect.Name Type_Name_field_name = "name"u8;
public static readonly protoreflect.Name Type_Fields_field_name = "fields"u8;
public static readonly protoreflect.Name Type_Oneofs_field_name = "oneofs"u8;
public static readonly protoreflect.Name Type_Options_field_name = "options"u8;
public static readonly protoreflect.Name Type_SourceContext_field_name = "source_context"u8;
public static readonly protoreflect.Name Type_Syntax_field_name = "syntax"u8;
public static readonly protoreflect.Name Type_Edition_field_name = "edition"u8;
public static readonly protoreflect.FullName Type_Name_field_fullname = "google.protobuf.Type.name"u8;
public static readonly protoreflect.FullName Type_Fields_field_fullname = "google.protobuf.Type.fields"u8;
public static readonly protoreflect.FullName Type_Oneofs_field_fullname = "google.protobuf.Type.oneofs"u8;
public static readonly protoreflect.FullName Type_Options_field_fullname = "google.protobuf.Type.options"u8;
public static readonly protoreflect.FullName Type_SourceContext_field_fullname = "google.protobuf.Type.source_context"u8;
public static readonly protoreflect.FullName Type_Syntax_field_fullname = "google.protobuf.Type.syntax"u8;
public static readonly protoreflect.FullName Type_Edition_field_fullname = "google.protobuf.Type.edition"u8;

public static protowire.Number Type_Name_field_number => 1;
public static protowire.Number Type_Fields_field_number => 2;
public static protowire.Number Type_Oneofs_field_number => 3;
public static protowire.Number Type_Options_field_number => 4;
public static protowire.Number Type_SourceContext_field_number => 5;
public static protowire.Number Type_Syntax_field_number => 6;
public static protowire.Number Type_Edition_field_number => 7;

public static readonly protoreflect.Name Field_message_name = "Field"u8;
public static readonly protoreflect.FullName Field_message_fullname = "google.protobuf.Field"u8;

public static readonly protoreflect.Name Field_Kind_field_name = "kind"u8;
public static readonly protoreflect.Name Field_Cardinality_field_name = "cardinality"u8;
public static readonly protoreflect.Name Field_Number_field_name = "number"u8;
public static readonly protoreflect.Name Field_Name_field_name = "name"u8;
public static readonly protoreflect.Name Field_TypeUrl_field_name = "type_url"u8;
public static readonly protoreflect.Name Field_OneofIndex_field_name = "oneof_index"u8;
public static readonly protoreflect.Name Field_Packed_field_name = "packed"u8;
public static readonly protoreflect.Name Field_Options_field_name = "options"u8;
public static readonly protoreflect.Name Field_JsonName_field_name = "json_name"u8;
public static readonly protoreflect.Name Field_DefaultValue_field_name = "default_value"u8;
public static readonly protoreflect.FullName Field_Kind_field_fullname = "google.protobuf.Field.kind"u8;
public static readonly protoreflect.FullName Field_Cardinality_field_fullname = "google.protobuf.Field.cardinality"u8;
public static readonly protoreflect.FullName Field_Number_field_fullname = "google.protobuf.Field.number"u8;
public static readonly protoreflect.FullName Field_Name_field_fullname = "google.protobuf.Field.name"u8;
public static readonly protoreflect.FullName Field_TypeUrl_field_fullname = "google.protobuf.Field.type_url"u8;
public static readonly protoreflect.FullName Field_OneofIndex_field_fullname = "google.protobuf.Field.oneof_index"u8;
public static readonly protoreflect.FullName Field_Packed_field_fullname = "google.protobuf.Field.packed"u8;
public static readonly protoreflect.FullName Field_Options_field_fullname = "google.protobuf.Field.options"u8;
public static readonly protoreflect.FullName Field_JsonName_field_fullname = "google.protobuf.Field.json_name"u8;
public static readonly protoreflect.FullName Field_DefaultValue_field_fullname = "google.protobuf.Field.default_value"u8;

public static protowire.Number Field_Kind_field_number => 1;
public static protowire.Number Field_Cardinality_field_number => 2;
public static protowire.Number Field_Number_field_number => 3;
public static protowire.Number Field_Name_field_number => 4;
public static protowire.Number Field_TypeUrl_field_number => 6;
public static protowire.Number Field_OneofIndex_field_number => 7;
public static protowire.Number Field_Packed_field_number => 8;
public static protowire.Number Field_Options_field_number => 9;
public static protowire.Number Field_JsonName_field_number => 10;
public static protowire.Number Field_DefaultValue_field_number => 11;

public static readonly @string Field_Kind_enum_fullname = "google.protobuf.Field.Kind"u8;
public static readonly @string Field_Kind_enum_name = "Kind"u8;

public static UntypedInt Field_TYPE_UNKNOWN_enum_value => 0;
public static UntypedInt Field_TYPE_DOUBLE_enum_value => 1;
public static UntypedInt Field_TYPE_FLOAT_enum_value => 2;
public static UntypedInt Field_TYPE_INT64_enum_value => 3;
public static UntypedInt Field_TYPE_UINT64_enum_value => 4;
public static UntypedInt Field_TYPE_INT32_enum_value => 5;
public static UntypedInt Field_TYPE_FIXED64_enum_value => 6;
public static UntypedInt Field_TYPE_FIXED32_enum_value => 7;
public static UntypedInt Field_TYPE_BOOL_enum_value => 8;
public static UntypedInt Field_TYPE_STRING_enum_value => 9;
public static UntypedInt Field_TYPE_GROUP_enum_value => 10;
public static UntypedInt Field_TYPE_MESSAGE_enum_value => 11;
public static UntypedInt Field_TYPE_BYTES_enum_value => 12;
public static UntypedInt Field_TYPE_UINT32_enum_value => 13;
public static UntypedInt Field_TYPE_ENUM_enum_value => 14;
public static UntypedInt Field_TYPE_SFIXED32_enum_value => 15;
public static UntypedInt Field_TYPE_SFIXED64_enum_value => 16;
public static UntypedInt Field_TYPE_SINT32_enum_value => 17;
public static UntypedInt Field_TYPE_SINT64_enum_value => 18;

public static readonly @string Field_Cardinality_enum_fullname = "google.protobuf.Field.Cardinality"u8;
public static readonly @string Field_Cardinality_enum_name = "Cardinality"u8;

public static UntypedInt Field_CARDINALITY_UNKNOWN_enum_value => 0;
public static UntypedInt Field_CARDINALITY_OPTIONAL_enum_value => 1;
public static UntypedInt Field_CARDINALITY_REQUIRED_enum_value => 2;
public static UntypedInt Field_CARDINALITY_REPEATED_enum_value => 3;

public static readonly protoreflect.Name Enum_message_name = "Enum"u8;
public static readonly protoreflect.FullName Enum_message_fullname = "google.protobuf.Enum"u8;

public static readonly protoreflect.Name Enum_Name_field_name = "name"u8;
public static readonly protoreflect.Name Enum_Enumvalue_field_name = "enumvalue"u8;
public static readonly protoreflect.Name Enum_Options_field_name = "options"u8;
public static readonly protoreflect.Name Enum_SourceContext_field_name = "source_context"u8;
public static readonly protoreflect.Name Enum_Syntax_field_name = "syntax"u8;
public static readonly protoreflect.Name Enum_Edition_field_name = "edition"u8;
public static readonly protoreflect.FullName Enum_Name_field_fullname = "google.protobuf.Enum.name"u8;
public static readonly protoreflect.FullName Enum_Enumvalue_field_fullname = "google.protobuf.Enum.enumvalue"u8;
public static readonly protoreflect.FullName Enum_Options_field_fullname = "google.protobuf.Enum.options"u8;
public static readonly protoreflect.FullName Enum_SourceContext_field_fullname = "google.protobuf.Enum.source_context"u8;
public static readonly protoreflect.FullName Enum_Syntax_field_fullname = "google.protobuf.Enum.syntax"u8;
public static readonly protoreflect.FullName Enum_Edition_field_fullname = "google.protobuf.Enum.edition"u8;

public static protowire.Number Enum_Name_field_number => 1;
public static protowire.Number Enum_Enumvalue_field_number => 2;
public static protowire.Number Enum_Options_field_number => 3;
public static protowire.Number Enum_SourceContext_field_number => 4;
public static protowire.Number Enum_Syntax_field_number => 5;
public static protowire.Number Enum_Edition_field_number => 6;

public static readonly protoreflect.Name EnumValue_message_name = "EnumValue"u8;
public static readonly protoreflect.FullName EnumValue_message_fullname = "google.protobuf.EnumValue"u8;

public static readonly protoreflect.Name EnumValue_Name_field_name = "name"u8;
public static readonly protoreflect.Name EnumValue_Number_field_name = "number"u8;
public static readonly protoreflect.Name EnumValue_Options_field_name = "options"u8;
public static readonly protoreflect.FullName EnumValue_Name_field_fullname = "google.protobuf.EnumValue.name"u8;
public static readonly protoreflect.FullName EnumValue_Number_field_fullname = "google.protobuf.EnumValue.number"u8;
public static readonly protoreflect.FullName EnumValue_Options_field_fullname = "google.protobuf.EnumValue.options"u8;

public static protowire.Number EnumValue_Name_field_number => 1;
public static protowire.Number EnumValue_Number_field_number => 2;
public static protowire.Number EnumValue_Options_field_number => 3;

public static readonly protoreflect.Name Option_message_name = "Option"u8;
public static readonly protoreflect.FullName Option_message_fullname = "google.protobuf.Option"u8;

public static readonly protoreflect.Name Option_Name_field_name = "name"u8;
public static readonly protoreflect.Name Option_Value_field_name = "value"u8;
public static readonly protoreflect.FullName Option_Name_field_fullname = "google.protobuf.Option.name"u8;
public static readonly protoreflect.FullName Option_Value_field_fullname = "google.protobuf.Option.value"u8;

public static protowire.Number Option_Name_field_number => 1;
public static protowire.Number Option_Value_field_number => 2;

} // end genid_package
