// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

// import _ "embed" (init forced in ImportInitializers)

partial class editiondefaults_package {

public static readonly ж<slice<byte>> ᏑDefaults = new StaticBox<slice<byte>>(go.embed_package.ΔEmbedBytes<byte>(typeof(editiondefaults_package).Assembly, "go.embed/google.golang.org/protobuf/internal/editiondefaults/", "editions_defaults.binpb"));
public static ref slice<byte> Defaults => ref ((StaticBox<slice<byte>>)ᏑDefaults).ValueSlot;

} // end editiondefaults_package
