/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using sync = sync_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class meta_package {


partial struct isListCacheᴛ1 /*dyn*/ {
    internal sync.RWMutex @lock;
    internal map<reflect.Type, bool> byType;
}
internal static readonly ж<isListCacheᴛ1> ᏑisListCache = new StaticBox<isListCacheᴛ1>(new isListCacheᴛ1(
    byType: new map<reflect.Type, bool>(1024)
));
internal static ref isListCacheᴛ1 isListCache => ref ((StaticBox<isListCacheᴛ1>)ᏑisListCache).ValueSlot;

public static bool IsListType(runtime.Object obj) {
    switch (obj.type()) {
    case {} ΔtΔ1 when ΔtΔ1._<runtime.Unstructured>(out var tΔ1): {
        return tΔ1.IsList();
    }}
    var t = reflect.TypeOf(obj);

    ᏑisListCache.of(isListCacheᴛ1.Ꮡlock).RLock();
    var (ok, exists) = isListCache.byType[t, ꟷ];
    ᏑisListCache.of(isListCacheᴛ1.Ꮡlock).RUnlock();

    if (!exists) {
        var (_, err) = getItemsPtr(obj);
        ok = err == nil;

        ᏑisListCache.of(isListCacheᴛ1.Ꮡlock).Lock();
        if (len(isListCache.byType) < 1024) {
            isListCache.byType[t] = ok;
        }
        ᏑisListCache.of(isListCacheᴛ1.Ꮡlock).Unlock();
    }

    return ok;
}

internal static error errExpectFieldItems = errors.New("no Items field in this object");
internal static error errExpectSliceItems = errors.New("Items field must be a slice of objects");

public static (any, error) GetItemsPtr(runtime.Object list) {
    var (obj, err) = getItemsPtr(list);
    if (err != nil) {
        return (default, fmt.Errorf("%T is not a list: %v"u8, list, err));
    }
    return (obj, default);
}

internal static (any, error) getItemsPtr(runtime.Object list) {
    var (v, err) = conversion.EnforcePtr(list);
    if (err != nil) {
        return (default, err);
    }

    var items = v.FieldByName("Items");
    if (!items.IsValid()) {
        return (default, errExpectFieldItems);
    }
    switch (items.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Pointer: {
        var target = reflect.TypeOf(items.Interface()).Elem();
        if (target.Kind() != reflect.Slice) {
            return (default, errExpectSliceItems);
        }
        return (items.Interface(), default);
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return (items.Addr().Interface(), default);
    }
    default: {
        return (default, errExpectSliceItems);
    }}

}

public static error EachListItem(runtime.Object obj, Func<runtime.Object, error> fn) {
    return eachListItem(obj, fn, false);
}

public static error EachListItemWithAlloc(runtime.Object obj, Func<runtime.Object, error> fn) {
    return eachListItem(obj, fn, true);
}

internal static error eachListItem(runtime.Object obj, Func<runtime.Object, error> fn, bool allocNew) {
    if (obj._<runtime.Unstructured>(out var unstructured)) {
        if (allocNew) {
            return unstructured.EachListItemWithAlloc(fn);
        }
        return unstructured.EachListItem(fn);
    }
    var (itemsPtr, err) = GetItemsPtr(obj);
    if (err != nil) {
        return err;
    }
    (var items, err) = conversion.EnforcePtr(itemsPtr);
    if (err != nil) {
        return err;
    }
    nint len = items.Len();
    if (len == 0) {
        return default;
    }
    var takeAddr = false;
    var elemType = items.Type().Elem(); if (elemType.Kind() != reflect.Pointer && elemType.Kind() != reflect.Interface) {
        if (!items.Index(0).CanAddr()) {
            return fmt.Errorf("unable to take address of items in %T for EachListItem"u8, obj);
        }
        takeAddr = true;
    }

    for (nint i = 0; i < len; i++) {
        var raw = items.Index(i);
        if (takeAddr) {
            if (allocNew) {
                var itemCopy = reflect.New(raw.Type());
                itemCopy.Elem().Set(raw);
                raw = itemCopy;
            } else {
                raw = raw.Addr();
            }
        }
        var switchᴛ1 = raw.Interface();
        switch (switchᴛ1.type()) {
        case ж<runtime.RawExtension> item: {
            var errΔ1 = fn(item.Object); if (errΔ1 != nil) {
                return errΔ1;
            }
            break;
        }
        case {} Δitem when Δitem._<runtime.Object>(out var item): {
            var errΔ2 = fn(item); if (errΔ2 != nil) {
                return errΔ2;
            }
            break;
        }
        default: {
            var item = switchᴛ1;
            var (objΔ1, ok) = item._<runtime.Object>(ᐧ);
            if (!ok) {
                return fmt.Errorf("%v: item[%v]: Expected object, got %#v(%s)"u8, objΔ1, i, raw.Interface(), raw.Kind());
            }
            var errΔ3 = fn(objΔ1); if (errΔ3 != nil) {
                return errΔ3;
            }
            break;
        }}
    }
    return default;
}

public static (slice<runtime.Object>, error) ExtractList(runtime.Object obj) {
    return extractList(obj, false);
}

public static (slice<runtime.Object>, error) ExtractListWithAlloc(runtime.Object obj) {
    return extractList(obj, true);
}

internal static (slice<runtime.Object>, error) extractList(runtime.Object obj, bool allocNew) {
    var (itemsPtr, err) = GetItemsPtr(obj);
    if (err != nil) {
        return (default, err);
    }
    (var items, err) = conversion.EnforcePtr(itemsPtr);
    if (err != nil) {
        return (default, err);
    }
    if (items.IsNil()) {
        return (default, default);
    }
    var list = new slice<runtime.Object>(items.Len());
    if (len(list) == 0) {
        return (list, default);
    }
    var elemType = items.Type().Elem();
    var isRawExtension = AreEqual(elemType, rawExtensionObjectType);
    var implementsObject = elemType.Implements(objectType);
    foreach (var i in range(len(list))) {
        var raw = items.Index(i);
        switch (ᐧ) {
        case {} when isRawExtension: {
            var item = raw.Interface()._<runtime.RawExtension>();
            switch (ᐧ) {
            case {} when item.Object != nil: {
                list[i] = item.Object;
                break;
            }
            case {} when item.Raw != nil: {
                list[i] = new runtime.UnknownжObject(Ꮡ(new runtime.Unknown(Raw: item.Raw)));
                break;
            }
            default: {
                list[i] = default;
                break;
            }}

            break;
        }
        case {} when implementsObject: {
            list[i] = raw.Interface()._<runtime.Object>();
            break;
        }
        case {} when allocNew: {
            var itemCopy = reflect.New(raw.Type());
            itemCopy.Elem().Set(raw);
            bool okΔ1 = default;
            (list[i], okΔ1) = itemCopy.Interface()._<runtime.Object>(ᐧ); if (!okΔ1) {
                return (default, fmt.Errorf("%v: item[%v]: Expected object, got %#v(%s)"u8, obj, i, raw.Interface(), raw.Kind()));
            }
            break;
        }
        default: {
            bool foundΔ1 = default;
            (list[i], foundΔ1) = raw.Addr().Interface()._<runtime.Object>(ᐧ); if (!foundΔ1) {
                return (default, fmt.Errorf("%v: item[%v]: Expected object, got %#v(%s)"u8, obj, i, raw.Interface(), raw.Kind()));
            }
            break;
        }}

    }
    return (list, default);
}

internal static reflect.Type objectSliceType = reflect.TypeOf(slice<runtime.Object>([]));
internal static reflect.Type objectType = reflect.TypeOf((ж<runtime.Object>)nil).Elem();
internal static reflect.Type rawExtensionObjectType = reflect.TypeOf(new runtime.RawExtension());

public static nint LenList(runtime.Object list) {
    var (itemsPtr, err) = GetItemsPtr(list);
    if (err != nil) {
        return 0;
    }
    (var items, err) = conversion.EnforcePtr(itemsPtr);
    if (err != nil) {
        return 0;
    }
    return items.Len();
}

public static error SetList(runtime.Object list, slice<runtime.Object> objects) {
    var (itemsPtr, err) = GetItemsPtr(list);
    if (err != nil) {
        return err;
    }
    (var items, err) = conversion.EnforcePtr(itemsPtr);
    if (err != nil) {
        return err;
    }
    if (AreEqual(items.Type(), objectSliceType)) {
        items.Set(reflect.ValueOf(objects));
        return default;
    }
    var Δslice = reflect.MakeSlice(items.Type(), len(objects), len(objects));
    foreach (var i in range(len(objects))) {
        var dest = Δslice.Index(i);
        if (AreEqual(dest.Type(), rawExtensionObjectType)) {
            dest = dest.FieldByName("Object");
        }

        if (reflect.TypeOf(objects[i]).AssignableTo(dest.Type())) {
            dest.Set(reflect.ValueOf(objects[i]));
            continue;
        }

        var (src, errΔ1) = conversion.EnforcePtr(objects[i]);
        if (errΔ1 != nil) {
            return errΔ1;
        }
        if (src.Type().AssignableTo(dest.Type())) {
            dest.Set(src);
        } else if (src.Type().ConvertibleTo(dest.Type())) {
            dest.Set(src.Convert(dest.Type()));
        } else {
            return fmt.Errorf("item[%d]: can't assign or convert %v into %v"u8, i, src.Type(), dest.Type());
        }
    }
    items.Set(Δslice);
    return default;
}

} // end meta_package
