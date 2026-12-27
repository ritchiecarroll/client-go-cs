/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;

partial class strategicpatch_package {

partial struct LookupPatchMetaError {
    public @string Path;
    public error Err;
}

internal static @string Error⁔(/*this*/ LookupPatchMetaError e) {
    return fmt.Sprintf("LookupPatchMetaError(%s): %v"u8, e.Path, e.Err);
}

partial struct FieldNotFoundError {
    public @string Path;
    public @string Field;
}

internal static @string Error⁔(/*this*/ FieldNotFoundError e) {
    return fmt.Sprintf("unable to find api field %q in %s"u8, e.Field, e.Path);
}

partial struct InvalidTypeError {
    public @string Path;
    public @string Expected;
    public @string Actual;
}

internal static @string Error⁔(/*this*/ InvalidTypeError e) {
    return fmt.Sprintf("invalid type for %s: got %q, expected %q"u8, e.Path, e.Actual, e.Expected);
}

} // end strategicpatch_package
