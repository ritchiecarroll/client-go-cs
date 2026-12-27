// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using descopts = global::go.google.golang.org.protobuf.@internal.descopts_package;
using pragma = global::go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;
using global::go.google.golang.org.protobuf.@internal;
using global::go.google.golang.org.protobuf.reflect;

partial class filedesc_package {

internal static ж<Names> emptyNames = @new<Names>();
internal static ж<EnumRanges> emptyEnumRanges = @new<EnumRanges>();
internal static ж<FieldRanges> emptyFieldRanges = @new<FieldRanges>();
internal static ж<FieldNumbers> emptyFieldNumbers = @new<FieldNumbers>();
internal static ж<SourceLocations> emptySourceLocations = @new<SourceLocations>();
internal static ж<FileImports> emptyFiles = @new<FileImports>();
internal static ж<Messages> emptyMessages = @new<Messages>();
internal static ж<Fields> emptyFields = @new<Fields>();
internal static ж<Oneofs> emptyOneofs = @new<Oneofs>();
internal static ж<Enums> emptyEnums = @new<Enums>();
internal static ж<EnumValues> emptyEnumValues = @new<EnumValues>();
internal static ж<Extensions> emptyExtensions = @new<Extensions>();
internal static ж<Services> emptyServices = @new<Services>();

partial struct PlaceholderFile /*@string*/;

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ PlaceholderFile f) { return f; }
internal static protoreflect.Descriptor Parent⁔(/*this*/ PlaceholderFile f) { return default; }
internal static nint Index⁔(/*this*/ PlaceholderFile f) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ PlaceholderFile f) { return 0; }
internal static protoreflect.Name Name⁔(/*this*/ PlaceholderFile f) { return (@string)""u8; }
internal static protoreflect.FullName FullName⁔(/*this*/ PlaceholderFile f) { return (@string)""u8; }
internal static bool IsPlaceholder⁔(/*this*/ PlaceholderFile f) { return true; }
internal static protoreflect.ProtoMessage Options⁔(/*this*/ PlaceholderFile f) { return descopts.File; }
internal static @string Path⁔(/*this*/ PlaceholderFile f) { return (@string)f; }
internal static protoreflect.FullName Package⁔(/*this*/ PlaceholderFile f) { return (@string)""u8; }
internal static protoreflect.FileImports Imports⁔(/*this*/ PlaceholderFile f) { return new FileImportsжFileImports(emptyFiles); }
internal static protoreflect.MessageDescriptors Messages⁔(/*this*/ PlaceholderFile f) { return new MessagesжMessageDescriptors(emptyMessages); }
internal static protoreflect.EnumDescriptors Enums⁔(/*this*/ PlaceholderFile f) { return new EnumsжEnumDescriptors(emptyEnums); }
internal static protoreflect.ExtensionDescriptors Extensions⁔(/*this*/ PlaceholderFile f) { return new ExtensionsжExtensionDescriptors(emptyExtensions); }
internal static protoreflect.ServiceDescriptors Services⁔(/*this*/ PlaceholderFile f) { return new ServicesжServiceDescriptors(emptyServices); }
internal static protoreflect.SourceLocations SourceLocations⁔(/*this*/ PlaceholderFile f) { return new SourceLocationsжSourceLocations(emptySourceLocations); }
internal static void ProtoType⁔(/*this*/ PlaceholderFile f, protoreflect.FileDescriptor _) { return; }
internal static void ProtoInternal⁔(/*this*/ PlaceholderFile f, pragma.DoNotImplement _) { return; }

partial struct PlaceholderEnum /*@string*/;

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ PlaceholderEnum e) { return default; }
internal static protoreflect.Descriptor Parent⁔(/*this*/ PlaceholderEnum e) { return default; }
internal static nint Index⁔(/*this*/ PlaceholderEnum e) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ PlaceholderEnum e) { return 0; }
internal static protoreflect.Name Name⁔(/*this*/ PlaceholderEnum e) { return ((protoreflect.FullName)(@string)e).Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ PlaceholderEnum e) { return (protoreflect.FullName)(@string)e; }
internal static bool IsPlaceholder⁔(/*this*/ PlaceholderEnum e) { return true; }
internal static protoreflect.ProtoMessage Options⁔(/*this*/ PlaceholderEnum e) { return descopts.Enum; }
internal static protoreflect.EnumValueDescriptors Values⁔(/*this*/ PlaceholderEnum e) { return new EnumValuesжEnumValueDescriptors(emptyEnumValues); }
internal static protoreflect.Names ReservedNames⁔(/*this*/ PlaceholderEnum e) { return new NamesжNames(emptyNames); }
internal static protoreflect.EnumRanges ReservedRanges⁔(/*this*/ PlaceholderEnum e) { return new EnumRangesжEnumRanges(emptyEnumRanges); }
internal static bool IsClosed⁔(/*this*/ PlaceholderEnum e) { return false; }
internal static void ProtoType⁔(/*this*/ PlaceholderEnum e, protoreflect.EnumDescriptor _) { return; }
internal static void ProtoInternal⁔(/*this*/ PlaceholderEnum e, pragma.DoNotImplement _) { return; }

