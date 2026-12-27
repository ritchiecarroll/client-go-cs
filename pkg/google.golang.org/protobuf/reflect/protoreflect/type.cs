// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using ExtensionDescriptor = go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor;

namespace go.google.golang.org.protobuf.reflect;

partial class protoreflect_package {

partial interface Descriptor :
    doNotImplement
{
    FileDescriptor ParentFile();
    Descriptor Parent();
    nint Index();
    Syntax Syntax();
    Name Name();
    FullName FullName();
    bool IsPlaceholder();
    ProtoMessage Options();
}

partial interface FileDescriptor :
    Descriptor,
    isFileDescriptor
{
    @string Path();
    FullName Package();
    FileImports Imports();
    EnumDescriptors Enums();
    MessageDescriptors Messages();
    ExtensionDescriptors Extensions();
    ServiceDescriptors Services();
    SourceLocations SourceLocations();
}
public partial interface isFileDescriptor {
    void ProtoType(FileDescriptor _);
}

partial interface FileImports :
    doNotImplement
{
    nint Len();
    FileImport Get(nint i);
}

partial struct FileImport {
    /*embed*/ public FileDescriptor FileDescriptor;
    public bool IsPublic;
    public bool IsWeak;
}

partial interface MessageDescriptor :
    Descriptor,
    isMessageDescriptor
{
    bool IsMapEntry();
    FieldDescriptors Fields();
    OneofDescriptors Oneofs();
    Names ReservedNames();
    FieldRanges ReservedRanges();
    FieldNumbers RequiredNumbers();
    FieldRanges ExtensionRanges();
    ProtoMessage ExtensionRangeOptions(nint i);
    EnumDescriptors Enums();
    MessageDescriptors Messages();
    ExtensionDescriptors Extensions();
}
public partial interface isMessageDescriptor {
    void ProtoType(MessageDescriptor _);
}

partial interface MessageType {
    Message New();
    Message Zero();
    MessageDescriptor Descriptor();
}

partial interface MessageFieldTypes :
    MessageType
{
    EnumType Enum(nint i);
    MessageType Message(nint i);
}

partial interface MessageDescriptors :
    doNotImplement
{
    nint Len();
    MessageDescriptor Get(nint i);
    MessageDescriptor ByName(Name s);
}

partial interface FieldDescriptor :
    Descriptor,
    isFieldDescriptor
{
    FieldNumber Number();
    Cardinality Cardinality();
    Kind Kind();
    bool HasJSONName();
    @string JSONName();
    @string TextName();
    bool HasPresence();
    bool IsExtension();
    bool HasOptionalKeyword();
    bool IsWeak();
    bool IsPacked();
    bool IsList();
    bool IsMap();
    FieldDescriptor MapKey();
    FieldDescriptor MapValue();
    bool HasDefault();
    Value Default();
    EnumValueDescriptor DefaultEnumValue();
    OneofDescriptor ContainingOneof();
    MessageDescriptor ContainingMessage();
    EnumDescriptor Enum();
    MessageDescriptor Message();
}
public partial interface isFieldDescriptor {
    void ProtoType(FieldDescriptor _);
}

partial interface FieldDescriptors :
    doNotImplement
{
    nint Len();
    FieldDescriptor Get(nint i);
    FieldDescriptor ByName(Name s);
    FieldDescriptor ByJSONName(@string s);
    FieldDescriptor ByTextName(@string s);
    FieldDescriptor ByNumber(FieldNumber n);
}

partial interface OneofDescriptor :
    Descriptor,
    isOneofDescriptor
{
    bool IsSynthetic();
    FieldDescriptors Fields();
}
public partial interface isOneofDescriptor {
    void ProtoType(OneofDescriptor _);
}

partial interface OneofDescriptors :
    doNotImplement
{
    nint Len();
    OneofDescriptor Get(nint i);
    OneofDescriptor ByName(Name s);
}

partial interface ExtensionTypeDescriptor :
    ExtensionDescriptor
{
    ExtensionType Type();
    ExtensionDescriptor Descriptor();
}

partial interface ExtensionDescriptors :
    doNotImplement
{
    nint Len();
    ExtensionDescriptor Get(nint i);
    ExtensionDescriptor ByName(Name s);
}

partial interface ExtensionType {
    Value New();
    Value Zero();
    ExtensionTypeDescriptor TypeDescriptor();
    Value ValueOf(any _);
    any InterfaceOf(Value _);
    bool IsValidValue(Value _);
    bool IsValidInterface(any _);
}

partial interface EnumDescriptor :
    Descriptor,
    isEnumDescriptor
{
    EnumValueDescriptors Values();
    Names ReservedNames();
    EnumRanges ReservedRanges();
    bool IsClosed();
}
public partial interface isEnumDescriptor {
    void ProtoType(EnumDescriptor _);
}

partial interface EnumType {
    Enum New(EnumNumber n);
    EnumDescriptor Descriptor();
}

partial interface EnumDescriptors :
    doNotImplement
{
    nint Len();
    EnumDescriptor Get(nint i);
    EnumDescriptor ByName(Name s);
}

partial interface EnumValueDescriptor :
    Descriptor,
    isEnumValueDescriptor
{
    EnumNumber Number();
}
public partial interface isEnumValueDescriptor {
    void ProtoType(EnumValueDescriptor _);
}

partial interface EnumValueDescriptors :
    doNotImplement
{
    nint Len();
    EnumValueDescriptor Get(nint i);
    EnumValueDescriptor ByName(Name s);
    EnumValueDescriptor ByNumber(EnumNumber n);
}

partial interface ServiceDescriptor :
    Descriptor,
    isServiceDescriptor
{
    MethodDescriptors Methods();
}
public partial interface isServiceDescriptor {
    void ProtoType(ServiceDescriptor _);
}

partial interface ServiceDescriptors :
    doNotImplement
{
    nint Len();
    ServiceDescriptor Get(nint i);
    ServiceDescriptor ByName(Name s);
}

partial interface MethodDescriptor :
    Descriptor,
    isMethodDescriptor
{
    MessageDescriptor Input();
    MessageDescriptor Output();
    bool IsStreamingClient();
    bool IsStreamingServer();
}
public partial interface isMethodDescriptor {
    void ProtoType(MethodDescriptor _);
}

partial interface MethodDescriptors :
    doNotImplement
{
    nint Len();
    MethodDescriptor Get(nint i);
    MethodDescriptor ByName(Name s);
}

} // end protoreflect_package
