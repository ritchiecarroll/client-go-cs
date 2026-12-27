// Copyright 2020 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using methods = go.google.golang.org.protobuf.reflect.protoreflect_package.methodsᴛ1;
global using supportFlags = ulong;
global using sizeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeInputᴛ1;
global using sizeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeOutputᴛ1;
global using marshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalInputᴛ1;
global using marshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalOutputᴛ1;
global using unmarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1;
global using unmarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using mergeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.mergeInputᴛ1;
global using mergeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using checkInitializedInput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedInputᴛ1;
global using checkInitializedOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedOutputᴛ1;
global using equalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalInputᴛ1;
global using equalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalOutputᴛ1;

namespace go.google.golang.org.protobuf.reflect;

using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using System.Runtime.InteropServices;
using go.google.golang.org.protobuf.@internal;

partial class protoreflect_package {

public partial struct methodsᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public supportFlags Flags;
    public Func<sizeInput, sizeOutput> Size;
    public Func<marshalInput, (marshalOutput, error)> Marshal;
    public Func<unmarshalInput, (unmarshalOutput, error)> Unmarshal;
    public Func<mergeInput, mergeOutput> Merge;
    public Func<checkInitializedInput, (checkInitializedOutput, error)> CheckInitialized;
    public Func<equalInput, equalOutput> Equal;
}

public partial struct sizeInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message Message;
    public uint8 Flags;
}

[StructLayout(LayoutKind.Explicit, Size = 8)] public partial struct sizeOutputᴛ1 /*dyn*/ {
    [FieldOffset(0)] /*embed*/ public readonly go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    [FieldOffset(0)] public nint Size;
}

public partial struct marshalInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message Message;
    public slice<byte> Buf;
    public uint8 Flags;
}

public partial struct marshalOutputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public slice<byte> Buf;
}

public partial interface unmarshalInputᴛ1_Resolver /*dyn*/ {
    (ExtensionType, error) FindExtensionByName(FullName field);
    (ExtensionType, error) FindExtensionByNumber(FullName message, FieldNumber field);
}

public partial struct unmarshalInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message Message;
    public slice<byte> Buf;
    public uint8 Flags;
    public unmarshalInputᴛ1_Resolver Resolver;
    public nint Depth;
}

[StructLayout(LayoutKind.Explicit, Size = 1)] public partial struct unmarshalOutputᴛ1 /*dyn*/ {
    [FieldOffset(0)] /*embed*/ public readonly go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    [FieldOffset(0)] public uint8 Flags;
}

public partial struct mergeInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message Source;
    public Message Destination;
}

public partial struct checkInitializedInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message Message;
}

public partial struct checkInitializedOutputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
}

public partial struct equalInputᴛ1 /*dyn*/ {
    /*embed*/ public go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    public Message MessageA;
    public Message MessageB;
}

[StructLayout(LayoutKind.Explicit, Size = 1)] public partial struct equalOutputᴛ1 /*dyn*/ {
    [FieldOffset(0)] /*embed*/ public readonly go.google.golang.org.protobuf.@internal.pragma_package.NoUnkeyedLiterals NoUnkeyedLiterals;
    [FieldOffset(0)] public bool Equal;
}

} // end protoreflect_package
