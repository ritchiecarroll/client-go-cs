// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class genid_package {

public static readonly @string File_google_protobuf_timestamp_proto = "google/protobuf/timestamp.proto"u8;

public static readonly protoreflect.Name Timestamp_message_name = "Timestamp"u8;
public static readonly protoreflect.FullName Timestamp_message_fullname = "google.protobuf.Timestamp"u8;

public static readonly protoreflect.Name Timestamp_Seconds_field_name = "seconds"u8;
public static readonly protoreflect.Name Timestamp_Nanos_field_name = "nanos"u8;
public static readonly protoreflect.FullName Timestamp_Seconds_field_fullname = "google.protobuf.Timestamp.seconds"u8;
public static readonly protoreflect.FullName Timestamp_Nanos_field_fullname = "google.protobuf.Timestamp.nanos"u8;

public static protowire.Number Timestamp_Seconds_field_number => 1;
public static protowire.Number Timestamp_Nanos_field_number => 2;

} // end genid_package
