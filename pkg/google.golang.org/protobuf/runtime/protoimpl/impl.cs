// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using DescBuilder = go.google.golang.org.protobuf.@internal.filedesc_package.Builder;
global using TypeBuilder = go.google.golang.org.protobuf.@internal.filetype_package.Builder;
global using EnumInfo = go.google.golang.org.protobuf.@internal.impl_package.EnumInfo;
global using MessageInfo = go.google.golang.org.protobuf.@internal.impl_package.MessageInfo;
global using ExtensionInfo = go.google.golang.org.protobuf.@internal.impl_package.ExtensionInfo;
global using MessageState = go.google.golang.org.protobuf.@internal.impl_package.MessageState;
global using SizeCache = int;
global using WeakFields = go.map<int, go.google.golang.org.protobuf.reflect.protoreflect_package.ProtoMessage>;
global using UnknownFields = go.slice<byte>;
global using ExtensionFields = go.map<int, go.google.golang.org.protobuf.@internal.impl_package.ExtensionField>;
global using ExtensionFieldV1 = go.google.golang.org.protobuf.@internal.impl_package.ExtensionField;
global using Pointer = go.google.golang.org.protobuf.@internal.impl_package.Pointer;
global using LazyUnmarshalInfo = go.ж<go.google.golang.org.protobuf.@internal.protolazy_package.XXX_lazyUnmarshalInfo>;
global using RaceDetectHookData = go.google.golang.org.protobuf.@internal.impl_package.RaceDetectHookData;

namespace go.google.golang.org.protobuf.runtime;

using filedesc = global::go.google.golang.org.protobuf.@internal.filedesc_package;
using filetype = global::go.google.golang.org.protobuf.@internal.filetype_package;
using impl = global::go.google.golang.org.protobuf.@internal.impl_package;
using protolazy = global::go.google.golang.org.protobuf.@internal.protolazy_package;
using global::go.google.golang.org.protobuf.@internal;

partial class protoimpl_package {

public const bool UnsafeEnabled = /* impl.UnsafeEnabled */ true;

public static readonly ж<impl.Export> ᏑX = new StaticBox<impl.Export>(default(impl.Export));
public static ref impl.Export X => ref ((StaticBox<impl.Export>)ᏑX).ValueSlot;

} // end protoimpl_package
