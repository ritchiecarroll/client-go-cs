/*
Copyright 2024 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.@internal;

using reflect = reflect_package;
using cbor = github.com.fxamacker.cbor.v2.cbor_package;
using github.com.fxamacker.cbor.v2;

partial class modes_package {

internal static ж<cbor.SimpleValueRegistry> simpleValues;
internal static void initᴛsimpleValues() { simpleValues = func([GoFunc("init.func1")] ж<cbor.SimpleValueRegistry> () => {
    slice<Func<ж<cbor.SimpleValueRegistry>, error>> opts = default;
    for (nint sv = 0; sv <= 255; sv++) {
        switch (sv) {
        case 20: {
            break;
        }
        case 21: {
            break;
        }
        case 22: {
            break;
        }
        case 24 or 25 or 26 or 27 or 28 or 29 or 30 or 31: {
            break;
        }
        default: {
            opts = append(opts, cbor.WithRejectedSimpleValue((cbor.SimpleValue)(uint8)sv));
            break;
        }}

    }
    var (simpleValues, err) = cbor.NewSimpleValueRegistryFromDefaults(opts.ꓸꓸꓸ);
    if (err != nil) {
        throw panic(err);
    }
    return simpleValues;
})(); }

internal static cbor.DecMode decode;
internal static void initᴛdecode() { decode = func([GoFunc("init.func2")] cbor.DecMode () => {
    var (decode, err) = new cbor.DecOptions(
        DupMapKey: cbor.DupMapKeyEnforcedAPF,

        TimeTag: cbor.DecTagOptional,

        MaxNestedLevels: 10000,

        MaxArrayElements: 2147483647,

        MaxMapPairs: 2097152,

        IndefLength: cbor.IndefLengthAllowed,

        TagsMd: cbor.TagsAllowed,

        IntDec: cbor.IntDecConvertSignedOrFail,

        MapKeyByteString: cbor.MapKeyByteStringForbidden,

        ExtraReturnErrors: cbor.ExtraDecErrorUnknownField,

        DefaultMapType: reflect.TypeOf((map<@string, any>)default),

        UTF8: cbor.UTF8RejectInvalid,

        FieldNameMatching: cbor.FieldNameMatchingCaseSensitive,

        DefaultByteStringType: reflect.TypeOf(""),

        ByteStringToString: cbor.ByteStringToStringAllowedWithExpectedLaterEncoding,

        FieldNameByteString: cbor.FieldNameByteStringAllowed,

        UnrecognizedTagToAny: cbor.UnrecognizedTagContentToAny,

        TimeTagToAny: cbor.TimeTagToRFC3339Nano,

        ByteStringToTime: cbor.ByteStringToTimeAllowed,

        NaN: cbor.NaNDecodeForbidden,
        Inf: cbor.InfDecodeForbidden,

        ByteStringExpectedFormat: cbor.ByteStringExpectedBase64,

        BignumTag: cbor.BignumTagForbidden,

        SimpleValues: simpleValues,

        BinaryUnmarshaler: cbor.BinaryUnmarshalerNone,

        TextUnmarshaler: cbor.TextUnmarshalerTextString
    ).DecMode();
    if (err != nil) {
        throw panic(err);
    }
    return decode;
})(); }

public static cbor.DecMode Decode;
internal static void initᴛDecode() { Decode = func([GoFunc("init.func3")] cbor.DecMode () => {
    var opts = decode.DecOptions();
    opts.JSONUnmarshalerTranscoder = new TranscodeFuncᴠTranscoder(new TranscodeFunc(TranscodeToJSON));
    var (dm, err) = opts.DecMode();
    if (err != nil) {
        throw panic(err);
    }
    return dm;
})(); }

public static cbor.DecMode DecodeLax;
internal static void initᴛDecodeLax() { DecodeLax = func([GoFunc("init.func4")] cbor.DecMode () => {
    var opts = Decode.DecOptions();
    opts.ExtraReturnErrors &= unchecked((cbor.ExtraDecErrorCond)~(cbor.ExtraDecErrorCond)(cbor.ExtraDecErrorUnknownField));
    var (dm, err) = opts.DecMode();
    if (err != nil) {
        throw panic(err);
    }
    return dm;
})(); }

} // end modes_package
