// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.reflect;

using protowire = go.google.golang.org.protobuf.encoding.protowire_package;
using go.google.golang.org.protobuf.encoding;

partial class protoreflect_package {

partial interface Enum {
    EnumDescriptor Descriptor();
    EnumType Type();
    EnumNumber Number();
}

partial interface Message {
    MessageDescriptor Descriptor();
    MessageType Type();
    Message New();
    ProtoMessage Interface();
    void Range(Func<FieldDescriptor, Value, bool> f);
    bool Has(FieldDescriptor _);
    void Clear(FieldDescriptor _);
    Value Get(FieldDescriptor _);
    void Set(FieldDescriptor _Δp0, Value _Δp1);
    Value Mutable(FieldDescriptor _);
    Value NewField(FieldDescriptor _);
    FieldDescriptor WhichOneof(OneofDescriptor _);
    RawFields GetUnknown();
    void SetUnknown(RawFields _);
    bool IsValid();
    ж<methods> ProtoMethods();
}

partial struct RawFields /*[]byte*/;

internal static bool IsValid⁔(/*this*/ RawFields b) {
    while (len(b) > 0) {
        var (_, _, n) = protowire.ConsumeField(b);
        if (n < 0) {
            return false;
        }
        b = b.slice(n);
    }
    return true;
}

partial interface List {
    nint Len();
    Value Get(nint _);
    void Set(nint _Δp0, Value _Δp1);
    void Append(Value _);
    Value AppendMutable();
    void Truncate(nint _);
    Value NewElement();
    bool IsValid();
}

partial interface Map {
    nint Len();
    void Range(Func<MapKey, Value, bool> f);
    bool Has(MapKey _);
    void Clear(MapKey _);
    Value Get(MapKey _);
    void Set(MapKey _Δp0, Value _Δp1);
    Value Mutable(MapKey _);
    Value NewValue();
    bool IsValid();
}

} // end protoreflect_package
