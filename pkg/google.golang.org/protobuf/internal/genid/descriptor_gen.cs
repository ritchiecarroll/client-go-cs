// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_descriptor_proto = "google/protobuf/descriptor.proto"u8;

public static readonly @string Edition_enum_fullname = "google.protobuf.Edition"u8;
public static readonly @string Edition_enum_name = "Edition"u8;

public static UntypedInt Edition_EDITION_UNKNOWN_enum_value => 0;
public static UntypedInt Edition_EDITION_LEGACY_enum_value => 900;
public static UntypedInt Edition_EDITION_PROTO2_enum_value => 998;
public static UntypedInt Edition_EDITION_PROTO3_enum_value => 999;
public static UntypedInt Edition_EDITION_2023_enum_value => 1000;
public static UntypedInt Edition_EDITION_2024_enum_value => 1001;
public static UntypedInt Edition_EDITION_UNSTABLE_enum_value => 9999;
public static UntypedInt Edition_EDITION_1_TEST_ONLY_enum_value => 1;
public static UntypedInt Edition_EDITION_2_TEST_ONLY_enum_value => 2;
public static UntypedInt Edition_EDITION_99997_TEST_ONLY_enum_value => 99997;
public static UntypedInt Edition_EDITION_99998_TEST_ONLY_enum_value => 99998;
public static UntypedInt Edition_EDITION_99999_TEST_ONLY_enum_value => 99999;
public static UntypedInt Edition_EDITION_MAX_enum_value => 2147483647;

public static readonly @string SymbolVisibility_enum_fullname = "google.protobuf.SymbolVisibility"u8;
public static readonly @string SymbolVisibility_enum_name = "SymbolVisibility"u8;

public static UntypedInt SymbolVisibility_VISIBILITY_UNSET_enum_value => 0;
public static UntypedInt SymbolVisibility_VISIBILITY_LOCAL_enum_value => 1;
public static UntypedInt SymbolVisibility_VISIBILITY_EXPORT_enum_value => 2;

public static readonly protoreflect.Name FileDescriptorSet_message_name = "FileDescriptorSet"u8;
public static readonly protoreflect.FullName FileDescriptorSet_message_fullname = "google.protobuf.FileDescriptorSet"u8;

public static readonly protoreflect.Name FileDescriptorSet_File_field_name = "file"u8;
public static readonly protoreflect.FullName FileDescriptorSet_File_field_fullname = "google.protobuf.FileDescriptorSet.file"u8;

public static protowire.Number FileDescriptorSet_File_field_number => 1;

public static readonly protoreflect.Name FileDescriptorProto_message_name = "FileDescriptorProto"u8;
public static readonly protoreflect.FullName FileDescriptorProto_message_fullname = "google.protobuf.FileDescriptorProto"u8;

public static readonly protoreflect.Name FileDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name FileDescriptorProto_Package_field_name = "package"u8;
public static readonly protoreflect.Name FileDescriptorProto_Dependency_field_name = "dependency"u8;
public static readonly protoreflect.Name FileDescriptorProto_PublicDependency_field_name = "public_dependency"u8;
public static readonly protoreflect.Name FileDescriptorProto_WeakDependency_field_name = "weak_dependency"u8;
public static readonly protoreflect.Name FileDescriptorProto_OptionDependency_field_name = "option_dependency"u8;
public static readonly protoreflect.Name FileDescriptorProto_MessageType_field_name = "message_type"u8;
public static readonly protoreflect.Name FileDescriptorProto_EnumType_field_name = "enum_type"u8;
public static readonly protoreflect.Name FileDescriptorProto_Service_field_name = "service"u8;
public static readonly protoreflect.Name FileDescriptorProto_Extension_field_name = "extension"u8;
public static readonly protoreflect.Name FileDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.Name FileDescriptorProto_SourceCodeInfo_field_name = "source_code_info"u8;
public static readonly protoreflect.Name FileDescriptorProto_Syntax_field_name = "syntax"u8;
public static readonly protoreflect.Name FileDescriptorProto_Edition_field_name = "edition"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Name_field_fullname = "google.protobuf.FileDescriptorProto.name"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Package_field_fullname = "google.protobuf.FileDescriptorProto.package"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Dependency_field_fullname = "google.protobuf.FileDescriptorProto.dependency"u8;
public static readonly protoreflect.FullName FileDescriptorProto_PublicDependency_field_fullname = "google.protobuf.FileDescriptorProto.public_dependency"u8;
public static readonly protoreflect.FullName FileDescriptorProto_WeakDependency_field_fullname = "google.protobuf.FileDescriptorProto.weak_dependency"u8;
public static readonly protoreflect.FullName FileDescriptorProto_OptionDependency_field_fullname = "google.protobuf.FileDescriptorProto.option_dependency"u8;
public static readonly protoreflect.FullName FileDescriptorProto_MessageType_field_fullname = "google.protobuf.FileDescriptorProto.message_type"u8;
public static readonly protoreflect.FullName FileDescriptorProto_EnumType_field_fullname = "google.protobuf.FileDescriptorProto.enum_type"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Service_field_fullname = "google.protobuf.FileDescriptorProto.service"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Extension_field_fullname = "google.protobuf.FileDescriptorProto.extension"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Options_field_fullname = "google.protobuf.FileDescriptorProto.options"u8;
public static readonly protoreflect.FullName FileDescriptorProto_SourceCodeInfo_field_fullname = "google.protobuf.FileDescriptorProto.source_code_info"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Syntax_field_fullname = "google.protobuf.FileDescriptorProto.syntax"u8;
public static readonly protoreflect.FullName FileDescriptorProto_Edition_field_fullname = "google.protobuf.FileDescriptorProto.edition"u8;

public static protowire.Number FileDescriptorProto_Name_field_number => 1;
public static protowire.Number FileDescriptorProto_Package_field_number => 2;
public static protowire.Number FileDescriptorProto_Dependency_field_number => 3;
public static protowire.Number FileDescriptorProto_PublicDependency_field_number => 10;
public static protowire.Number FileDescriptorProto_WeakDependency_field_number => 11;
public static protowire.Number FileDescriptorProto_OptionDependency_field_number => 15;
public static protowire.Number FileDescriptorProto_MessageType_field_number => 4;
public static protowire.Number FileDescriptorProto_EnumType_field_number => 5;
public static protowire.Number FileDescriptorProto_Service_field_number => 6;
public static protowire.Number FileDescriptorProto_Extension_field_number => 7;
public static protowire.Number FileDescriptorProto_Options_field_number => 8;
public static protowire.Number FileDescriptorProto_SourceCodeInfo_field_number => 9;
public static protowire.Number FileDescriptorProto_Syntax_field_number => 12;
public static protowire.Number FileDescriptorProto_Edition_field_number => 14;

public static readonly protoreflect.Name DescriptorProto_message_name = "DescriptorProto"u8;
public static readonly protoreflect.FullName DescriptorProto_message_fullname = "google.protobuf.DescriptorProto"u8;

public static readonly protoreflect.Name DescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name DescriptorProto_Field_field_name = "field"u8;
public static readonly protoreflect.Name DescriptorProto_Extension_field_name = "extension"u8;
public static readonly protoreflect.Name DescriptorProto_NestedType_field_name = "nested_type"u8;
public static readonly protoreflect.Name DescriptorProto_EnumType_field_name = "enum_type"u8;
public static readonly protoreflect.Name DescriptorProto_ExtensionRange_field_name = "extension_range"u8;
public static readonly protoreflect.Name DescriptorProto_OneofDecl_field_name = "oneof_decl"u8;
public static readonly protoreflect.Name DescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.Name DescriptorProto_ReservedRange_field_name = "reserved_range"u8;
public static readonly protoreflect.Name DescriptorProto_ReservedName_field_name = "reserved_name"u8;
public static readonly protoreflect.Name DescriptorProto_Visibility_field_name = "visibility"u8;
public static readonly protoreflect.FullName DescriptorProto_Name_field_fullname = "google.protobuf.DescriptorProto.name"u8;
public static readonly protoreflect.FullName DescriptorProto_Field_field_fullname = "google.protobuf.DescriptorProto.field"u8;
public static readonly protoreflect.FullName DescriptorProto_Extension_field_fullname = "google.protobuf.DescriptorProto.extension"u8;
public static readonly protoreflect.FullName DescriptorProto_NestedType_field_fullname = "google.protobuf.DescriptorProto.nested_type"u8;
public static readonly protoreflect.FullName DescriptorProto_EnumType_field_fullname = "google.protobuf.DescriptorProto.enum_type"u8;
public static readonly protoreflect.FullName DescriptorProto_ExtensionRange_field_fullname = "google.protobuf.DescriptorProto.extension_range"u8;
public static readonly protoreflect.FullName DescriptorProto_OneofDecl_field_fullname = "google.protobuf.DescriptorProto.oneof_decl"u8;
public static readonly protoreflect.FullName DescriptorProto_Options_field_fullname = "google.protobuf.DescriptorProto.options"u8;
public static readonly protoreflect.FullName DescriptorProto_ReservedRange_field_fullname = "google.protobuf.DescriptorProto.reserved_range"u8;
public static readonly protoreflect.FullName DescriptorProto_ReservedName_field_fullname = "google.protobuf.DescriptorProto.reserved_name"u8;
public static readonly protoreflect.FullName DescriptorProto_Visibility_field_fullname = "google.protobuf.DescriptorProto.visibility"u8;

