// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using json = encoding.json_package;
using errors = errors_package;
using filepath = global::go.path.filepath_package;
using encoding;
using global::go.path;
using ꓸꓸꓸOption = variadic<loading_package.Option>;

partial class loading_package {

public static bool JSONMatcher(@string path) {
    @string ext = filepath.Ext(path);
    return ext == ".json"u8 || ext == ".jsn"u8 || ext == ".jso"u8;
}

public static (json.RawMessage, error) JSONDoc(@string path, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp;

    var (data, err) = LoadFromFileOrHTTP(path, opts.ꓸꓸꓸ);
    if (err != nil) {
        return (default, errors.Join(err, ErrLoader));
    }
    return ((json.RawMessage)data, default);
}

} // end loading_package
