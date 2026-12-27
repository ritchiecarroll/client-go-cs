// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

partial class protoreflect_package {

internal static slice<byte> appendFileDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "package", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendRepeatedField(b, "dependency", default);
        break;
    }
    case 10: {
        b = Ꮡp.appendRepeatedField(b, "public_dependency", default);
        break;
    }
    case 11: {
        b = Ꮡp.appendRepeatedField(b, "weak_dependency", default);
        break;
    }
    case 15: {
        b = Ꮡp.appendRepeatedField(b, "option_dependency", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendRepeatedField(b, "message_type", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendDescriptorProto⁔))));
        break;
    }
    case 5: {
        b = Ꮡp.appendRepeatedField(b, "enum_type", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumDescriptorProto⁔))));
        break;
    }
    case 6: {
        b = Ꮡp.appendRepeatedField(b, "service", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendServiceDescriptorProto⁔))));
        break;
    }
    case 7: {
        b = Ꮡp.appendRepeatedField(b, "extension", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldDescriptorProto⁔))));
        break;
    }
    case 8: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFileOptions⁔))));
        break;
    }
    case 9: {
        b = Ꮡp.appendSingularField(b, "source_code_info", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendSourceCodeInfo⁔))));
        break;
    }
    case 12: {
        b = Ꮡp.appendSingularField(b, "syntax", default);
        break;
    }
    case 14: {
        b = Ꮡp.appendSingularField(b, "edition", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "field", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldDescriptorProto⁔))));
        break;
    }
    case 6: {
        b = Ꮡp.appendRepeatedField(b, "extension", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldDescriptorProto⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendRepeatedField(b, "nested_type", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendDescriptorProto⁔))));
        break;
    }
    case 4: {
        b = Ꮡp.appendRepeatedField(b, "enum_type", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumDescriptorProto⁔))));
        break;
    }
    case 5: {
        b = Ꮡp.appendRepeatedField(b, "extension_range", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendDescriptorProto_ExtensionRange⁔))));
        break;
    }
    case 8: {
        b = Ꮡp.appendRepeatedField(b, "oneof_decl", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendOneofDescriptorProto⁔))));
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendMessageOptions⁔))));
        break;
    }
    case 9: {
        b = Ꮡp.appendRepeatedField(b, "reserved_range", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendDescriptorProto_ReservedRange⁔))));
        break;
    }
    case 10: {
        b = Ꮡp.appendRepeatedField(b, "reserved_name", default);
        break;
    }
    case 11: {
        b = Ꮡp.appendSingularField(b, "visibility", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendEnumDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "value", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumValueDescriptorProto⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumOptions⁔))));
        break;
    }
    case 4: {
        b = Ꮡp.appendRepeatedField(b, "reserved_range", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumDescriptorProto_EnumReservedRange⁔))));
        break;
    }
    case 5: {
        b = Ꮡp.appendRepeatedField(b, "reserved_name", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "visibility", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendServiceDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "method", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendMethodDescriptorProto⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendServiceOptions⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendFieldDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "number", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "label", default);
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "type", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "type_name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "extendee", default);
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "default_value", default);
        break;
    }
    case 9: {
        b = Ꮡp.appendSingularField(b, "oneof_index", default);
        break;
    }
    case 10: {
        b = Ꮡp.appendSingularField(b, "json_name", default);
        break;
    }
    case 8: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldOptions⁔))));
        break;
    }
    case 17: {
        b = Ꮡp.appendSingularField(b, "proto3_optional", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendFileOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "java_package", default);
        break;
    }
    case 8: {
        b = Ꮡp.appendSingularField(b, "java_outer_classname", default);
        break;
    }
    case 10: {
        b = Ꮡp.appendSingularField(b, "java_multiple_files", default);
        break;
    }
    case 20: {
        b = Ꮡp.appendSingularField(b, "java_generate_equals_and_hash", default);
        break;
    }
    case 27: {
        b = Ꮡp.appendSingularField(b, "java_string_check_utf8", default);
        break;
    }
    case 9: {
        b = Ꮡp.appendSingularField(b, "optimize_for", default);
        break;
    }
    case 11: {
        b = Ꮡp.appendSingularField(b, "go_package", default);
        break;
    }
    case 16: {
        b = Ꮡp.appendSingularField(b, "cc_generic_services", default);
        break;
    }
    case 17: {
        b = Ꮡp.appendSingularField(b, "java_generic_services", default);
        break;
    }
    case 18: {
        b = Ꮡp.appendSingularField(b, "py_generic_services", default);
        break;
    }
    case 23: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 31: {
        b = Ꮡp.appendSingularField(b, "cc_enable_arenas", default);
        break;
    }
    case 36: {
        b = Ꮡp.appendSingularField(b, "objc_class_prefix", default);
        break;
    }
    case 37: {
        b = Ꮡp.appendSingularField(b, "csharp_namespace", default);
        break;
    }
    case 39: {
        b = Ꮡp.appendSingularField(b, "swift_prefix", default);
        break;
    }
    case 40: {
        b = Ꮡp.appendSingularField(b, "php_class_prefix", default);
        break;
    }
    case 41: {
        b = Ꮡp.appendSingularField(b, "php_namespace", default);
        break;
    }
    case 44: {
        b = Ꮡp.appendSingularField(b, "php_metadata_namespace", default);
        break;
    }
    case 45: {
        b = Ꮡp.appendSingularField(b, "ruby_package", default);
        break;
    }
    case 50: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendSourceCodeInfo⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendRepeatedField(b, "location", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendSourceCodeInfo_Location⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendDescriptorProto_ExtensionRange⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "start", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "end", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendExtensionRangeOptions⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendOneofDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendOneofOptions⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendMessageOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "message_set_wire_format", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "no_standard_descriptor_accessor", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "map_entry", default);
        break;
    }
    case 11: {
        b = Ꮡp.appendSingularField(b, "deprecated_legacy_json_field_conflicts", default);
        break;
    }
    case 12: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendDescriptorProto_ReservedRange⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "start", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "end", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendEnumValueDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "number", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendEnumValueOptions⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendEnumOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 2: {
        b = Ꮡp.appendSingularField(b, "allow_alias", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "deprecated_legacy_json_field_conflicts", default);
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendEnumDescriptorProto_EnumReservedRange⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "start", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "end", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendMethodDescriptorProto⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "input_type", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "output_type", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "options", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendMethodOptions⁔))));
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "client_streaming", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "server_streaming", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendServiceOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 34: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 33: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendFieldOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "ctype", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "packed", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "jstype", default);
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "lazy", default);
        break;
    }
    case 15: {
        b = Ꮡp.appendSingularField(b, "unverified_lazy", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 10: {
        b = Ꮡp.appendSingularField(b, "weak", default);
        break;
    }
    case 16: {
        b = Ꮡp.appendSingularField(b, "debug_redact", default);
        break;
    }
    case 17: {
        b = Ꮡp.appendSingularField(b, "retention", default);
        break;
    }
    case 19: {
        b = Ꮡp.appendRepeatedField(b, "targets", default);
        break;
    }
    case 20: {
        b = Ꮡp.appendRepeatedField(b, "edition_defaults", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldOptions_EditionDefault⁔))));
        break;
    }
    case 21: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 22: {
        b = Ꮡp.appendSingularField(b, "feature_support", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldOptions_FeatureSupport⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendFeatureSet⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "field_presence", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "enum_type", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "repeated_field_encoding", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "utf8_validation", default);
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "message_encoding", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "json_format", default);
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "enforce_naming_style", default);
        break;
    }
    case 8: {
        b = Ꮡp.appendSingularField(b, "default_symbol_visibility", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendUninterpretedOption⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "name", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption_NamePart⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "identifier_value", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "positive_int_value", default);
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "negative_int_value", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "double_value", default);
        break;
    }
    case 7: {
        b = Ꮡp.appendSingularField(b, "string_value", default);
        break;
    }
    case 8: {
        b = Ꮡp.appendSingularField(b, "aggregate_value", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendSourceCodeInfo_Location⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendRepeatedField(b, "path", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "span", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "leading_comments", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "trailing_comments", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendRepeatedField(b, "leading_detached_comments", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendExtensionRangeOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }
    case 2: {
        b = Ꮡp.appendRepeatedField(b, "declaration", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendExtensionRangeOptions_Declaration⁔))));
        break;
    }
    case 50: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "verification", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendOneofOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendEnumValueOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "debug_redact", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "feature_support", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFieldOptions_FeatureSupport⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendMethodOptions⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 33: {
        b = Ꮡp.appendSingularField(b, "deprecated", default);
        break;
    }
    case 34: {
        b = Ꮡp.appendSingularField(b, "idempotency_level", default);
        break;
    }
    case 35: {
        b = Ꮡp.appendSingularField(b, "features", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendFeatureSet⁔))));
        break;
    }
    case 999: {
        b = Ꮡp.appendRepeatedField(b, "uninterpreted_option", new appendFunc(((Func<ж<SourcePath>, slice<byte>, slice<byte>>)(protoreflect_package.appendUninterpretedOption⁔))));
        break;
    }}

    return b;
}