public static protowire.Number DescriptorProto_Name_field_number => 1;
public static protowire.Number DescriptorProto_Field_field_number => 2;
public static protowire.Number DescriptorProto_Extension_field_number => 6;
public static protowire.Number DescriptorProto_NestedType_field_number => 3;
public static protowire.Number DescriptorProto_EnumType_field_number => 4;
public static protowire.Number DescriptorProto_ExtensionRange_field_number => 5;
public static protowire.Number DescriptorProto_OneofDecl_field_number => 8;
public static protowire.Number DescriptorProto_Options_field_number => 7;
public static protowire.Number DescriptorProto_ReservedRange_field_number => 9;
public static protowire.Number DescriptorProto_ReservedName_field_number => 10;
public static protowire.Number DescriptorProto_Visibility_field_number => 11;

public static readonly protoreflect.Name DescriptorProto_ExtensionRange_message_name = "ExtensionRange"u8;
public static readonly protoreflect.FullName DescriptorProto_ExtensionRange_message_fullname = "google.protobuf.DescriptorProto.ExtensionRange"u8;

public static readonly protoreflect.Name DescriptorProto_ExtensionRange_Start_field_name = "start"u8;
public static readonly protoreflect.Name DescriptorProto_ExtensionRange_End_field_name = "end"u8;
public static readonly protoreflect.Name DescriptorProto_ExtensionRange_Options_field_name = "options"u8;
public static readonly protoreflect.FullName DescriptorProto_ExtensionRange_Start_field_fullname = "google.protobuf.DescriptorProto.ExtensionRange.start"u8;
public static readonly protoreflect.FullName DescriptorProto_ExtensionRange_End_field_fullname = "google.protobuf.DescriptorProto.ExtensionRange.end"u8;
public static readonly protoreflect.FullName DescriptorProto_ExtensionRange_Options_field_fullname = "google.protobuf.DescriptorProto.ExtensionRange.options"u8;

public static protowire.Number DescriptorProto_ExtensionRange_Start_field_number => 1;
public static protowire.Number DescriptorProto_ExtensionRange_End_field_number => 2;
public static protowire.Number DescriptorProto_ExtensionRange_Options_field_number => 3;

public static readonly protoreflect.Name DescriptorProto_ReservedRange_message_name = "ReservedRange"u8;
public static readonly protoreflect.FullName DescriptorProto_ReservedRange_message_fullname = "google.protobuf.DescriptorProto.ReservedRange"u8;

public static readonly protoreflect.Name DescriptorProto_ReservedRange_Start_field_name = "start"u8;
public static readonly protoreflect.Name DescriptorProto_ReservedRange_End_field_name = "end"u8;
public static readonly protoreflect.FullName DescriptorProto_ReservedRange_Start_field_fullname = "google.protobuf.DescriptorProto.ReservedRange.start"u8;
public static readonly protoreflect.FullName DescriptorProto_ReservedRange_End_field_fullname = "google.protobuf.DescriptorProto.ReservedRange.end"u8;

public static protowire.Number DescriptorProto_ReservedRange_Start_field_number => 1;
public static protowire.Number DescriptorProto_ReservedRange_End_field_number => 2;

public static readonly protoreflect.Name ExtensionRangeOptions_message_name = "ExtensionRangeOptions"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_message_fullname = "google.protobuf.ExtensionRangeOptions"u8;

public static readonly protoreflect.Name ExtensionRangeOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_field_name = "declaration"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Verification_field_name = "verification"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_UninterpretedOption_field_fullname = "google.protobuf.ExtensionRangeOptions.uninterpreted_option"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_field_fullname = "google.protobuf.ExtensionRangeOptions.declaration"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Features_field_fullname = "google.protobuf.ExtensionRangeOptions.features"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Verification_field_fullname = "google.protobuf.ExtensionRangeOptions.verification"u8;

public static protowire.Number ExtensionRangeOptions_UninterpretedOption_field_number => 999;
public static protowire.Number ExtensionRangeOptions_Declaration_field_number => 2;
public static protowire.Number ExtensionRangeOptions_Features_field_number => 50;
public static protowire.Number ExtensionRangeOptions_Verification_field_number => 3;

public static readonly @string ExtensionRangeOptions_VerificationState_enum_fullname = "google.protobuf.ExtensionRangeOptions.VerificationState"u8;
public static readonly @string ExtensionRangeOptions_VerificationState_enum_name = "VerificationState"u8;

public static UntypedInt ExtensionRangeOptions_DECLARATION_enum_value => 0;
public static UntypedInt ExtensionRangeOptions_UNVERIFIED_enum_value => 1;

public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_message_name = "Declaration"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_message_fullname = "google.protobuf.ExtensionRangeOptions.Declaration"u8;

public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_Number_field_name = "number"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_FullName_field_name = "full_name"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_Type_field_name = "type"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_Reserved_field_name = "reserved"u8;
public static readonly protoreflect.Name ExtensionRangeOptions_Declaration_Repeated_field_name = "repeated"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_Number_field_fullname = "google.protobuf.ExtensionRangeOptions.Declaration.number"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_FullName_field_fullname = "google.protobuf.ExtensionRangeOptions.Declaration.full_name"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_Type_field_fullname = "google.protobuf.ExtensionRangeOptions.Declaration.type"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_Reserved_field_fullname = "google.protobuf.ExtensionRangeOptions.Declaration.reserved"u8;
public static readonly protoreflect.FullName ExtensionRangeOptions_Declaration_Repeated_field_fullname = "google.protobuf.ExtensionRangeOptions.Declaration.repeated"u8;

public static protowire.Number ExtensionRangeOptions_Declaration_Number_field_number => 1;
public static protowire.Number ExtensionRangeOptions_Declaration_FullName_field_number => 2;
public static protowire.Number ExtensionRangeOptions_Declaration_Type_field_number => 3;
public static protowire.Number ExtensionRangeOptions_Declaration_Reserved_field_number => 5;
public static protowire.Number ExtensionRangeOptions_Declaration_Repeated_field_number => 6;

public static readonly protoreflect.Name FieldDescriptorProto_message_name = "FieldDescriptorProto"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_message_fullname = "google.protobuf.FieldDescriptorProto"u8;

public static readonly protoreflect.Name FieldDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Number_field_name = "number"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Label_field_name = "label"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Type_field_name = "type"u8;
public static readonly protoreflect.Name FieldDescriptorProto_TypeName_field_name = "type_name"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Extendee_field_name = "extendee"u8;
public static readonly protoreflect.Name FieldDescriptorProto_DefaultValue_field_name = "default_value"u8;
public static readonly protoreflect.Name FieldDescriptorProto_OneofIndex_field_name = "oneof_index"u8;
public static readonly protoreflect.Name FieldDescriptorProto_JsonName_field_name = "json_name"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.Name FieldDescriptorProto_Proto3Optional_field_name = "proto3_optional"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Name_field_fullname = "google.protobuf.FieldDescriptorProto.name"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Number_field_fullname = "google.protobuf.FieldDescriptorProto.number"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Label_field_fullname = "google.protobuf.FieldDescriptorProto.label"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Type_field_fullname = "google.protobuf.FieldDescriptorProto.type"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_TypeName_field_fullname = "google.protobuf.FieldDescriptorProto.type_name"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Extendee_field_fullname = "google.protobuf.FieldDescriptorProto.extendee"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_DefaultValue_field_fullname = "google.protobuf.FieldDescriptorProto.default_value"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_OneofIndex_field_fullname = "google.protobuf.FieldDescriptorProto.oneof_index"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_JsonName_field_fullname = "google.protobuf.FieldDescriptorProto.json_name"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Options_field_fullname = "google.protobuf.FieldDescriptorProto.options"u8;
public static readonly protoreflect.FullName FieldDescriptorProto_Proto3Optional_field_fullname = "google.protobuf.FieldDescriptorProto.proto3_optional"u8;

public static protowire.Number FieldDescriptorProto_Name_field_number => 1;
public static protowire.Number FieldDescriptorProto_Number_field_number => 3;
public static protowire.Number FieldDescriptorProto_Label_field_number => 4;
public static protowire.Number FieldDescriptorProto_Type_field_number => 5;
public static protowire.Number FieldDescriptorProto_TypeName_field_number => 6;
public static protowire.Number FieldDescriptorProto_Extendee_field_number => 2;
public static protowire.Number FieldDescriptorProto_DefaultValue_field_number => 7;
public static protowire.Number FieldDescriptorProto_OneofIndex_field_number => 9;
public static protowire.Number FieldDescriptorProto_JsonName_field_number => 10;
public static protowire.Number FieldDescriptorProto_Options_field_number => 8;
public static protowire.Number FieldDescriptorProto_Proto3Optional_field_number => 17;

