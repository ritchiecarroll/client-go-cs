// Copyright 2017 Google LLC. All Rights Reserved.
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

namespace go.github.com.google.gnostic_models;

using fmt = fmt_package;

partial class compiler_package {

partial struct Error {
    public ж<Context> Context;
    public @string Message;
}

public static ж<Error> NewError(ж<Context> context, @string message) {
    return Ꮡ(new Error(Context: context, Message: message));
}

internal static @string locationDescription⁔(/*this*/ ref Error err) {
    if (err.Context.Node != nil) {
        var evalᴛ1 = err.Context.Description();
        return fmt.Sprintf("[%d,%d] %s"u8, err.Context.Node.Line, err.Context.Node.Column, evalᴛ1);
    }
    return err.Context.Description();
}

internal static @string Error⁔(/*this*/ ref Error err) {
    if (err.Context == nil) {
        return err.Message;
    }
    return err.locationDescription() + " "u8 + err.Message;
}

partial struct ErrorGroup {
    public slice<error> Errors;
}

public static error NewErrorGroupOrNil(slice<error> errors) {
    if (len(errors) == 0) {
        return default;
    } else if (len(errors) == 1) {
        return errors[0];
    } else {
        return new ErrorGroupжerror(Ꮡ(new ErrorGroup(Errors: errors)));
    }
}

internal static @string Error⁔(/*this*/ ref ErrorGroup group) {
    @string result = "";
    foreach (var (i, err) in range(group.Errors)) {
        if (i > 0) {
            result += "\n"u8;
        }
        result += err.Error();
    }
    return result;
}

} // end compiler_package
