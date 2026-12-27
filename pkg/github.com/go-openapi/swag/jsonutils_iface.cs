// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

global using JSONMapSlice = go.github.com.go_openapi.swag.jsonutils_package.JSONMapSlice;
global using JSONMapItem = go.github.com.go_openapi.swag.jsonutils_package.JSONMapItem;

namespace go.github.com.go_openapi;

using log = log_package;
using jsonutils = global::go.github.com.go_openapi.swag.jsonutils_package;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static (slice<byte>, error) WriteJSON(any data) { return jsonutils.WriteJSON(data); }

public static error ReadJSON(slice<byte> data, any value) { return jsonutils.ReadJSON(data, value); }

public static error DynamicJSONToStruct(any data, any target) {
    return jsonutils.FromDynamicJSON(data, target);
}

public static slice<byte> ConcatJSON(params variadic<slice<byte>> blobsʗp) {
    var blobs = blobsʗp;

    return jsonutils.ConcatJSON(blobs.ꓸꓸꓸ);
}

public static any ToDynamicJSON(any value) {
    ref var res = ref heap<any>(out var Ꮡres);
    var err = FromDynamicJSON(value, Ꮡres); if (err != nil) {
        log.Println(err);
    }

    return res;
}

public static error FromDynamicJSON(any data, any target) { return jsonutils.FromDynamicJSON(data, target); }

} // end swag_package
