// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using bytes = bytes_package;
using json = encoding.json_package;
using adapters = go.github.com.go_openapi.swag.jsonutils.adapters_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using encoding;
using go.github.com.go_openapi.swag.jsonutils;
using go.github.com.go_openapi.swag.jsonutils.adapters;

partial class jsonutils_package {

public static (slice<byte>, error) WriteJSON(any value) { GoFrame ᒐ = default; try {
    {
        var (orderedMap, isOrdered) = value._<ifaces.Ordered>(ᐧ); if (isOrdered) {
            var orderedMarshaler = adapters.OrderedMarshalAdapterFor(orderedMap);

            if (orderedMarshaler != nil) {
                defer(orderedMarshaler.Redeem, ref ᒐ);

                return orderedMarshaler.OrderedMarshal(orderedMap);
            }
        }
    }

    var marshaler = adapters.MarshalAdapterFor(value);
    if (marshaler != nil) {
        defer(marshaler.Redeem, ref ᒐ);

        return marshaler.Marshal(value);
    }

    return json.Marshal(value);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static error ReadJSON(slice<byte> data, any value) { GoFrame ᒐ = default; try {
    var trimmedData = bytes.Trim(data, "\x00");

    {
        var (orderedMap, isOrdered) = value._<ifaces.SetOrdered>(ᐧ); if (isOrdered) {
            var orderedUnmarshaler = adapters.OrderedUnmarshalAdapterFor(orderedMap);

            if (orderedUnmarshaler != nil) {
                defer(orderedUnmarshaler.Redeem, ref ᒐ);

                return orderedUnmarshaler.OrderedUnmarshal(trimmedData, orderedMap);
            }
        }
    }

    var unmarshaler = adapters.UnmarshalAdapterFor(value);
    if (unmarshaler != nil) {
        defer(unmarshaler.Redeem, ref ᒐ);

        return unmarshaler.Unmarshal(trimmedData, value);
    }

    return json.Unmarshal(trimmedData, value);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static error FromDynamicJSON(any source, any target) {
    var (b, err) = WriteJSON(source);
    if (err != nil) {
        return err;
    }

    return ReadJSON(b, target);
}

} // end jsonutils_package
