// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using json = encoding.json_package;
using yamlutils = global::go.github.com.go_openapi.swag.yamlutils_package;
using encoding;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static (json.RawMessage, error) YAMLToJSON(any data) { return yamlutils.YAMLToJSON(data); }

public static (any, error) BytesToYAMLDoc(slice<byte> data) { return yamlutils.BytesToYAMLDoc(data); }

} // end swag_package
