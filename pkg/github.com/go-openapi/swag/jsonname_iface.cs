// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

global using NameProvider = go.github.com.go_openapi.jsonpointer.jsonname_package.NameProvider;

namespace go.github.com.go_openapi;

using jsonname = global::go.github.com.go_openapi.jsonpointer.jsonname_package;
using global::go.github.com.go_openapi.jsonpointer;

partial class swag_package {

public static ж<jsonname.NameProvider> DefaultJSONNameProvider = jsonname.DefaultJSONNameProvider;

public static ж<NameProvider> NewNameProvider() { return jsonname.NewNameProvider(); }

} // end swag_package