partial struct PlaceholderEnumValue /*@string*/;

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ PlaceholderEnumValue e) { return default; }
internal static protoreflect.Descriptor Parent⁔(/*this*/ PlaceholderEnumValue e) { return default; }
internal static nint Index⁔(/*this*/ PlaceholderEnumValue e) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ PlaceholderEnumValue e) { return 0; }
internal static protoreflect.Name Name⁔(/*this*/ PlaceholderEnumValue e) { return ((protoreflect.FullName)(@string)e).Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ PlaceholderEnumValue e) { return (protoreflect.FullName)(@string)e; }
internal static bool IsPlaceholder⁔(/*this*/ PlaceholderEnumValue e) { return true; }
internal static protoreflect.ProtoMessage Options⁔(/*this*/ PlaceholderEnumValue e) { return descopts.EnumValue; }
internal static protoreflect.EnumNumber Number⁔(/*this*/ PlaceholderEnumValue e) { return 0; }
internal static void ProtoType⁔(/*this*/ PlaceholderEnumValue e, protoreflect.EnumValueDescriptor _) { return; }
internal static void ProtoInternal⁔(/*this*/ PlaceholderEnumValue e, pragma.DoNotImplement _) { return; }

partial struct PlaceholderMessage /*@string*/;

internal static protoreflect.FileDescriptor ParentFile⁔(/*this*/ PlaceholderMessage m) { return default; }
internal static protoreflect.Descriptor Parent⁔(/*this*/ PlaceholderMessage m) { return default; }
internal static nint Index⁔(/*this*/ PlaceholderMessage m) { return 0; }
internal static protoreflect.Syntax Syntax⁔(/*this*/ PlaceholderMessage m) { return 0; }
internal static protoreflect.Name Name⁔(/*this*/ PlaceholderMessage m) { return ((protoreflect.FullName)(@string)m).Name(); }
internal static protoreflect.FullName FullName⁔(/*this*/ PlaceholderMessage m) { return (protoreflect.FullName)(@string)m; }
internal static bool IsPlaceholder⁔(/*this*/ PlaceholderMessage m) { return true; }
internal static protoreflect.ProtoMessage Options⁔(/*this*/ PlaceholderMessage m) { return descopts.Message; }
internal static bool IsMapEntry⁔(/*this*/ PlaceholderMessage m) { return false; }
internal static protoreflect.FieldDescriptors Fields⁔(/*this*/ PlaceholderMessage m) { return new FieldsжFieldDescriptors(emptyFields); }
internal static protoreflect.OneofDescriptors Oneofs⁔(/*this*/ PlaceholderMessage m) { return new OneofsжOneofDescriptors(emptyOneofs); }
internal static protoreflect.Names ReservedNames⁔(/*this*/ PlaceholderMessage m) { return new NamesжNames(emptyNames); }
internal static protoreflect.FieldRanges ReservedRanges⁔(/*this*/ PlaceholderMessage m) { return new FieldRangesжFieldRanges(emptyFieldRanges); }
internal static protoreflect.FieldNumbers RequiredNumbers⁔(/*this*/ PlaceholderMessage m) { return new FieldNumbersжFieldNumbers(emptyFieldNumbers); }
internal static protoreflect.FieldRanges ExtensionRanges⁔(/*this*/ PlaceholderMessage m) { return new FieldRangesжFieldRanges(emptyFieldRanges); }
internal static protoreflect.ProtoMessage ExtensionRangeOptions⁔(/*this*/ PlaceholderMessage m, nint _) {
    throw panic("index out of range");
}
internal static protoreflect.MessageDescriptors Messages⁔(/*this*/ PlaceholderMessage m) { return new MessagesжMessageDescriptors(emptyMessages); }
internal static protoreflect.EnumDescriptors Enums⁔(/*this*/ PlaceholderMessage m) { return new EnumsжEnumDescriptors(emptyEnums); }
internal static protoreflect.ExtensionDescriptors Extensions⁔(/*this*/ PlaceholderMessage m) { return new ExtensionsжExtensionDescriptors(emptyExtensions); }
internal static void ProtoType⁔(/*this*/ PlaceholderMessage m, protoreflect.MessageDescriptor _) { return; }
internal static void ProtoInternal⁔(/*this*/ PlaceholderMessage m, pragma.DoNotImplement _) { return; }

} // end filedesc_package