public static readonly @string FieldDescriptorProto_Type_enum_fullname = "google.protobuf.FieldDescriptorProto.Type"u8;
public static readonly @string FieldDescriptorProto_Type_enum_name = "Type"u8;

public static UntypedInt FieldDescriptorProto_TYPE_DOUBLE_enum_value => 1;
public static UntypedInt FieldDescriptorProto_TYPE_FLOAT_enum_value => 2;
public static UntypedInt FieldDescriptorProto_TYPE_INT64_enum_value => 3;
public static UntypedInt FieldDescriptorProto_TYPE_UINT64_enum_value => 4;
public static UntypedInt FieldDescriptorProto_TYPE_INT32_enum_value => 5;
public static UntypedInt FieldDescriptorProto_TYPE_FIXED64_enum_value => 6;
public static UntypedInt FieldDescriptorProto_TYPE_FIXED32_enum_value => 7;
public static UntypedInt FieldDescriptorProto_TYPE_BOOL_enum_value => 8;
public static UntypedInt FieldDescriptorProto_TYPE_STRING_enum_value => 9;
public static UntypedInt FieldDescriptorProto_TYPE_GROUP_enum_value => 10;
public static UntypedInt FieldDescriptorProto_TYPE_MESSAGE_enum_value => 11;
public static UntypedInt FieldDescriptorProto_TYPE_BYTES_enum_value => 12;
public static UntypedInt FieldDescriptorProto_TYPE_UINT32_enum_value => 13;
public static UntypedInt FieldDescriptorProto_TYPE_ENUM_enum_value => 14;
public static UntypedInt FieldDescriptorProto_TYPE_SFIXED32_enum_value => 15;
public static UntypedInt FieldDescriptorProto_TYPE_SFIXED64_enum_value => 16;
public static UntypedInt FieldDescriptorProto_TYPE_SINT32_enum_value => 17;
public static UntypedInt FieldDescriptorProto_TYPE_SINT64_enum_value => 18;

public static readonly @string FieldDescriptorProto_Label_enum_fullname = "google.protobuf.FieldDescriptorProto.Label"u8;
public static readonly @string FieldDescriptorProto_Label_enum_name = "Label"u8;

public static UntypedInt FieldDescriptorProto_LABEL_OPTIONAL_enum_value => 1;
public static UntypedInt FieldDescriptorProto_LABEL_REPEATED_enum_value => 3;
public static UntypedInt FieldDescriptorProto_LABEL_REQUIRED_enum_value => 2;

public static readonly protoreflect.Name OneofDescriptorProto_message_name = "OneofDescriptorProto"u8;
public static readonly protoreflect.FullName OneofDescriptorProto_message_fullname = "google.protobuf.OneofDescriptorProto"u8;

public static readonly protoreflect.Name OneofDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name OneofDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.FullName OneofDescriptorProto_Name_field_fullname = "google.protobuf.OneofDescriptorProto.name"u8;
public static readonly protoreflect.FullName OneofDescriptorProto_Options_field_fullname = "google.protobuf.OneofDescriptorProto.options"u8;

public static protowire.Number OneofDescriptorProto_Name_field_number => 1;
public static protowire.Number OneofDescriptorProto_Options_field_number => 2;

public static readonly protoreflect.Name EnumDescriptorProto_message_name = "EnumDescriptorProto"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_message_fullname = "google.protobuf.EnumDescriptorProto"u8;

public static readonly protoreflect.Name EnumDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name EnumDescriptorProto_Value_field_name = "value"u8;
public static readonly protoreflect.Name EnumDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.Name EnumDescriptorProto_ReservedRange_field_name = "reserved_range"u8;
public static readonly protoreflect.Name EnumDescriptorProto_ReservedName_field_name = "reserved_name"u8;
public static readonly protoreflect.Name EnumDescriptorProto_Visibility_field_name = "visibility"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_Name_field_fullname = "google.protobuf.EnumDescriptorProto.name"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_Value_field_fullname = "google.protobuf.EnumDescriptorProto.value"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_Options_field_fullname = "google.protobuf.EnumDescriptorProto.options"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_ReservedRange_field_fullname = "google.protobuf.EnumDescriptorProto.reserved_range"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_ReservedName_field_fullname = "google.protobuf.EnumDescriptorProto.reserved_name"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_Visibility_field_fullname = "google.protobuf.EnumDescriptorProto.visibility"u8;

public static protowire.Number EnumDescriptorProto_Name_field_number => 1;
public static protowire.Number EnumDescriptorProto_Value_field_number => 2;
public static protowire.Number EnumDescriptorProto_Options_field_number => 3;
public static protowire.Number EnumDescriptorProto_ReservedRange_field_number => 4;
public static protowire.Number EnumDescriptorProto_ReservedName_field_number => 5;
public static protowire.Number EnumDescriptorProto_Visibility_field_number => 6;

public static readonly protoreflect.Name EnumDescriptorProto_EnumReservedRange_message_name = "EnumReservedRange"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_EnumReservedRange_message_fullname = "google.protobuf.EnumDescriptorProto.EnumReservedRange"u8;

public static readonly protoreflect.Name EnumDescriptorProto_EnumReservedRange_Start_field_name = "start"u8;
public static readonly protoreflect.Name EnumDescriptorProto_EnumReservedRange_End_field_name = "end"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_EnumReservedRange_Start_field_fullname = "google.protobuf.EnumDescriptorProto.EnumReservedRange.start"u8;
public static readonly protoreflect.FullName EnumDescriptorProto_EnumReservedRange_End_field_fullname = "google.protobuf.EnumDescriptorProto.EnumReservedRange.end"u8;

public static protowire.Number EnumDescriptorProto_EnumReservedRange_Start_field_number => 1;
public static protowire.Number EnumDescriptorProto_EnumReservedRange_End_field_number => 2;

public static readonly protoreflect.Name EnumValueDescriptorProto_message_name = "EnumValueDescriptorProto"u8;
public static readonly protoreflect.FullName EnumValueDescriptorProto_message_fullname = "google.protobuf.EnumValueDescriptorProto"u8;

public static readonly protoreflect.Name EnumValueDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name EnumValueDescriptorProto_Number_field_name = "number"u8;
public static readonly protoreflect.Name EnumValueDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.FullName EnumValueDescriptorProto_Name_field_fullname = "google.protobuf.EnumValueDescriptorProto.name"u8;
public static readonly protoreflect.FullName EnumValueDescriptorProto_Number_field_fullname = "google.protobuf.EnumValueDescriptorProto.number"u8;
public static readonly protoreflect.FullName EnumValueDescriptorProto_Options_field_fullname = "google.protobuf.EnumValueDescriptorProto.options"u8;

public static protowire.Number EnumValueDescriptorProto_Name_field_number => 1;
public static protowire.Number EnumValueDescriptorProto_Number_field_number => 2;
public static protowire.Number EnumValueDescriptorProto_Options_field_number => 3;

public static readonly protoreflect.Name ServiceDescriptorProto_message_name = "ServiceDescriptorProto"u8;
public static readonly protoreflect.FullName ServiceDescriptorProto_message_fullname = "google.protobuf.ServiceDescriptorProto"u8;

public static readonly protoreflect.Name ServiceDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name ServiceDescriptorProto_Method_field_name = "method"u8;
public static readonly protoreflect.Name ServiceDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.FullName ServiceDescriptorProto_Name_field_fullname = "google.protobuf.ServiceDescriptorProto.name"u8;
public static readonly protoreflect.FullName ServiceDescriptorProto_Method_field_fullname = "google.protobuf.ServiceDescriptorProto.method"u8;
public static readonly protoreflect.FullName ServiceDescriptorProto_Options_field_fullname = "google.protobuf.ServiceDescriptorProto.options"u8;

public static protowire.Number ServiceDescriptorProto_Name_field_number => 1;
public static protowire.Number ServiceDescriptorProto_Method_field_number => 2;
public static protowire.Number ServiceDescriptorProto_Options_field_number => 3;

public static readonly protoreflect.Name MethodDescriptorProto_message_name = "MethodDescriptorProto"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_message_fullname = "google.protobuf.MethodDescriptorProto"u8;

public static readonly protoreflect.Name MethodDescriptorProto_Name_field_name = "name"u8;
public static readonly protoreflect.Name MethodDescriptorProto_InputType_field_name = "input_type"u8;
public static readonly protoreflect.Name MethodDescriptorProto_OutputType_field_name = "output_type"u8;
public static readonly protoreflect.Name MethodDescriptorProto_Options_field_name = "options"u8;
public static readonly protoreflect.Name MethodDescriptorProto_ClientStreaming_field_name = "client_streaming"u8;
public static readonly protoreflect.Name MethodDescriptorProto_ServerStreaming_field_name = "server_streaming"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_Name_field_fullname = "google.protobuf.MethodDescriptorProto.name"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_InputType_field_fullname = "google.protobuf.MethodDescriptorProto.input_type"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_OutputType_field_fullname = "google.protobuf.MethodDescriptorProto.output_type"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_Options_field_fullname = "google.protobuf.MethodDescriptorProto.options"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_ClientStreaming_field_fullname = "google.protobuf.MethodDescriptorProto.client_streaming"u8;
public static readonly protoreflect.FullName MethodDescriptorProto_ServerStreaming_field_fullname = "google.protobuf.MethodDescriptorProto.server_streaming"u8;

