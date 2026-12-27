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

using bytes = bytes_package;
using fmt = fmt_package;
using exec = os.exec_package;
using strings = strings_package;
using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using Δextensions = global::go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.types.known;
using gnostic_extension_v1 = global::go.github.com.google.gnostic_models.extensions.gnostic_extension_v1_package;
using os;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

partial class compiler_package {

partial struct ExtensionHandler {
    public @string Name;
}

public static (bool handled, ж<anypb.Any> response, error err) CallExtension(ж<Context> Ꮡcontext, ж<yaml.Node> @in, @string extensionName) {
    bool handled = default;
    ж<anypb.Any> response = default;
    error err = default;
    ref var context = ref Ꮡcontext.DerefOrNull();

    if (Ꮡcontext == nil || context.ExtensionHandlers == nil) {
        return (false, default, default);
    }
    handled = false;
    foreach (var (_, vᴛ1) in range((context.ExtensionHandlers).ValueSlot)) {
        var handler = vᴛ1;

        (response, err) = handler.handle(@in, extensionName);
        if (response == nil) {
            continue;
        } else {
            handled = true;
            break;
        }
    }
    return (handled, response, err);
}

internal static (ж<anypb.Any>, error) handle⁔(/*this*/ ref ExtensionHandler extensionHandlers, ж<yaml.Node> @in, @string extensionName) {
    if (extensionHandlers.Name != ""u8) {
        var (yamlData, _) = yaml.Marshal(@in.OrTypedNil());
        var request = Ꮡ(new Δextensions.ExtensionHandlerRequest(
            CompilerVersion: Ꮡ(new Δextensions.Version(
                Major: 0,
                Minor: 1,
                Patch: 0
            )),
            Wrapper: Ꮡ(new Δextensions.Wrapper(
                Version: "unknown",
                Yaml: ((@string)yamlData),
                ExtensionName: extensionName
            ))
        ));
        var (requestBytes, _) = proto.Marshal(new Δextensions.ExtensionHandlerRequestжProtoMessage(request));
        var cmd = exec.Command(extensionHandlers.Name);
        cmd.Stdin = new bytes_ReaderжReader(bytes.NewReader(requestBytes));
        var (output, err) = cmd.Output();
        if (err != nil) {
            return (default, err);
        }
        var response = Ꮡ(new Δextensions.ExtensionHandlerResponse());
        err = proto.Unmarshal(output, new Δextensions.ExtensionHandlerResponseжProtoMessage(response));
        if (err != nil || !response.Handled) {
            return (default, err);
        }
        if (len(response.Errors) != 0) {
            var evalᴛ1 = strings.Join(response.Errors, ",");
            return (default, fmt.Errorf("Errors when parsing: %+v for field %s by vendor extension handler %s. Details %+v"u8, @in.OrTypedNil(), extensionName, extensionHandlers.Name, evalᴛ1));
        }
        return ((~response).Value, default);
    }
    return (default, default);
}

} // end compiler_package
