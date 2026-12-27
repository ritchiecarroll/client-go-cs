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

using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;

partial class mergepatch_package {

public static error ErrBadJSONDoc = errors.New("invalid JSON document");
public static error ErrNoListOfLists = errors.New("lists of lists are not supported");
public static error ErrBadPatchFormatForPrimitiveList = errors.New("invalid patch format of primitive list");
public static error ErrBadPatchFormatForRetainKeys = errors.New("invalid patch format of retainKeys");
public static error ErrBadPatchFormatForSetElementOrderList = errors.New("invalid patch format of setElementOrder list");
public static error ErrPatchContentNotMatchRetainKeys = errors.New("patch content doesn't match retainKeys list");
public static error ErrUnsupportedStrategicMergePatchFormat = errors.New("strategic merge patch format is not supported");

public static error ErrNoMergeKey(map<@string, any> m, @string k) {
    return fmt.Errorf("map: %v does not contain declared merge key: %s"u8, m, k);
}

public static error ErrBadArgType(any expected, any actual) {
    return fmt.Errorf("expected a %s, but received a %s"u8,
        reflect.TypeOf(expected),
        reflect.TypeOf(actual));
}

public static partial error ErrBadArgKind(any expected, any actual) {
    @string expectedKindString = default, actualKindString = default;
    if (expected == nil) {
        expectedKindString = "nil";
    } else {
        expectedKindString = reflect.TypeOf(expected).Kind().String();
    }
    if (actual == nil) {
        actualKindString = "nil";
    } else {
        actualKindString = reflect.TypeOf(actual).Kind().String();
    }
    return fmt.Errorf("expected a %s, but received a %s"u8, expectedKindString, actualKindString);
}

public static error ErrBadPatchType(any t, map<@string, any> m) {
    return fmt.Errorf("unknown patch type: %s in map: %v"u8, t, m);
}

public static bool IsPreconditionFailed(error err) {
    var (_, ok) = err._<ErrPreconditionFailed>(ᐧ);
    return ok;
}

partial struct ErrPreconditionFailed {
    internal @string message;
}

public static ErrPreconditionFailed NewErrPreconditionFailed(map<@string, any> target) {
    @string s = fmt.Sprintf("precondition failed for: %v"u8, target);
    return new ErrPreconditionFailed(s);
}

internal static @string Error⁔(/*this*/ ErrPreconditionFailed err) {
    return err.message;
}

partial struct ErrConflict {
    internal @string message;
}

public static ErrConflict NewErrConflict(@string patch, @string current) {
    @string s = fmt.Sprintf("patch:\n%s\nconflicts with changes made from original to current:\n%s\n"u8, patch, current);
    return new ErrConflict(s);
}

internal static @string Error⁔(/*this*/ ErrConflict err) {
    return err.message;
}

public static bool IsConflict(error err) {
    var (_, ok) = err._<ErrConflict>(ᐧ);
    return ok;
}

} // end mergepatch_package
