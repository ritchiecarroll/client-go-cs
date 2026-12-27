// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using Methods = go.google.golang.org.protobuf.reflect.protoreflect_package.methodsᴛ1;
global using SupportFlags = ulong;
global using SizeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeInputᴛ1;
global using SizeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.sizeOutputᴛ1;
global using MarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalInputᴛ1;
global using MarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.marshalOutputᴛ1;
global using MarshalInputFlags = byte;
global using UnmarshalInput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalInputᴛ1;
global using UnmarshalOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using UnmarshalInputFlags = byte;
global using UnmarshalOutputFlags = byte;
global using MergeInput = go.google.golang.org.protobuf.reflect.protoreflect_package.mergeInputᴛ1;
global using MergeOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.unmarshalOutputᴛ1;
global using MergeOutputFlags = byte;
global using CheckInitializedInput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedInputᴛ1;
global using CheckInitializedOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.checkInitializedOutputᴛ1;
global using EqualInput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalInputᴛ1;
global using EqualOutput = go.google.golang.org.protobuf.reflect.protoreflect_package.equalOutputᴛ1;

namespace go.google.golang.org.protobuf.runtime;

using pragma = go.google.golang.org.protobuf.@internal.pragma_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.@internal;
using go.google.golang.org.protobuf.reflect;

partial class protoiface_package {

public const SupportFlags SupportMarshalDeterministic = /* 1 << iota */ 1;
public const SupportFlags SupportUnmarshalDiscardUnknown = 2;

public const MarshalInputFlags MarshalDeterministic = /* 1 << iota */ 1;
public const MarshalInputFlags MarshalUseCachedSize = 2;

public const UnmarshalInputFlags UnmarshalDiscardUnknown = /* 1 << iota */ 1;
public const UnmarshalInputFlags UnmarshalAliasBuffer = 2;
public const UnmarshalInputFlags UnmarshalValidated = 4;
public const UnmarshalInputFlags UnmarshalCheckRequired = 8;
public const UnmarshalInputFlags UnmarshalNoLazyDecoding = 16;

public const UnmarshalOutputFlags UnmarshalInitialized = /* 1 << iota */ 1;

public const MergeOutputFlags MergeComplete = /* 1 << iota */ 1;

} // end protoiface_package
