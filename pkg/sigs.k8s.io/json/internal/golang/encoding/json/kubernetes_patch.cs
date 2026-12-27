/*
Copyright 2021 The Kubernetes Authors.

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

global using UnmarshalTypeError = go.encoding.json_package.UnmarshalTypeError;
global using UnmarshalFieldError = go.encoding.json_package.UnmarshalFieldError;
global using InvalidUnmarshalError = go.encoding.json_package.InvalidUnmarshalError;
global using Number = go.encoding.json_package.Number;
global using RawMessage = go.encoding.json_package.RawMessage;
global using Token = object;
global using Delim = go.encoding.json_package.Delim;

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using gojson = go.encoding.json_package;
using strconv = strconv_package;
using strings = strings_package;

partial class json_package {

public delegate void UnmarshalOpt(ж<decodeState> _);

public static void UseNumber(ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.useNumber = true;
}
public static void DisallowUnknownFields(ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.disallowUnknownFields = true;
}

public static void CaseSensitive(ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.caseSensitive = true;
}
internal static void CaseSensitive⁔(/*this*/ ref Decoder d) {
    d.d.caseSensitive = true;
}

public static void PreserveInts(ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.preserveInts = true;
}
internal static void PreserveInts⁔(/*this*/ ref Decoder d) {
    d.d.preserveInts = true;
}

public static void DisallowDuplicateFields(ж<decodeState> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    d.disallowDuplicateFields = true;
}
internal static void DisallowDuplicateFields⁔(/*this*/ ref Decoder d) {
    d.d.disallowDuplicateFields = true;
}

internal static ж<strictError> newFieldError⁔(/*this*/ ref decodeState d, strictErrType errType, @string field) {
    if (len(d.strictFieldStack) > 0) {
        return Ꮡ(new strictError(
            ErrType: errType,
            Path: strings.Join(d.strictFieldStack, "") + "."u8 + field
        ));
    } else {
        return Ꮡ(new strictError(
            ErrType: errType,
            Path: field
        ));
    }
}

internal static void saveStrictError⁔(/*this*/ ref decodeState d, ж<strictError> Ꮡerr) {
    ref var err = ref Ꮡerr.DerefOrNull();

    if (len(d.savedStrictErrors) >= 100) {
        return;
    }
    if (d.seenStrictErrors == nil) {
        d.seenStrictErrors = new map<strictError, EmptyStruct>{};
    }
    var (_, seen) = d.seenStrictErrors[err, ꟷ]; if (seen) {
        return;
    }

    d.seenStrictErrors[err] = new EmptyStruct();
    d.savedStrictErrors = append(d.savedStrictErrors, (error)(new strictErrorжerror(Ꮡerr)));
}

internal static void appendStrictFieldStackKey⁔(/*this*/ ref decodeState d, @string key) {
    if (!d.disallowDuplicateFields && !d.disallowUnknownFields) {
        return;
    }
    if (len(d.strictFieldStack) > 0) {
        d.strictFieldStack = append(d.strictFieldStack, (@string)".", key);
    } else {
        d.strictFieldStack = append(d.strictFieldStack, key);
    }
}

internal static void appendStrictFieldStackIndex⁔(/*this*/ ref decodeState d, nint i) {
    if (!d.disallowDuplicateFields && !d.disallowUnknownFields) {
        return;
    }
    var evalᴛ1 = strconv.Itoa(i);
    d.strictFieldStack = append(d.strictFieldStack, (@string)"[", evalᴛ1, (@string)"]");
}

public partial struct strictErrType /*@string*/;

internal static readonly strictErrType unknownStrictErrType = "unknown field"u8;
internal static readonly strictErrType duplicateStrictErrType = "duplicate field"u8;

partial struct strictError {
    public strictErrType ErrType;
    public @string Path;
}

internal static @string Error⁔(/*this*/ ref strictError e) {
    var evalᴛ1 = strconv.Quote(e.Path);
    return ((@string)e.ErrType) + " "u8 + evalᴛ1;
}

internal static @string FieldPath⁔(/*this*/ ref strictError e) {
    return e.Path;
}

internal static void SetFieldPath⁔(/*this*/ ref strictError e, @string path) {
    e.Path = path;
}

partial struct UnmarshalStrictError {
    public slice<error> Errors;
}

internal static @string Error⁔(/*this*/ ref UnmarshalStrictError e) {
    ref var b = ref heap(new strings.Builder(), out var Ꮡb);
    Ꮡb.WriteString("json: ");
    foreach (var (i, err) in range(e.Errors)) {
        if (i > 0) {
            Ꮡb.WriteString(", ");
        }
        Ꮡb.WriteString(err.Error());
    }
    return b.String();
}

} // end json_package