public static protowire.Number MethodDescriptorProto_Name_field_number => 1;
public static protowire.Number MethodDescriptorProto_InputType_field_number => 2;
public static protowire.Number MethodDescriptorProto_OutputType_field_number => 3;
public static protowire.Number MethodDescriptorProto_Options_field_number => 4;
public static protowire.Number MethodDescriptorProto_ClientStreaming_field_number => 5;
public static protowire.Number MethodDescriptorProto_ServerStreaming_field_number => 6;

public static readonly protoreflect.Name FileOptions_message_name = "FileOptions"u8;
public static readonly protoreflect.FullName FileOptions_message_fullname = "google.protobuf.FileOptions"u8;

public static readonly protoreflect.Name FileOptions_JavaPackage_field_name = "java_package"u8;
public static readonly protoreflect.Name FileOptions_JavaOuterClassname_field_name = "java_outer_classname"u8;
public static readonly protoreflect.Name FileOptions_JavaMultipleFiles_field_name = "java_multiple_files"u8;
public static readonly protoreflect.Name FileOptions_JavaGenerateEqualsAndHash_field_name = "java_generate_equals_and_hash"u8;
public static readonly protoreflect.Name FileOptions_JavaStringCheckUtf8_field_name = "java_string_check_utf8"u8;
public static readonly protoreflect.Name FileOptions_OptimizeFor_field_name = "optimize_for"u8;
public static readonly protoreflect.Name FileOptions_GoPackage_field_name = "go_package"u8;
public static readonly protoreflect.Name FileOptions_CcGenericServices_field_name = "cc_generic_services"u8;
public static readonly protoreflect.Name FileOptions_JavaGenericServices_field_name = "java_generic_services"u8;
public static readonly protoreflect.Name FileOptions_PyGenericServices_field_name = "py_generic_services"u8;
public static readonly protoreflect.Name FileOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name FileOptions_CcEnableArenas_field_name = "cc_enable_arenas"u8;
public static readonly protoreflect.Name FileOptions_ObjcClassPrefix_field_name = "objc_class_prefix"u8;
public static readonly protoreflect.Name FileOptions_CsharpNamespace_field_name = "csharp_namespace"u8;
public static readonly protoreflect.Name FileOptions_SwiftPrefix_field_name = "swift_prefix"u8;
public static readonly protoreflect.Name FileOptions_PhpClassPrefix_field_name = "php_class_prefix"u8;
public static readonly protoreflect.Name FileOptions_PhpNamespace_field_name = "php_namespace"u8;
public static readonly protoreflect.Name FileOptions_PhpMetadataNamespace_field_name = "php_metadata_namespace"u8;
public static readonly protoreflect.Name FileOptions_RubyPackage_field_name = "ruby_package"u8;
public static readonly protoreflect.Name FileOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name FileOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName FileOptions_JavaPackage_field_fullname = "google.protobuf.FileOptions.java_package"u8;
public static readonly protoreflect.FullName FileOptions_JavaOuterClassname_field_fullname = "google.protobuf.FileOptions.java_outer_classname"u8;
public static readonly protoreflect.FullName FileOptions_JavaMultipleFiles_field_fullname = "google.protobuf.FileOptions.java_multiple_files"u8;
public static readonly protoreflect.FullName FileOptions_JavaGenerateEqualsAndHash_field_fullname = "google.protobuf.FileOptions.java_generate_equals_and_hash"u8;
public static readonly protoreflect.FullName FileOptions_JavaStringCheckUtf8_field_fullname = "google.protobuf.FileOptions.java_string_check_utf8"u8;
public static readonly protoreflect.FullName FileOptions_OptimizeFor_field_fullname = "google.protobuf.FileOptions.optimize_for"u8;
public static readonly protoreflect.FullName FileOptions_GoPackage_field_fullname = "google.protobuf.FileOptions.go_package"u8;
public static readonly protoreflect.FullName FileOptions_CcGenericServices_field_fullname = "google.protobuf.FileOptions.cc_generic_services"u8;
public static readonly protoreflect.FullName FileOptions_JavaGenericServices_field_fullname = "google.protobuf.FileOptions.java_generic_services"u8;
public static readonly protoreflect.FullName FileOptions_PyGenericServices_field_fullname = "google.protobuf.FileOptions.py_generic_services"u8;
public static readonly protoreflect.FullName FileOptions_Deprecated_field_fullname = "google.protobuf.FileOptions.deprecated"u8;
public static readonly protoreflect.FullName FileOptions_CcEnableArenas_field_fullname = "google.protobuf.FileOptions.cc_enable_arenas"u8;
public static readonly protoreflect.FullName FileOptions_ObjcClassPrefix_field_fullname = "google.protobuf.FileOptions.objc_class_prefix"u8;
public static readonly protoreflect.FullName FileOptions_CsharpNamespace_field_fullname = "google.protobuf.FileOptions.csharp_namespace"u8;
public static readonly protoreflect.FullName FileOptions_SwiftPrefix_field_fullname = "google.protobuf.FileOptions.swift_prefix"u8;
public static readonly protoreflect.FullName FileOptions_PhpClassPrefix_field_fullname = "google.protobuf.FileOptions.php_class_prefix"u8;
public static readonly protoreflect.FullName FileOptions_PhpNamespace_field_fullname = "google.protobuf.FileOptions.php_namespace"u8;
public static readonly protoreflect.FullName FileOptions_PhpMetadataNamespace_field_fullname = "google.protobuf.FileOptions.php_metadata_namespace"u8;
public static readonly protoreflect.FullName FileOptions_RubyPackage_field_fullname = "google.protobuf.FileOptions.ruby_package"u8;
public static readonly protoreflect.FullName FileOptions_Features_field_fullname = "google.protobuf.FileOptions.features"u8;
public static readonly protoreflect.FullName FileOptions_UninterpretedOption_field_fullname = "google.protobuf.FileOptions.uninterpreted_option"u8;

public static protowire.Number FileOptions_JavaPackage_field_number => 1;
public static protowire.Number FileOptions_JavaOuterClassname_field_number => 8;
public static protowire.Number FileOptions_JavaMultipleFiles_field_number => 10;
public static protowire.Number FileOptions_JavaGenerateEqualsAndHash_field_number => 20;
public static protowire.Number FileOptions_JavaStringCheckUtf8_field_number => 27;
public static protowire.Number FileOptions_OptimizeFor_field_number => 9;
public static protowire.Number FileOptions_GoPackage_field_number => 11;
public static protowire.Number FileOptions_CcGenericServices_field_number => 16;
public static protowire.Number FileOptions_JavaGenericServices_field_number => 17;
public static protowire.Number FileOptions_PyGenericServices_field_number => 18;
public static protowire.Number FileOptions_Deprecated_field_number => 23;
public static protowire.Number FileOptions_CcEnableArenas_field_number => 31;
public static protowire.Number FileOptions_ObjcClassPrefix_field_number => 36;
public static protowire.Number FileOptions_CsharpNamespace_field_number => 37;
public static protowire.Number FileOptions_SwiftPrefix_field_number => 39;
public static protowire.Number FileOptions_PhpClassPrefix_field_number => 40;
public static protowire.Number FileOptions_PhpNamespace_field_number => 41;
public static protowire.Number FileOptions_PhpMetadataNamespace_field_number => 44;
public static protowire.Number FileOptions_RubyPackage_field_number => 45;
public static protowire.Number FileOptions_Features_field_number => 50;
public static protowire.Number FileOptions_UninterpretedOption_field_number => 999;

public static readonly @string FileOptions_OptimizeMode_enum_fullname = "google.protobuf.FileOptions.OptimizeMode"u8;
public static readonly @string FileOptions_OptimizeMode_enum_name = "OptimizeMode"u8;

public static UntypedInt FileOptions_SPEED_enum_value => 1;
public static UntypedInt FileOptions_CODE_SIZE_enum_value => 2;
public static UntypedInt FileOptions_LITE_RUNTIME_enum_value => 3;

public static readonly protoreflect.Name MessageOptions_message_name = "MessageOptions"u8;
public static readonly protoreflect.FullName MessageOptions_message_fullname = "google.protobuf.MessageOptions"u8;

