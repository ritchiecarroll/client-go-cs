// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.runtime;

using version = global::go.google.golang.org.protobuf.@internal.version_package;
using global::go.google.golang.org.protobuf.@internal;

partial class protoimpl_package {

public static UntypedInt MaxVersion => /* version.Minor */ 36;
public static UntypedInt GenVersion => 20;
public static UntypedInt MinVersion => 0;

partial struct EnforceVersion /*num:nuint*/;

internal static EnforceVersion _ᴛ1ʗ => /* EnforceVersion(GenVersion - MinVersion) */ 20;
internal static EnforceVersion _ᴛ2ʗ => /* EnforceVersion(MaxVersion - GenVersion) */ 16;

} // end protoimpl_package
