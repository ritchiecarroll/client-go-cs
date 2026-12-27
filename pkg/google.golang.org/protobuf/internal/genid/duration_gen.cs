// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_duration_proto = "google/protobuf/duration.proto"u8;

public static readonly protoreflect.Name Duration_message_name = "Duration"u8;
public static readonly protoreflect.FullName Duration_message_fullname = "google.protobuf.Duration"u8;

public static readonly protoreflect.Name Duration_Seconds_field_name = "seconds"u8;
public static readonly protoreflect.Name Duration_Nanos_field_name = "nanos"u8;
public static readonly protoreflect.FullName Duration_Seconds_field_fullname = "google.protobuf.Duration.seconds"u8;
public static readonly protoreflect.FullName Duration_Nanos_field_fullname = "google.protobuf.Duration.nanos"u8;

public static protowire.Number Duration_Seconds_field_number => 1;
public static protowire.Number Duration_Nanos_field_number => 2;

} // end genid_package
