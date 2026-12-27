// Copyright 2020 Google LLC. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//    http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.github.com.google.gnostic_models.openapiv3;

using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using compiler = global::go.github.com.google.gnostic_models.compiler_package;
using global::go.github.com.google.gnostic_models;

partial class openapi_v3_package {

public static (ж<Document>, error) ParseDocument(slice<byte> b) {
    var (info, err) = compiler.ReadInfoFromBytes("", b);
    if (err != nil) {
        return (default, err);
    }
    var root = info.Content[0];
    return NewDocument(root, compiler.NewContextWithExtensions("$root", root, nil, nil));
}

internal static (slice<byte>, error) YAMLValue⁔(/*this*/ ж<Document> Ꮡd, @string comment) {
    var rawInfo = Ꮡd.ToRawInfo();
    rawInfo = Ꮡ(new yaml.Node(
        Kind: yaml.DocumentNode,
        Content: [rawInfo],
        HeadComment: comment
    ));
    return yaml.Marshal(rawInfo.OrTypedNil());
}

} // end openapi_v3_package
