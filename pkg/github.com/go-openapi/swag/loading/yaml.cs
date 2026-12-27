// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using json = encoding.json_package;
using filepath = global::go.path.filepath_package;
using yamlutils = global::go.github.com.go_openapi.swag.yamlutils_package;
using encoding;
using global::go.github.com.go_openapi.swag;
using global::go.path;
using ꓸꓸꓸOption = variadic<loading_package.Option>;

partial class loading_package {

public static bool YAMLMatcher(@string path) {
    @string ext = filepath.Ext(path);
    return ext == ".yaml"u8 || ext == ".yml"u8;
}

public static (json.RawMessage, error) YAMLDoc(@string path, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp;

    var (yamlDoc, err) = YAMLData(path, opts.ꓸꓸꓸ);
    if (err != nil) {
        return (default, err);
    }

    return yamlutils.YAMLToJSON(yamlDoc);
}

public static (any, error) YAMLData(@string path, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp;

    var (data, err) = LoadFromFileOrHTTP(path, opts.ꓸꓸꓸ);
    if (err != nil) {
        return (default, err);
    }

    return yamlutils.BytesToYAMLDoc(data);
}

} // end loading_package