public static readonly protoreflect.Name MessageOptions_MessageSetWireFormat_field_name = "message_set_wire_format"u8;
public static readonly protoreflect.Name MessageOptions_NoStandardDescriptorAccessor_field_name = "no_standard_descriptor_accessor"u8;
public static readonly protoreflect.Name MessageOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name MessageOptions_MapEntry_field_name = "map_entry"u8;
public static readonly protoreflect.Name MessageOptions_DeprecatedLegacyJsonFieldConflicts_field_name = "deprecated_legacy_json_field_conflicts"u8;
public static readonly protoreflect.Name MessageOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name MessageOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName MessageOptions_MessageSetWireFormat_field_fullname = "google.protobuf.MessageOptions.message_set_wire_format"u8;
public static readonly protoreflect.FullName MessageOptions_NoStandardDescriptorAccessor_field_fullname = "google.protobuf.MessageOptions.no_standard_descriptor_accessor"u8;
public static readonly protoreflect.FullName MessageOptions_Deprecated_field_fullname = "google.protobuf.MessageOptions.deprecated"u8;
public static readonly protoreflect.FullName MessageOptions_MapEntry_field_fullname = "google.protobuf.MessageOptions.map_entry"u8;
public static readonly protoreflect.FullName MessageOptions_DeprecatedLegacyJsonFieldConflicts_field_fullname = "google.protobuf.MessageOptions.deprecated_legacy_json_field_conflicts"u8;
public static readonly protoreflect.FullName MessageOptions_Features_field_fullname = "google.protobuf.MessageOptions.features"u8;
public static readonly protoreflect.FullName MessageOptions_UninterpretedOption_field_fullname = "google.protobuf.MessageOptions.uninterpreted_option"u8;

public static protowire.Number MessageOptions_MessageSetWireFormat_field_number => 1;
public static protowire.Number MessageOptions_NoStandardDescriptorAccessor_field_number => 2;
public static protowire.Number MessageOptions_Deprecated_field_number => 3;
public static protowire.Number MessageOptions_MapEntry_field_number => 7;
public static protowire.Number MessageOptions_DeprecatedLegacyJsonFieldConflicts_field_number => 11;
public static protowire.Number MessageOptions_Features_field_number => 12;
public static protowire.Number MessageOptions_UninterpretedOption_field_number => 999;

public static readonly protoreflect.Name FieldOptions_message_name = "FieldOptions"u8;
public static readonly protoreflect.FullName FieldOptions_message_fullname = "google.protobuf.FieldOptions"u8;

public static readonly protoreflect.Name FieldOptions_Ctype_field_name = "ctype"u8;
public static readonly protoreflect.Name FieldOptions_Packed_field_name = "packed"u8;
public static readonly protoreflect.Name FieldOptions_Jstype_field_name = "jstype"u8;
public static readonly protoreflect.Name FieldOptions_Lazy_field_name = "lazy"u8;
public static readonly protoreflect.Name FieldOptions_UnverifiedLazy_field_name = "unverified_lazy"u8;
public static readonly protoreflect.Name FieldOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name FieldOptions_Weak_field_name = "weak"u8;
public static readonly protoreflect.Name FieldOptions_DebugRedact_field_name = "debug_redact"u8;
public static readonly protoreflect.Name FieldOptions_Retention_field_name = "retention"u8;
public static readonly protoreflect.Name FieldOptions_Targets_field_name = "targets"u8;
public static readonly protoreflect.Name FieldOptions_EditionDefaults_field_name = "edition_defaults"u8;
public static readonly protoreflect.Name FieldOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name FieldOptions_FeatureSupport_field_name = "feature_support"u8;
public static readonly protoreflect.Name FieldOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName FieldOptions_Ctype_field_fullname = "google.protobuf.FieldOptions.ctype"u8;
public static readonly protoreflect.FullName FieldOptions_Packed_field_fullname = "google.protobuf.FieldOptions.packed"u8;
public static readonly protoreflect.FullName FieldOptions_Jstype_field_fullname = "google.protobuf.FieldOptions.jstype"u8;
public static readonly protoreflect.FullName FieldOptions_Lazy_field_fullname = "google.protobuf.FieldOptions.lazy"u8;
public static readonly protoreflect.FullName FieldOptions_UnverifiedLazy_field_fullname = "google.protobuf.FieldOptions.unverified_lazy"u8;
public static readonly protoreflect.FullName FieldOptions_Deprecated_field_fullname = "google.protobuf.FieldOptions.deprecated"u8;
public static readonly protoreflect.FullName FieldOptions_Weak_field_fullname = "google.protobuf.FieldOptions.weak"u8;
public static readonly protoreflect.FullName FieldOptions_DebugRedact_field_fullname = "google.protobuf.FieldOptions.debug_redact"u8;
public static readonly protoreflect.FullName FieldOptions_Retention_field_fullname = "google.protobuf.FieldOptions.retention"u8;
public static readonly protoreflect.FullName FieldOptions_Targets_field_fullname = "google.protobuf.FieldOptions.targets"u8;
public static readonly protoreflect.FullName FieldOptions_EditionDefaults_field_fullname = "google.protobuf.FieldOptions.edition_defaults"u8;
public static readonly protoreflect.FullName FieldOptions_Features_field_fullname = "google.protobuf.FieldOptions.features"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_field_fullname = "google.protobuf.FieldOptions.feature_support"u8;
public static readonly protoreflect.FullName FieldOptions_UninterpretedOption_field_fullname = "google.protobuf.FieldOptions.uninterpreted_option"u8;

public static protowire.Number FieldOptions_Ctype_field_number => 1;
public static protowire.Number FieldOptions_Packed_field_number => 2;
public static protowire.Number FieldOptions_Jstype_field_number => 6;
public static protowire.Number FieldOptions_Lazy_field_number => 5;
public static protowire.Number FieldOptions_UnverifiedLazy_field_number => 15;
public static protowire.Number FieldOptions_Deprecated_field_number => 3;
public static protowire.Number FieldOptions_Weak_field_number => 10;
public static protowire.Number FieldOptions_DebugRedact_field_number => 16;
public static protowire.Number FieldOptions_Retention_field_number => 17;
public static protowire.Number FieldOptions_Targets_field_number => 19;
public static protowire.Number FieldOptions_EditionDefaults_field_number => 20;
public static protowire.Number FieldOptions_Features_field_number => 21;
public static protowire.Number FieldOptions_FeatureSupport_field_number => 22;
public static protowire.Number FieldOptions_UninterpretedOption_field_number => 999;

public static readonly @string FieldOptions_CType_enum_fullname = "google.protobuf.FieldOptions.CType"u8;
public static readonly @string FieldOptions_CType_enum_name = "CType"u8;

public static UntypedInt FieldOptions_STRING_enum_value => 0;
public static UntypedInt FieldOptions_CORD_enum_value => 1;
public static UntypedInt FieldOptions_STRING_PIECE_enum_value => 2;

public static readonly @string FieldOptions_JSType_enum_fullname = "google.protobuf.FieldOptions.JSType"u8;
public static readonly @string FieldOptions_JSType_enum_name = "JSType"u8;

public static UntypedInt FieldOptions_JS_NORMAL_enum_value => 0;
public static UntypedInt FieldOptions_JS_STRING_enum_value => 1;
public static UntypedInt FieldOptions_JS_NUMBER_enum_value => 2;

public static readonly @string FieldOptions_OptionRetention_enum_fullname = "google.protobuf.FieldOptions.OptionRetention"u8;
public static readonly @string FieldOptions_OptionRetention_enum_name = "OptionRetention"u8;

public static UntypedInt FieldOptions_RETENTION_UNKNOWN_enum_value => 0;
public static UntypedInt FieldOptions_RETENTION_RUNTIME_enum_value => 1;
public static UntypedInt FieldOptions_RETENTION_SOURCE_enum_value => 2;

public static readonly @string FieldOptions_OptionTargetType_enum_fullname = "google.protobuf.FieldOptions.OptionTargetType"u8;
public static readonly @string FieldOptions_OptionTargetType_enum_name = "OptionTargetType"u8;

public static UntypedInt FieldOptions_TARGET_TYPE_UNKNOWN_enum_value => 0;
public static UntypedInt FieldOptions_TARGET_TYPE_FILE_enum_value => 1;
public static UntypedInt FieldOptions_TARGET_TYPE_EXTENSION_RANGE_enum_value => 2;
public static UntypedInt FieldOptions_TARGET_TYPE_MESSAGE_enum_value => 3;
public static UntypedInt FieldOptions_TARGET_TYPE_FIELD_enum_value => 4;
public static UntypedInt FieldOptions_TARGET_TYPE_ONEOF_enum_value => 5;
public static UntypedInt FieldOptions_TARGET_TYPE_ENUM_enum_value => 6;
public static UntypedInt FieldOptions_TARGET_TYPE_ENUM_ENTRY_enum_value => 7;
public static UntypedInt FieldOptions_TARGET_TYPE_SERVICE_enum_value => 8;
public static UntypedInt FieldOptions_TARGET_TYPE_METHOD_enum_value => 9;

public static readonly protoreflect.Name FieldOptions_EditionDefault_message_name = "EditionDefault"u8;
public static readonly protoreflect.FullName FieldOptions_EditionDefault_message_fullname = "google.protobuf.FieldOptions.EditionDefault"u8;

