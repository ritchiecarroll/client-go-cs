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

using yaml = global::go.go.yaml.@in.yaml.v3.yaml_package;

partial class compiler_package {

partial struct Context {
    public ж<Context> Parent;
    public @string Name;
    public ж<yaml.Node> Node;
    public ж<slice<ExtensionHandler>> ExtensionHandlers;
}

public static ж<Context> NewContextWithExtensions(@string name, ж<yaml.Node> node, ж<Context> parent, ж<slice<ExtensionHandler>> extensionHandlers) {
    return Ꮡ(new Context(Name: name, Node: node, Parent: parent, ExtensionHandlers: extensionHandlers));
}

public static ж<Context> NewContext(@string name, ж<yaml.Node> node, ж<Context> Ꮡparent) {
    ref var parent = ref Ꮡparent.DerefOrNull();

    if (Ꮡparent != nil) {
        return Ꮡ(new Context(Name: name, Node: node, Parent: Ꮡparent, ExtensionHandlers: parent.ExtensionHandlers));
    }
    return Ꮡ(new Context(Name: name, Parent: Ꮡparent, ExtensionHandlers: nil));
}

internal static @string Description⁔(/*this*/ ref Context context) {
    @string name = context.Name;
    if (context.Parent != nil) {
        name = context.Parent.Description() + "."u8 + name;
    }
    return name;
}

} // end compiler_package