internal static slice<byte> appendFieldOptions_EditionDefault⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 3: {
        b = Ꮡp.appendSingularField(b, "edition", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "value", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendFieldOptions_FeatureSupport⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "edition_introduced", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "edition_deprecated", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "deprecation_warning", default);
        break;
    }
    case 4: {
        b = Ꮡp.appendSingularField(b, "edition_removed", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendUninterpretedOption_NamePart⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "name_part", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "is_extension", default);
        break;
    }}

    return b;
}

internal static slice<byte> appendExtensionRangeOptions_Declaration⁔(/*this*/ ж<SourcePath> Ꮡp, slice<byte> b) {
    ref var p = ref Ꮡp.DerefOrNull();

    if (len(p) == 0) {
        return b;
    }
    switch ((p)[0]) {
    case 1: {
        b = Ꮡp.appendSingularField(b, "number", default);
        break;
    }
    case 2: {
        b = Ꮡp.appendSingularField(b, "full_name", default);
        break;
    }
    case 3: {
        b = Ꮡp.appendSingularField(b, "type", default);
        break;
    }
    case 5: {
        b = Ꮡp.appendSingularField(b, "reserved", default);
        break;
    }
    case 6: {
        b = Ꮡp.appendSingularField(b, "repeated", default);
        break;
    }}

    return b;
}

} // end protoreflect_package