public static readonly protoreflect.Name FieldOptions_EditionDefault_Edition_field_name = "edition"u8;
public static readonly protoreflect.Name FieldOptions_EditionDefault_Value_field_name = "value"u8;
public static readonly protoreflect.FullName FieldOptions_EditionDefault_Edition_field_fullname = "google.protobuf.FieldOptions.EditionDefault.edition"u8;
public static readonly protoreflect.FullName FieldOptions_EditionDefault_Value_field_fullname = "google.protobuf.FieldOptions.EditionDefault.value"u8;

public static protowire.Number FieldOptions_EditionDefault_Edition_field_number => 3;
public static protowire.Number FieldOptions_EditionDefault_Value_field_number => 2;

public static readonly protoreflect.Name FieldOptions_FeatureSupport_message_name = "FeatureSupport"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_message_fullname = "google.protobuf.FieldOptions.FeatureSupport"u8;

public static readonly protoreflect.Name FieldOptions_FeatureSupport_EditionIntroduced_field_name = "edition_introduced"u8;
public static readonly protoreflect.Name FieldOptions_FeatureSupport_EditionDeprecated_field_name = "edition_deprecated"u8;
public static readonly protoreflect.Name FieldOptions_FeatureSupport_DeprecationWarning_field_name = "deprecation_warning"u8;
public static readonly protoreflect.Name FieldOptions_FeatureSupport_EditionRemoved_field_name = "edition_removed"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_EditionIntroduced_field_fullname = "google.protobuf.FieldOptions.FeatureSupport.edition_introduced"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_EditionDeprecated_field_fullname = "google.protobuf.FieldOptions.FeatureSupport.edition_deprecated"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_DeprecationWarning_field_fullname = "google.protobuf.FieldOptions.FeatureSupport.deprecation_warning"u8;
public static readonly protoreflect.FullName FieldOptions_FeatureSupport_EditionRemoved_field_fullname = "google.protobuf.FieldOptions.FeatureSupport.edition_removed"u8;

public static protowire.Number FieldOptions_FeatureSupport_EditionIntroduced_field_number => 1;
public static protowire.Number FieldOptions_FeatureSupport_EditionDeprecated_field_number => 2;
public static protowire.Number FieldOptions_FeatureSupport_DeprecationWarning_field_number => 3;
public static protowire.Number FieldOptions_FeatureSupport_EditionRemoved_field_number => 4;

public static readonly protoreflect.Name OneofOptions_message_name = "OneofOptions"u8;
public static readonly protoreflect.FullName OneofOptions_message_fullname = "google.protobuf.OneofOptions"u8;

public static readonly protoreflect.Name OneofOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name OneofOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName OneofOptions_Features_field_fullname = "google.protobuf.OneofOptions.features"u8;
public static readonly protoreflect.FullName OneofOptions_UninterpretedOption_field_fullname = "google.protobuf.OneofOptions.uninterpreted_option"u8;

public static protowire.Number OneofOptions_Features_field_number => 1;
public static protowire.Number OneofOptions_UninterpretedOption_field_number => 999;

public static readonly protoreflect.Name EnumOptions_message_name = "EnumOptions"u8;
public static readonly protoreflect.FullName EnumOptions_message_fullname = "google.protobuf.EnumOptions"u8;

public static readonly protoreflect.Name EnumOptions_AllowAlias_field_name = "allow_alias"u8;
public static readonly protoreflect.Name EnumOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name EnumOptions_DeprecatedLegacyJsonFieldConflicts_field_name = "deprecated_legacy_json_field_conflicts"u8;
public static readonly protoreflect.Name EnumOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name EnumOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName EnumOptions_AllowAlias_field_fullname = "google.protobuf.EnumOptions.allow_alias"u8;
public static readonly protoreflect.FullName EnumOptions_Deprecated_field_fullname = "google.protobuf.EnumOptions.deprecated"u8;
public static readonly protoreflect.FullName EnumOptions_DeprecatedLegacyJsonFieldConflicts_field_fullname = "google.protobuf.EnumOptions.deprecated_legacy_json_field_conflicts"u8;
public static readonly protoreflect.FullName EnumOptions_Features_field_fullname = "google.protobuf.EnumOptions.features"u8;
public static readonly protoreflect.FullName EnumOptions_UninterpretedOption_field_fullname = "google.protobuf.EnumOptions.uninterpreted_option"u8;

public static protowire.Number EnumOptions_AllowAlias_field_number => 2;
public static protowire.Number EnumOptions_Deprecated_field_number => 3;
public static protowire.Number EnumOptions_DeprecatedLegacyJsonFieldConflicts_field_number => 6;
public static protowire.Number EnumOptions_Features_field_number => 7;
public static protowire.Number EnumOptions_UninterpretedOption_field_number => 999;

public static readonly protoreflect.Name EnumValueOptions_message_name = "EnumValueOptions"u8;
public static readonly protoreflect.FullName EnumValueOptions_message_fullname = "google.protobuf.EnumValueOptions"u8;

public static readonly protoreflect.Name EnumValueOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name EnumValueOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name EnumValueOptions_DebugRedact_field_name = "debug_redact"u8;
public static readonly protoreflect.Name EnumValueOptions_FeatureSupport_field_name = "feature_support"u8;
public static readonly protoreflect.Name EnumValueOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName EnumValueOptions_Deprecated_field_fullname = "google.protobuf.EnumValueOptions.deprecated"u8;
public static readonly protoreflect.FullName EnumValueOptions_Features_field_fullname = "google.protobuf.EnumValueOptions.features"u8;
public static readonly protoreflect.FullName EnumValueOptions_DebugRedact_field_fullname = "google.protobuf.EnumValueOptions.debug_redact"u8;
public static readonly protoreflect.FullName EnumValueOptions_FeatureSupport_field_fullname = "google.protobuf.EnumValueOptions.feature_support"u8;
public static readonly protoreflect.FullName EnumValueOptions_UninterpretedOption_field_fullname = "google.protobuf.EnumValueOptions.uninterpreted_option"u8;

public static protowire.Number EnumValueOptions_Deprecated_field_number => 1;
public static protowire.Number EnumValueOptions_Features_field_number => 2;
public static protowire.Number EnumValueOptions_DebugRedact_field_number => 3;
public static protowire.Number EnumValueOptions_FeatureSupport_field_number => 4;
public static protowire.Number EnumValueOptions_UninterpretedOption_field_number => 999;

public static readonly protoreflect.Name ServiceOptions_message_name = "ServiceOptions"u8;
public static readonly protoreflect.FullName ServiceOptions_message_fullname = "google.protobuf.ServiceOptions"u8;

public static readonly protoreflect.Name ServiceOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name ServiceOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name ServiceOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName ServiceOptions_Features_field_fullname = "google.protobuf.ServiceOptions.features"u8;
public static readonly protoreflect.FullName ServiceOptions_Deprecated_field_fullname = "google.protobuf.ServiceOptions.deprecated"u8;
public static readonly protoreflect.FullName ServiceOptions_UninterpretedOption_field_fullname = "google.protobuf.ServiceOptions.uninterpreted_option"u8;

public static protowire.Number ServiceOptions_Features_field_number => 34;
public static protowire.Number ServiceOptions_Deprecated_field_number => 33;
public static protowire.Number ServiceOptions_UninterpretedOption_field_number => 999;

public static readonly protoreflect.Name MethodOptions_message_name = "MethodOptions"u8;
public static readonly protoreflect.FullName MethodOptions_message_fullname = "google.protobuf.MethodOptions"u8;

public static readonly protoreflect.Name MethodOptions_Deprecated_field_name = "deprecated"u8;
public static readonly protoreflect.Name MethodOptions_IdempotencyLevel_field_name = "idempotency_level"u8;
public static readonly protoreflect.Name MethodOptions_Features_field_name = "features"u8;
public static readonly protoreflect.Name MethodOptions_UninterpretedOption_field_name = "uninterpreted_option"u8;
public static readonly protoreflect.FullName MethodOptions_Deprecated_field_fullname = "google.protobuf.MethodOptions.deprecated"u8;
public static readonly protoreflect.FullName MethodOptions_IdempotencyLevel_field_fullname = "google.protobuf.MethodOptions.idempotency_level"u8;
public static readonly protoreflect.FullName MethodOptions_Features_field_fullname = "google.protobuf.MethodOptions.features"u8;
public static readonly protoreflect.FullName MethodOptions_UninterpretedOption_field_fullname = "google.protobuf.MethodOptions.uninterpreted_option"u8;

public static protowire.Number MethodOptions_Deprecated_field_number => 33;
public static protowire.Number MethodOptions_IdempotencyLevel_field_number => 34;
public static protowire.Number MethodOptions_Features_field_number => 35;
public static protowire.Number MethodOptions_UninterpretedOption_field_number => 999;

public static readonly @string MethodOptions_IdempotencyLevel_enum_fullname = "google.protobuf.MethodOptions.IdempotencyLevel"u8;
public static readonly @string MethodOptions_IdempotencyLevel_enum_name = "IdempotencyLevel"u8;

