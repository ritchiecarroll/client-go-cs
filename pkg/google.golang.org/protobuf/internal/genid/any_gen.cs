// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_any_proto = "google/protobuf/any.proto"u8;

public static readonly protoreflect.Name Any_message_name = "Any"u8;
public static readonly protoreflect.FullName Any_message_fullname = "google.protobuf.Any"u8;

public static readonly protoreflect.Name Any_TypeUrl_field_name = "type_url"u8;
public static readonly protoreflect.Name Any_Value_field_name = "value"u8;
public static readonly protoreflect.FullName Any_TypeUrl_field_fullname = "google.protobuf.Any.type_url"u8;
public static readonly protoreflect.FullName Any_Value_field_fullname = "google.protobuf.Any.value"u8;

public static protowire.Number Any_TypeUrl_field_number => 1;
public static protowire.Number Any_Value_field_number => 2;

} // end genid_package
