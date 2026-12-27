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

namespace go.github.com.google.gnostic_models.extensions;

using ioutil = io.ioutil_package;
using log = log_package;
using os = os_package;
using proto = global::go.google.golang.org.protobuf.proto_package;
using anypb = global::go.google.golang.org.protobuf.types.known.anypb_package;
using global::go.google.golang.org.protobuf;
using global::go.google.golang.org.protobuf.types.known;
using io;
using io = io_package;
using protoreflect = global::go.google.golang.org.protobuf.reflect.protoreflect_package;

partial class gnostic_extension_v1_package {

public delegate (bool, protoreflect.ProtoMessage, error) extensionHandler(@string name, @string yamlInput);

public static partial void ΔMain(extensionHandler handler) {
    var (data, err) = ioutil.ReadAll(new os_FileжReader(os.Stdin));
    if (err != nil) {
        log.Println("File error:", err.Error());
        os.Exit(1);
    }
    if (len(data) == 0) {
        log.Println("No input data.");
        os.Exit(1);
    }
    var request = Ꮡ(new ExtensionHandlerRequest());
    err = proto.Unmarshal(data, new ExtensionHandlerRequestжProtoMessage(request));
    if (err != nil) {
        log.Println("Input error:", err.Error());
        os.Exit(1);
    }
    (var handled, var output, err) = handler(request.Wrapper.ExtensionName, request.Wrapper.Yaml);
    var response = Ꮡ(new ExtensionHandlerResponse(
        Handled: false,
        Errors: new slice<@string>(0)
    ));
    if (err != nil) {
        var evalᴛ1 = err.Error();
        response.Errors = append(response.Errors, evalᴛ1);
    } else if (handled) {
        response.Handled = true;
        (response.Value.Value, err) = anypb.New(output);
        if (err != nil) {
            var evalᴛ2 = err.Error();
            response.Errors = append(response.Errors, evalᴛ2);
        }
    }
    var (responseBytes, _) = proto.Marshal(new ExtensionHandlerResponseжProtoMessage(response));
    os.Stdout.Write(responseBytes);
}

} // end gnostic_extension_v1_package