public static UntypedInt MethodOptions_IDEMPOTENCY_UNKNOWN_enum_value => 0;
public static UntypedInt MethodOptions_NO_SIDE_EFFECTS_enum_value => 1;
public static UntypedInt MethodOptions_IDEMPOTENT_enum_value => 2;

public static readonly protoreflect.Name UninterpretedOption_message_name = "UninterpretedOption"u8;
public static readonly protoreflect.FullName UninterpretedOption_message_fullname = "google.protobuf.UninterpretedOption"u8;

public static readonly protoreflect.Name UninterpretedOption_Name_field_name = "name"u8;
public static readonly protoreflect.Name UninterpretedOption_IdentifierValue_field_name = "identifier_value"u8;
public static readonly protoreflect.Name UninterpretedOption_PositiveIntValue_field_name = "positive_int_value"u8;
public static readonly protoreflect.Name UninterpretedOption_NegativeIntValue_field_name = "negative_int_value"u8;
public static readonly protoreflect.Name UninterpretedOption_DoubleValue_field_name = "double_value"u8;
public static readonly protoreflect.Name UninterpretedOption_StringValue_field_name = "string_value"u8;
public static readonly protoreflect.Name UninterpretedOption_AggregateValue_field_name = "aggregate_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_Name_field_fullname = "google.protobuf.UninterpretedOption.name"u8;
public static readonly protoreflect.FullName UninterpretedOption_IdentifierValue_field_fullname = "google.protobuf.UninterpretedOption.identifier_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_PositiveIntValue_field_fullname = "google.protobuf.UninterpretedOption.positive_int_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_NegativeIntValue_field_fullname = "google.protobuf.UninterpretedOption.negative_int_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_DoubleValue_field_fullname = "google.protobuf.UninterpretedOption.double_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_StringValue_field_fullname = "google.protobuf.UninterpretedOption.string_value"u8;
public static readonly protoreflect.FullName UninterpretedOption_AggregateValue_field_fullname = "google.protobuf.UninterpretedOption.aggregate_value"u8;

public static protowire.Number UninterpretedOption_Name_field_number => 2;
public static protowire.Number UninterpretedOption_IdentifierValue_field_number => 3;
public static protowire.Number UninterpretedOption_PositiveIntValue_field_number => 4;
public static protowire.Number UninterpretedOption_NegativeIntValue_field_number => 5;
public static protowire.Number UninterpretedOption_DoubleValue_field_number => 6;
public static protowire.Number UninterpretedOption_StringValue_field_number => 7;
public static protowire.Number UninterpretedOption_AggregateValue_field_number => 8;

public static readonly protoreflect.Name UninterpretedOption_NamePart_message_name = "NamePart"u8;
public static readonly protoreflect.FullName UninterpretedOption_NamePart_message_fullname = "google.protobuf.UninterpretedOption.NamePart"u8;

public static readonly protoreflect.Name UninterpretedOption_NamePart_NamePart_field_name = "name_part"u8;
public static readonly protoreflect.Name UninterpretedOption_NamePart_IsExtension_field_name = "is_extension"u8;
public static readonly protoreflect.FullName UninterpretedOption_NamePart_NamePart_field_fullname = "google.protobuf.UninterpretedOption.NamePart.name_part"u8;
public static readonly protoreflect.FullName UninterpretedOption_NamePart_IsExtension_field_fullname = "google.protobuf.UninterpretedOption.NamePart.is_extension"u8;

public static protowire.Number UninterpretedOption_NamePart_NamePart_field_number => 1;
public static protowire.Number UninterpretedOption_NamePart_IsExtension_field_number => 2;

public static readonly protoreflect.Name FeatureSet_message_name = "FeatureSet"u8;
public static readonly protoreflect.FullName FeatureSet_message_fullname = "google.protobuf.FeatureSet"u8;

public static readonly protoreflect.Name FeatureSet_FieldPresence_field_name = "field_presence"u8;
public static readonly protoreflect.Name FeatureSet_EnumType_field_name = "enum_type"u8;
public static readonly protoreflect.Name FeatureSet_RepeatedFieldEncoding_field_name = "repeated_field_encoding"u8;
public static readonly protoreflect.Name FeatureSet_Utf8Validation_field_name = "utf8_validation"u8;
public static readonly protoreflect.Name FeatureSet_MessageEncoding_field_name = "message_encoding"u8;
public static readonly protoreflect.Name FeatureSet_JsonFormat_field_name = "json_format"u8;
public static readonly protoreflect.Name FeatureSet_EnforceNamingStyle_field_name = "enforce_naming_style"u8;
public static readonly protoreflect.Name FeatureSet_DefaultSymbolVisibility_field_name = "default_symbol_visibility"u8;
public static readonly protoreflect.FullName FeatureSet_FieldPresence_field_fullname = "google.protobuf.FeatureSet.field_presence"u8;
public static readonly protoreflect.FullName FeatureSet_EnumType_field_fullname = "google.protobuf.FeatureSet.enum_type"u8;
public static readonly protoreflect.FullName FeatureSet_RepeatedFieldEncoding_field_fullname = "google.protobuf.FeatureSet.repeated_field_encoding"u8;
public static readonly protoreflect.FullName FeatureSet_Utf8Validation_field_fullname = "google.protobuf.FeatureSet.utf8_validation"u8;
public static readonly protoreflect.FullName FeatureSet_MessageEncoding_field_fullname = "google.protobuf.FeatureSet.message_encoding"u8;
public static readonly protoreflect.FullName FeatureSet_JsonFormat_field_fullname = "google.protobuf.FeatureSet.json_format"u8;
public static readonly protoreflect.FullName FeatureSet_EnforceNamingStyle_field_fullname = "google.protobuf.FeatureSet.enforce_naming_style"u8;
public static readonly protoreflect.FullName FeatureSet_DefaultSymbolVisibility_field_fullname = "google.protobuf.FeatureSet.default_symbol_visibility"u8;

public static protowire.Number FeatureSet_FieldPresence_field_number => 1;
public static protowire.Number FeatureSet_EnumType_field_number => 2;
public static protowire.Number FeatureSet_RepeatedFieldEncoding_field_number => 3;
public static protowire.Number FeatureSet_Utf8Validation_field_number => 4;
public static protowire.Number FeatureSet_MessageEncoding_field_number => 5;
public static protowire.Number FeatureSet_JsonFormat_field_number => 6;
public static protowire.Number FeatureSet_EnforceNamingStyle_field_number => 7;
public static protowire.Number FeatureSet_DefaultSymbolVisibility_field_number => 8;

public static readonly @string FeatureSet_FieldPresence_enum_fullname = "google.protobuf.FeatureSet.FieldPresence"u8;
public static readonly @string FeatureSet_FieldPresence_enum_name = "FieldPresence"u8;

public static UntypedInt FeatureSet_FIELD_PRESENCE_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_EXPLICIT_enum_value => 1;
public static UntypedInt FeatureSet_IMPLICIT_enum_value => 2;
public static UntypedInt FeatureSet_LEGACY_REQUIRED_enum_value => 3;

public static readonly @string FeatureSet_EnumType_enum_fullname = "google.protobuf.FeatureSet.EnumType"u8;
public static readonly @string FeatureSet_EnumType_enum_name = "EnumType"u8;

public static UntypedInt FeatureSet_ENUM_TYPE_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_OPEN_enum_value => 1;
public static UntypedInt FeatureSet_CLOSED_enum_value => 2;

public static readonly @string FeatureSet_RepeatedFieldEncoding_enum_fullname = "google.protobuf.FeatureSet.RepeatedFieldEncoding"u8;
public static readonly @string FeatureSet_RepeatedFieldEncoding_enum_name = "RepeatedFieldEncoding"u8;

public static UntypedInt FeatureSet_REPEATED_FIELD_ENCODING_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_PACKED_enum_value => 1;
public static UntypedInt FeatureSet_EXPANDED_enum_value => 2;

public static readonly @string FeatureSet_Utf8Validation_enum_fullname = "google.protobuf.FeatureSet.Utf8Validation"u8;
public static readonly @string FeatureSet_Utf8Validation_enum_name = "Utf8Validation"u8;

public static UntypedInt FeatureSet_UTF8_VALIDATION_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_VERIFY_enum_value => 2;
public static UntypedInt FeatureSet_NONE_enum_value => 3;

public static readonly @string FeatureSet_MessageEncoding_enum_fullname = "google.protobuf.FeatureSet.MessageEncoding"u8;
public static readonly @string FeatureSet_MessageEncoding_enum_name = "MessageEncoding"u8;

public static UntypedInt FeatureSet_MESSAGE_ENCODING_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_LENGTH_PREFIXED_enum_value => 1;
public static UntypedInt FeatureSet_DELIMITED_enum_value => 2;

public static readonly @string FeatureSet_JsonFormat_enum_fullname = "google.protobuf.FeatureSet.JsonFormat"u8;
public static readonly @string FeatureSet_JsonFormat_enum_name = "JsonFormat"u8;

