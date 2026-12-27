// Copyright 2021 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using unix = go.golang.org.x.sys.unix_package;
using go.golang.org.x.sys;

partial class term_package {

internal static UntypedInt ioctlReadTermios => /* unix.TCGETS */ 21505;
internal static UntypedInt ioctlWriteTermios => /* unix.TCSETS */ 21506;

} // end term_package