public static UntypedInt FeatureSet_JSON_FORMAT_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_ALLOW_enum_value => 1;
public static UntypedInt FeatureSet_LEGACY_BEST_EFFORT_enum_value => 2;

public static readonly @string FeatureSet_EnforceNamingStyle_enum_fullname = "google.protobuf.FeatureSet.EnforceNamingStyle"u8;
public static readonly @string FeatureSet_EnforceNamingStyle_enum_name = "EnforceNamingStyle"u8;

public static UntypedInt FeatureSet_ENFORCE_NAMING_STYLE_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_STYLE2024_enum_value => 1;
public static UntypedInt FeatureSet_STYLE_LEGACY_enum_value => 2;

public static readonly protoreflect.Name FeatureSet_VisibilityFeature_message_name = "VisibilityFeature"u8;
public static readonly protoreflect.FullName FeatureSet_VisibilityFeature_message_fullname = "google.protobuf.FeatureSet.VisibilityFeature"u8;

public static readonly @string FeatureSet_VisibilityFeature_DefaultSymbolVisibility_enum_fullname = "google.protobuf.FeatureSet.VisibilityFeature.DefaultSymbolVisibility"u8;
public static readonly @string FeatureSet_VisibilityFeature_DefaultSymbolVisibility_enum_name = "DefaultSymbolVisibility"u8;

public static UntypedInt FeatureSet_VisibilityFeature_DEFAULT_SYMBOL_VISIBILITY_UNKNOWN_enum_value => 0;
public static UntypedInt FeatureSet_VisibilityFeature_EXPORT_ALL_enum_value => 1;
public static UntypedInt FeatureSet_VisibilityFeature_EXPORT_TOP_LEVEL_enum_value => 2;
public static UntypedInt FeatureSet_VisibilityFeature_LOCAL_ALL_enum_value => 3;
public static UntypedInt FeatureSet_VisibilityFeature_STRICT_enum_value => 4;

public static readonly protoreflect.Name FeatureSetDefaults_message_name = "FeatureSetDefaults"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_message_fullname = "google.protobuf.FeatureSetDefaults"u8;

public static readonly protoreflect.Name FeatureSetDefaults_Defaults_field_name = "defaults"u8;
public static readonly protoreflect.Name FeatureSetDefaults_MinimumEdition_field_name = "minimum_edition"u8;
public static readonly protoreflect.Name FeatureSetDefaults_MaximumEdition_field_name = "maximum_edition"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_Defaults_field_fullname = "google.protobuf.FeatureSetDefaults.defaults"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_MinimumEdition_field_fullname = "google.protobuf.FeatureSetDefaults.minimum_edition"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_MaximumEdition_field_fullname = "google.protobuf.FeatureSetDefaults.maximum_edition"u8;

public static protowire.Number FeatureSetDefaults_Defaults_field_number => 1;
public static protowire.Number FeatureSetDefaults_MinimumEdition_field_number => 4;
public static protowire.Number FeatureSetDefaults_MaximumEdition_field_number => 5;

public static readonly protoreflect.Name FeatureSetDefaults_FeatureSetEditionDefault_message_name = "FeatureSetEditionDefault"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_FeatureSetEditionDefault_message_fullname = "google.protobuf.FeatureSetDefaults.FeatureSetEditionDefault"u8;

public static readonly protoreflect.Name FeatureSetDefaults_FeatureSetEditionDefault_Edition_field_name = "edition"u8;
public static readonly protoreflect.Name FeatureSetDefaults_FeatureSetEditionDefault_OverridableFeatures_field_name = "overridable_features"u8;
public static readonly protoreflect.Name FeatureSetDefaults_FeatureSetEditionDefault_FixedFeatures_field_name = "fixed_features"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_FeatureSetEditionDefault_Edition_field_fullname = "google.protobuf.FeatureSetDefaults.FeatureSetEditionDefault.edition"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_FeatureSetEditionDefault_OverridableFeatures_field_fullname = "google.protobuf.FeatureSetDefaults.FeatureSetEditionDefault.overridable_features"u8;
public static readonly protoreflect.FullName FeatureSetDefaults_FeatureSetEditionDefault_FixedFeatures_field_fullname = "google.protobuf.FeatureSetDefaults.FeatureSetEditionDefault.fixed_features"u8;

public static protowire.Number FeatureSetDefaults_FeatureSetEditionDefault_Edition_field_number => 3;
public static protowire.Number FeatureSetDefaults_FeatureSetEditionDefault_OverridableFeatures_field_number => 4;
public static protowire.Number FeatureSetDefaults_FeatureSetEditionDefault_FixedFeatures_field_number => 5;

public static readonly protoreflect.Name SourceCodeInfo_message_name = "SourceCodeInfo"u8;
public static readonly protoreflect.FullName SourceCodeInfo_message_fullname = "google.protobuf.SourceCodeInfo"u8;

public static readonly protoreflect.Name SourceCodeInfo_Location_field_name = "location"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_field_fullname = "google.protobuf.SourceCodeInfo.location"u8;

public static protowire.Number SourceCodeInfo_Location_field_number => 1;

public static readonly protoreflect.Name SourceCodeInfo_Location_message_name = "Location"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_message_fullname = "google.protobuf.SourceCodeInfo.Location"u8;

public static readonly protoreflect.Name SourceCodeInfo_Location_Path_field_name = "path"u8;
public static readonly protoreflect.Name SourceCodeInfo_Location_Span_field_name = "span"u8;
public static readonly protoreflect.Name SourceCodeInfo_Location_LeadingComments_field_name = "leading_comments"u8;
public static readonly protoreflect.Name SourceCodeInfo_Location_TrailingComments_field_name = "trailing_comments"u8;
public static readonly protoreflect.Name SourceCodeInfo_Location_LeadingDetachedComments_field_name = "leading_detached_comments"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_Path_field_fullname = "google.protobuf.SourceCodeInfo.Location.path"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_Span_field_fullname = "google.protobuf.SourceCodeInfo.Location.span"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_LeadingComments_field_fullname = "google.protobuf.SourceCodeInfo.Location.leading_comments"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_TrailingComments_field_fullname = "google.protobuf.SourceCodeInfo.Location.trailing_comments"u8;
public static readonly protoreflect.FullName SourceCodeInfo_Location_LeadingDetachedComments_field_fullname = "google.protobuf.SourceCodeInfo.Location.leading_detached_comments"u8;

public static protowire.Number SourceCodeInfo_Location_Path_field_number => 1;
public static protowire.Number SourceCodeInfo_Location_Span_field_number => 2;
public static protowire.Number SourceCodeInfo_Location_LeadingComments_field_number => 3;
public static protowire.Number SourceCodeInfo_Location_TrailingComments_field_number => 4;
public static protowire.Number SourceCodeInfo_Location_LeadingDetachedComments_field_number => 6;

public static readonly protoreflect.Name GeneratedCodeInfo_message_name = "GeneratedCodeInfo"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_message_fullname = "google.protobuf.GeneratedCodeInfo"u8;

public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_field_name = "annotation"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_field_fullname = "google.protobuf.GeneratedCodeInfo.annotation"u8;

public static protowire.Number GeneratedCodeInfo_Annotation_field_number => 1;

public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_message_name = "Annotation"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_message_fullname = "google.protobuf.GeneratedCodeInfo.Annotation"u8;

public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_Path_field_name = "path"u8;
public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_SourceFile_field_name = "source_file"u8;
public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_Begin_field_name = "begin"u8;
public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_End_field_name = "end"u8;
public static readonly protoreflect.Name GeneratedCodeInfo_Annotation_Semantic_field_name = "semantic"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_Path_field_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.path"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_SourceFile_field_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.source_file"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_Begin_field_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.begin"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_End_field_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.end"u8;
public static readonly protoreflect.FullName GeneratedCodeInfo_Annotation_Semantic_field_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.semantic"u8;

public static protowire.Number GeneratedCodeInfo_Annotation_Path_field_number => 1;
public static protowire.Number GeneratedCodeInfo_Annotation_SourceFile_field_number => 2;
public static protowire.Number GeneratedCodeInfo_Annotation_Begin_field_number => 3;
public static protowire.Number GeneratedCodeInfo_Annotation_End_field_number => 4;
public static protowire.Number GeneratedCodeInfo_Annotation_Semantic_field_number => 5;

public static readonly @string GeneratedCodeInfo_Annotation_Semantic_enum_fullname = "google.protobuf.GeneratedCodeInfo.Annotation.Semantic"u8;
public static readonly @string GeneratedCodeInfo_Annotation_Semantic_enum_name = "Semantic"u8;

public static UntypedInt GeneratedCodeInfo_Annotation_NONE_enum_value => 0;
public static UntypedInt GeneratedCodeInfo_Annotation_SET_enum_value => 1;
public static UntypedInt GeneratedCodeInfo_Annotation_ALIAS_enum_value => 2;

} // end genid_package
